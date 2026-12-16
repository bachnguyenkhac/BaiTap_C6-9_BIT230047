using System.IO;
using UnityEditor;
using UnityEngine;

namespace DungeonAdventure.EditorTools
{
    /// <summary>Cất bản lưu của người chơi trước khi kiểm thử và trả lại sau đó.</summary>
    internal static class SaveFileGuard
    {
        public static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");
        private static string BackupPath => SavePath + ".playerbackup";

        /// <returns>False nếu game đang chạy: lúc đó file lưu có thể là của lượt thử khác, không được đụng vào.</returns>
        public static bool TryStash()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Dừng Play trước khi chạy kiểm thử.");
                return false;
            }

            // Lượt trước bị ngắt giữa chừng thì bản cất cũ mới là bản của người chơi, giữ nguyên bản đó.
            if (File.Exists(SavePath) && !File.Exists(BackupPath))
            {
                File.Copy(SavePath, BackupPath);
            }

            File.Delete(SavePath);
            return true;
        }

        public static void Restore()
        {
            File.Delete(SavePath);
            if (File.Exists(BackupPath))
            {
                File.Move(BackupPath, SavePath);
            }
        }

        public static void DeleteAll()
        {
            File.Delete(SavePath);
            File.Delete(BackupPath);
        }
    }
}
