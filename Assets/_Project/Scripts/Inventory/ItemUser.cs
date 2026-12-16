using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using DungeonAdventure.Items;
using DungeonAdventure.Player;
using DungeonAdventure.SaveSystem;
using UnityEngine;

namespace DungeonAdventure.InventorySystem
{
    /// <summary>Dùng vật phẩm cho nhân vật: uống thuốc, mặc trang bị. Nghe cả phím nhanh lẫn túi đồ.</summary>
    public sealed class ItemUser : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private InputReader input;
        [SerializeField] private Health health;
        [SerializeField] private PlayerMana mana;
        [SerializeField] private ConsumableData healthPotion;
        [SerializeField] private ConsumableData manaPotion;
        [SerializeField] private ItemEventChannel itemUseRequested;
        [SerializeField] private StringEventChannel toastRequested;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip potionClip;
        [SerializeField] private AudioClip equipClip;

        private void OnEnable()
        {
            itemUseRequested.Raised += Use;
            input.HealthPotionPressed += UseHealthPotion;
            input.ManaPotionPressed += UseManaPotion;
        }

        private void OnDisable()
        {
            itemUseRequested.Raised -= Use;
            input.HealthPotionPressed -= UseHealthPotion;
            input.ManaPotionPressed -= UseManaPotion;
        }

        private void UseHealthPotion() => Use(healthPotion);

        private void UseManaPotion() => Use(manaPotion);

        private void Use(ItemData item)
        {
            if (health.IsDead)
            {
                return;
            }

            Inventory inventory = session.Profile.Inventory;
            if (inventory.CountOf(item) == 0)
            {
                toastRequested.Raise($"Hết {item.DisplayName}");
                return;
            }

            switch (item)
            {
                case ConsumableData consumable:
                    Drink(consumable, inventory);
                    break;
                case EquipmentData equipment:
                    Equip(equipment, inventory);
                    break;
                default:
                    toastRequested.Raise("Vật phẩm này tự dùng khi cần");
                    break;
            }
        }

        private void Drink(ConsumableData item, Inventory inventory)
        {
            bool helpsHealth = item.HealthRestored > 0 && health.Current < health.Max;
            bool helpsMana = item.ManaRestored > 0 && !mana.IsFull;
            if (!helpsHealth && !helpsMana)
            {
                toastRequested.Raise("Chưa cần dùng");
                return;
            }

            inventory.TryRemove(item);
            health.Heal(item.HealthRestored);
            mana.Restore(item.ManaRestored);
            sfxRequested.RaiseIfSet(potionClip);
        }

        private void Equip(EquipmentData item, Inventory inventory)
        {
            // Lấy món mới ra trước nên luôn còn chỗ để cất món cũ.
            inventory.TryRemove(item);
            EquipmentData previous = session.Profile.Equipment.Equip(item);
            if (previous != null)
            {
                inventory.TryAdd(previous);
            }

            sfxRequested.RaiseIfSet(equipClip);
            toastRequested.Raise($"Đã trang bị {item.DisplayName}");
        }
    }
}
