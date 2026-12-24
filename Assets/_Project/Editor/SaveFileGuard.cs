using System.IO;
using UnityEditor;
using UnityEngine;

namespace DungeonAdventure.EditorTools
{
    /// <summary>Cất bản lưu và bảng xếp hạng của người chơi trước khi kiểm thử và trả lại sau đó.</summary>
    internal static class SaveFileGuard
    {
        public static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");
        public static string LeaderboardPath => Path.Combine(Application.persistentDataPath, "leaderboard.json");
        private static string SaveBackupPath => SavePath + ".playerbackup";
        private static string LeaderboardBackupPath => LeaderboardPath + ".playerbackup";

        /// <returns>False nếu game đang chạy: lúc đó file lưu có thể là của lượt thử khác, không được đụng vào.</returns>
        public static bool TryStash()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Dừng Play trước khi chạy kiểm thử.");
                return false;
            }

            // Lượt trước bị ngắt giữa chừng thì bản cất cũ mới là bản của người chơi, giữ nguyên bản đó.
            Stash(SavePath, SaveBackupPath);
            Stash(LeaderboardPath, LeaderboardBackupPath);
            return true;
        }

        public static void Restore()
        {
            RestoreFile(SavePath, SaveBackupPath);
            RestoreFile(LeaderboardPath, LeaderboardBackupPath);
        }

        public static void DeleteAll()
        {
            File.Delete(SavePath);
            File.Delete(SaveBackupPath);
            File.Delete(LeaderboardPath);
            File.Delete(LeaderboardBackupPath);
        }

        private static void Stash(string path, string backupPath)
        {
            if (File.Exists(path) && !File.Exists(backupPath))
            {
                File.Copy(path, backupPath);
            }

            File.Delete(path);
        }

        private static void RestoreFile(string path, string backupPath)
        {
            File.Delete(path);
            if (File.Exists(backupPath))
            {
                File.Move(backupPath, path);
            }
        }
    }
}
