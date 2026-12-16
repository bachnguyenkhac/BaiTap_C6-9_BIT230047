using System;

namespace DungeonAdventure.Core
{
    /// <summary>Tên các Scene, gom một chỗ để không viết chuỗi rải rác trong code.</summary>
    public static class SceneNames
    {
        public const string Bootstrap = "Bootstrap";
        public const string MainMenu = "MainMenu";
        public const string Dungeon01 = "Dungeon_01";
        public const string Dungeon02 = "Dungeon_02";
        public const string DungeonBoss = "Dungeon_Boss";

        /// <summary>Các Scene được nạp chồng lên Bootstrap và thay nhau.</summary>
        public static readonly string[] ContentScenes = { MainMenu, Dungeon01, Dungeon02, DungeonBoss };

        public static bool IsContentScene(string sceneName)
        {
            return Array.IndexOf(ContentScenes, sceneName) >= 0;
        }

        public static string DisplayName(string sceneName)
        {
            switch (sceneName)
            {
                case Dungeon01: return "Tầng 1: Lối vào hầm ngục";
                case Dungeon02: return "Tầng 2: Hành lang cạm bẫy";
                case DungeonBoss: return "Tầng 3: Sảnh Chúa Ngục";
                default: return sceneName;
            }
        }
    }
}
