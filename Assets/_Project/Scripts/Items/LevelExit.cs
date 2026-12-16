using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Items
{
    /// <summary>Cầu thang sang màn kế tiếp.</summary>
    public sealed class LevelExit : MonoBehaviour
    {
        [SerializeField] private StringEventChannel levelRequested;
        [SerializeField] private string nextScene;

        private bool used;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!used && other.CompareTag("Player"))
            {
                used = true;
                levelRequested.Raise(nextScene);
            }
        }
    }
}
