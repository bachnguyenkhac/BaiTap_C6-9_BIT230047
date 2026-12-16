using UnityEngine;

namespace DungeonAdventure.Core
{
    /// <summary>Kênh báo trạng thái trò chơi vừa thay đổi.</summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Events/Game State Event", fileName = "GameStateEvent")]
    public sealed class GameStateEventChannel : EventChannel<GameState>
    {
    }
}
