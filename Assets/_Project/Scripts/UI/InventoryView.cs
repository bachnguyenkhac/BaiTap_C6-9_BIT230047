using DungeonAdventure.Core;
using DungeonAdventure.InventorySystem;
using DungeonAdventure.Items;
using DungeonAdventure.Player;
using DungeonAdventure.SaveSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.UI
{
    /// <summary>Túi đồ: các ô vật phẩm, trang bị đang mặc, chỉ số và nút dùng.</summary>
    public sealed class InventoryView : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private ItemEventChannel itemUseRequested;
        [SerializeField] private InventorySlotView[] slots = new InventorySlotView[0];

        [Header("Đang mặc: kiếm, cung, giáp, trang sức")]
        [SerializeField] private InventorySlotView weaponSlot;
        [SerializeField] private InventorySlotView bowSlot;
        [SerializeField] private InventorySlotView armorSlot;
        [SerializeField] private InventorySlotView accessorySlot;

        [Header("Chi tiết")]
        [SerializeField] private TMP_Text nameLabel;
        [SerializeField] private TMP_Text descriptionLabel;
        [SerializeField] private TMP_Text statsLabel;
        [SerializeField] private Button useButton;
        [SerializeField] private TMP_Text useLabel;

        private InventorySlotView selected;
        private PlayerProfile profile;

        private void OnEnable()
        {
            profile = session.Profile;
            profile.Changed += Redraw;
            useButton.onClick.AddListener(UseSelected);
            foreach (InventorySlotView slot in AllSlots())
            {
                slot.Clicked += Select;
            }

            selected = null;
            Redraw();
        }

        private void OnDisable()
        {
            profile.Changed -= Redraw;
            useButton.onClick.RemoveListener(UseSelected);
            foreach (InventorySlotView slot in AllSlots())
            {
                slot.Clicked -= Select;
            }
        }

        private void Select(InventorySlotView slot)
        {
            selected = slot;
            Redraw();
        }

        private void UseSelected()
        {
            if (selected != null && selected.Item != null)
            {
                itemUseRequested.Raise(selected.Item);
            }
        }

        private void Redraw()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                InventorySlot data = profile.Inventory.Slots[i];
                slots[i].Show(data.Item, data.Count);
            }

            weaponSlot.Show(profile.Equipment.Get(EquipmentSlotType.Weapon), 1);
            bowSlot.Show(profile.Equipment.Get(EquipmentSlotType.Ranged), 1);
            armorSlot.Show(profile.Equipment.Get(EquipmentSlotType.Armor), 1);
            accessorySlot.Show(profile.Equipment.Get(EquipmentSlotType.Accessory), 1);

            foreach (InventorySlotView slot in AllSlots())
            {
                slot.SetSelected(slot == selected);
            }

            DrawDetails();
        }

        private void DrawDetails()
        {
            StatBlock stats = session.Stats;
            statsLabel.text = $"Tấn công  {stats.Attack}     Cung  {stats.BowAttack}\nPhòng thủ  {stats.Defense}\nMáu tối đa  {stats.MaxHealth}\nMáu ảo  {stats.MaxShield}";

            ItemData item = selected != null ? selected.Item : null;
            nameLabel.text = item != null ? item.DisplayName : "Chọn một vật phẩm";
            descriptionLabel.text = item != null ? item.Description : string.Empty;

            bool isWorn = selected == weaponSlot || selected == bowSlot || selected == armorSlot || selected == accessorySlot;
            bool usable = item != null && !isWorn && item.Type != ItemType.Key;
            useButton.gameObject.SetActive(usable);
            useLabel.text = item is EquipmentData ? "Trang bị" : "Dùng";
        }

        private System.Collections.Generic.IEnumerable<InventorySlotView> AllSlots()
        {
            foreach (InventorySlotView slot in slots)
            {
                yield return slot;
            }

            yield return weaponSlot;
            yield return bowSlot;
            yield return armorSlot;
            yield return accessorySlot;
        }
    }
}
