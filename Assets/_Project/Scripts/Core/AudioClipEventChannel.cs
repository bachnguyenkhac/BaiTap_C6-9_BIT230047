using UnityEngine;

namespace DungeonAdventure.Core
{
    /// <summary>Kênh yêu cầu phát âm thanh. Gameplay phát, AudioManager nghe.</summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Events/Audio Clip Event", fileName = "AudioClipEvent")]
    public sealed class AudioClipEventChannel : EventChannel<AudioClip>
    {
        /// <summary>Bỏ qua nếu clip rỗng, để Prefab chưa gắn âm thanh vẫn chạy được.</summary>
        public void RaiseIfSet(AudioClip clip)
        {
            if (clip != null)
            {
                Raise(clip);
            }
        }
    }
}
