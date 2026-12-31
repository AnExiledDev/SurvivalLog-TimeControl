# Changelog

## 0.11.14

- Works with Survival Log 1.3.26018. The part of the mod that frees a stuck game with the pause key didn't work right on that version.
- Now in Spanish too. This is a machine translation. For Spanish you need Exiled's Toolkit 0.53.1 or later.
- Made for Survival Log 1.3.26018.

## 0.11.12

- If the game stops time and the screen stays frozen with no menu, story or choice open, the pause key (`Space` by default) now starts it again. Before, the game ignored every key and the only way out was to quit. This works once the game has been frozen for 10 seconds.
- When the game keeps time stopped for 30 seconds with nothing on screen, `BepInEx\LogOutput.log` now says where it was stopped. If your game ever looks stuck, send that log with your report.
- Made for Survival Log 1.2.25264.

## 0.11.11

- Now in Korean, Japanese, Russian and French too. These are machine translations. They need Exiled's Toolkit 0.47.0 or later.
- Made for Survival Log 1.2.24806.

## 0.11.10

- Made for Survival Log 1.2.24510.
- Fixed the screen staying black after you complete preparations and the disaster starts. Idle pause could pause the game while it was still loading, and the game only takes the loading screen down while time is running. The mod now waits until the game has finished loading before it pauses anything.

## 0.11.9

- Made for Survival Log 1.2.24330.
- Camera follow now starts on `Y` instead of `G`. The game uses `G` for Tend Garden, and Tend Garden stopped working while camera follow was on it. If you already had the mod, your settings still say `G`. Set `CenterCameraKey` to `Y` or another key the game doesn't use.

## 0.11.8

- Made for Survival Log 1.2.24311.
- On a Relaxed Night the game allows only normal speed and pause. The mod no longer tries to hold its other speeds then, and a resume after a pause goes back to normal speed instead of leaving the game paused.

## 0.11.7

- The game now uses `L` to lock items, so `HoldFastKey` starts on `J` instead. If you already had the mod, your settings still say `L`, and a hold key on one of the game's keys does nothing. Set `HoldFastKey` to `J` or another key the game doesn't use, or move Lock Item to another key in the game's settings.
- Made for Survival Log 1.1.22650.

## 0.11.6

- The game now uses `X` to transplant vines, so `HoldFastKey` starts on `L` instead. If you already had the mod, your settings still say `X`, and a hold key on one of the game's keys does nothing. Set `HoldFastKey` to `L` or another key the game doesn't use, or move Transplant Vines to another key in the game's settings.
- Made for Survival Log 1.1.22055.

## 0.11.5

- Small speed up: the mod checks the frame in a cheaper way.
- Made for Survival Log 1.1.21671.

## 0.11.4

- The settings that wait for the next game start now say why.
- Made for Survival Log 1.1.21671.

## 0.11.3

- `TimeControlOnExpeditions` now applies right away instead of at the next game start. Turning it off during an expedition puts the speed back to normal.
- Made for Survival Log 1.1.21671.

## 0.11.2

- With `TimeControlOnExpeditions` off, opening a menu on an expedition stops time again like it does without the mod. The same goes for any other time the mod leaves the game's pace alone. Before, the mod still took that pause away.
- Made for Survival Log 1.1.21671.

## 0.11.1

- The paused banner across the lower middle of the screen is now hidden while a menu is open, such as the bag, a storage rack, the shop, the phone or the settings, so it no longer covers what you're using. With `PauseOverlayOpacity` at 1 the banner stays as the game draws it.
- Made for Survival Log 1.1.21671.

## 0.11.0

- Works with Multiplayer. While someone plays in your game, Alt+Tab no longer pauses it, and the idle pause waits while any player has an order queued. In someone else's game, this mod leaves the speed and pausing to the host.
- Now needs Exiled's Toolkit 0.22.0 or newer.
- Made for Survival Log 1.1.21271.

