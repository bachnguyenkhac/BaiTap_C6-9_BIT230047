using UnityEngine;

namespace DungeonAdventure.Enemy.States
{
    /// <summary>Trạng thái đứng yên của quái: chờ hết thời gian nghỉ rồi đi tuần, hoặc đuổi khi phát hiện người chơi.</summary>
    public sealed class IdleState : IEnemyState
    {
        private float endsAt;

        public EnemyStateId Id => EnemyStateId.Idle;

        /// <summary>Bắt đầu đếm thời gian nghỉ và phát hoạt ảnh Idle.</summary>
        public void Enter(EnemyController enemy)
        {
            endsAt = Time.time + enemy.Data.idleSeconds * Random.Range(0.7f, 1.3f);
            enemy.Movement.Stop();
            enemy.Animator.Play(EnemyAnimator.Idle);
        }

        /// <summary>Chuyển sang Chase nếu phát hiện người chơi, hết giờ thì chuyển sang Patrol.</summary>
        public EnemyStateId Tick(EnemyController enemy)
        {
            if (enemy.Sensor.IsAware)
            {
                return EnemyStateId.Chase;
            }

            return Time.time >= endsAt ? EnemyStateId.Patrol : Id;
        }

        /// <summary>Không cần dọn dẹp khi rời trạng thái.</summary>
        public void Exit(EnemyController enemy)
        {
        }
    }
}
