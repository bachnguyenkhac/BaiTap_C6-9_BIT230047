namespace DungeonAdventure.Player
{
    /// <summary>Chỉ số cuối cùng sau khi cộng cấp độ, trang bị và nâng cấp.</summary>
    public readonly struct StatBlock
    {
        public readonly int MaxHealth;
        public readonly int MaxMana;
        public readonly int Attack;
        public readonly int Defense;
        public readonly int MaxShield;
        public readonly float MoveSpeed;

        public StatBlock(int maxHealth, int maxMana, int attack, int defense, int maxShield, float moveSpeed)
        {
            MaxHealth = maxHealth;
            MaxMana = maxMana;
            Attack = attack;
            Defense = defense;
            MaxShield = maxShield;
            MoveSpeed = moveSpeed;
        }
    }
}
