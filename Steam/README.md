# Steam integration

The game is ready for Steam: **signing in**, **achievements**, **Steam Cloud saves**, and a **sign-in ticket**
for a game server, should one ever exist. Steamworks.NET is installed and the App ID is Ship It!'s own (5379550),
so the game switches to Steam by itself whenever Steam is running, and plays offline when it isn't.
Uploading a build and the release checklist are under [Releasing on Steam](#releasing-on-steam).

Store-page assets (capsules, screenshots, trailer, store text) are separate, in [`Marketing/Steam/`](../Marketing/Steam).

## What the player gets

- **Signing in.** Steam games don't have a login screen: the game runs as whoever is signed in to Steam. Their
  Steam name appears in Doug's first line ("Hey Sam, I'm Doug."), in the welcome back, on the founder's card and
  in the menu ("Signed in to Steam as Sam"). If Steam isn't running, the game plays offline and the menu says why.
- **Achievements.** There are 24 (see [achievements.md](achievements.md)). They unlock on Steam with Steam's pop-up
  and the game's own toast. The menu lists them all with progress ("Cat Person 4/10"), and hidden ones stay
  secret. Offline, they're remembered on the computer and sent to Steam the next time it's available.
- **Steam Cloud.** The save follows the player to every computer:
  - The game writes `studio.isav` to Steam Cloud each time it saves, and checks the cloud copy when it starts.
  - Whichever copy changed since the two last matched wins.
  - If both changed (offline play here and online play elsewhere), the player picks the studio to keep, from
    cards showing each one's name, day, money and save time.
  - The other copy is kept beside the save, never deleted.
- **Sign-in ticket for a server.** `Platform.RequestAuthTicket(audience, ticket => …)` returns a Steam Web API
  ticket (hex). A server checks it with the `ISteamUserAuth/AuthenticateUserTicket` Web API, using the same
  `audience` string and your publisher key. Nothing uses it yet; it's there for online features (cloud
  leaderboards, a community site).

## How it fits together

