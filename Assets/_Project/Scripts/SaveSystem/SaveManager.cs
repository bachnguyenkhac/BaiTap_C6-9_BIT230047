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
            saveRequested.Raised += Save;
        }

        private void OnDisable()
        {
            saveRequested.Raised -= Save;
        }

        public void Save()
        {
            if (!session.IsActive)
            {
                return;
            }

            if (storage.TryWrite(session.Capture()))
            {
                session.HasSave = true;
            }
            else
            {
                toastRequested.Raise("Không lưu được game");
            }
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
