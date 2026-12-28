using System;
using System.Collections.Generic;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;
using GameCore.HotUpdate.Battle.Show;
using ExiledToolkit;
using ExiledToolkit.Game;
using HarmonyLib;
using Il2CppInterop.Runtime;
using TimeControl.Core;
using UnityEngine;
using CameraTouch = GameCore.Scripts.CameraTouch;

namespace TimeControl.Adapters;

/// <summary>The settings the hooks read; fixed for the session.</summary>
internal sealed record SpeedSettings(
    IReadOnlyList<float> SlowSpeeds,
    IReadOnlyList<float> FastMultiples,
    KeyCode PauseKey,
    KeyCode CenterCameraKey,
    bool IsSleepFastForwardOn,
    bool IsExpeditionOn);

/// <summary>
/// The Harmony hooks into the game's time manager, hotkeys and hover testing. Static because a patch has nowhere else
/// to look; the ticker owns everything that changes over time and writes <see cref="LastRunningLevel"/>
/// here.
/// </summary>
internal static partial class SpeedPatches
{
    /// <summary>
    /// Who asked for a speed change: the game (its buttons, keys and menus), the player through this mod's keys, the
    /// player through this mod's copy of the speed buttons, or this mod itself.
    /// </summary>
    private enum ChangeSource
    {
        Game,
        Player,
        Button,
        Mod,
    }

    private static readonly SpeedChangeFanOut FanOut = new();

    /// <summary>The game's speed keys and the level its key handler sends for each.</summary>
    private static readonly (HotKeyAction Action, int Level)[] GameSpeedKeys =
    {
        (HotKeyAction.SpeedSlow, PauseToggle.Slow),
        (HotKeyAction.Speed1x, PauseToggle.Normal),
        (HotKeyAction.Speed2x, PauseToggle.Double),
        (HotKeyAction.Speed3x, PauseToggle.Triple),
        (HotKeyAction.SpeedPause, PauseToggle.Paused),
    };

    private static IReadOnlyList<float> _slowSpeeds = Array.Empty<float>();
    private static IReadOnlyList<float> _fastMultiples = Array.Empty<float>();
    private static KeyCode _pauseKey = KeyCode.None;
    private static KeyCode _centerCameraKey = KeyCode.None;
    private static IntPtr _listeningActionField;
    private static IntPtr _listeningActionClass;
    private static int _slowIndex = SlowGear.GamesOwn;
    private static SlowPress _slowPressFrom = SlowPress.FromOtherSpeed;
    private static int? _forcedSlowIndex;
    private static float? _lastLoggedHeld;
    private static int _fastGear = FastGear.GamesOwn;
    private static int? _forcedFastGear;
    private static FastPress _fastPressFrom = FastPress.FromOtherSpeed;
    private static string? _lastLoggedFast;
    private static ChangeSource _changeSource = ChangeSource.Game;
    private static bool _wasChangedByHand;
    private static bool _isPausedByKey;
    private static bool _wasPauseRefused;
    private static bool _isExpeditionOn;
    private static bool _isNormalMode;
    private static bool _isInputOff;
    private static bool _areKeysSetUp;
    private static bool _hasLoggedPauseKeyIgnored;
    private static bool _hasLoggedPauseKeyTaken;
    private static PatchKit? _hooks;
    private static Action<string> _log = _ => { };

    /// <summary>The speed level the pause key and idle freeze resume to.</summary>
    internal static int LastRunningLevel = PauseToggle.Normal;

    public static bool OwnsSlowGear => _slowSpeeds.Count > 0;

    public static bool OwnsFastGear => _fastMultiples.Count > 0;

    /// <summary>
    /// Whether the live world's last speed change was the player pausing through this mod's pause key, so the pause
    /// badge can say who holds the game. Any later change, by anyone, clears it.
    /// </summary>
    public static bool IsPausedByKey => _isPausedByKey;

