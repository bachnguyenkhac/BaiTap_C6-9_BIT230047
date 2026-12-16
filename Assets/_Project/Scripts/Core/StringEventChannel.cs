using UnityEngine;

namespace DungeonAdventure.Core
{
    /// <summary>Kênh sự kiện kèm chuỗi, ví dụ thông báo ngắn hoặc tên màn cần mở.</summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Events/String Event", fileName = "StringEvent")]
    public sealed class StringEventChannel : EventChannel<string>
    {
    }
}
