using UnityEngine;

namespace DungeonAdventure.Enemy
{
    /// <summary>Phát hoạt ảnh của quái theo tên state trong Animator Controller.</summary>
    public sealed class EnemyAnimator : MonoBehaviour
    {
        public static readonly int Idle = Animator.StringToHash("Idle");
        public static readonly int Walk = Animator.StringToHash("Walk");
        public static readonly int Attack = Animator.StringToHash("Attack");
        public static readonly int Cast = Animator.StringToHash("Cast");
        public static readonly int Hurt = Animator.StringToHash("Hurt");
        public static readonly int Death = Animator.StringToHash("Death");

        [SerializeField] private Animator animator;

        private int current;

        public void Play(int state)
        {
            if (state != current)
            {
                Restart(state);
            }
        }

        public void Restart(int state)
        {
            current = state;
            animator.Play(state, 0, 0f);
        }
    }
}
