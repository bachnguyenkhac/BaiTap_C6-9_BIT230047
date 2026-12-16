namespace DungeonAdventure.Combat
{
    /// <summary>Bất cứ thứ gì có thể nhận sát thương.</summary>
    public interface IDamageable
    {
        /// <returns>true nếu đòn đánh thật sự gây sát thương.</returns>
        bool TakeDamage(in DamageInfo info);
    }
}
