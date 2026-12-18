namespace IndieStudio.Steam
{
    /// <summary>The game's Steam settings (Steam/README.md): the App IDs from the Steamworks partner site.</summary>
    public static class SteamSettings
    {
        /// <summary>Valve's "Spacewar" test app: fine for trying sign-in and Steam Cloud, but it has none of this game's achievements.</summary>
        public const uint TestAppId = 480;

        /// <summary>
        /// Ship It!'s Steam App ID. The same number goes in steam_appid.txt (next to Assets/) for running with Steam in
        /// the editor; it's never shipped.
        /// </summary>
        public const uint FullGameAppId = 5379550;

        /// <summary>
        /// The demo's Steam App ID. On Steam a demo is an app of its own: create it from the full game's
        /// "All Associated Packages, DLC, Demos and Tools" page in Steamworks (Steam/README.md, "The demo"),
        /// then put its App ID here. Until then the demo uses the Spacewar test app.
        /// </summary>
        public const uint DemoAppId = TestAppId;

        /// <summary>The App ID of this build: a demo build (scripting define SHIPIT_DEMO) is the demo app.</summary>
#if SHIPIT_DEMO
        public const uint AppId = DemoAppId;
#else
        public const uint AppId = FullGameAppId;
#endif

        /// <summary>
        /// When a release build is started outside Steam, ask Steam to start it instead (so the overlay, sign-in and
        /// achievements work). On for a real App ID; off for the Spacewar test app, which Steam would start instead.
        /// A steam_appid.txt next to the exe also skips the restart (local testing).
        /// </summary>
        public static readonly bool RestartThroughSteam = AppId != TestAppId;
    }
}
