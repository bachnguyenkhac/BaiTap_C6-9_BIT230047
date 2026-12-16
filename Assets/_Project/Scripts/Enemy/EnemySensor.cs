using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Enemy
{
    /// <summary>Mắt của quái: chỉ thấy người chơi khi trong tầm và không bị tường che.</summary>
    public sealed class EnemySensor : MonoBehaviour
    {
        private const float CheckInterval = 0.12f;
        private const float MemorySeconds = 3f;

        [SerializeField] private TransformAnchor playerAnchor;
        [SerializeField] private LayerMask obstacleLayers;

        private float range;
        private float nextCheck;
        private float lastSeenAt = -100f;

        public bool HasTarget => playerAnchor.IsSet;
        public bool HasLineOfSight { get; private set; }
        public Vector2 TargetPosition => playerAnchor.IsSet ? (Vector2)playerAnchor.Target.position : Vector2.zero;
        public float Distance => playerAnchor.IsSet
            ? Vector2.Distance(transform.position, playerAnchor.Target.position)
            : float.PositiveInfinity;

        /// <summary>Vẫn còn nhớ người chơi dù vừa khuất tầm nhìn.</summary>
        public bool IsAware => HasTarget && Time.time - lastSeenAt < MemorySeconds;

        public void Initialize(float detectionRange)
        {
            range = detectionRange;
        }

        /// <summary>Bị đánh lén thì biết ngay người chơi ở đâu.</summary>
        public void Alert()
        {
            lastSeenAt = Time.time;
        }

        private void Update()
        {
            if (Time.time < nextCheck)
            {
                return;
            }

            nextCheck = Time.time + CheckInterval;
            if (!HasTarget)
            {
                HasLineOfSight = false;
                return;
            }

            Vector2 eye = (Vector2)transform.position + Vector2.up * 0.3f;
            Vector2 target = TargetPosition + Vector2.up * 0.3f;
            HasLineOfSight = !Physics2D.Linecast(eye, target, obstacleLayers);

            // Đã phát hiện rồi thì khó cắt đuôi hơn lúc chưa phát hiện.
            float effectiveRange = IsAware ? range * 1.6f : range;
            if (HasLineOfSight && Distance <= effectiveRange)
            {
                lastSeenAt = Time.time;
            }
        }
    }
}
