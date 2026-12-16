using UnityEngine;

namespace DungeonAdventure.Player
{
    /// <summary>Chọn hoạt ảnh theo trạng thái và hướng nhìn. Tên state: Idle/Walk/Attack/Hurt/Death + Down/Up/Side.</summary>
    public sealed class PlayerAnimator : MonoBehaviour
    {
        private static readonly int[] Idle = Hashes("Idle");
        private static readonly int[] Walk = Hashes("Walk");
        private static readonly int[] Attack = Hashes("Attack");
        private static readonly int[] Hurt = Hashes("Hurt");
        private static readonly int[] Death = Hashes("Death");

        [SerializeField] private Animator animator;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private PlayerMovement movement;

        private float lockedUntil;
        private bool isDead;
        private int current;

        public void PlayAttack(float duration) => PlayLocked(Attack, duration);

        public void PlayHurt(float duration) => PlayLocked(Hurt, duration);

        public void PlayDeath()
        {
            PlayLocked(Death, 0f);
            isDead = true;
        }

        private void Update()
        {
            if (isDead || Time.time < lockedUntil)
            {
                return;
            }

            int state = (movement.IsMoving ? Walk : Idle)[DirectionIndex()];
            if (state != current)
            {
                current = state;
                animator.Play(state);
            }
        }

        private void PlayLocked(int[] states, float duration)
        {
            if (isDead)
            {
                return;
            }

            lockedUntil = Time.time + duration;
            current = states[DirectionIndex()];
            animator.Play(current, 0, 0f);
        }

        private int DirectionIndex()
        {
            Vector2 facing = movement.Facing;
            if (facing.x != 0f)
            {
                spriteRenderer.flipX = facing.x < 0f;
                return 2;
            }

            spriteRenderer.flipX = false;
            return facing.y > 0f ? 1 : 0;
        }

        private static int[] Hashes(string state)
        {
            return new[]
            {
                Animator.StringToHash(state + "Down"),
                Animator.StringToHash(state + "Up"),
                Animator.StringToHash(state + "Side")
            };
        }
    }
}
