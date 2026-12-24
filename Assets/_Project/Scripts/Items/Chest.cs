using System;
using DungeonAdventure.Core;
using DungeonAdventure.SaveSystem;
using UnityEngine;

namespace DungeonAdventure.Items
{
    /// <summary>Rương báu mở một lần.</summary>
    public sealed class Chest : MonoBehaviour, IInteractable
    {
        [Serializable]
        private struct Content
        {
            public ItemData item;
            [Min(1)] public int count;
        }

        [SerializeField] private GameSession session;
        [SerializeField] private PersistentId persistentId;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite openedSprite;
        [SerializeField] private ItemPickup pickupPrefab;
        [SerializeField] private StringEventChannel toastRequested;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip openClip;
        [SerializeField] private Content[] contents = new Content[0];

        private bool isOpen;

        public string Prompt => "Mở rương";
        public bool CanInteract => !isOpen;

        private void Start()
        {
            if (session.IsCompleted(persistentId.Value))
            {
                SetOpen();
            }
        }

        public void Interact()
        {
            SetOpen();
            session.MarkCompleted(persistentId.Value);
            sfxRequested.RaiseIfSet(openClip);

            string names = string.Empty;
            string equippedNames = string.Empty;
            foreach (Content content in contents)
            {
                int amount = Mathf.Max(1, content.count);
                names += (names.Length > 0 ? ", " : string.Empty) + content.item.DisplayName + (amount > 1 ? $" x{amount}" : string.Empty);

                if (!session.Profile.Inventory.TryAdd(content.item, amount))
                {
                    // Túi đầy thì đặt xuống sàn, không làm mất đồ.
                    ItemPickup pickup = Instantiate(pickupPrefab, transform.position + Vector3.down, Quaternion.identity);
                    pickup.SetContent(content.item, amount, 0);
                }
                else if (content.item is EquipmentData equipment)
                {
                    // Nhặt được trang bị thì mặc ngay; món cũ cùng ô được cất lại vào túi.
                    for (int i = 0; i < amount; i++)
                    {
                        if (session.Profile.EquipFromInventory(equipment))
                        {
                            equippedNames += (equippedNames.Length > 0 ? ", " : string.Empty) + equipment.DisplayName;
                        }
                    }
                }
            }

            toastRequested.Raise($"Nhận: {names}");
            if (equippedNames.Length > 0)
            {
                toastRequested.Raise($"Đã trang bị {equippedNames}");
            }
        }

        private void SetOpen()
        {
            isOpen = true;
            spriteRenderer.sprite = openedSprite;
        }
    }
}
