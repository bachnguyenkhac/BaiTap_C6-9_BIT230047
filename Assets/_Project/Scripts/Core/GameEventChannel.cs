using System;
using UnityEngine;

namespace DungeonAdventure.Core
{
    /// <summary>
    /// Kênh sự kiện không kèm dữ liệu. Bên phát gọi Raise(), bên nghe đăng ký Raised,
    /// nhờ vậy hai hệ thống không cần tham chiếu trực tiếp tới nhau.
    /// </summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Events/Game Event", fileName = "GameEvent")]
    public sealed class GameEventChannel : ScriptableObject
    {
        public event Action Raised;

        public void Raise()
        {
            Raised?.Invoke();
        }
    }
}
