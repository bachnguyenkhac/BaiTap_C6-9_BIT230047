using DungeonAdventure.Core;
using DungeonAdventure.Player;
using DungeonAdventure.SaveSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.UI
{
    /// <summary>Bảng nâng cấp ở bàn thờ: đổi vàng lấy chỉ số.</summary>
    public sealed class UpgradeView : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private Button healthButton;
        [SerializeField] private Button attackButton;
        [SerializeField] private Button defenseButton;
        [SerializeField] private TMP_Text costLabel;
        [SerializeField] private TMP_Text statsLabel;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip buyClip;

        private void OnEnable()
        {
            healthButton.onClick.AddListener(BuyHealth);
            attackButton.onClick.AddListener(BuyAttack);
            defenseButton.onClick.AddListener(BuyDefense);
            Redraw();
        }

        private void OnDisable()
        {
            healthButton.onClick.RemoveListener(BuyHealth);
            attackButton.onClick.RemoveListener(BuyAttack);
            defenseButton.onClick.RemoveListener(BuyDefense);
        }

        private void BuyHealth() => Buy(UpgradeType.Health);

        private void BuyAttack() => Buy(UpgradeType.Attack);

        private void BuyDefense() => Buy(UpgradeType.Defense);

        private void Buy(UpgradeType type)
        {
            if (session.Profile.TryBuyUpgrade(type, session.Config))
            {
                sfxRequested.RaiseIfSet(buyClip);
            }

            Redraw();
        }

        private void Redraw()
        {
            int cost = ProgressionRules.UpgradeCost(session.Profile.TotalUpgrades, session.Config);
            int gold = session.Profile.Wallet.Gold;
            costLabel.text = $"Giá: {cost} vàng   Đang có: {gold} vàng";

            StatBlock stats = session.Stats;
            statsLabel.text = $"Máu {stats.MaxHealth}   Tấn công {stats.Attack}   Phòng thủ {stats.Defense}" +
                              (stats.MaxShield > 0 ? $"   Máu ảo {stats.MaxShield}" : string.Empty);

            bool affordable = gold >= cost;
            healthButton.interactable = affordable;
            attackButton.interactable = affordable;
            defenseButton.interactable = affordable;
        }
    }
}
