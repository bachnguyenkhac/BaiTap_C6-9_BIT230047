using DungeonAdventure.Items;
using DungeonAdventure.Player;
using DungeonAdventure.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.UI
{
    /// <summary>Vẽ đúng vũ khí đang mặc lên nút cảm ứng: nút đánh theo vũ khí đang chọn, nút chọn theo ô của nó.</summary>
    [RequireComponent(typeof(Image))]
    public sealed class SelectedWeaponIcon : MonoBehaviour
    {
        public enum Source
        {
            Selected,
            Melee,
            Bow
        }

        [SerializeField] private GameSession session;
        [Tooltip("Hình kiếm khi chưa nhặt được thanh kiếm nào.")]
        [SerializeField] private Sprite defaultSword;
        [SerializeField] private Source source;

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
            bool isBow = source == Source.Bow || (source == Source.Selected && profile.SelectedWeapon == WeaponSlot.Bow);
            EquipmentData weapon = profile.Equipment.Get(isBow ? EquipmentSlotType.Ranged : EquipmentSlotType.Weapon);
            image.sprite = weapon != null ? weapon.Icon : defaultSword;
        }
    }
}
