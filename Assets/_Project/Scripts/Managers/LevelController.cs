using DungeonAdventure.Core;
using DungeonAdventure.Items;
using DungeonAdventure.Player;
using DungeonAdventure.SaveSystem;
using UnityEngine;

namespace DungeonAdventure.Managers
{
    /// <summary>Khởi động một màn: sinh nhân vật đúng chỗ, phát nhạc, hiện tên màn.
    /// Chạy sớm nhất trong màn để lượt chơi luôn sẵn sàng trước khi HUD và các vật thể đọc nó.</summary>
    [DefaultExecutionOrder(-100)]
    public sealed class LevelController : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private PlayerCharacter playerPrefab;
        [SerializeField] private Transform defaultSpawn;
        [SerializeField] private SavePoint[] savePoints = new SavePoint[0];
        [SerializeField] private AudioClip music;
        [SerializeField] private AudioClipEventChannel musicRequested;
        [SerializeField] private StringEventChannel toastRequested;

        private void Awake()
        {
            // Chỉ xảy ra khi Play thẳng từ màn này trong Editor.
            if (!session.IsActive)
            {
                session.StartNew();
            }
        }

        private void Start()
        {
            Instantiate(playerPrefab, FindSpawnPosition(), Quaternion.identity, transform);
            musicRequested.RaiseIfSet(music);
            toastRequested.Raise(SceneNames.DisplayName(gameObject.scene.name));
        }

        private Vector3 FindSpawnPosition()
        {
            foreach (SavePoint savePoint in savePoints)
            {
                if (savePoint.Id == session.Profile.SpawnPointId)
                {
                    return savePoint.SpawnPosition;
                }
            }

            return defaultSpawn.position;
        }
    }
}