| Path | What it is |
|---|---|
| `Assets/IndieStudio/Simulation/Content/Achievements.cs` | The 24 achievements and their rules (plain C#, tested in `AchievementTests`) |
| `Assets/IndieStudio/Simulation/Core/SaveSync.cs` | Which save copy wins: this computer's, the cloud's, or the player's choice |
| `Assets/IndieStudio/Game/Platform/` | `IPlatform` (Steam or offline), `OfflinePlatform`, `AchievementTracker`, and `FolderCloudStorage` (a folder that stands in for the cloud in tests) |
| `Assets/IndieStudio/Game/Persistence.cs` | The save on disk and its cloud copy, including the conflict handling |
| `Assets/IndieStudio/Steam/` | **The Steam module:** `SteamPlatform` (Steamworks.NET) and `SteamSettings` (your App ID). Its assembly only compiles once Steamworks.NET is installed: a version define sets `STEAMWORKS_NET` when the package is present. Without the package, the game builds and plays offline. |
| `SimHarness/SteamCompileCheck/` | Type-checks the Steam module without Unity, against a stand-in for the Steamworks.NET API (`dotnet build SimHarness/SteamCompileCheck`) |

## Turning it on

Done for Ship It! (December 2026):
1. **Steamworks.NET** is in `Packages/manifest.json`, from git:
   `https://github.com/rlabrecque/Steamworks.NET.git?path=/com.rlabrecque.steamworks.net#2025.164.1`. Unity
   fetches it with git, so git must be installed.
2. **The App ID** is 5379550 in `Assets/IndieStudio/Steam/SteamSettings.cs`. `RestartThroughSteam` is on for
   real App IDs: a copy started outside Steam asks Steam to start it, which gives it the overlay and the
   signed-in player.
3. **For the editor and local tests:** `steam_appid.txt` in the project folder (next to `Assets/`) holds the App
   ID. It's never shipped: Unity doesn't copy it into builds, the build script deletes any copy, and the depot
   script excludes it. To try a build with Steam before a build is live, put a copy next to `Ship It.exe`, run
   it, then delete it. Doug's first line should greet you by your Steam name.

Still to set up on the Steamworks site (a signed-in Steamworks account):
- **Stats & Achievements:** enter the 24 achievements from [achievements.md](achievements.md) with their icons,
  then publish.
- **Steam Cloud:**
  - Turn it on with **Byte quota per user** 4,000,000 and **Number of files allowed per user** 10. A two-year
    save is about 70 KB.
  - Leave the Auto-Cloud paths empty: the game syncs the save itself.
  - Publish.

## Releasing on Steam

The order Valve expects, for Ship It! (App ID 5379550, Windows depot 5379551):

1. **Installation settings** (Steamworks, Ship It!, Installation, General):
   - A launch option for Windows: executable `Ship It.exe`, operating system Windows, 64-bit only.
   - Depots: depot 5379551 for Windows content, all languages. Check the depot's number on the Depots page;
     if it differs, rename `Steam/upload/depot_build_5379551.vdf` and the number in `app_build_5379550.vdf`.
   - Publish the settings (Publish tab).
2. **Build:** Unity, **Indie Studio → Build the Windows game** (or `GameBuilds.BuildWindowsGameFromCommandLine`)
   writes `Builds/Game/Windows/Ship It.exe` (about 88 MB, Steamworks included).
3. **Upload:** double-click `Steam/upload/Upload to Steam.cmd`.
   - The first run downloads SteamCMD from Valve.
   - It asks for your Steam account, password and a Steam Guard code. You type them; SteamCMD keeps only a login
     token on this computer.
   - The account needs the "Edit App Metadata" and "Publish App Changes To Steam" permissions.
   - The build scripts are `app_build_5379550.vdf` and `depot_build_5379551.vdf`. Logs go to `Steam/upload/output/`.
4. **Set the build live:** SteamPipe, Builds (`https://partner.steamgames.com/apps/builds/5379550`), on the
   `default` branch. Then install it from your Steam library and play it once: that's what reviewers will do.
5. **Release checklist** (Ship It!'s landing page, "View the release checklist"). Every item must be green:
   - The store page is approved (it has been in review since October).
   - A build is live on `default`, with launch options and depots set.
   - A price is submitted and approved (Pricing), or the game is set to free.
   - System requirements are filled in.
   - The content survey is complete (it is).
   - The release date is set. Steam wants the "Coming Soon" page live for at least two weeks before release.
6. **Submit for review:** Valve tests the build, usually within 3 to 5 business days. When it passes, the game
   is released from the same page on the release date. That button is final, so it stays your click.

## The demo

The free demo (README, "The demo") is the same project built with the scripting define `SHIPIT_DEMO`. On Steam a
demo is **an app of its own**, tied to the full game. It shows up on Ship It!'s store page as a "Download Ship It!
Demo" button. Players wishlist the full game, not the demo, and a demo costs no extra Steam Direct fee.

1. **Create the demo app.** In Steamworks, open Ship It! (App ID 5379550). Then go to **All Associated Packages,
   DLC, Demos and Tools**, and under **Demos** create a new demo named "Ship It! Demo". Steam gives it its own App ID.
2. **Put that App ID in `Assets/IndieStudio/Steam/SteamSettings.cs`** as `DemoAppId`. A demo build uses
   `DemoAppId`, and the full game uses `FullGameAppId`. `RestartThroughSteam` turns on by itself for a real ID.
3. **Set the demo up in Steamworks:**
   - **Installation → General:** a launch option for Windows (64-bit) running `Ship It Demo.exe`.
   - **No achievements on Steam:** the demo shows them as you earn them, but keeps them in the demo run.
   - **Steam Cloud is optional.** The demo saves `demo.isav` and works without it. To carry demo studios between
     computers, use the same quota as the full game (4,000,000 bytes, 10 files).
   - Publish the settings.
4. **Build it:** **Indie Studio → Build the Windows demo** writes `Builds/Demo/Windows/` (no `steam_appid.txt`, no
   debug symbols).
5. **Upload it with SteamPipe:**
   - Copy `Steam/upload/app_build_5379550.vdf` and `depot_build_5379551.vdf` for the demo's App ID and its first
     depot (the App ID + 1), with `..\..\Builds\Demo\Windows\` as the content root.
   - Run `Steam/upload/steamcmd/steamcmd.exe +login <account> +run_app_build <the demo's app build script> +quit`
     (the full game's upload script downloads SteamCMD there on its first run).
   - In **SteamPipe → Builds**, set the new build live on the `default` branch.
6. **Review and release:** complete the demo's checklist and submit it for review. Once approved, release it from
   the demo's page. It can go live before the full game's release date, which is the point of a demo (and what
   Next Fest needs).

The end card's **Wishlist Ship It! on Steam** button opens the full game's store page (5379550) in the Steam
overlay. When the overlay is off, it opens the page in the browser. To try the demo with Steam in the editor, put
the demo's App ID in `steam_appid.txt` and turn on **Indie Studio → Play as the demo**.

## Testing

- **Automated** (no Steam needed):
  - `PlatformTests` play the game with a fake Steam signed in as "Tester". The studio follows them across two
    "computers" that share a folder as the cloud, a real conflict asks which studio to keep, achievements unlock
    with a toast (and quietly when earned before), and the menu shows who's signed in.
  - `AchievementTests` (also run by `dotnet test SimHarness/Tests`) check the rules, the cloud decision, and that
    this sheet matches the game.
- **With the Spacewar App ID (480):** sign-in and Steam Cloud work, but Steam refuses this game's achievements.
  The game retries for a couple of minutes, then logs a warning.
- **Clearing achievements:** open the Steam console (`steam://open/console` in a browser) and use
  `achievement_clear <appid> <API name>` or `reset_all_stats <appid>`.
- **Cloud conflicts by hand:**
  1. Play on two computers.
  2. Go offline on one of them (or turn Steam Cloud off for the game in its Steam properties) and play on.
  3. Go back online.