## 0.10.10

- Clearer wording in the settings.
- Made for Survival Log 1.1.20719.

## 0.10.9

- Clearer wording in the settings and on screen.
- Made for Survival Log 1.1.20719.

## 0.10.8

- Now needs Exiled's Toolkit 0.20.0 or newer.
- Made for Survival Log 1.1.20719.

## 0.10.7

- Now uses code shared through Exiled's Toolkit, so it needs Exiled's Toolkit 0.19.0 or newer.
- `time-control.log` no longer trims itself past 1 MB. It is moved to `time-control.log.1` and a new one starts.
- Made for Survival Log 1.1.20719.

## 0.10.6

- Fixed: clicking Complete Preparations, or the countdown running out, while the idle pause or an alert pause has the game paused no longer leaves the screen black before the disaster starts. Once preparations are complete the mod stops pausing and lifts any pause it made, so the disaster plays at your speed. A pause you made yourself stays. Press play or a speed key to carry on.
- Made for Survival Log 1.1.20151.

## 0.10.3

- Typing a space or a number in another mod's search box or text box no longer pauses the game or changes its speed. This needs Exiled's Toolkit 0.12.0 or newer.
- Made for Survival Log 1.1.20151.

## 0.10.2

- Fixed: typing in the item search on Survival Log 1.1.20151 no longer pauses the game or changes its speed when you type a space or a number.
- Made for Survival Log 1.1.20151.

## 0.10.1

- Fixed: Time Control no longer puts an error and a list of warnings from Il2CppInterop in the game log when the game starts.
- Made for Survival Log 1.1.19611.

## 0.10.0

- Every menu now opens paused: the bag, phone and trade window as well as the workbench, and with the new setting `PauseInOtherMenus` also cooking, brewing, the heater, the machines, shops, the drones, the codex, the map and the rest. Your speed comes back when you close it. `PauseInBag`, `PauseInPhone` and `PauseInTrade` are now on by default. If you already changed one, your setting stays.
- Starting a machine from its menu, such as cooking, brewing, dyeing, shredding or compressing, runs the game until you close the menu. An order or a craft started in a menu still runs until it is done, then the game pauses again.
- Made for Survival Log 1.1.19611.

## 0.9.6

- Fixed: waking your character with `WakeAtHour` or `WakeOnAlert` cost you Vim and Vigor. Your character now wakes the way the game wakes them after a full sleep, and gets Vim and Vigor if they slept at least 3 hours.
- Made for Survival Log 1.1.19611.

## 0.9.5

- Smoother play: Time Control now does far less work each frame, so it no longer causes small stutters.
- Made for Survival Log 1.1.19611.

## 0.9.4

- The speed keys and buttons now work in every menu: the workbench, bag, phone, trade, shops, stove, heater and the rest. The game stops time on its own when one of these opens (and when a craft finishes at the workbench), and ignores the speed keys until the menu closes. The mod now lifts that stop, so time runs at your speed. Use the PauseIn... and PauseAtWorkbench settings to have a menu open paused. Story, ending, settlement, event choice and settings screens still stop time.
- `PauseAtWorkbench` is now on by default, so the workbench still opens paused, now with the speed under your control. If you already changed it, your setting stays.
- A craft at the workbench now counts as work: with a menu pause on, starting one runs the game until it is done, then the game pauses again, and the next craft of a batch or queue starting within a second keeps it running. The idle pause no longer pauses the game while a workbench is crafting.
- The idle pause and the queue slow-down no longer start while you hold the game's hold-to-speed-up key.
- While you hold the game's hold-to-speed-up key, only danger alerts pause the game: a zombie wave, an emergency, zombies damaging the house or a trap, and low life. Turn this off with the new setting `DangerPausesWhileHolding`.
- Holding the game's hold-to-speed-up key while paused now runs time, and letting go pauses again.
- With `GameHoldKeySpeed` above 1, the fastest speed button shows the speed you run at while the key is held.
- New setting `GameHoldKeySpeed` sets how fast the game's hold-to-speed-up key (`Shift` by default) runs, as a multiple of Fastest. The default, 1, keeps the game's speed.
- Made for Survival Log 1.1.19611.

