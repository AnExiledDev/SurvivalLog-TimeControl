# Time Control settings

Settings live in `BepInEx\config\com.dev.survivallog.timecontrol.cfg`, created the first time the game starts with the mod. Change them in game on the Mod Manager's Mods screen, or edit the file while the game is closed. Settings you change on the Mods screen take effect right away, except `SlowSpeeds`, `FastSpeeds`, `FastForwardSleep`, `PauseToggleKey` and `CenterCameraKey`, which take effect the next time you start the game. Delete the file to get the defaults back. Each setting in the file is described in English and in Simplified Chinese.

## SlowButton

| Setting | Default | What it does |
| --- | --- | --- |
| `SlowSpeeds` | `0.5,0.25` | Extra slower speeds for the Slow button and the `` ` `` (`~`) key. The first press is the game's slow speed. Press slow again to step through these speeds, and after the last one you're back at the game's slow speed. |

A comma-separated list. Each speed is kept between 0.05 and 0.95. A number outside that range is moved to the nearest end, and an entry that is not a number is skipped. Leave it empty to keep only the game's slow.

## FastButton

| Setting | Default | What it does |
| --- | --- | --- |
| `FastSpeeds` | `2` | Extra speeds above the game's Fastest speed, as multiples of it. Pressing the Fastest button or the `3` key while already at Fastest moves to the next one, and after the last one you're back at Fastest. |

A comma-separated list, for example `2,4`. Each multiple is kept between 1.1 and 10, and an entry that is not a number is skipped. Speeds are capped at 40x, because the game moves the world one step per frame, and past 40x each step at 30 frames a second would be longer than the game allows. Leave it empty to keep the game's Fastest button.

## Clock

| Setting | Default | What it does |
| --- | --- | --- |
| `IdleFreeze` | `true` | Pause the game while your character is idle with nothing queued, and resume it on your next order. Works at home, before the disaster and on expeditions. Pick a speed or press the pause key (`Space` by default) while it is paused to let time run until your next order. |
| `IdleFreezeDelaySeconds` | `3` | How many real seconds your character stands idle before the game pauses, so a short gap between two orders does not pause it. `0` pauses as soon as nothing is queued. |
| `PauseOnFocusLoss` | `true` | Pause the game when its window goes to the background, for example after Alt+Tab, and bring back your speed when you switch back. Works at home, before the disaster, on expeditions (with `TimeControlOnExpeditions` on) and during sleep fast-forward. A running Wait until carries on when you come back. While another player is in the same game with you, for example through Multiplayer, this setting is ignored so the game keeps running for them. |
| `PauseInBag` | `true` | Pause the game while your bag is open, and bring back your speed when you close it. An order given while it is open runs the game until it is done, then it pauses again. |
| `PauseAtWorkbench` | `true` | Pause the game while the workbench window is open, and bring back your speed when you close it. An order or a craft started while it is open runs the game until it is done, then it pauses again. If the next craft of a batch or queue starts within a second, the game keeps running. |
| `PauseInPhone` | `true` | Pause the game while the phone is open, and bring back your speed when you close it. An order given while it is open runs the game until it is done, then it pauses again. |
| `PauseInTrade` | `true` | Pause the game while the trade window is open, and bring back your speed when you close it. An order given while it is open runs the game until it is done, then it pauses again. |
| `PauseInOtherMenus` | `true` | Pause the game while any other menu for something you use is open, such as cooking, a brewing barrel, a heater, a machine, a shop, the drones, the codex or the map. Your speed comes back when you close it. An order or a craft started there runs until it is done, then the game pauses again. Starting a machine there, such as cooking or brewing, runs the game until you close the menu. |
| `StartPaused` | `false` | Start paused when a save is loaded or a new game begins, at home and before the disaster. The pause key starts time at the speed the game would have run at. A guided start or a story scene is left running. |

If you change the speed yourself while the game is paused because its window is in the background or a menu is open, your choice is kept and nothing is brought back.

`IdleFreezeDelaySeconds` below 0 counts as 0.

## Sleep

| Setting | Default | What it does |
| --- | --- | --- |
| `FastForwardSleep` | `true` | Run sleep and naps at the fastest `FastSpeeds` speed (or at Fastest if `FastSpeeds` is empty), instead of the game's sleep speed-up. A speed you pick while asleep is kept until you wake. `false` keeps the game's sleep speed-up. |
| `PauseOnWake` | `true` | Pause the game when your character wakes from sleep or a nap, however it ends. Your next order or the pause key brings back the speed you had before the sleep. |
| `WakeAtHour` | empty | A time of day on a 24-hour clock, such as `6` or `6:30`, at which your character wakes from sleep if the game has not woken them yet. It can wake your character early, but it can't make a sleep longer. Naps are never cut short. Empty lets the game decide. If your character slept at least 3 hours, they still get Vim and Vigor when they wake. |
| `WakeOnAlert` | `false` | Wake your character from sleep when an alert switched on under Alerts pauses the game, and keep the game paused once they are up. `false` lets a sleeping character sleep through alerts. Naps are never cut short. If your character slept at least 3 hours, they still get Vim and Vigor when they wake. |

A time that cannot be read is logged once and counts as empty.

## Alarm

| Setting | Default | What it does |
| --- | --- | --- |
| `AlarmTime` | empty | A time of day on a 24-hour clock, such as `7` or `21:30`, at which the game pauses once, at home and before the disaster. The pause key carries on at the speed you had. It stays quiet while your character sleeps and rings once they wake. Empty means no alarm. |
| `AlarmDaily` | `true` | Pause at `AlarmTime` every day. `false` pauses only once, and again only after `AlarmTime` changes or the game restarts. |

With `WaitButton` on, the Wait until button (below) can also set a one-time alarm a few hours ahead.

## Alerts

| Setting | Default | What it does |
| --- | --- | --- |
| `PauseOnWave` | `true` | Pause the game once when a zombie wave starts. |
| `PauseOnEmergency` | `true` | Pause the game once when an emergency starts. |
| `PauseOnDroneArrival` | `false` | Pause the game once when a trade drone comes home from a trip. |
| `OnQueueEmpty` | `Off` | What happens when your character finishes the last order in their queue. `Off` does nothing. `Slow` drops the game to `QueueEmptySlowSpeed` if it runs faster, and brings your speed back on your next order unless you change the speed yourself in between. `Pause` pauses the game once. Unlike `IdleFreeze`, it pauses right away and stays paused until you pick a speed or press the pause key. |
| `QueueEmptySlowSpeed` | `Normal` | The speed `OnQueueEmpty` = `Slow` drops the game to: `Slow` (the slow speed you last used), `Normal` or `Fast`. If the game already runs at this speed or slower, nothing changes. |
| `PauseOnHouseHit` | `false` | Pause the game once when zombies first damage the house, a door or a window during a wave. |
| `PauseOnTrapHit` | `false` | Pause the game once when zombies first damage a trap during a wave. |
| `PauseOnPowerOut` | `false` | Pause the game once when the power goes out. |
| `PauseOnLowNeed` | `false` | Pause the game once when your character's satiety, morale, stamina, fitness or life falls to `LowNeedPercent` of its maximum or below. It pauses again for the same need only after it has risen a little above that. |
| `LowNeedPercent` | `20` | How low a need has to fall, in percent of its maximum, for `PauseOnLowNeed`. From 1 to 90. |
| `PauseOnSick` | `false` | Pause the game once when your character falls ill. |
| `PauseOnPhoneMessage` | `false` | Pause the game once when a new text message arrives on the phone. Trade messages have their own setting. |
| `PauseOnTradeMessage` | `false` | Pause the game once when a new trade message arrives on the phone. |
| `PauseOnCropRipe` | `false` | Pause the game once when a crop is ready to harvest. If several crops ripen at once, it pauses only once. |
| `PauseOnDusk` | `false` | Pause the game once at 19:00 game time. |
| `PauseOnDawn` | `false` | Pause the game once at 7:00 game time. Sleeping through it does not pause the game. |
| `DangerPausesWhileHolding` | `true` | While you hold the game's hold-to-speed-up key (`Shift` by default), danger alerts still pause the game: a zombie wave starting, an emergency, zombies damaging the house or a trap, and low life. Each one still needs its own setting switched on. `false` means no alert pauses the game while the key is held. Other alerts never pause it while the key is held. |

`OnQueueEmpty` replaces `PauseOnQueueEmpty`. An old `PauseOnQueueEmpty = true` becomes `OnQueueEmpty = Pause` the first time the game starts with this version.

Pick a speed or press the pause key to carry on. The same alert never pauses the game twice. Alerts pause only at home, in the countdown before the disaster and on expeditions, and not while your character sleeps. On expeditions alerts only pause when `TimeControlOnExpeditions` is `true`. An alert that starts while the game is already paused is skipped and won't pause the game later.

## Keys

| Setting | Default | What it does |
| --- | --- | --- |
| `PauseToggleKey` | `Space` | The key that pauses the game and, on the next press, brings back the speed you had. Works at home, before the disaster and on expeditions. The game uses `Space` for camera follow (centering the camera on your character), so while this is `Space` the mod moves camera follow to `CenterCameraKey`. `None` turns it off. |
| `CenterCameraKey` | `Y` | The key for camera follow (centering the camera on your character) when `PauseToggleKey` is `Space`, which is the game's key for camera follow. The game does not use `Y` by default. Don't use `G`: the game uses `G` for Tend Garden, and Tend Garden stops working while camera follow is on it. `None` leaves camera follow with no key. |
| `HoldFastKey` | `J` | Hold this key to run the game at the fastest speed the mod has (the fastest `FastSpeeds` speed, or Fastest if `FastSpeeds` is empty). Letting go brings back the speed you had, and if the game was paused it pauses again. Not while your character sleeps. `None` turns it off. |
| `HoldSlowKey` | `K` | Hold this key to run the game at the slowest `SlowSpeeds` speed. Letting go brings back the speed you had, pause included. Does nothing while `SlowSpeeds` is empty. While both hold keys are down, `HoldFastKey` wins. `None` turns it off. |
| `GameHoldKeySpeed` | `1` | How fast the game runs while you hold the game's hold-to-speed-up key (`Shift` by default), as a multiple of the game's Fastest speed, from 1 to 10. `1` keeps the game's speed-up, which runs at Fastest. Holding the key does nothing while the game already runs at that speed or faster. Held while paused, it runs time and pauses again when you let go. Above `1`, the Fastest button shows the speed while the key is held. Speeds are capped at 40x. |
| `SpeedKeys5To9` | empty | Custom speeds for the keys `5` to `9`, separated by commas in that order, each from 0.05 to 40 (for example `0.75,1.5,6`). Leave a place empty to skip that key. Pressing the key runs the game at that speed and also resumes a pause. The game keeps 5 to 9 for its quick actions, which it has switched off for now. If a game update turns them back on, a key set here does both. Empty turns them all off. |
| `SpeedWheel` | `true` | Turn the mouse wheel over the speed buttons to step through every speed, slowest to fastest. Wheel up is faster. The camera does not zoom while the pointer is over the buttons. Does nothing while paused. |

The hold keys work at home, before the disaster and on expeditions when `TimeControlOnExpeditions` is on. A key the game uses for anything else does nothing. `PauseToggleKey`, `CenterCameraKey` and the hold keys take a Unity key name, such as `Space`, `P`, `F5`, `Pause` or `Keypad0`. Upper and lower case do not matter. A name that is not a Unity key turns the pause key off, or puts camera follow on `Y`, and the log says so.

If the game uses the pause key for one of its own actions, the pause key does nothing. Rebind that action in the game's key settings or pick another key. A key you set for camera follow in the game's key settings always wins over `CenterCameraKey`.

The game's speed keys are `1` (normal), `2` (fast), `3` (fastest), `4` (pause) and `` ` `` (`~`, slow) by default. They keep working alongside the pause key.

