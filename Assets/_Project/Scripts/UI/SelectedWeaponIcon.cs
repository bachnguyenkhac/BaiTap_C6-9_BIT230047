using DungeonAdventure.Items;
using DungeonAdventure.Player;
using DungeonAdventure.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.UI
{
    /// <summary>Đổi hình trên nút đánh cảm ứng theo vũ khí đang chọn.</summary>
    [RequireComponent(typeof(Image))]
    public sealed class SelectedWeaponIcon : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [Tooltip("Hình kiếm khi chưa nhặt được thanh kiếm nào.")]
        [SerializeField] private Sprite defaultSword;

        private Image image;
        private PlayerProfile profile;

        private void Awake()
        {
            image = GetComponent<Image>();
        }

        private void OnEnable()
        {
            profile = session.Profile;
            profile.Changed += Redraw;
            Redraw();
        }

        private void OnDisable()
        {
            profile.Changed -= Redraw;
        }

        private void Redraw()
        {
            bool isBow = profile.SelectedWeapon == WeaponSlot.Bow;
            EquipmentData weapon = profile.Equipment.Get(isBow ? EquipmentSlotType.Ranged : EquipmentSlotType.Weapon);
            image.sprite = weapon != null ? weapon.Icon : defaultSword;
        }
    }
}
