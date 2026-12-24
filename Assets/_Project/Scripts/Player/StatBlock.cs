namespace DungeonAdventure.Player
{
    /// <summary>Chỉ số cuối cùng sau khi cộng cấp độ, trang bị và nâng cấp.</summary>
    public readonly struct StatBlock
    {
        public readonly int MaxHealth;
        public readonly int MaxMana;
        public readonly int Attack;

        /// <summary>Sát thương khi bắn cung, không hưởng tấn công của kiếm.</summary>
        public readonly int BowAttack;
        public readonly int Defense;
        public readonly int MaxShield;
        public readonly float MoveSpeed;

        public StatBlock(int maxHealth, int maxMana, int attack, int bowAttack, int defense, int maxShield, float moveSpeed)
        {
            MaxHealth = maxHealth;
            MaxMana = maxMana;
            Attack = attack;
            BowAttack = bowAttack;
            Defense = defense;
            MaxShield = maxShield;
            MoveSpeed = moveSpeed;
        }
    }
}