    /// <summary>
    /// Whether the game was in its normal mode on the last frame it handled keys, where it would answer its own speed
    /// keys. False until the key hook has run, so nothing that depends on it shows before the game's mode is known.
    /// </summary>
    public static bool IsNormalMode => _isNormalMode;

    /// <summary>Whether the game had the player's input turned off on the last frame it handled keys, as it does in a scene it plays.</summary>
    public static bool IsInputOff => _isInputOff;

    /// <summary>Called on the main thread after each change of TimeControlOnExpeditions.</summary>
    public static void UseExpedition(bool isOn) => _isExpeditionOn = isOn;

    /// <summary>The fast gear sleep runs at: the one with the largest multiple, or the game's high speed when there are none.</summary>
    public static int FastestGear => FastGear.FastestGear(_fastMultiples);

    public static void Apply(PatchKit hooks, SpeedSettings settings, Action<string> log)
    {
        _hooks = hooks;
        _slowSpeeds = settings.SlowSpeeds;
        _fastMultiples = settings.FastMultiples;
        _pauseKey = settings.PauseKey;
        _centerCameraKey = settings.CenterCameraKey;
        _isExpeditionOn = settings.IsExpeditionOn;
        _log = log;

        hooks.Patch(typeof(SpeedPatches), typeof(GameTimeManager), nameof(GameTimeManager.ChangeGameSpeed), prefix: nameof(BeforeSpeedChange),
            done: "speed changes watched", consequence: "leftover game worlds cannot be detected and the slow button keeps the game's behaviour");

        if (OwnsSlowGear)
        {
            hooks.Patch(typeof(SpeedPatches), typeof(GameTimeManager), nameof(GameTimeManager.ChangeGameSpeed), postfix: nameof(HoldChosenSlowSpeed),
                done: $"slow button goes on from the game's slow to {string.Join(" then ", Labels())}", consequence: "the slow button keeps the game's behaviour");
            hooks.Patch(typeof(SpeedPatches), typeof(GameTimeManager), nameof(GameTimeManager.UpdateIdleSlowdown), prefix: nameof(SkipGameIdleSlowdownOnOurSpeeds),
                done: "the game's idle slowdown is off while one of our slow speeds is held", consequence: "the game may drop our slow speeds to 0.3x when idle");
        }

        if (OwnsFastGear)
        {
            hooks.Patch(typeof(SpeedPatches), typeof(GameTimeManager), nameof(GameTimeManager.ChangeGameSpeed), postfix: nameof(HoldChosenFastSpeed),
                done: $"fast button goes on to {string.Join(" then ", FastLabels())} the game's high speed", consequence: "the fast button keeps the game's behaviour");
        }

        if (settings.IsSleepFastForwardOn)
        {
            hooks.Patch(typeof(SpeedPatches), typeof(GameTimeManager), nameof(GameTimeManager.StartTempSpeedUp), prefix: nameof(SkipGameSleepSpeedUp),
                done: "the game's sleep speed-up is replaced by the sleep fast-forward",
                consequence: "the game's sleep speed-up takes over from the sleep fast-forward partway through a sleep");
        }

        hooks.Patch(typeof(SpeedPatches), typeof(CameraTouch), nameof(CameraTouch.Update), prefix: nameof(KeepHoverTestOnRealTime),
            done: "hover highlight works while paused", consequence: "objects will not highlight on hover while paused");

        FindListeningActionField();

        // Last, so the key handler runs after every other mod's hook on the same method.
        hooks.Patch(typeof(SpeedPatches), typeof(HotKeyManager), nameof(HotKeyManager.Update), null, Priority.Last, prefix: nameof(HandleSpeedKeys),
            done: KeysHooked(settings.PauseKey), consequence: "the pause key and the game's speed keys before the disaster and on expeditions will not work");
    }

