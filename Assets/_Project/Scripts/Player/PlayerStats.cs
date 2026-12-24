using System;
using DungeonAdventure.Combat;
using DungeonAdventure.SaveSystem;
using UnityEngine;

namespace DungeonAdventure.Player
{
    /// <summary>Đưa chỉ số từ hồ sơ vào các component của nhân vật, cập nhật khi lên cấp hoặc đổi trang bị.</summary>
    [RequireComponent(typeof(Health))]
    public sealed class PlayerStats : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private PlayerMovement movement;

        private Health health;
        private PlayerProfile profile;

        public StatBlock Current { get; private set; }

        private void Awake()
        {
            health = GetComponent<Health>();
            profile = session.Profile;
            Current = session.Stats;
            movement.Speed = Current.MoveSpeed;
            // Vào mỗi màn, thanh máu ảo của trang bị được nạp đầy.
            health.Initialize(Current.MaxHealth, profile.Health, Current.Defense, Current.MaxShield, Current.MaxShield);
            profile.Shield = health.Shield;
        }

        private void OnEnable()
        {
            profile.StatsChanged += Recalculate;
            health.Changed += StoreHealth;
        }

        private void OnDisable()
        {
            profile.StatsChanged -= Recalculate;
            health.Changed -= StoreHealth;
        }

        private void Recalculate()
        {
            Current = session.Stats;
            movement.Speed = Current.MoveSpeed;
            health.Configure(Current.MaxHealth, Current.Defense, Current.MaxShield);
        }

        private void StoreHealth()
        {
            profile.Health = health.Current;
            profile.Shield = health.Shield;
        }
    }
}
