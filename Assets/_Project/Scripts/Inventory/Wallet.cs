using System;

namespace DungeonAdventure.InventorySystem
{
    /// <summary>Ví vàng.</summary>
    public sealed class Wallet
    {
        public event Action Changed;

        public int Gold { get; private set; }

        public void Add(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Gold += amount;
            Changed?.Invoke();
        }

        public bool TrySpend(int amount)
        {
            if (amount < 0 || Gold < amount)
            {
                return false;
            }

            Gold -= amount;
            Changed?.Invoke();
            return true;
        }
    }
}
