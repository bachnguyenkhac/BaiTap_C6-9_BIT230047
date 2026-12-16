using DungeonAdventure.Core;
using DungeonAdventure.SaveSystem;
using UnityEngine;

namespace DungeonAdventure.Items
{
    /// <summary>Tinh thể lưu game. Lần chơi sau bắt đầu ngay tại đây.</summary>
    public sealed class SavePoint : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameSession session;
        [SerializeField] private PersistentId persistentId;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite activeSprite;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private GameEventChannel saveRequested;
        [SerializeField] private StringEventChannel toastRequested;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip saveClip;

        public string Prompt => "Lưu game";
        public bool CanInteract => true;
        public string Id => persistentId.Value;
        public Vector3 SpawnPosition => spawnPoint.position;

        private void Start()
        {
            if (session.Profile.SpawnPointId == Id)
            {
                spriteRenderer.sprite = activeSprite;
            }
        }

        public void Interact()
        {
            session.Profile.SpawnPointId = Id;
            spriteRenderer.sprite = activeSprite;
            saveRequested.Raise();
            sfxRequested.RaiseIfSet(saveClip);
            toastRequested.Raise("Đã lưu game");
        }
    }
}
