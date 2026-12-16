using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Managers
{
    /// <summary>Nghe yêu cầu phát nhạc và hiệu ứng, áp dụng âm lượng trong cài đặt.</summary>
    public sealed class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private GameSettings settings;
        [SerializeField] private AudioClipEventChannel musicRequested;
        [SerializeField] private AudioClipEventChannel sfxRequested;

        private void Awake()
        {
            musicSource.loop = true;
            ApplyVolumes();
        }

        private void OnEnable()
        {
            musicRequested.Raised += PlayMusic;
            sfxRequested.Raised += PlaySfx;
            settings.Changed += ApplyVolumes;
        }

        private void OnDisable()
        {
            musicRequested.Raised -= PlayMusic;
            sfxRequested.Raised -= PlaySfx;
            settings.Changed -= ApplyVolumes;
        }

        private void PlayMusic(AudioClip clip)
        {
            if (musicSource.clip == clip && musicSource.isPlaying)
            {
                return;
            }

            musicSource.clip = clip;
            musicSource.Play();
        }

        private void PlaySfx(AudioClip clip)
        {
            sfxSource.PlayOneShot(clip);
        }

        private void ApplyVolumes()
        {
            musicSource.volume = settings.MusicVolume;
            sfxSource.volume = settings.SfxVolume;
        }
    }
}
