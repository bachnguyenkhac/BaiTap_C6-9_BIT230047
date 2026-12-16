using DungeonAdventure.SaveSystem;
using TMPro;
using UnityEngine;

namespace DungeonAdventure.UI
{
    /// <summary>Màn hình chiến thắng kèm thống kê lượt chơi.</summary>
    public sealed class VictoryView : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private TMP_Text summaryLabel;

        private void OnEnable()
        {
            int seconds = Mathf.FloorToInt(session.Profile.PlayTime);
            summaryLabel.text = $"Thời gian  {seconds / 60:00}:{seconds % 60:00}\n" +
                                $"Cấp độ  {session.Profile.Level}\n" +
                                $"Vàng  {session.Profile.Wallet.Gold}";
        }
    }
}
