using System;

namespace DungeonAdventure.Scoring
{
    /// <summary>Một thành tích trên bảng xếp hạng. Chỉ dùng kiểu đơn giản để JsonUtility đọc ghi được.</summary>
    [Serializable]
    public sealed class ScoreEntry
    {
        /// <summary>Mã lượt chơi (GameSession.RunId); mỗi lượt chỉ có một dòng, lần sau tốt hơn sẽ thay dòng cũ.</summary>
        public string runId = string.Empty;
        public string playerName = string.Empty;
        public int score;
        public int level;
        public int gold;
        public float playTime;
        public bool victory;
        public long dateUtcTicks;

        public string FormattedTime => ScoreRules.FormatTime(playTime);

        public string FormattedScore => ScoreRules.Format(score);

        /// <summary>Ngày lập thành tích theo giờ máy, ví dụ "24/12/2026 10:50".</summary>
        public string FormattedDate
        {
            get
            {
                try
                {
                    return new DateTime(dateUtcTicks, DateTimeKind.Utc).ToLocalTime().ToString("dd/MM/yyyy HH:mm");
                }
                catch (ArgumentOutOfRangeException)
                {
                    return string.Empty;
                }
            }
        }

        /// <summary>Ngày ngắn gọn cho bảng xếp hạng, ví dụ "24/12/26 10:50".</summary>
        public string FormattedShortDate
        {
            get
            {
                try
                {
                    return new DateTime(dateUtcTicks, DateTimeKind.Utc).ToLocalTime().ToString("dd/MM/yy HH:mm");
                }
                catch (ArgumentOutOfRangeException)
                {
                    return string.Empty;
                }
            }
        }
    }
}