## 0.9.3

- With a menu pause on, an order given in that menu now runs the game only until it is done, then the game pauses again. Each new order there runs it again, even one queued behind an order that was already running when the menu opened.
- The Wait until button is hidden unless `WaitButton` (under Display) is set to `true`.
- Made for Survival Log 1.1.19611.

## 0.9.2

- The Slow button keeps the game's slow on its first press, idle slowdown included. Pressing it again goes on to the slower speeds in `SlowSpeeds` (0.5x, then 0.25x by default), then back to the game's slow.
- Holding the game's hold-to-speed-up key now works while one of the mod's slow speeds or super speed is in use. Before, the mod put its speed straight back.
- With a menu pause on (`PauseAtWorkbench` and the others), giving an order in that menu, such as a craft at the workbench, brings your speed back at once.
- Made for Survival Log 1.1.19611.

## 0.9.1

- Works with Survival Log 1.1.19611, which changed how the game checks whether a key belongs to one of its own actions.
- Made for Survival Log 1.1.19611.

## 0.9.0

- Pause when the game window goes to the background (on by default), and optional pauses while the bag, workbench, phone or trade window is open. Your speed comes back when you return.
- `OnQueueEmpty` replaces `PauseOnQueueEmpty` with Off, Slow or Pause, so the game can slow down instead of pausing when the queue runs out. An old `PauseOnQueueEmpty = true` becomes Pause.
- New optional pause alerts: house or trap damage in a wave, power out, low needs, illness, phone and trade messages, ripe crops, dusk and dawn.
- Hold `X` for the fastest speed and `K` for the slowest slow speed. Letting go brings back the speed you had, pause included.
- Keys `5` to `9` can hold speeds of your own, and the mouse wheel over the speed buttons steps through every speed.
- At home the clock shows when the current order is done and how long until night and the next wave.
- A Wait until button beside the speed buttons: fast-forward to morning, the alarm time, a brew or the queue being done, or a few hours later, then pause. The same menu sets one-time "Pause in" alarms.
- An alarm clock (`AlarmTime`, `AlarmDaily`), `StartPaused`, and `WakeAtHour` and `WakeOnAlert` to end a sleep early. Naps are never cut short.
- Made for Survival Log 1.1.19131.

## 0.8.1

- A small chip on the top right corner of the slow or fastest speed button shows the speed the game really runs at while the mod holds a slow speed or a speed above Fastest, such as 0.25x or 6x. Clicks go through it.
- After a game update, Mod Manager can tell you if this mod may need an update.
- Made for Survival Log 1.1.19131.

## 0.8.0

- Mod Manager's Mods screen links to this changelog.
- On the Mods screen, a setting that only matters while another one is on stays hidden until that one is on.
- Settings changed on the Mod Manager's Mods screen take effect at once, except SlowSpeeds, FastSpeeds, FastForwardSleep, PauseToggleKey, CenterCameraKey and TimeControlOnExpeditions, which take effect at the next game start.
- Mod Manager's Mods screen shows the mod's name, description, category and links.
- Exiled's Toolkit 0.4.0 or newer is optional. With it, settings you change on the Mods screen take effect right away. Without it, they take effect the next time you start the game.

## 0.7.0

- Removed the `ClockRate` setting. For longer days, use the Day Length mod. An old `ClockRate` line left in the config file does nothing.

## 0.6.3

- First release.
- A true slow speed and a super speed.
- The game can pause while you stand idle, or when a wave or emergency starts.
- Fast sleep, with a pause on waking.
- A pause key that works before the disaster and on expeditions.
