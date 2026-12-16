using System;
using System.Collections;
using DungeonAdventure.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DungeonAdventure.Managers
{
    /// <summary>Nạp chồng các Scene nội dung lên Bootstrap, mỗi lúc chỉ có một Scene nội dung.</summary>
    public sealed class SceneLoader : MonoBehaviour
    {
        private const float FadeSeconds = 0.2f;

        [Tooltip("Màn đen che lúc chuyển Scene.")]
        [SerializeField] private CanvasGroup fader;

        public bool IsLoading { get; private set; }

        /// <summary>Tên Scene nội dung đang mở, hoặc null nếu chưa có.</summary>
        public string CurrentScene { get; private set; }

        /// <summary>
        /// Nhận lại Scene nội dung đã mở sẵn. Dùng khi bấm Play trực tiếp từ một màn trong Editor.
        /// </summary>
        public bool TryAdoptOpenScene()
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded && SceneNames.IsContentScene(scene.name))
                {
                    CurrentScene = scene.name;
                    SceneManager.SetActiveScene(scene);
                    fader.gameObject.SetActive(false);
                    return true;
                }
            }

            return false;
        }

        public void Load(string sceneName, Action onLoaded = null)
        {
            if (IsLoading)
            {
                Debug.LogWarning($"Đang chuyển Scene, bỏ qua yêu cầu mở '{sceneName}'.", this);
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"Scene '{sceneName}' chưa có trong Build Profiles.", this);
                return;
            }

            StartCoroutine(LoadRoutine(sceneName, onLoaded));
        }

        private IEnumerator LoadRoutine(string sceneName, Action onLoaded)
        {
            IsLoading = true;
            yield return Fade(1f);

            if (!string.IsNullOrEmpty(CurrentScene))
            {
                // Đưa Bootstrap lên làm Scene chính trước khi gỡ Scene cũ.
                SceneManager.SetActiveScene(gameObject.scene);
                yield return SceneManager.UnloadSceneAsync(CurrentScene);
                CurrentScene = null;
            }

            AsyncOperation loading = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            loading.completed += _ => SceneManager.SetActiveScene(SceneManager.GetSceneByName(sceneName));
            yield return loading;

            CurrentScene = sceneName;
            IsLoading = false;
            onLoaded?.Invoke();
            yield return Fade(0f);
        }

        private IEnumerator Fade(float target)
        {
            fader.gameObject.SetActive(true);
            while (!Mathf.Approximately(fader.alpha, target))
            {
                fader.alpha = Mathf.MoveTowards(fader.alpha, target, Time.unscaledDeltaTime / FadeSeconds);
                yield return null;
            }

            fader.gameObject.SetActive(target > 0f);
        }
    }
}