    private static string KeysHooked(KeyCode pauseKey)
    {
        var where = _isExpeditionOn ? "in the countdown to the disaster and on expeditions" : "in the countdown to the disaster";

        return pauseKey == KeyCode.None
            ? $"the game's speed keys work {where}"
            : $"{pauseKey} toggles pause, and the game's speed keys work {where}";
    }

    /// <summary>The slow speed being held, or null when the slow button is not in use, not ours, or on the game's slow.</summary>
    public static float? HeldSlowSpeed(GameTimeManager time)
    {
        if (!IsOnOurSlowSpeed || !time.IsSlowGearActive) return null;

        return _slowSpeeds[_slowIndex];
    }

    /// <summary>Whether the slow button sits on one of our speeds rather than the game's slow.</summary>
    private static bool IsOnOurSlowSpeed => _slowIndex >= 0 && _slowIndex < _slowSpeeds.Count;

    /// <summary>
    /// The fast speed being held, or null on the game's high speed, at any other speed, while paused, or before
    /// the game's high speed is known.
    /// </summary>
    public static float? HeldFastSpeed(GameTimeManager time)
    {
        if (!OwnsFastGear || _fastGear == FastGear.GamesOwn || time.IsPausedScale() || time.GetSpeedLevel() != PauseToggle.Triple) return null;

        return FastGear.HeldScale(time.ChapterSpeedUp2, FastMultiple());
    }

    /// <summary>The speed the game runs at, or resumes to while paused, with the fast gear in use.</summary>
    public static GameSpeed CurrentSpeed(GameTimeManager time, bool isPaused) =>
        GameSpeed.Of(isPaused ? LastRunningLevel : time.GetSpeedLevel(), _fastGear);

    /// <summary>Makes the next resume, from the pause key, the play button or idle freeze, go back to this speed.</summary>
    public static void SetResumeSpeed(GameSpeed speed)
    {
        LastRunningLevel = speed.Level;
        _fastGear = FastGear.Valid(speed.Gear, _fastMultiples.Count);
    }

    /// <summary>A new world starts at the game's speeds, and unpaused by the pause key.</summary>
    public static void ForgetWorld()
    {
        _fastGear = FastGear.GamesOwn;
        _isPausedByKey = false;
        _wasPauseRefused = false;
    }

    /// <summary>Whether the player or the game's speed buttons changed the live world's speed since the last call.</summary>
    public static bool TakeSpeedChangedByHand()
    {
        var wasChanged = _wasChangedByHand;

        _wasChangedByHand = false;

        return wasChanged;
    }

    /// <summary>Whether a pause was refused since the last call, as an expedition was being finished.</summary>
    public static bool TakePauseRefused()
    {
        var wasRefused = _wasPauseRefused;

        _wasPauseRefused = false;

        return wasRefused;
    }

    /// <summary>The most time managers one frame's speed change reached since the last call; 0 when none changed speed.</summary>
    public static int TakeLargestFanOut() => FanOut.TakeLargest();

    /// <summary>A speed change this mod makes on its own, for idle freeze or sleep.</summary>
    public static void ChangeSpeed(GameTimeManager time, int level) => ChangeSpeedAs(time, level, ChangeSource.Mod);

    /// <summary>A speed change this mod makes on its own, landing on the given fast gear when the level is the high speed.</summary>
    public static void ChangeSpeed(GameTimeManager time, GameSpeed speed)
    {
        _forcedFastGear = speed.Gear;

        try
        {
            ChangeSpeed(time, speed.Level);
        }
        finally
        {
            _forcedFastGear = null;
        }
    }

    /// <summary>
    /// A click on this mod's copy of the game's speed buttons. It counts as a change by hand and never as a pause key
    /// press, as a click on the game's button does.
    /// </summary>
    public static void PressSpeedButton(GameTimeManager time, int level) => ChangeSpeedAs(time, level, ChangeSource.Button);

