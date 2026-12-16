using DungeonAdventure.SaveSystem;
using UnityEngine;

namespace DungeonAdventure.Player
{
    /// <summary>Mana của nhân vật, giá trị nằm trong hồ sơ để giữ nguyên khi đổi màn.</summary>
    public sealed class PlayerMana : MonoBehaviour
    {
        [SerializeField] private GameSession session;

        public bool IsFull => session.Profile.Mana >= session.Stats.MaxMana;

        public bool TrySpend(int amount)
        {
            if (session.Profile.Mana < amount)
            {
                return false;
            }

            session.Profile.Mana -= amount;
            return true;
        }

        public void Restore(int amount)
        {
            session.Profile.Mana = Mathf.Min(session.Stats.MaxMana, session.Profile.Mana + amount);
        }
    }
}
