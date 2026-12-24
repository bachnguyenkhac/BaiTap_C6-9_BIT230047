using UnityEngine;

namespace DungeonAdventure.Enemy
{
    /// <summary>Kiểu tấn công gắn vào quái. Máy trạng thái chỉ biết giao diện này.</summary>
    public interface IEnemyAttack
    {
        bool IsBusy { get; }
        bool IsCoolingDown { get; }
        /// <param name="attack">Sức đánh đã nhân hệ số của tầng.</param>
        void Initialize(EnemyData data, int attack);
        bool CanStart(float distance);
        void Begin(Vector2 target);
        void Cancel();
    }
}
