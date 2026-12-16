using DungeonAdventure.Core;
using DungeonAdventure.Enemy;
using DungeonAdventure.SaveSystem;
using UnityEngine;

namespace DungeonAdventure.Items
{
    /// <summary>Cửa khóa, tốn một chìa để mở. Khi còn đóng thì chặn cả đường đi của quái.</summary>
    public sealed class LockedDoor : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameSession session;
        [SerializeField] private PersistentId persistentId;
        [SerializeField] private ItemData keyItem;
        [SerializeField] private BoxCollider2D blocker;
        [SerializeField] private NavigationGrid navigation;
        [SerializeField] private StringEventChannel toastRequested;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip openClip;
        [SerializeField] private AudioClip denyClip;

        private bool isOpen;

        public string Prompt => "Mở khóa";
        public bool CanInteract => !isOpen;

        private void Start()
        {
            if (session.IsCompleted(persistentId.Value))
            {
                isOpen = true;
                gameObject.SetActive(false);
                return;
            }

            navigation.SetBlocked(blocker.bounds, true);
        }

        public void Interact()
        {
            if (!session.Profile.Inventory.TryRemove(keyItem))
            {
                toastRequested.Raise("Cần chìa khóa");
                sfxRequested.RaiseIfSet(denyClip);
                return;
            }

            isOpen = true;
            session.MarkCompleted(persistentId.Value);
            navigation.SetBlocked(blocker.bounds, false);
            sfxRequested.RaiseIfSet(openClip);
            toastRequested.Raise("Cửa đã mở");
            gameObject.SetActive(false);
        }
    }
}
