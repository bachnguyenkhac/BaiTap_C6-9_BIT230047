namespace DungeonAdventure.Scoring
{
    /// <summary>Kết quả ghi một lượt chơi vào bảng xếp hạng.</summary>
    public readonly struct ScorePlacement
    {
        public static readonly ScorePlacement None = new ScorePlacement(0, false, null);

        public ScorePlacement(int rank, bool isNewRecord, ScoreEntry entry)
        {
            Rank = rank;
            IsNewRecord = isNewRecord;
            Entry = entry;
        }

        /// <summary>Hạng 1-based trên bảng xếp hạng; 0 nghĩa là không lọt vào bảng.</summary>
        public int Rank { get; }

        /// <summary>True nếu lượt này vừa lập kỷ lục mới (đứng đầu bảng với điểm cao hơn kỷ lục cũ).</summary>
        public bool IsNewRecord { get; }

        /// <summary>Dòng đang nằm trên bảng của lượt chơi này (có thể là thành tích cũ nếu lần này tệ hơn).</summary>
        public ScoreEntry Entry { get; }

        public bool OnBoard => Rank > 0;
    }
}
