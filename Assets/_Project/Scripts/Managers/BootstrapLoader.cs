#if UNITY_EDITOR
using DungeonAdventure.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DungeonAdventure.Managers
{
    /// <summary>
    /// Chỉ dùng trong Editor: khi bấm Play thẳng từ MainMenu hoặc một màn chơi, tự nạp thêm Bootstrap
    /// để các Manager luôn có mặt. Bản build luôn bắt đầu từ Bootstrap nên không cần lớp này.
    /// </summary>
    internal static class BootstrapLoader
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootstrapLoaded()
        {
            if (!SceneNames.IsContentScene(SceneManager.GetActiveScene().name))
            {
                return;
            }

            if (!SceneManager.GetSceneByName(SceneNames.Bootstrap).isLoaded)
            {
                SceneManager.LoadScene(SceneNames.Bootstrap, LoadSceneMode.Additive);
            }
        }
    }
}
#endif
