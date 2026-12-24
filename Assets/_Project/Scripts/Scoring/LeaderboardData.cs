using System;
using System.Collections.Generic;

namespace DungeonAdventure.Scoring
{
    /// <summary>Nội dung file leaderboard.json.</summary>
    [Serializable]
    public sealed class LeaderboardData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public List<ScoreEntry> entries = new List<ScoreEntry>();
    }
}