    /// <summary>A speed change the player asked for through this mod's keys.</summary>
    private static void ChangeSpeedForPlayer(GameTimeManager time, int level) => ChangeSpeedAs(time, level, ChangeSource.Player);

    /// <summary>
    /// A speed change this mod makes goes straight to the live time manager, so it would always count one and say
    /// nothing about leftover worlds; only the game's changes, which reach every manager listening, are counted.
    /// No pause goes through while an expedition is being finished, whoever asks for it, the player or this mod, as
    /// the trip home waits on game time; the refusal is kept for the ticker to tell of.
    /// </summary>
    private static void ChangeSpeedAs(GameTimeManager time, int level, ChangeSource source)
    {
        if (IsRefusedForTripHome(time, level))
        {
            _wasPauseRefused = true;

            return;
        }

        _changeSource = source;

        try
        {
            time.ChangeGameSpeed(NightLock.Allowed(level, GameClock.IsNightLocked(time)));
        }
        finally
        {
            _changeSource = ChangeSource.Game;
        }
    }

    private static bool IsRefusedForTripHome(GameTimeManager time, int level) =>
        ExpeditionFinish.RefusesSpeed(level, GameClock.IsExpeditionEnding(GameTimers.Controlled(GameClock.Timer(time), _isExpeditionOn)));

    private static float FastMultiple() => _fastMultiples[Math.Clamp(_fastGear, 1, _fastMultiples.Count) - 1];

    private static IEnumerable<string> Labels()
    {
        foreach (var speed in _slowSpeeds) yield return SlowGear.Label(speed);
    }

    private static IEnumerable<string> FastLabels()
    {
        foreach (var multiple in _fastMultiples) yield return FastGear.Label(multiple);
    }

    /// <summary>
    /// The game's getter for HotKeyManager._listeningAction boxes the nullable, and il2cpp boxes an empty nullable to
    /// null, so the getter throws whenever no key is being rebound. The field and the nullable's class are looked up
    /// once here so <see cref="IsRebindingAKey"/> can box it itself and check for null.
    /// </summary>
    private static void FindListeningActionField()
    {
        try
        {
            _listeningActionField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HotKeyManager>.NativeClassPtr, "_listeningAction");
            _listeningActionClass = Il2CppClassPointerStore<Il2CppSystem.Nullable<HotKeyAction>>.NativeClassPtr;
        }
        catch (Exception ex)
        {
            _listeningActionField = IntPtr.Zero;
            _log("could not look up the key rebinding state: " + ex.Message);
        }

