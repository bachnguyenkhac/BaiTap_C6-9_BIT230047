using System;
using System.IO;
using UnityEngine;

namespace DungeonAdventure.SaveSystem
{
    /// <summary>Đọc và ghi SaveData ra một file JSON.</summary>
    public sealed class JsonFileStorage
    {
        private readonly string path;
        private readonly string temporaryPath;

        public JsonFileStorage(string filePath)
        {
            path = filePath;
            temporaryPath = filePath + ".tmp";
        }

        public bool Exists => File.Exists(path);

        /// <summary>Ghi ra file tạm rồi mới thay file thật, để mất điện giữa chừng không làm hỏng bản lưu.</summary>
        public bool TryWrite(SaveData data)
        {
            try
            {
                File.WriteAllText(temporaryPath, JsonUtility.ToJson(data, true));
                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                File.Move(temporaryPath, path);
                return true;
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                Debug.LogWarning($"Không ghi được file lưu: {exception.Message}");
                return false;
            }
        }

        public bool TryRead(out SaveData data)
        {
            data = null;
            try
            {
                // Nếu bị ngắt đúng lúc đổi file, bản tạm đã ghi xong vẫn dùng được.
                string source = File.Exists(path) ? path : temporaryPath;
                if (!File.Exists(source))
                {
                    return false;
                }

                data = JsonUtility.FromJson<SaveData>(File.ReadAllText(source));
            }
            catch (Exception exception) when (exception is IOException || exception is ArgumentException ||
                                              exception is UnauthorizedAccessException)
            {
                Debug.LogWarning($"File lưu không đọc được: {exception.Message}");
                data = null;
                return false;
            }

            bool valid = data != null && data.version == SaveData.CurrentVersion &&
                         data.level >= 1 && !string.IsNullOrEmpty(data.scene);
            if (!valid)
            {
                data = null;
            }

            return valid;
        }

        public void Delete()
        {
            File.Delete(path);
            File.Delete(temporaryPath);
        }
    }
}
