using System;
using System.IO;
using UnityEngine;

namespace DungeonAdventure.Scoring
{
    /// <summary>Đọc và ghi LeaderboardData ra file JSON, cùng cách an toàn với file lưu tiến trình.</summary>
    public sealed class LeaderboardStorage
    {
        private readonly string path;
        private readonly string temporaryPath;

        public LeaderboardStorage(string filePath)
        {
            path = filePath;
            temporaryPath = filePath + ".tmp";
        }

        public bool Exists => File.Exists(path);

        /// <summary>Ghi ra file tạm rồi mới thay file thật, để mất điện giữa chừng không làm hỏng bảng xếp hạng.</summary>
        public bool TryWrite(LeaderboardData data)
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
                Debug.LogWarning($"Không ghi được bảng xếp hạng: {exception.Message}");
                return false;
            }
        }

        public bool TryRead(out LeaderboardData data)
        {
            data = null;
            bool hasEntries = false;
            try
            {
                // Nếu bị ngắt đúng lúc đổi file, bản tạm đã ghi xong vẫn dùng được.
                string source = File.Exists(path) ? path : temporaryPath;
                if (!File.Exists(source))
                {
                    return false;
                }

                string json = File.ReadAllText(source);
                hasEntries = json.IndexOf("\"entries\"", StringComparison.Ordinal) >= 0;
                data = JsonUtility.FromJson<LeaderboardData>(json);
            }
            catch (Exception exception) when (exception is IOException || exception is ArgumentException ||
                                              exception is UnauthorizedAccessException)
            {
                Debug.LogWarning($"File bảng xếp hạng không đọc được: {exception.Message}");
                data = null;
                return false;
            }

            bool valid = data != null && data.version == LeaderboardData.CurrentVersion && data.entries != null &&
                         hasEntries;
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