## Expedition

| Setting | Default | What it does |
| --- | --- | --- |
| `TimeControlOnExpeditions` | `true` | Let the pause key, the game's speed keys (`1`, `2`, `3`, `4` for pause and `` ` `` (`~`) for slow, by default), the `SlowSpeeds` and `FastSpeeds` speeds, the idle pause and the alert pauses work on expeditions. Pausing there also stops the exposure meter. `false` leaves expeditions at the game's pace and hides the mod's speed buttons there. Turning it off during an expedition puts the speed back to normal. |

## Display

| Setting | Default | What it does |
| --- | --- | --- |
| `IdleBadge` | `true` | Show a small "Paused: idle" badge next to the speed buttons while the idle pause holds the game. |
| `PauseKeyBadge` | `true` | Show a small "Paused" badge next to the speed buttons while a pause you made with a key holds the game: the pause key anywhere, or the game's pause key (`4` by default) before the disaster and on expeditions. Before the disaster the badge needs the mod's speed buttons (see below). |
| `AlertBadge` | `true` | Show a small badge naming the alert, such as "Paused: wave", next to the speed buttons while an alert pause holds the game. |
| `SpeedButtons` | `true` | Show speed buttons (slow, normal, fast, fastest and pause) before the disaster and on expeditions, where the game has none. They work like the game's buttons at home, using your `SlowSpeeds` and `FastSpeeds`. `false` hides them, and the keys still work. |
| `OrderFinishTime` | `true` | Show, under the clock at home, the game time your character's current order will be done. Only the order being carried out counts, not the ones queued after it. |
| `NightCountdown` | `true` | Show, under the clock at home, how much game time is left until night. It shows during the day only. |
| `WaveCountdown` | `true` | Show, under the clock at home, how much game time is left until the next wave. It counts the waves the game has planned for today and the wave a lure rig calls in. |
| `WaitButton` | `false` | Show the Wait until button beside the speed buttons (see below). |
| `PauseOverlayOpacity` | `0.5` | How visible the game's paused banner across the lower middle of the screen is, from `0` (hidden) to `1` (as the game draws it). Below 1, it's also hidden while any menu is open, such as the bag, a storage rack, the workbench, the shop, the phone or the settings, so it doesn't cover what you're using. Clicks always pass through the banner. |

Each badge goes away the moment time runs again. A badge is see-through and clicks go straight through it. Where the screen shows no speed buttons, the badge sits at the top centre instead. The one exception is the countdown before the disaster: there a badge only shows beside the mod's speed buttons, so with `SpeedButtons` set to `false`, or where the mod adds no buttons, no badge shows in the countdown.

`SpeedButtons` only adds buttons where the mod controls the speed: on expeditions only when `TimeControlOnExpeditions` is `true`. At home after the disaster the game shows its own buttons, and the mod adds none.

## Wait until button

With `WaitButton` set to `true`, a clock button at the end of the speed buttons (at home, and before the disaster when `SpeedButtons` is on) opens a menu:

- **Wait until** morning (07:00), the `AlarmTime`, a brew being done, or the queue being done. Or **Wait** 1, 2, 4 or 8 hours. The game runs at the fastest speed and pauses when it gets there. Then the pause key brings back the speed you had before. Picking a speed yourself ends the wait.
- **Pause in** 1, 2, 4 or 8 hours sets a one-time alarm.
- A running wait or alarm shows in the menu with a Cancel button, and the button lights up.

Waits are greyed out while your character sleeps or on the way back from an expedition. An alert pause ends a wait.
