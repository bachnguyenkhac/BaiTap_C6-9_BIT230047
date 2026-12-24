using DungeonAdventure.Core;
using DungeonAdventure.Items;
using DungeonAdventure.Player;
using DungeonAdventure.SaveSystem;
using DungeonAdventure.Scoring;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.UI
{
    /// <summary>Thanh máu, mana, kinh nghiệm, vàng, vật phẩm nhanh, hồi chiêu và máu Boss.</summary>
    public sealed class HudView : MonoBehaviour
    {
        [Header("Dữ liệu")]
        [SerializeField] private GameSession session;
        [SerializeField] private LeaderboardService leaderboard;
        [SerializeField] private ItemData healthPotion;
        [SerializeField] private ItemData manaPotion;
        [SerializeField] private ItemData keyItem;

        [Header("Kênh sự kiện")]
        [SerializeField] private FloatEventChannel skillUsed;
        [SerializeField] private FloatEventChannel bossHealthChanged;
        [SerializeField] private StringEventChannel promptChanged;
        [SerializeField] private GameStateEventChannel stateChanged;

        [Header("Chỉ số")]
        [SerializeField] private Image healthFill;
        [SerializeField] private TMP_Text healthLabel;
        [Header("Máu ảo")]
        [SerializeField] private GameObject shieldBar;
        [SerializeField] private Image shieldFill;
        [SerializeField] private TMP_Text shieldLabel;
        [SerializeField] private Image manaFill;
        [SerializeField] private TMP_Text manaLabel;
        [SerializeField] private Image experienceFill;
        [SerializeField] private TMP_Text levelLabel;
        [SerializeField] private TMP_Text goldLabel;
        [SerializeField] private TMP_Text keyLabel;
        [Tooltip("Kỷ lục điểm cao nhất, hiển thị dưới nút túi đồ và tạm dừng.")]
        [SerializeField] private TMP_Text highscoreLabel;

        [Header("Ô nhanh")]
        [SerializeField] private Image swordIcon;
        [Tooltip("Hình kiếm khi chưa nhặt được thanh kiếm nào.")]
        [SerializeField] private Sprite defaultSword;
        [SerializeField] private Image bowIcon;
        [SerializeField] private GameObject swordSelection;
        [SerializeField] private GameObject bowSelection;
        [SerializeField] private TMP_Text healthPotionLabel;
        [SerializeField] private TMP_Text manaPotionLabel;
        [SerializeField] private Image skillCooldownFill;

        [Header("Khác")]
        [SerializeField] private GameObject bossBar;
        [SerializeField] private Image bossFill;
        [SerializeField] private GameObject promptBox;
        [SerializeField] private TMP_Text promptLabel;

        private PlayerProfile profile;
        private string prompt = string.Empty;
        private bool isPlaying = true;
        private bool isDirty;
        private float cooldownDuration;
        private float cooldownEndsAt;

        private void OnEnable()
        {
            profile = session.Profile;
            profile.Changed += MarkDirty;
            skillUsed.Raised += StartCooldown;
            bossHealthChanged.Raised += ShowBossHealth;
            promptChanged.Raised += ShowPrompt;
            stateChanged.Raised += OnStateChanged;
            leaderboard.Changed += RefreshHighscore;
            RefreshHighscore();
            isDirty = true;
        }

        private void OnDisable()
        {
            profile.Changed -= MarkDirty;
            skillUsed.Raised -= StartCooldown;
            bossHealthChanged.Raised -= ShowBossHealth;
            promptChanged.Raised -= ShowPrompt;
            stateChanged.Raised -= OnStateChanged;
            leaderboard.Changed -= RefreshHighscore;
        }

        private void Awake()
        {
            bossBar.SetActive(false);
            if (shieldBar != null)
            {
                shieldBar.SetActive(false);
            }

            promptBox.SetActive(false);
            skillCooldownFill.fillAmount = 0f;
        }

        private void LateUpdate()
        {
            if (isDirty)
            {
                isDirty = false;
                Redraw();
            }

            if (cooldownDuration > 0f)
            {
                float remaining = Mathf.Max(0f, cooldownEndsAt - Time.time);
                skillCooldownFill.fillAmount = remaining / cooldownDuration;
                if (remaining <= 0f)
                {
                    cooldownDuration = 0f;
                }
            }
        }

        private void MarkDirty()
        {
            isDirty = true;
        }

        private void Redraw()
        {
            StatBlock stats = session.Stats;
            healthFill.fillAmount = (float)profile.Health / stats.MaxHealth;
            healthLabel.text = $"{profile.Health}/{stats.MaxHealth}";

            bool hasShield = stats.MaxShield > 0;
            if (shieldBar != null)
            {
                shieldBar.SetActive(hasShield);
                if (hasShield)
                {
                    shieldFill.fillAmount = Mathf.Clamp01((float)profile.Shield / stats.MaxShield);
                    shieldLabel.text = $"Máu ảo {profile.Shield}/{stats.MaxShield}";
                }
            }

            manaFill.fillAmount = (float)profile.Mana / stats.MaxMana;
            manaLabel.text = $"{profile.Mana}/{stats.MaxMana}";

            bool isMaxLevel = profile.Level >= session.Config.maxLevel;
            int needed = ProgressionRules.ExperienceToNext(profile.Level, session.Config);
            experienceFill.fillAmount = isMaxLevel ? 1f : (float)profile.Experience / needed;
            levelLabel.text = $"Cấp {profile.Level}";

            goldLabel.text = profile.Wallet.Gold.ToString();
            keyLabel.text = profile.Inventory.CountOf(keyItem).ToString();
            healthPotionLabel.text = profile.Inventory.CountOf(healthPotion).ToString();
            manaPotionLabel.text = profile.Inventory.CountOf(manaPotion).ToString();

            EquipmentData sword = profile.Equipment.Get(EquipmentSlotType.Weapon);
            swordIcon.sprite = sword != null ? sword.Icon : defaultSword;
            EquipmentData bow = profile.Equipment.Get(EquipmentSlotType.Ranged);
            if (bow != null)
            {
                bowIcon.sprite = bow.Icon;
            }

            swordSelection.SetActive(profile.SelectedWeapon == WeaponSlot.Melee);
            bowSelection.SetActive(profile.SelectedWeapon == WeaponSlot.Bow);
        }

        private void StartCooldown(float seconds)
        {
            cooldownDuration = seconds;
            cooldownEndsAt = Time.time + seconds;
        }

        private void RefreshHighscore()
        {
            ScoreEntry best = leaderboard.BestEntry;
            highscoreLabel.text = best == null ? "Kỷ lục: —" : $"Kỷ lục: {best.FormattedScore}";
        }

        private void ShowBossHealth(float ratio)
        {
            bossBar.SetActive(ratio >= 0f);
            bossFill.fillAmount = Mathf.Clamp01(ratio);
        }

        private void ShowPrompt(string text)
        {
            prompt = text;
            RedrawPrompt();
        }

        private void OnStateChanged(GameState state)
        {
            isPlaying = state == GameState.Playing;
            RedrawPrompt();
        }

        private void RedrawPrompt()
        {
            // Đang mở bảng thì không bấm được, để gợi ý lại chỉ gây rối.
            promptBox.SetActive(isPlaying && !string.IsNullOrEmpty(prompt));
            promptLabel.text = Application.isMobilePlatform ? prompt : $"[E] {prompt}";
        }
    }
}
