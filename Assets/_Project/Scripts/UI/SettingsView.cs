using DungeonAdventure.Core;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.UI
{
    /// <summary>Cài đặt âm lượng và toàn màn hình (chỉ có trên máy tính).</summary>
    public sealed class SettingsView : MonoBehaviour
    {
        [SerializeField] private GameSettings settings;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private Button closeButton;

        private void OnEnable()
        {
            musicSlider.SetValueWithoutNotify(settings.MusicVolume);
            sfxSlider.SetValueWithoutNotify(settings.SfxVolume);
            fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
            fullscreenToggle.gameObject.SetActive(!Application.isMobilePlatform);

            musicSlider.onValueChanged.AddListener(SetMusic);
            sfxSlider.onValueChanged.AddListener(SetSfx);
            fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
            closeButton.onClick.AddListener(Close);
        }

        private void OnDisable()
        {
            musicSlider.onValueChanged.RemoveListener(SetMusic);
            sfxSlider.onValueChanged.RemoveListener(SetSfx);
            fullscreenToggle.onValueChanged.RemoveListener(SetFullscreen);
            closeButton.onClick.RemoveListener(Close);
        }

        private void SetMusic(float value) => settings.MusicVolume = value;

        private void SetSfx(float value) => settings.SfxVolume = value;

        private static void SetFullscreen(bool value)
        {
            Screen.fullScreenMode = value ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        }

        private void Close()
        {
            gameObject.SetActive(false);
        }
    }
}
