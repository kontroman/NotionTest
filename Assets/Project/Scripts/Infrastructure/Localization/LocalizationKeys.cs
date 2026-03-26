namespace NotionTestwork.Infrastructure.Localization
{
    public static class LocalizationKeys
    {
        public static class SessionStatus
        {
            public const string Disconnected = "session.status.disconnected";
            public const string Connecting = "session.status.connecting";
            public const string Connected = "session.status.connected";
            public const string JoiningRoom = "session.status.joining_room";
            public const string LoadingGame = "session.status.loading_game";
            public const string LeavingRoom = "session.status.leaving_room";
        }

        public static class Hud
        {
            public const string CollectedFormat = "hud.collected.format";
            public const string PromptCollect = "hud.prompt.collect";
        }

        public static class Match
        {
            public const string CompletedMessage = "match.completed.message";
        }
    }
}
