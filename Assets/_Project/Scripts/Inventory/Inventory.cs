using System;
using System.Collections.Generic;
using DungeonAdventure.Items;

namespace DungeonAdventure.InventorySystem
{
    /// <summary>Túi đồ có số ô cố định. Là lớp C# thuần nên kiểm thử được mà không cần Scene.</summary>
    public sealed class Inventory
    {
        private readonly InventorySlot[] slots;

        public event Action Changed;

        public Inventory(int capacity)
        {
            slots = new InventorySlot[capacity];
            for (int i = 0; i < capacity; i++)
            {
                slots[i] = new InventorySlot();
            }
        }

        public IReadOnlyList<InventorySlot> Slots => slots;

        public int CountOf(ItemData item)
        {
            int total = 0;
            foreach (InventorySlot slot in slots)
            {
                if (slot.Item == item && item != null)
                {
                    total += slot.Count;
                }
            }

            return total;
        }

        /// <summary>Thêm toàn bộ hoặc không thêm gì. Trả về false khi túi không đủ chỗ.</summary>
        public bool TryAdd(ItemData item, int count = 1)
        {
            if (item == null || count <= 0 || FreeSpaceFor(item) < count)
            {
                return false;
            }

            int remaining = count;
            foreach (InventorySlot slot in slots)
            {
                if (slot.Item == item)
                {
                    remaining = Fill(slot, item, remaining);
                }
            }

            foreach (InventorySlot slot in slots)
            {
                if (remaining > 0 && slot.IsEmpty)
                {
                    remaining = Fill(slot, item, remaining);
                }
            }

            Changed?.Invoke();
            return true;
        }

        /// <summary>Lấy đủ số lượng ra khỏi túi, hoặc không lấy gì nếu thiếu.</summary>
        public bool TryRemove(ItemData item, int count = 1)
        {
            if (count <= 0 || CountOf(item) < count)
            {
                return false;
            }

            for (int i = slots.Length - 1; i >= 0 && count > 0; i--)
            {
                InventorySlot slot = slots[i];
                if (slot.Item != item)
                {
                    continue;
                }

                int taken = Math.Min(slot.Count, count);
                slot.Count -= taken;
                count -= taken;
                if (slot.Count == 0)
                {
                    slot.Clear();
                }
            }

            Changed?.Invoke();
            return true;
        }

        private int FreeSpaceFor(ItemData item)
        {
            int space = 0;
            foreach (InventorySlot slot in slots)
            {
                if (slot.IsEmpty)
                {
                    space += item.MaxStack;
                }
                else if (slot.Item == item)
                {
                    space += item.MaxStack - slot.Count;
                }
            }

            return space;
        }

        private static int Fill(InventorySlot slot, ItemData item, int amount)
        {
            int added = Math.Min(item.MaxStack - slot.Count, amount);
            slot.Item = item;
            slot.Count += added;
            return amount - added;
        }
    }
}
