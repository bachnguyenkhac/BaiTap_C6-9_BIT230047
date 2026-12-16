using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using DungeonAdventure.SaveSystem;
using UnityEngine;

namespace DungeonAdventure.Player
{
    /// <summary>Gốc của nhân vật: đăng ký điểm neo, phản ứng khi trúng đòn và khi chết.</summary>
    [RequireComponent(typeof(Health))]
    public sealed class PlayerCharacter : MonoBehaviour
    {
        private const float HurtDuration = 0.2f;

        [SerializeField] private GameSession session;
        [SerializeField] private TransformAnchor playerAnchor;
        [SerializeField] private GameEventChannel playerDied;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerAnimator playerAnimator;
        [SerializeField] private PlayerCombat combat;
        [SerializeField] private Behaviour[] disabledOnDeath;

        private Health health;

        private void Awake()
        {
            health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            playerAnchor.Set(transform);
            health.Damaged += OnDamaged;
            health.Died += OnDied;
        }

        private void OnDisable()
        {
            playerAnchor.Clear(transform);
            health.Damaged -= OnDamaged;
            health.Died -= OnDied;
        }

        private void Update()
        {
            session.Profile.PlayTime += Time.deltaTime;
        }

        private void OnDamaged(DamageInfo info, int amount)
        {
            Vector2 away = ((Vector2)transform.position - info.Origin).normalized;
            movement.ApplyKnockback(away * info.Knockback);
            if (!combat.IsBusy)
            {
                playerAnimator.PlayHurt(HurtDuration);
            }
        }

        private void OnDied()
        {
            playerAnimator.PlayDeath();
            foreach (Behaviour behaviour in disabledOnDeath)
            {
                behaviour.StopAllCoroutinesIfPossible();
                behaviour.enabled = false;
            }

            movement.CanMove = false;
            playerDied.Raise();
        }
    }

    internal static class BehaviourExtensions
    {
        public static void StopAllCoroutinesIfPossible(this Behaviour behaviour)
        {
            if (behaviour is MonoBehaviour monoBehaviour)
            {
                monoBehaviour.StopAllCoroutines();
            }
        }
    }
}
