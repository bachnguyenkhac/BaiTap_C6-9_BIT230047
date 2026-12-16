using System;
using DungeonAdventure.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.UI
{
    /// <summary>Một ô vật phẩm trên giao diện.</summary>
    [RequireComponent(typeof(Button))]
    public sealed class InventorySlotView : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text countLabel;
        [SerializeField] private GameObject selection;

        private Button button;

        public event Action<InventorySlotView> Clicked;

        public ItemData Item { get; private set; }

        private void Awake()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(() => Clicked?.Invoke(this));
        }

        public void Show(ItemData item, int count)
        {
            Item = item;
            icon.enabled = item != null;
            icon.sprite = item != null ? item.Icon : null;
            countLabel.text = count > 1 ? count.ToString() : string.Empty;
        }

        public void SetSelected(bool selected)
        {
            selection.SetActive(selected);
        }
    }
}
