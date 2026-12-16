using System;
using System.Collections.Generic;
using DungeonAdventure.Items;

namespace DungeonAdventure.InventorySystem
{
    /// <summary>Trang bị đang mặc: mỗi loại một món.</summary>
    public sealed class EquipmentSlots
    {
        private readonly Dictionary<EquipmentSlotType, EquipmentData> equipped =
            new Dictionary<EquipmentSlotType, EquipmentData>();

        public event Action Changed;

        public IEnumerable<EquipmentData> All => equipped.Values;

        public EquipmentData Get(EquipmentSlotType slot)
        {
            return equipped.TryGetValue(slot, out EquipmentData item) ? item : null;
        }

        /// <returns>Món đồ cũ ở cùng vị trí, hoặc null.</returns>
        public EquipmentData Equip(EquipmentData item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            EquipmentData previous = Get(item.Slot);
            equipped[item.Slot] = item;
            Changed?.Invoke();
            return previous;
        }
    }
}
