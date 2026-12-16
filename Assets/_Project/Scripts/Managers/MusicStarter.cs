using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Managers
{
    /// <summary>Phát nhạc nền cho Scene không có LevelController, ví dụ MainMenu.</summary>
    public sealed class MusicStarter : MonoBehaviour
    {
        [SerializeField] private AudioClip music;
        [SerializeField] private AudioClipEventChannel musicRequested;

        private void Start()
        {
            musicRequested.RaiseIfSet(music);
        }
    }
}
