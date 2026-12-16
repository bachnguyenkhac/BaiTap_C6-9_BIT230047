using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Items
{
    /// <summary>Bàn thờ mở bảng nâng cấp bằng vàng.</summary>
    public sealed class UpgradeAltar : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameEventChannel upgradeRequested;

        public string Prompt => "Nâng cấp";
        public bool CanInteract => true;

        public void Interact()
        {
            upgradeRequested.Raise();
        }
    }
}
