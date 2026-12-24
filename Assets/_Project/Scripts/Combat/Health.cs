using System;
using UnityEngine;

namespace DungeonAdventure.Combat
{
    /// <summary>Máu dùng chung cho nhân vật, quái và Boss.</summary>
    public sealed class Health : MonoBehaviour, IDamageable
    {
        [Tooltip("Thời gian không nhận thêm sát thương sau khi trúng đòn.")]
        [SerializeField, Min(0f)] private float invulnerableSeconds;

        private float invulnerableUntil;

        public event Action Changed;
        public event Action<DamageInfo, int> Damaged;
        public event Action Died;

        public int Max { get; private set; }
        public int Current { get; private set; }
        public int Defense { get; private set; }
        /// <summary>Máu ảo tối đa (0 nếu không có trang bị tạo khiên).</summary>
        public int ShieldMax { get; private set; }
        /// <summary>Máu ảo còn lại, hấp thụ sát thương trước khi trừ máu thật.</summary>
        public int Shield { get; private set; }
        public bool IsDead => Current <= 0;

        public void Initialize(int max, int current, int defense, int shieldMax = 0, int shield = 0)
        {
            Max = Mathf.Max(1, max);
            Current = Mathf.Clamp(current, 1, Max);
            Defense = defense;
            ShieldMax = Mathf.Max(0, shieldMax);
            Shield = Mathf.Clamp(shield, 0, ShieldMax);
            invulnerableUntil = 0f;
            Changed?.Invoke();
        }

        /// <summary>Cập nhật khi chỉ số thay đổi. Tăng máu tối đa thì máu hiện tại tăng theo phần chênh.</summary>
        public void Configure(int max, int defense, int shieldMax = 0)
        {
            if (IsDead)
            {
                return;
            }

            int difference = max - Max;
            Max = Mathf.Max(1, max);
            Defense = defense;
            Current = Mathf.Clamp(Current + Mathf.Max(0, difference), 1, Max);

            // Mặc thêm giáp tạo khiên thì phần máu ảo mới được nạp đầy; các thay đổi khác giữ nguyên khiên hiện tại.
            int previousShieldMax = ShieldMax;
            ShieldMax = Mathf.Max(0, shieldMax);
            if (ShieldMax > previousShieldMax)
            {
                Shield += ShieldMax - previousShieldMax;
            }

            Shield = Mathf.Clamp(Shield, 0, ShieldMax);
            Changed?.Invoke();
        }

        public void Heal(int amount)
        {
            if (IsDead || amount <= 0)
            {
                return;
            }

            Current = Mathf.Min(Max, Current + amount);
            Changed?.Invoke();
        }

        public bool TakeDamage(in DamageInfo info)
        {
            if (IsDead || Time.time < invulnerableUntil)
            {
                return false;
            }

            int damage = DamageCalculator.Calculate(info.Attack, Defense);
            int absorbed = 0;
            if (Shield > 0)
            {
                absorbed = Mathf.Min(Shield, damage);
                Shield -= absorbed;
                damage -= absorbed;
            }

            Current = Mathf.Max(0, Current - damage);
            invulnerableUntil = Time.time + invulnerableSeconds;

            Damaged?.Invoke(info, absorbed + damage);
            Changed?.Invoke();
            if (IsDead)
            {
                Died?.Invoke();
            }

            return true;
        }
    }
}
