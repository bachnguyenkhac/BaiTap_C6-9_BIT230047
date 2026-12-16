using System;
using UnityEngine;

namespace DungeonAdventure.Core
{
    /// <summary>Cài đặt của người chơi, ghi nhớ bằng PlayerPrefs (tách khỏi file lưu tiến trình).</summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Game Settings", fileName = "GameSettings")]
    public sealed class GameSettings : ScriptableObject
    {
        private const string MusicKey = "audio.music";
        private const string SfxKey = "audio.sfx";

        [SerializeField, Range(0f, 1f)] private float defaultMusicVolume = 0.6f;
        [SerializeField, Range(0f, 1f)] private float defaultSfxVolume = 0.8f;

        public event Action Changed;

        public float MusicVolume
        {
            get => PlayerPrefs.GetFloat(MusicKey, defaultMusicVolume);
            set => SetVolume(MusicKey, value);
        }

        public float SfxVolume
        {
            get => PlayerPrefs.GetFloat(SfxKey, defaultSfxVolume);
            set => SetVolume(SfxKey, value);
        }

        private void SetVolume(string key, float value)
        {
            PlayerPrefs.SetFloat(key, Mathf.Clamp01(value));
            Changed?.Invoke();
        }
    }
}
