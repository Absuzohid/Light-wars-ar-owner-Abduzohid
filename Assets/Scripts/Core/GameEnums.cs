namespace LightWars.Core
{
    public enum GameMode
    {
        SoloAR = 0,
        FriendlyLobby = 1,
        TeamBattle = 2
    }

    public enum MatchState
    {
        Boot,
        Menu,
        Lobby,
        Playing,
        Paused,
        Results
    }
}

