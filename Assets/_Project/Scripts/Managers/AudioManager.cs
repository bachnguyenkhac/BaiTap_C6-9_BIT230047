using UnityEngine;

namespace DungeonAdventure.Managers
{
    /// <summary>Phát nhạc nền và hiệu ứng, đồng thời ghi nhớ âm lượng người chơi đã chọn.</summary>
    public sealed class AudioManager : MonoBehaviour
    {
        private const string MusicVolumeKey = "audio.music";
        private const string SfxVolumeKey = "audio.sfx";

        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField, Range(0f, 1f)] private float defaultVolume = 0.8f;

        public float MusicVolume => musicSource.volume;
        public float SfxVolume => sfxSource.volume;

        private void Awake()
        {
            if (musicSource == null || sfxSource == null)
            {
                Debug.LogError("AudioManager còn thiếu AudioSource.", this);
                enabled = false;
                return;
            }

            musicSource.loop = true;
            musicSource.volume = PlayerPrefs.GetFloat(MusicVolumeKey, defaultVolume);
            sfxSource.volume = PlayerPrefs.GetFloat(SfxVolumeKey, defaultVolume);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || (musicSource.clip == clip && musicSource.isPlaying))
            {
                return;
            }

            musicSource.clip = clip;
            musicSource.Play();
        }

        public void PlaySfx(AudioClip clip)
        {
            if (clip != null)
            {
                sfxSource.PlayOneShot(clip);
            }
        }

        public void SetMusicVolume(float value)
        {
            musicSource.volume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(MusicVolumeKey, musicSource.volume);
        }

        public void SetSfxVolume(float value)
        {
            sfxSource.volume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(SfxVolumeKey, sfxSource.volume);
        }
    }
}
