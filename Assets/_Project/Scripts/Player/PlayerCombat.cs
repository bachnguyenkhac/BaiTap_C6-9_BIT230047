using System.Collections;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DungeonAdventure.Player
{
    /// <summary>Đánh thường: có thời gian hồi, vùng đánh ở trước mặt theo hướng nhìn.</summary>
    public sealed class PlayerCombat : MonoBehaviour
    {
        private static readonly Vector2 ChestOffset = new Vector2(0f, 0.45f);
        private const float SwingDuration = 0.3f;

        [SerializeField] private InputReader input;
        [SerializeField] private PlayerConfig config;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerAnimator playerAnimator;
        [SerializeField] private PlayerStats stats;
        [SerializeField] private MeleeHitbox hitbox;
        [SerializeField] private EffectPool slashEffect;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip swingClip;

        private float readyAt;
        private bool attackQueued;
        private bool queuedFromPointer;

        /// <summary>Đang trong động tác đánh hoặc kỹ năng.</summary>
        public bool IsBusy { get; set; }

        private void OnEnable()
        {
            input.AttackPressed += QueueAttack;
        }

        private void OnDisable()
        {
            input.AttackPressed -= QueueAttack;
            attackQueued = false;
        }

        private void QueueAttack()
        {
            attackQueued = true;
            queuedFromPointer = input.LastAttackFromPointer;
        }

        private void Update()
        {
            if (!attackQueued)
            {
                return;
            }

            attackQueued = false;

            // Bấm chuột lên nút giao diện thì không tính là tấn công.
            bool clickedUi = queuedFromPointer && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            if (!clickedUi && !IsBusy && Time.time >= readyAt)
            {
                readyAt = Time.time + config.attackCooldown;
                StartCoroutine(AttackRoutine());
            }
        }

        private IEnumerator AttackRoutine()
        {
            IsBusy = true;
            movement.CanMove = false;
            Vector2 facing = movement.Facing;
            playerAnimator.PlayAttack(SwingDuration);
            sfxRequested.RaiseIfSet(swingClip);

            yield return new WaitForSeconds(config.attackWindup);

            Vector2 chest = (Vector2)transform.position + ChestOffset;
            Vector2 center = chest + facing * config.attackReach;
            Vector2 size = facing.x != 0f ? new Vector2(config.attackSize.y, config.attackSize.x) : config.attackSize;

            OneShotEffect slash = slashEffect.Get(chest + facing * 0.6f);
            slash.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg);
            hitbox.StrikeBox(center, size, new DamageInfo(stats.Current.Attack, chest, config.attackKnockback));

            yield return new WaitForSeconds(SwingDuration - config.attackWindup);
            movement.CanMove = true;
            IsBusy = false;
        }
    }
}
