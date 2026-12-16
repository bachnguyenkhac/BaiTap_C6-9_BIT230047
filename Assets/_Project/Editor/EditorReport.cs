using System;
using System.IO;
using UnityEngine;

namespace DungeonAdventure.EditorTools
{
    /// <summary>Ghi kết quả của các công cụ Editor vào thư mục Logs của project (không đưa lên Git).</summary>
    internal static class EditorReport
    {
        public static string FolderPath
        {
            get
            {
                string folder = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Logs", "DungeonAdventure");
                Directory.CreateDirectory(folder);
                return folder;
            }
        }

        public static void Begin(string reportName)
        {
            File.WriteAllText(PathOf(reportName), $"{reportName} {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n");
        }

        public static void Line(string reportName, string message)
        {
            File.AppendAllText(PathOf(reportName), message + "\n");
        }

        private static string PathOf(string reportName)
        {
            return Path.Combine(FolderPath, reportName + ".txt");
        }
    }
}
