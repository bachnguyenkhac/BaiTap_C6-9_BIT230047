using DungeonAdventure.Core;
using DungeonAdventure.SaveSystem;
using UnityEngine;

namespace DungeonAdventure.Items
{
    /// <summary>Vật phẩm hoặc vàng nằm trên sàn, nhặt khi chạm vào.</summary>
    public sealed class ItemPickup : MonoBehaviour
    {
        private const float RetrySeconds = 1.5f;

        [SerializeField] private GameSession session;
        [SerializeField] private SpriteRenderer iconRenderer;
        [SerializeField] private PersistentId persistentId;
        [SerializeField] private StringEventChannel toastRequested;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip itemClip;
        [SerializeField] private AudioClip goldClip;
        [SerializeField] private Sprite goldSprite;

        [Header("Nội dung")]
        [SerializeField] private ItemData item;
        [SerializeField, Min(1)] private int count = 1;
        [Tooltip("Lớn hơn 0 thì đây là vàng, bỏ qua item.")]
        [SerializeField, Min(0)] private int gold;

        private Vector3 iconBase;
        private float retryAt;

        private void Start()
        {
            if (persistentId != null && session.IsCompleted(persistentId.Value))
            {
                Destroy(gameObject);
                return;
            }

            iconBase = iconRenderer.transform.localPosition;
            RefreshIcon();
        }

        /// <summary>Dùng cho đồ rơi ra lúc chơi.</summary>
        public void SetContent(ItemData newItem, int newCount, int newGold)
        {
            item = newItem;
            count = Mathf.Max(1, newCount);
            gold = newGold;
            RefreshIcon();
        }

        private void Update()
        {
            float bob = Mathf.Sin(Time.time * 4f + transform.position.x) * 0.06f;
            iconRenderer.transform.localPosition = iconBase + Vector3.up * bob;
        }

        private void OnTriggerEnter2D(Collider2D other) => TryCollect(other);

        // Túi đang đầy thì thử lại khi nhân vật vẫn đứng trên vật phẩm.
        private void OnTriggerStay2D(Collider2D other)
        {
            if (retryAt > 0f && Time.time >= retryAt)
            {
                TryCollect(other);
            }
        }

        private void TryCollect(Collider2D other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            if (gold > 0)
            {
                session.Profile.Wallet.Add(gold);
                sfxRequested.RaiseIfSet(goldClip);
            }
            else if (session.Profile.Inventory.TryAdd(item, count))
            {
                if (item is EquipmentData equipment && session.Profile.EquipFromInventory(equipment))
                {
                    toastRequested.Raise($"Đã trang bị {item.DisplayName}");
                }
                else
                {
                    toastRequested.Raise(count > 1 ? $"Nhặt {item.DisplayName} x{count}" : $"Nhặt {item.DisplayName}");
                }

                sfxRequested.RaiseIfSet(itemClip);
            }
            else
            {
                retryAt = Time.time + RetrySeconds;
                toastRequested.Raise("Túi đồ đã đầy");
                return;
            }

            if (persistentId != null)
            {
                session.MarkCompleted(persistentId.Value);
            }

            Destroy(gameObject);
        }

        private void RefreshIcon()
        {
            iconRenderer.sprite = gold > 0 ? goldSprite : item != null ? item.Icon : null;
        }
    }
}
