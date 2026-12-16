namespace DungeonAdventure.Combat
{
    public static class DamageCalculator
    {
        /// <summary>Sát thương nhận = max(1, tấn công − phòng thủ).</summary>
        public static int Calculate(int attack, int defense)
        {
            int damage = attack - defense;
            return damage < 1 ? 1 : damage;
        }
    }
}
