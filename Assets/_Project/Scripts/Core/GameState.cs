namespace DungeonAdventure.Core
{
    /// <summary>Các trạng thái tổng thể của trò chơi.</summary>
    public enum GameState
    {
        Booting,
        MainMenu,
        Playing,
        Paused,
        Inventory,
        Upgrade,
        GameOver,
        Victory
    }
}
