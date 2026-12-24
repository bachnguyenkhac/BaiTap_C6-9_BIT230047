using System;
using System.Collections.Generic;

namespace DungeonAdventure.Scoring
{
    /// <summary>
    /// Bảng xếp hạng cục bộ: giữ tối đa 10 thành tích, điểm cao đứng trước.
    /// Hòa điểm thì ưu tiên lượt phá đảo, rồi thời gian ngắn hơn, rồi lượt lập sớm hơn.
    /// Mỗi lượt chơi (runId) chỉ chiếm một dòng và giữ thành tích tốt nhất của lượt đó.
    /// Lớp C# thuần, không phụ thuộc Unity để test trực tiếp.
    /// </summary>
    public sealed class Leaderboard
    {
        public const int Capacity = 10;

        private readonly List<ScoreEntry> entries = new List<ScoreEntry>();

        public IReadOnlyList<ScoreEntry> Entries => entries;
        public int Count => entries.Count;
        public ScoreEntry Best => entries.Count > 0 ? entries[0] : null;
        public int BestScore => entries.Count > 0 ? entries[0].score : 0;

        /// <summary>Nạp dữ liệu đã đọc từ file, bỏ dòng lỗi và cắt còn tối đa Capacity dòng.</summary>
        public void Load(LeaderboardData data)
        {
            entries.Clear();
            if (data?.entries == null)
            {
                return;
            }

            foreach (ScoreEntry entry in data.entries)
            {
                if (entry == null || string.IsNullOrEmpty(entry.runId))
                {
                    continue;
                }

                int index = entries.FindIndex(candidate => candidate.runId == entry.runId);
                if (index < 0)
                {
                    entries.Add(entry);
                }
                else if (Compare(entry, entries[index]) < 0)
                {
                    entries[index] = entry;
                }
            }

            entries.Sort(Compare);
            Trim();
        }

        public LeaderboardData Save()
        {
            return new LeaderboardData { entries = new List<ScoreEntry>(entries) };
        }

        /// <summary>Hạng hiện tại của một lượt chơi (1-based), 0 nếu không có trên bảng.</summary>
        public int RankOf(string runId)
        {
            if (string.IsNullOrEmpty(runId))
            {
                return 0;
            }

            int index = entries.FindIndex(entry => entry.runId == runId);
            return index < 0 ? 0 : index + 1;
        }

        /// <summary>Ghi một thành tích; nếu lượt đã có dòng tốt hơn thì giữ dòng cũ.</summary>
        public ScorePlacement Submit(ScoreEntry entry)
        {
            if (entry == null)
            {
                throw new ArgumentNullException(nameof(entry));
            }

            if (string.IsNullOrEmpty(entry.runId))
            {
                throw new ArgumentException("Thành tích phải có mã lượt chơi.", nameof(entry));
            }

            int previousBest = BestScore;
            int index = entries.FindIndex(candidate => candidate.runId == entry.runId);
            ScoreEntry kept = entry;
            if (index >= 0)
            {
                // Chơi lại từ bản lưu vẫn là cùng một lượt: chỉ thay khi lần này xếp hạng tốt hơn.
                if (Compare(entry, entries[index]) < 0)
                {
                    entries[index] = entry;
                }
                else
                {
                    kept = entries[index];
                }
            }
            else
            {
                entries.Add(entry);
            }

            entries.Sort(Compare);
            Trim();

            int rank = RankOf(entry.runId);
            bool isNewRecord = rank == 1 && kept.score > previousBest;
            return new ScorePlacement(rank, isNewRecord, kept);
        }

        /// <summary>Thứ tự xếp hạng: điểm giảm dần, rồi đến phá đảo, thời gian ngắn, ngày sớm, mã lượt.</summary>
        public static int Compare(ScoreEntry a, ScoreEntry b)
        {
            if (ReferenceEquals(a, b))
            {
                return 0;
            }

            if (a == null)
            {
                return 1;
            }

            if (b == null)
            {
                return -1;
            }

            int result = b.score.CompareTo(a.score);
            if (result != 0)
            {
                return result;
            }

            result = b.victory.CompareTo(a.victory);
            if (result != 0)
            {
                return result;
            }

            result = a.playTime.CompareTo(b.playTime);
            if (result != 0)
            {
                return result;
            }

            result = a.dateUtcTicks.CompareTo(b.dateUtcTicks);
            if (result != 0)
            {
                return result;
            }

            return string.CompareOrdinal(a.runId, b.runId);
        }

        private void Trim()
        {
            if (entries.Count > Capacity)
            {
                entries.RemoveRange(Capacity, entries.Count - Capacity);
            }
        }
    }
}
