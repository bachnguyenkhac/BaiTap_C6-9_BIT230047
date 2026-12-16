using UnityEngine;

namespace DungeonAdventure.Enemy
{
    /// <summary>Kiểu tấn công gắn vào quái. Máy trạng thái chỉ biết giao diện này.</summary>
    public interface IEnemyAttack
    {
        bool IsBusy { get; }
        bool IsCoolingDown { get; }
        void Initialize(EnemyData data);
        bool CanStart(float distance);
        void Begin(Vector2 target);
        void Cancel();
    }
}
