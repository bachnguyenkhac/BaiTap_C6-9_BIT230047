using UnityEngine;

namespace DungeonAdventure.Core
{
    /// <summary>Kênh sự kiện kèm số nguyên, ví dụ số vàng hoặc cấp độ mới.</summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Events/Int Event", fileName = "IntEvent")]
    public sealed class IntEventChannel : EventChannel<int>
    {
    }
}
