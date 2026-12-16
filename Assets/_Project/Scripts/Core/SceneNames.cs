using System;

namespace DungeonAdventure.Core
{
    /// <summary>Tên các Scene, gom một chỗ để không viết chuỗi rải rác trong code.</summary>
    public static class SceneNames
    {
        public const string Bootstrap = "Bootstrap";
        public const string MainMenu = "MainMenu";
        public const string Dungeon01 = "Dungeon_01";

        /// <summary>Các Scene được nạp chồng lên Bootstrap và thay nhau.</summary>
        public static readonly string[] ContentScenes = { MainMenu, Dungeon01 };

        public static bool IsContentScene(string sceneName)
        {
            return Array.IndexOf(ContentScenes, sceneName) >= 0;
        }
    }
}
