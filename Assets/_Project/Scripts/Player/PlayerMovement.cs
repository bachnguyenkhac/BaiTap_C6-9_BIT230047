using UnityEngine;

namespace DungeonAdventure.Player
{
    /// <summary>Di chuyển 4 hướng bằng Rigidbody2D, kèm lực đẩy lùi khi trúng đòn.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        private const float KnockbackDamping = 12f;

        [SerializeField] private InputReader input;

        private Rigidbody2D body;
        private Vector2 lastStraight = Vector2.down;
        private Vector2 knockback;

        public Vector2 Facing { get; private set; } = Vector2.down;
        public bool IsMoving { get; private set; }
        public float Speed { get; set; } = 4f;

        /// <summary>Tắt khi đang tấn công hoặc đã chết.</summary>
        public bool CanMove { get; set; } = true;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        public void ApplyKnockback(Vector2 velocity)
        {
            knockback = velocity;
        }

        private void FixedUpdate()
        {
            Vector2 raw = input.Move;
            Vector2 direction = CardinalInput.Resolve(raw, lastStraight);
            if (direction != Vector2.zero && !CardinalInput.IsDiagonal(raw))
            {
                lastStraight = direction;
            }

            if (!CanMove)
            {
                direction = Vector2.zero;
            }

            IsMoving = direction != Vector2.zero;
            if (IsMoving)
            {
                Facing = direction;
            }

            body.linearVelocity = direction * Speed + knockback;
            knockback = Vector2.MoveTowards(knockback, Vector2.zero, KnockbackDamping * 4f * Time.fixedDeltaTime);
        }
    }
}
