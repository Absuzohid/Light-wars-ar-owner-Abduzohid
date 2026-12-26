namespace LightWars.Core
{
    public static class MatchModes
    {
        public static string GetTitle(GameMode mode)
        {
            switch (mode)
            {
                case GameMode.SoloAR:
                    return "Solo AR";
                case GameMode.FriendlyLobby:
                    return "Do'stlar jangi";
                case GameMode.TeamBattle:
                    return "Jamoaviy o'yin";
                default:
                    return "O'yin";
            }
        }

        public static int GetRecommendedMaxPlayers(GameMode mode)
        {
            return mode == GameMode.FriendlyLobby || mode == GameMode.TeamBattle ? 4 : 1;
        }
    }
}
