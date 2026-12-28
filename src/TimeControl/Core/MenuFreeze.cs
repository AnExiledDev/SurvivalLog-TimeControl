namespace TimeControl.Core;

/// <summary>What the ticker saw on one check.</summary>
/// <param name="IsFrozen">The game has frozen its world, the stop apart from the speed that also makes it ignore the speed keys.</param>
/// <param name="IsPlayerMenuOpen">A menu the player opened to use something is open: a workbench, the bag, a shop, a stove and the like.</param>
/// <param name="IsHeld">A screen the game must keep time stopped for is up: a story, an ending, a settlement, an event choice or the settings.</param>
/// <param name="Elapsed">Real seconds since the last check.</param>
public readonly record struct FreezeSnapshot(bool IsFrozen, bool IsPlayerMenuOpen, bool IsHeld, float Elapsed);

/// <param name="Lifts">Undo the game's freeze now.</param>
/// <param name="Reports">The game's freeze has just lasted <see cref="MenuFreeze.ReportSeconds"/>: say what holds it, once.</param>
public readonly record struct FreezeStep(MenuFreeze State, bool Lifts, bool Reports = false);

/// <summary>Everything that can keep the game's freeze on for a reason, read when the pause key is pressed during one.</summary>
/// <param name="IsPlayerMenuOpen">A player menu is open. Closing it ends the freeze.</param>
/// <param name="IsHeldScreenOpen">A story, ending, settlement, choice or settings screen is up.</param>
/// <param name="MenuHolds">The game's count of open menus that hold time.</param>
/// <param name="IsGameWaiting">The game says the stop is wanted: a save in progress, an event that is locked or asks a choice, or a menu hold.</param>
/// <param name="IsMapJump">The game is moving to another map. It ends that freeze itself.</param>
/// <param name="IsInputOff">The game has turned the player's input off, as it does in a scene it plays.</param>
public readonly record struct FreezeHolds(bool IsPlayerMenuOpen, bool IsHeldScreenOpen, int MenuHolds, bool IsGameWaiting, bool IsMapJump, bool IsInputOff)
{
    public bool IsAny => IsPlayerMenuOpen || IsHeldScreenOpen || MenuHolds > 0 || IsGameWaiting || IsMapJump || IsInputOff;
}

/// <summary>
/// The game freezes its world when a menu opens (and at some moments inside one, such as a craft finishing), and while
/// frozen it ignores the speed keys and buttons. The speed belongs to the player in every menu, so a freeze that starts
/// while a player menu is open, or just before one shows, is lifted at once. A freeze that started with no player menu
/// coming, or while the game holds time for a story, ending or choice, belongs to the game and is left alone until it
/// ends on its own. If one outlasts <see cref="StuckSeconds"/> with nothing holding it, the pause key lifts it, as the
/// game ignores every other key while frozen and the player would have no way out.
/// </summary>
public abstract record MenuFreeze
{
    /// <summary>Real seconds a new freeze waits for its menu to show, as the game freezes as the menu opens, before it is drawn.</summary>
    public const float LateSeconds = 1f;

    /// <summary>Real seconds before the pause key may lift a freeze nothing holds. The game waits that long before it lifts some freezes itself.</summary>
    public const float StuckSeconds = 10f;

    /// <summary>Real seconds a freeze of the game's lasts before the log says what holds it.</summary>
    public const float ReportSeconds = 30f;

    public static readonly MenuFreeze Start = new Running();

    private MenuFreeze()
    {
    }

    /// <summary>The world is not frozen.</summary>
    public sealed record Running : MenuFreeze;

    /// <summary>The world froze <paramref name="Age"/> real seconds ago and no player menu has shown yet.</summary>
    public sealed record New(float Age) : MenuFreeze;

    /// <summary>The game froze the world <paramref name="Age"/> real seconds ago for its own reasons; it stays frozen until the game ends it.</summary>
    public sealed record Games(float Age) : MenuFreeze;

    public static FreezeStep Next(MenuFreeze state, FreezeSnapshot seen)
    {
        if (!seen.IsFrozen) return new FreezeStep(Start, false);

        if (state is Games games)
        {
            var older = games.Age + seen.Elapsed;

            return new FreezeStep(new Games(older), false, games.Age < ReportSeconds && older >= ReportSeconds);
        }

        if (seen.IsPlayerMenuOpen && !seen.IsHeld) return new FreezeStep(Start, true);

        var age = state is New fresh ? fresh.Age + seen.Elapsed : 0f;

        return new FreezeStep(age > LateSeconds ? new Games(age) : new New(age), false);
    }

    /// <summary>Whether a pause key press should lift the game's freeze: it has lasted <see cref="StuckSeconds"/> and nothing holds it.</summary>
    public static bool CanLiftOnKey(MenuFreeze state, FreezeHolds holds) => state is Games { Age: >= StuckSeconds } && !holds.IsAny;
}
