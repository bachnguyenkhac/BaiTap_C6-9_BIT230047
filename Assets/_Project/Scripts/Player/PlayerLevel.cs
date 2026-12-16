using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using DungeonAdventure.SaveSystem;
using UnityEngine;

namespace DungeonAdventure.Player
{
    /// <summary>Nhận kinh nghiệm khi hạ quái. Lên cấp thì hồi đầy máu và mana.</summary>
    public sealed class PlayerLevel : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private Health health;
        [SerializeField] private PlayerMana mana;
        [SerializeField] private IntEventChannel enemyKilled;
        [SerializeField] private StringEventChannel toastRequested;
        [SerializeField] private EffectPool levelUpEffect;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip levelUpClip;

        private void OnEnable()
        {
            enemyKilled.Raised += OnEnemyKilled;
        }

        private void OnDisable()
        {
            enemyKilled.Raised -= OnEnemyKilled;
        }

        private void OnEnemyKilled(int experience)
        {
            if (health.IsDead || session.Profile.AddExperience(experience, session.Config) == 0)
            {
                return;
            }

            health.Heal(health.Max);
            mana.Restore(session.Stats.MaxMana);
            levelUpEffect.Get(transform.position + Vector3.up * 0.5f);
            sfxRequested.RaiseIfSet(levelUpClip);
            toastRequested.Raise($"Lên cấp {session.Profile.Level}!");
        }
    }
}
