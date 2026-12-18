# Indie Studio

A deep 2D management sim about building an indie game studio from a bedroom and $5,000.
The full game design lives in [`Design/`](Design/README.md). This repository currently contains
**milestone M1**, a playable slice of the solo "Bedroom Developer" years (Design/20).

## Play it

1. Open the project in **Unity 6000.0.32f1**.
2. Open `Assets/Scenes/SampleScene.unity` and press **Play**. The game starts itself; no scene setup is needed.
3. Old Dev Doug walks you through your first day (you can skip him), starting with your studio's name. **There is no clock:** time only moves when you decide what to do with the morning, afternoon and evening, using the **day panel** on the left, and then go to sleep.
4. **Work is played.** Building a feature of your game is **Wire It Up**, a connection puzzle: turn tiles until the flow reaches every module. It dresses up as the work: a circuit for code, paint pipes for art, patch cables for audio, level paths for design, red string on a corkboard for writing. Tiny projects bolt a few tiles in place; bigger ones have wobbly tiles. Each kind of gig has its own minigame: **Bug Squash** (programming, also used for polishing your game), **Pixel Match** (art), **Typo Hunt** (writing), **Synth Tuner** (audio) and **Feedback Sort** (design). The better you play, the more the session gets done.
5. The HUD shows the part of the day, your money and runway, how you feel, one **mail** button, and your **goal**: the current chapter, starting with *Ship your first game*. Click it for the steps. The **menu** (☰, top right) shows who's signed in and your **achievements** (24 of them), and has **How to play**, **relaxed minigames** (no timers), the save status, "Replay the tutorial", "Rename your studio" and "Start a new studio…". The dock has seven apps: Room, Project, GigGrid, Mail, Bank, You and Shop.
6. **The game saves itself** a second after every change and on quit, to `Saves/studio.isav` in Unity's `persistentDataPath` (on Windows, under `AppData/LocalLow/McHunter Studio/Ship It!/`; a save from the old `DefaultCompany/IndieStudio` folder is copied over once). Next time you press Play you're welcomed back where you left off. A damaged save is set aside and the backup loaded. On Steam the save also goes to **Steam Cloud**, so your studio follows you to any computer.
7. The room is a status display, and it **grows with your studio**:
   - The window shows the time of day, and your studio's sign hangs above it. The sign gets a coat of paint when you ship your first game.
   - You sleep in bed when you rest. Pizza boxes pile up with burnout, and trophies appear when you ship.
   - The laptop shows **your game as it grows**: gray boxes and a magenta placeholder hero become art, levels, music and dialogue, one feature at a time.
   - The plant you start with on day one sprouts, grows and, months in, flowers (it droops when you're low). Your released games hang framed on the wall, and fan notes go up on a corkboard at 10, 50, 100, 250… followers.
   - **Decor** from the Shop (string lights, a desk lamp, a fluffy rug, a neon studio sign) shows up in the room. Each piece lifts your morale and keeps it settling a little higher.
   - **Interactions:** click the bed to rest (or sleep at night), or click the laptop, calendar, phone, savings jar or yourself. Click the **mug** to brew a coffee, and pet the **cat** when you're feeling low.
8. **You can see how far you've come.**
   - After every session a level bar fills up for the skill you used, and a new level gets its own moment.
   - Monday mornings open with **last week in review**: money in, features built, gigs delivered, new followers, levels gained.
   - The You page keeps **your story so far**: your first gig, every game started and launched, follower milestones, levels, chapters, setbacks too.

**What you can do in M1:**
- Spend every morning, afternoon and evening yourself: Build, Gig work and Rest from day one. Once your first game is underway, **Marketing** (screenshots, a devlog or a meme), **Get inspired** (play games and read reviews for new ideas) and **Learn** join them. Weeks over 45 hours build burnout.
- Take GigGrid freelance gigs to pay the rent. Pay grows with skill and rating; careful sessions earn better ratings; some clients never pay.
- Start a Tiny or Small game from an idea card, choosing genre, scope and art style. A game is a list of named features ("Player controls", "Hero sprite", "Jump scares"…), and you wire them up one session at a time.
- Work through four chapters (ship a game, find players, ship a Small game, live off your games) plus side goals.
- Keep a **flow** streak going (up to +15% for staying on the same work), drink coffee for a boost that costs a little burnout, and finish features to a burst of confetti.
- Open a scratch.io or Vapor store page and collect wishlists. Sign a Vapor game up for **Next Fest** (February, June, October; once per game): make a demo in Build sessions, and the fest week brings wishlists depending on how good the game and the demo are.
- **Launch.** You get a launch-day show with ticking counters and players' first impressions of the features you built.
- Then play **launch week**: each morning brings yesterday's sales, the reviews and the critics. You decide whether to hotfix (early fixes count most), answer players, post while the game is hot, or move on. Word of mouth carries the reviews into every month of sales after.
- A month after launch, look back: copies, money, what players loved and what held the game back. Then pick a lesson to keep.
- Survive: rent on the 1st, burnout, money stress, a dying laptop, day-job offers, game jams, rent increases, and bankruptcy past the credit limit.
- Hover numbers with a "Why?" explanation: runway, burnout, rates, output.

## Steam

The game is prepared for Steam:
- **Signing in:** your Steam name is used in the game.
- **24 achievements:** with ready-made icons.
- **Steam Cloud saves:** a conflict between two computers is put to you.
- **A sign-in ticket** for a future game server.

Steamworks.NET is installed (`Packages/manifest.json`) and the App ID is Ship It!'s own (5379550), so a build
started from Steam signs in, unlocks achievements and syncs saves. Without Steam running, the game plays
offline. Uploading builds (`Steam/upload/Upload to Steam.cmd`), the Steamworks settings and the release
checklist are in [`Steam/README.md`](Steam/README.md). Store-page assets are in `Marketing/Steam/`.

## The demo

A free demo of chapter 1 that takes **10 to 15 minutes**: your first two weeks in the bedroom studio, and your first game, with a win every minute or two.

- **It opens with a welcome** (what the demo is, in three steps) and a **How to play** page: your day, building, gigs, staying fresh, shipping and the goal. How to play is in the menu for the full game too.
- **Doug's tutorial runs for the first day**, without the money and burnout lessons the demo doesn't need. After it, his guide keeps pointing at the next step until the game is out: Sam's gig, every feature, a store page, the launch. Players can hide it.
- **It's the simple game.** Tiny games only, at 40% of the full game's work: about one Build session per feature, so most sessions end with "Feature complete!". Sam's gig is two sessions. There are gigs, coffee, the cat, rest and launch day. scratch.io is the only store.
  - The Bank, You and Shop apps carry a lock and say what they do in the full game.
  - Marketing, research and learning are left out of the day panel.
  - There's no Vapor and no Next Fest.
- **Wins along the way:**
  - The founder is a quick study: Programming levels up as Sam's gig is delivered, and Art and Audio while you build.
  - Achievements pop up as you earn them. They stay in the demo run, since a Steam demo is an app without achievements.
  - Payments arrive with a "Paid!" note.
- **A stretch goal:** launch by Friday the 5th and PixelPost, a games blog, features the game. That means more copies on launch day, 25 followers, and a "Featured" badge on the launch show and the end card. A typical player makes it with days to spare; a careless one misses it, and the end card dares them to try again.
- **The clock:** the HUD's goal reads "DEMO · 9 DAYS LEFT". Doug warns three days before the end, and the last night's button says "Sleep (ends the demo)".
- **The end.** Launching your first game ends the demo, after its launch-day show. So does the morning after Sunday the 14th. Then the end card:
  - It says "That's the end of the demo! … I hope you liked it!" (or "Your two weeks are up!"), with what you made: the game, launch-day copies, features, achievements and days to ship.
  - It lists what the full game adds.
  - Its buttons: **Wishlist Ship It! on Steam** (the Steam overlay, or the browser), **Play the demo again** and **Quit**.
  - Time stops there, and a saved finished demo opens at that card.
- **Its own save:** `Saves/demo.isav`, under the product name "Ship It! Demo". A demo studio never replaces a full-game studio, and the full game ignores a demo save.

**Play it in the editor:** turn on **Indie Studio → Play as the demo**, then press Play (turn it off again for the full game). Any build also starts as the demo with the command-line argument `-demo`.

**Build it:** **Indie Studio → Build the Windows demo** writes `Builds/Demo/Windows/Ship It Demo.exe` (the scripting define `SHIPIT_DEMO`, product name "Ship It! Demo"). **Build the Windows game** writes `Builds/Game/Windows/Ship It.exe`. From the command line, with the editor closed:

```bash
"C:\Program Files\Unity\Hub\Editor\6000.0.32f1\Editor\Unity.exe" -batchmode -quit -projectPath . -executeMethod IndieStudio.EditorTools.GameBuilds.BuildWindowsDemoFromCommandLine -logFile Logs/build-demo.log
```

The rules are in `Simulation/Content/DemoRules.cs`. `DemoTests` checks them and plays 40 seeds with a time model of the minigames and every celebrated win.
- **Typical player:** ships on day 3, featured, after about 10.4 minutes, with 3 level-ups and never more than 97 seconds without a win.
- **Careful player:** about 9.6 minutes.
- **Careless player** (weaker sessions, evenings off): ships on day 6 after about 14 minutes, missing the stretch goal.

Real first-time players read and fumble more than the model, so expect a little longer. Putting it on Steam (a demo is an app of its own) is in [`Steam/README.md`](Steam/README.md#the-demo).

## Project layout

| Path | What it is |
|---|---|
| `Design/` | The game design document (21 docs) and `Tools/economy_sim.py`, the Python economy model used to explore strategies (`python Design/Tools/economy_sim.py`) |
| `Assets/IndieStudio/Simulation/` | **The game rules.** Plain C#, no UnityEngine references, deterministic per seed. Start at `GameSimulation.cs`. Other key files: <ul><li>`Content/Tuning.cs`: all tunables</li><li>`Core/SaveGame.cs`: save games</li><li>`Core/SaveSync.cs`: which copy wins between this computer and the cloud</li><li>`GameSimulation.Life.cs`: flow, coffee, the cat and the studio's name</li><li>`Content/Reviews.cs`: player reviews</li><li>`Content/Achievements.cs`: achievements</li></ul> |
| `Assets/IndieStudio/Simulation/Tests/` | NUnit tests: rules, full game flows, and bot-driven 2-year **balance tests** |
| `Assets/IndieStudio/Game/` | Unity layer: <ul><li>`GameBootstrap`: auto-start</li><li>`GameController`: owns the simulation, the platform and the autosave; no clock</li><li>`Persistence`: the save file and its cloud copy, player settings</li><li>`Platform/`: Steam or offline, and achievements</li><li>`UI/`: UI Toolkit built in code: `TodayPanel` (the day), `Coach` (the tutorial), `Activities` (activity → minigame), `Minigames/`, `LaunchShow` (launch day), `Celebrate` (confetti and hearts), `AchievementView`</li></ul> |
| `Assets/IndieStudio/Steam/` | The Steam module (Steamworks.NET): sign-in, achievements, Steam Cloud. It compiles only once the package is installed (`Steam/README.md`). |
| `Assets/IndieStudio/Game/UI/Drawing/` | Things USS can't draw, done with Painter2D: the cartoon `Avatar`, line `Icon`s (from SVG path data), `GamePreview` (your game, drawn from its genre, art style and progress), the cash-forecast chart, the cat, generated textures |
| `Assets/IndieStudio/Game/Resources/IndieStudio/` | `Styles.uss` (the warm "sticker" look: all colors and layout), `Theme.tss`, and `Fonts/` (Lilita One, SIL OFL) |
| `Assets/IndieStudio/Game/Tests/` | Play-mode tests. The smoke test boots the real game, then: names the studio and follows the tutorial; plays every minigame and every look of Wire It Up (relaxed too); brews a coffee and pets the cat; sleeps; launches a first game with its launch-day show; and opens every screen. The save tests autosave, continue in a new session and recover from a damaged save (in a temp folder). The platform tests use a fake Steam: the studio follows you to a second computer, a conflict asks which studio to keep, and achievements unlock with a toast. The Next Fest test signs up from the Project page, makes a demo session and shows the fest week. The demo tests play the free demo from its welcome, past the closed apps and Doug's guide, to the launch and the end card. They also run out its two weeks, and check that its save stays apart from the full game's. The progress tests check a first day with three choices that opens up later, the single mail button, the level bar after a session, Monday's look back, "Your story so far", and the room growing (the plant, your games on the wall, fan notes, decor). |
| `Assets/IndieStudio/Editor/` | Editor menus: branding, **Play as the demo**, and the Windows builds of the game and the demo (`GameBuilds`) |
| `SimHarness/` | .NET projects that build and test the simulation **outside Unity** in seconds, and type-check the Unity layer and the Steam module |
| `Steam/` | The Steamworks setup: steps, the achievements sheet and their icons (`AchievementIcons/`) |

## Test it

**Fast (no Unity, about 5 seconds):**

```bash
dotnet test SimHarness/Tests
```

It runs the same test files Unity uses: 86 tests. They cover the day/slot rules, flow, coffee, tired evenings, Next Fest and demos, launch week, player and critic reviews, achievements, the cloud-save decision, the free demo (its rules, its 10–15 minutes, its wins and its stretch goal), and your progress (the studio's story, the week's look back, decor). Save tests check that every field survives and that a loaded game plays on identically (older save versions still load). The balance tests print a two-year economy report per strategy.

**Type-check the Unity layer against the engine DLLs, without opening the editor:**

```bash
dotnet build SimHarness/GameCompileCheck
```

**The same for the Steam module**, against a stand-in for the Steamworks.NET API (so it works without the package):

```bash
dotnet build SimHarness/SteamCompileCheck
```

**Inside Unity:** Window → General → Test Runner (Edit Mode and Play Mode). Or headless, with the editor closed:

```bash
"C:\Program Files\Unity\Hub\Editor\6000.0.32f1\Editor\Unity.exe" -batchmode -projectPath . -runTests -testPlatform PlayMode -testResults Logs/TestResults-PlayMode.xml
```

Set the environment variable `INDIE_SCREENSHOTS=1` before a Play-mode run to save screenshots of the tutorial, every minigame, launch day, every screen and the Steam features to `Logs/UiScreenshots/`. `INDIE_ACHIEVEMENT_ICONS=1` redraws the achievement icons in `Steam/AchievementIcons/`. `INDIE_GIFS=1` (with `INDIE_FFMPEG` set to an ffmpeg.exe) records the gameplay clips for the store-page GIFs; `Marketing/Steam/gifs/make_gifs.sh` cuts them into GIFs.

## Balance at a glance (40 seeds × 2 years, bot players)

Bots play every session as an ordinary one (×1.0), and their week plans earn flow streaks like a person would. A careful human playing the minigames well does a little better.

| Strategy | Went negative | Bankrupt | Median low cash | First (Tiny) game | Small game |
|---|---|---|---|---|---|
| All-in on your own game | 40/40 | 40/40 | −$4.8k | ~day 16 | — (broke first) |
| Balanced (20h gigs, 20h game, 8h marketing) | 1/40 | 0 | $2.3k | ~day 22 | ~day 519 |
| Survival (28h gigs) | 0/40 | 0 | $3.3k | ~day 40 | not within 2 years |
| Full-time job + evenings | 0/40 | 0 | $4.9k | ~day 36 | not within 2 years |

These match the shape the design promises (Design/13 §12): going all-in needs outside money, balanced play survives by a thread, gig-heavy play is safe but slow, and keeping a full-time job never finishes a Small game. That's why you quit. The balance tests fail if a change breaks that shape.
