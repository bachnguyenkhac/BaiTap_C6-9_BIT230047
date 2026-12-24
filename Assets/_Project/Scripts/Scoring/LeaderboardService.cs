using System;
using System.IO;
using DungeonAdventure.SaveSystem;
using UnityEngine;

namespace DungeonAdventure.Scoring
{
    /// <summary>
    /// Dịch vụ bảng xếp hạng dùng chung: đọc/ghi leaderboard.json trong Application.persistentDataPath
    /// và nhớ tên người chơi bằng PlayerPrefs. Là ScriptableObject gán qua Inspector như GameSession.
    /// </summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Leaderboard", fileName = "Leaderboard")]
    public sealed class LeaderboardService : ScriptableObject
    {
        public const string FileName = "leaderboard.json";
        public const string PlayerNameKey = "leaderboard.playerName";
        public const string DefaultPlayerName = "Mạo hiểm giả";
        public const int MaxNameLength = 16;

        [NonSerialized] private Leaderboard board;
        [NonSerialized] private LeaderboardStorage storage;
        [NonSerialized] private bool loaded;
        [NonSerialized] private bool hasLastResult;
        [NonSerialized] private ScorePlacement lastPlacement;
        [NonSerialized] private ScoreBreakdown lastBreakdown;

        /// <summary>Phát ra khi danh sách thành tích hoặc tên người chơi thay đổi.</summary>
        public event Action Changed;

        public string PlayerName
        {
            get => NormalizeName(PlayerPrefs.GetString(PlayerNameKey, DefaultPlayerName));
            set
            {
                string name = NormalizeName(value);
                if (name == PlayerName)
                {
                    return;
                }

                PlayerPrefs.SetString(PlayerNameKey, name);
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }

        public int Count
        {
            get
            {
                EnsureLoaded();
                return board.Count;
            }
        }

        public System.Collections.Generic.IReadOnlyList<ScoreEntry> Entries
        {
            get
            {
                EnsureLoaded();
                return board.Entries;
            }
        }

        public ScoreEntry BestEntry
        {
            get
            {
                EnsureLoaded();
                return board.Best;
            }
        }

        public int BestScore => BestEntry?.score ?? 0;

        /// <summary>Kết quả của lượt chơi vừa kết thúc (dùng cho màn hình Victory / Game Over).</summary>
        public bool HasLastResult => hasLastResult;

        public ScorePlacement LastPlacement => lastPlacement;

        /// <summary>Chi tiết điểm của lần ghi gần nhất.</summary>
        public ScoreBreakdown LastBreakdown => lastBreakdown;

        /// <summary>Nạp lại bảng xếp hạng từ đĩa; gọi đầu mỗi phiên chơi.</summary>
        public void Reload()
        {
            loaded = false;
            board = null;
            storage = null;
            hasLastResult = false;
            lastPlacement = default;
            lastBreakdown = default;
            EnsureLoaded();
        }

        /// <summary>Ghi thành tích lượt chơi hiện tại vào bảng xếp hạng và lưu xuống file.</summary>
        public ScorePlacement Record(GameSession session, bool victory)
        {
            if (session == null || !session.IsActive)
            {
                return ScorePlacement.None;
            }

            EnsureLoaded();
            ScoreBreakdown breakdown = ScoreRules.Calculate(session.Profile, victory);
            var entry = new ScoreEntry
            {
                runId = session.RunId,
                playerName = PlayerName,
                score = breakdown.Total,
                level = session.Profile.Level,
                gold = session.Profile.Wallet.Gold,
                playTime = Mathf.Max(0f, session.Profile.PlayTime),
                victory = victory,
                dateUtcTicks = DateTime.UtcNow.Ticks
            };

            ScorePlacement placement = board.Submit(entry);
            lastPlacement = placement;
            lastBreakdown = breakdown;
            hasLastResult = true;
            storage.TryWrite(board.Save());
            Changed?.Invoke();
            return placement;
        }

        /// <summary>Xóa toàn bộ bảng xếp hạng trên đĩa (dùng cho công cụ kiểm thử).</summary>
        public void DeleteAll()
        {
            EnsureLoaded();
            storage.Delete();
            board = new Leaderboard();
            hasLastResult = false;
            lastPlacement = default;
            lastBreakdown = default;
            Changed?.Invoke();
        }

        public static string NormalizeName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DefaultPlayerName;
            }

            string trimmed = value.Trim();
            return trimmed.Length > MaxNameLength ? trimmed.Substring(0, MaxNameLength) : trimmed;
        }

        private void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            loaded = true;
            board = new Leaderboard();
            storage = new LeaderboardStorage(Path.Combine(Application.persistentDataPath, FileName));
            if (storage.TryRead(out LeaderboardData data))
            {
                board.Load(data);
            }
        }
    }
}
