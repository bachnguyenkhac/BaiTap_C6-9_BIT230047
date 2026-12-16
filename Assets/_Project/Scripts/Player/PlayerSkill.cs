using System.Collections;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Player
{
    /// <summary>Kỹ năng Chém xoáy: tốn mana, gây sát thương mọi quái xung quanh.</summary>
    public sealed class PlayerSkill : MonoBehaviour
    {
        private const float CastDuration = 0.35f;

        [SerializeField] private InputReader input;
        [SerializeField] private PlayerConfig config;
        [SerializeField] private PlayerCombat combat;
        [SerializeField] private PlayerMana mana;
        [SerializeField] private PlayerStats stats;
        [SerializeField] private PlayerAnimator playerAnimator;
        [SerializeField] private MeleeHitbox hitbox;
        [SerializeField] private EffectPool spinEffect;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip spinClip;
        [SerializeField] private AudioClip denyClip;
        [SerializeField] private FloatEventChannel skillUsed;
        [SerializeField] private StringEventChannel toastRequested;

        private float readyAt;

        private void OnEnable()
        {
            input.SkillPressed += TryCast;
        }

        private void OnDisable()
        {
            input.SkillPressed -= TryCast;
        }

        private void TryCast()
        {
            if (combat.IsBusy || Time.time < readyAt)
            {
                return;
            }

            if (!mana.TrySpend(config.skillManaCost))
            {
                toastRequested.Raise("Không đủ mana");
                sfxRequested.RaiseIfSet(denyClip);
                return;
            }

            readyAt = Time.time + config.skillCooldown;
            skillUsed.Raise(config.skillCooldown);
            StartCoroutine(CastRoutine());
        }

        private IEnumerator CastRoutine()
        {
            combat.IsBusy = true;
            playerAnimator.PlayAttack(CastDuration);
            sfxRequested.RaiseIfSet(spinClip);

            Vector2 center = (Vector2)transform.position + Vector2.up * 0.4f;
            spinEffect.Get(center);
            int attack = Mathf.RoundToInt(stats.Current.Attack * config.skillMultiplier);
            hitbox.StrikeCircle(center, config.skillRadius, new DamageInfo(attack, center, config.attackKnockback * 1.4f));

            yield return new WaitForSeconds(CastDuration);
            combat.IsBusy = false;
        }
    }
}