        if (_listeningActionField == IntPtr.Zero || _listeningActionClass == IntPtr.Zero)
        {
            _listeningActionField = IntPtr.Zero;
            _log("the key rebinding state was not found, so the pause key also works while a key is being rebound");
        }
    }

    /// <summary>The game's slow keeps its idle slowdown; on our speeds it would put the game at 0.3x instead.</summary>
    private static bool SkipGameIdleSlowdownOnOurSpeeds() => !IsOnOurSlowSpeed;

    /// <summary>
    /// The game's sleep speed-up would run at its high speed partway through the sleep and put its own speed back
    /// when the sleep ends; sleep runs at the fast gear the ticker picks instead, so the game's is never started.
    /// Its other speed-ups are left alone.
    /// </summary>
    private static bool SkipGameSleepSpeedUp(SpeedUpType speedUpType) => speedUpType != SpeedUpType.Sleep;

    /// <summary>
    /// Every speed change from the game is counted per frame, to catch leftover worlds answering its events. Only
    /// the live world's change counts for the slow and fast buttons, and a press while paused resumes rather than
    /// cycles, so only a running slow or fast speed counts as already slow or fast. Only plain fields are written here:
    /// this runs inside the game's speed change.
    /// </summary>
    private static void BeforeSpeedChange(GameTimeManager __instance, int speed)
    {
        try
        {
            if (_changeSource == ChangeSource.Game) FanOut.Record(UnityFrame.Count(), __instance.Pointer.ToInt64());

            if (!GameClock.IsLive(__instance)) return;

            if (_changeSource != ChangeSource.Mod) _wasChangedByHand = true;

            _isPausedByKey = speed == PauseToggle.Paused && _changeSource == ChangeSource.Player;

            var isPaused = __instance.IsPausedScale();

            _slowPressFrom = SlowGear.PressFrom(isPaused, __instance.IsSlowGearActive);
            _fastPressFrom = FastGear.PressFrom(isPaused, __instance.GetSpeedLevel());
        }
        catch (Exception ex)
        {
            _slowPressFrom = SlowPress.FromOtherSpeed;
            _fastPressFrom = FastPress.FromOtherSpeed;
            Fail("reading the speed before a change", ex);
        }
    }

    /// <summary>
    /// The game's slow is left as the game made it. On one of our speeds the game would run at full speed until
    /// the player idles, so the chosen speed is held at once. In someone else's game the host's speed counts, so
    /// nothing is held.
    /// </summary>
    private static void HoldChosenSlowSpeed(GameTimeManager __instance, int speed)
    {
        if (speed != PauseToggle.Slow || OtherPlayers.IsGuest) return;

        try
        {
            if (!GameClock.IsLive(__instance)) return;

            _slowIndex = _forcedSlowIndex ?? SlowGear.NextIndex(_slowIndex, _slowSpeeds.Count, _slowPressFrom);

            float? held = IsOnOurSlowSpeed ? _slowSpeeds[_slowIndex] : null;

            if (held is { } scale) GameClock.HoldSpeed(__instance, scale);

            if (held == _lastLoggedHeld) return;

            _lastLoggedHeld = held;
            _log(held is { } logged ? $"slow button: holding {SlowGear.Label(logged)}" : "slow button: the game's slow");
        }
        catch (Exception ex)
        {
            Fail("holding the slow speed", ex);
        }
    }

    /// <summary>
    /// The game's high speed button stays lit on every fast gear, since the game reads any speed at or above its high
    /// speed as that level. A change this mod makes for sleep or a resume lands on the gear it asks for; any other
    /// goes by where the speed was. In someone else's game the host's speed counts, so nothing is held.
    /// </summary>
    private static void HoldChosenFastSpeed(GameTimeManager __instance, int speed)
    {
        if (OtherPlayers.IsGuest) return;

        try
        {
            if (!GameClock.IsLive(__instance)) return;

            _fastGear = speed == PauseToggle.Triple && _forcedFastGear is { } forced
                ? FastGear.Valid(forced, _fastMultiples.Count)
                : FastGear.GearAfter(_fastGear, _fastMultiples.Count, speed, _fastPressFrom);

            if (speed != PauseToggle.Triple) return;

            if (HeldFastSpeed(__instance) is { } held) GameClock.HoldSpeed(__instance, held);

            LogFastSpeed(__instance);
        }
        catch (Exception ex)
        {
            Fail("holding the fast speed", ex);
        }
    }

    private static void LogFastSpeed(GameTimeManager time)
    {
        var gameFastSpeed = time.ChapterSpeedUp2;
        var line = HeldFastSpeed(time) is { } held
            ? $"fast button: holding {held:0.##}x ({FastGear.Label(FastMultiple())} the game's high speed of {gameFastSpeed}x)" +
              (held < gameFastSpeed * FastMultiple() ? $", capped at {FastGear.FastestScale:0}x" : "")
            : $"fast button: the game's high speed of {gameFastSpeed}x";

        if (line == _lastLoggedFast) return;

        _lastLoggedFast = line;
        _log(line);
    }

    /// <summary>
    /// The game tests what the mouse is over once per tenth of a second of game time, which while paused is about a
    /// quarter of an hour of real time; topping its timer up to real time first keeps hover highlights working while
    /// paused or slowed.
    /// </summary>
    private static void KeepHoverTestOnRealTime(CameraTouch __instance)
    {
        try
        {
            var topUp = HoverClock.TopUp(Time.deltaTime, Time.unscaledDeltaTime);

            if (topUp > 0f) __instance.testActionTimer += topUp;
        }
        catch (Exception ex)
        {
            Fail("keeping hover testing on real time", ex);
        }
    }

    /// <summary>
    /// Runs before the game's key handling. The game ignores its speed keys before the disaster and on expeditions,
    /// so there this answers them, along with the pause key wherever it works. A pause key press is never also read as
    /// one of the game's speed keys, unless the game itself uses that key.
    /// </summary>
    private static void HandleSpeedKeys(HotKeyManager __instance, bool __runOriginal)
    {
        SetUpKeysOnce();
        RememberGameMode(__instance);

        if (!__runOriginal || !Input.anyKeyDown) return;

        try
        {
            if (GameClock.Find() is not { IsGameStart: true } time) return;

            var isAfterDisaster = __instance._worldStateType == WorldStateType.PostDisaster;
            var timer = GameTimers.Controlled(GameClock.Timer(time), _isExpeditionOn);

            if (IsPauseKeyDown() && TogglePause(__instance, time, isAfterDisaster, timer)) return;

            if (AreKeysForTheGame(__instance, timer) && SpeedKeys.AreGameKeysOurs(isAfterDisaster, timer)) AnswerGameSpeedKeys(time);
        }
        catch (Exception ex)
        {
            Fail("handling the speed keys", ex);
        }
    }

    /// <summary>
    /// Read every frame, before any key is checked, so the speed buttons know the mode even when no key is pressed, and
    /// the report on a long freeze can say whether input was off.
    /// </summary>
    private static void RememberGameMode(HotKeyManager keys)
    {
        try
        {
            _isNormalMode = keys._gameMode == GameMode.Default;
            _isInputOff = keys._isInputDisabled;
        }
        catch (Exception ex)
        {
            _isNormalMode = false;
            _isInputOff = false;
            Fail("reading the game's mode", ex);
        }
    }

    private static bool IsPauseKeyDown() => _pauseKey != KeyCode.None && Input.GetKeyDown(_pauseKey);

    /// <returns>Whether the press was taken as a pause key press.</returns>
    private static bool TogglePause(HotKeyManager keys, GameTimeManager time, bool isAfterDisaster, GameTimer timer)
    {
        if (keys._isTimePaused && IsPlayerAtTheKeys(keys, timer) && SpeedKeys.IsPauseKeyLive(isAfterDisaster, timer) &&
            GameFreeze.TryLiftOnPauseKey(keys._isInputDisabled)) return true;

        if (!AreKeysForTheGame(keys, timer) || !SpeedKeys.IsPauseKeyLive(isAfterDisaster, timer))
        {
            LogOnce(ref _hasLoggedPauseKeyIgnored,
                $"{_pauseKey} pressed where it does not pause (mode {keys._gameMode}, world {keys._worldStateType}, timer {timer}, " +
                $"menu holding time {keys._isTimePaused}, input off {keys._isInputDisabled}, typing {keys._isTextInputActive || HotKeyManager.IsUGUIInputFocused() || Typing.IsActive}); logged once");

            return false;
        }

        if (IsGameKey(_pauseKey))
        {
            LogOnce(ref _hasLoggedPauseKeyTaken,
                $"{_pauseKey} is bound to one of the game's actions, so it does not pause: rebind that action in the game's key settings or pick another PauseToggleKey; logged once");

            return false;
        }

        ChangeSpeedForPlayer(time, PauseToggle.Target(time.IsPausedScale(), LastRunningLevel));

        return true;
    }

    /// <summary>The game's speed keys, read the way its key handler reads them and sending the levels it sends.</summary>
    private static void AnswerGameSpeedKeys(GameTimeManager time)
    {
        foreach (var (action, level) in GameSpeedKeys)
        {
            if (!Input.GetKeyDown(HotKeyManager.Bind(action))) continue;

            ChangeSpeedForPlayer(time, level);

            return;
        }
    }

    /// <summary>
    /// Done on the first frame the game handles keys rather than at plugin load: the game's key settings are read
    /// through its SettingManager, and reading them at load would build it before the game does.
    /// </summary>
    private static void SetUpKeysOnce()
    {
        if (_areKeysSetUp) return;

        _areKeysSetUp = true;
        MoveCenterCameraOffPauseKey();
        LogGamePauseKey();
    }

    /// <summary>
    /// Only the game's default moves, so a key the player set in the game's key settings still wins, and the
    /// settings page and its reset show the new default.
    /// </summary>
    private static void MoveCenterCameraOffPauseKey()
    {
        try
        {
            var defaults = HotKeyBinding.Defaults;

            if (defaults == null || !defaults.TryGetValue(HotKeyAction.CameraLock, out var gameDefault)) return;

            if (CenterCameraKey.Move((int)gameDefault, (int)_pauseKey, (int)_centerCameraKey) is not { } moved) return;

            defaults[HotKeyAction.CameraLock] = (KeyCode)moved;

            var bound = HotKeyManager.Bind(HotKeyAction.CameraLock);

            _log(bound == _pauseKey
                ? $"centering the camera moved off {gameDefault} by default, but the game's key settings keep it on {_pauseKey}, so {_pauseKey} does not pause until it is rebound there"
                : $"centering the camera on your character moved from {gameDefault} to {bound}, so {_pauseKey} pauses");
        }
        catch (Exception ex)
        {
            _log($"could not move centering the camera off {_pauseKey}, so {_pauseKey} may not pause: {ex.Message}");
        }
    }

    private static void LogGamePauseKey()
    {
        try
        {
            _log($"the game's pause key is {HotKeyManager.Bind(HotKeyAction.SpeedPause)}");
        }
        catch (Exception ex)
        {
            _log("could not read the game's pause key: " + ex.Message);
        }
    }

    private static void LogOnce(ref bool hasLogged, string line)
    {
        if (hasLogged) return;

        hasLogged = true;
        _log(line);
    }

    /// <summary>
    /// The conditions the game checks before its own speed keys apart from where the player is (normal mode, no menu
    /// holding time, input on, no text being typed in a menu such as the item search), plus no other text box being
    /// typed in (a mod window's included, seen through Exiled's Toolkit) and no key being rebound. An
    /// expedition runs in the game's exploration mode, which the mod accepts too.
    /// </summary>
    private static bool AreKeysForTheGame(HotKeyManager keys, GameTimer timer) =>
        IsPlayerAtTheKeys(keys, timer) &&
        !keys._isTimePaused &&
        !keys._isInputDisabled;

    /// <summary>The game is in a mode for the speed keys and the player is not typing or rebinding a key.</summary>
    private static bool IsPlayerAtTheKeys(HotKeyManager keys, GameTimer timer) =>
        SpeedKeys.IsModeForKeys(keys._gameMode == GameMode.Default, timer) &&
        !keys._isTextInputActive &&
        !IsRebindingAKey(keys) &&
        !HotKeyManager.IsUGUIInputFocused() &&
        !Typing.IsActive;

    /// <summary>Boxing an empty nullable gives null, so a non-null box means a key is being rebound.</summary>
    private static bool IsRebindingAKey(HotKeyManager keys)
    {
        if (_listeningActionField == IntPtr.Zero) return false;

        var field = IL2CPP.Il2CppObjectBaseToPtrNotNull(keys) + (int)IL2CPP.il2cpp_field_get_offset(_listeningActionField);

        return IL2CPP.il2cpp_value_box(_listeningActionClass, field) != IntPtr.Zero;
    }

    private static void Fail(string doing, Exception ex) => _hooks?.Fail(doing, ex);
}
