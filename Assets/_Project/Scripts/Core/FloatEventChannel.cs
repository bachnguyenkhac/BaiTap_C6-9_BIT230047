using UnityEngine;

namespace DungeonAdventure.Core
{
    /// <summary>Kênh sự kiện kèm số thực, ví dụ thời gian hồi chiêu hoặc tỉ lệ máu Boss.</summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Events/Float Event", fileName = "FloatEvent")]
    public sealed class FloatEventChannel : EventChannel<float>
    {
    }
}
