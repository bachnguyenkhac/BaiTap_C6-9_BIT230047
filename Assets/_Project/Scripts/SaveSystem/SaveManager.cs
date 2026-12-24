using System.IO;
using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.SaveSystem
{
    /// <summary>Lưu và tải lượt chơi. Sống trong Bootstrap, nhận yêu cầu lưu qua kênh sự kiện.</summary>
    public sealed class SaveManager : MonoBehaviour
    {
        private const string FileName = "save.json";

        [SerializeField] private GameSession session;
        [SerializeField] private GameEventChannel saveRequested;
        [SerializeField] private StringEventChannel toastRequested;

        private JsonFileStorage storage;

        private void Awake()
        {
            storage = new JsonFileStorage(Path.Combine(Application.persistentDataPath, FileName));
            session.HasSave = storage.TryRead(out _);
        }

        private void OnEnable()
        {
            saveRequested.Raised += SaveAndNotify;
        }

        private void OnDisable()
        {
            saveRequested.Raised -= SaveAndNotify;
        }

        private void SaveAndNotify()
        {
            if (Save())
            {
                toastRequested.Raise("Đã lưu game");
            }
        }

        /// <summary>Lưu im lặng, chỉ báo khi thất bại.</summary>
        public bool Save()
        {
            if (!session.IsActive)
            {
                return false;
            }

            if (storage.TryWrite(session.Capture()))
            {
                session.HasSave = true;
                return true;
            }

            toastRequested.Raise("Không lưu được game");
            return false;
        }

        public bool TryLoad()
        {
            if (!storage.TryRead(out SaveData data))
            {
                session.HasSave = false;
                return false;
            }

            session.Restore(data);
            return true;
        }

        public void DeleteSave()
        {
            storage.Delete();
            session.HasSave = false;
        }
    }
}
