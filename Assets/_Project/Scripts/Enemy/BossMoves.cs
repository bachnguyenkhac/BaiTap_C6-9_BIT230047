namespace DungeonAdventure.Enemy
{
    public enum BossMove
    {
        Slam,
        Charge,
        Radial,
        Rockfall
    }

    /// <summary>Chọn chiêu cho Boss. Hàm thuần nên kiểm thử được mà không cần chạy trận đấu.</summary>
    public static class BossMoves
    {
        private const float RadialChance = 0.25f;

        /// <param name="roll">Số ngẫu nhiên từ 0 tới 1.</param>
        public static BossMove Choose(float distance, float slamReach, float chargeRange, bool enraged, float roll)
        {
            // Đứng ngoài tầm lao thì chỉ có đá với tới.
            if (distance > chargeRange)
            {
                return BossMove.Rockfall;
            }

            bool isNear = distance <= slamReach;
            float rockfallChance = RockfallChance(isNear, enraged);
            if (roll < rockfallChance)
            {
                return BossMove.Rockfall;
            }

            if (enraged && roll < rockfallChance + RadialChance)
            {
                return BossMove.Radial;
            }

            return isNear ? BossMove.Slam : BossMove.Charge;
        }

        /// <summary>Đứng xa bị thả đá nhiều hơn, để không thể đứng yên một chỗ bắn cung.</summary>
        private static float RockfallChance(bool isNear, bool enraged)
        {
            float chance = isNear ? 0.1f : 0.4f;
            return enraged ? chance + 0.1f : chance;
        }
    }
}
