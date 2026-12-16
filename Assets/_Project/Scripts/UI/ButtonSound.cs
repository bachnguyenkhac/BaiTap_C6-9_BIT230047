using DungeonAdventure.Core;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.UI
{
    /// <summary>Phát tiếng bấm cho một Button.</summary>
    [RequireComponent(typeof(Button))]
    public sealed class ButtonSound : MonoBehaviour
    {
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip clickClip;

        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            button.onClick.AddListener(Play);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(Play);
        }

        private void Play()
        {
            sfxRequested.RaiseIfSet(clickClip);
        }
    }
}
