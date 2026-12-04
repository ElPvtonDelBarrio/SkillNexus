
using System.Collections.Generic;

namespace SkillNexus.Models
{
    public sealed class MatchResult
    {
        // Properties
        public Developer Developer { get; }
        public IReadOnlyList<string> MatchedSkills { get; }
        public int RequiredCount { get; }

        // Calculates the compatibility percentage
        public double Score => RequiredCount == 0
            ? 0
            : 100.0 * MatchedSkills.Count / RequiredCount;

        // Checks whether the developer meets the minimum threshold
        public bool IsSuitable => RequiredCount > 0
            && 2L * MatchedSkills.Count >= RequiredCount;

        // Constructor
        internal MatchResult(
            Developer developer,
            List<string> matchedSkills,
            int requiredCount)
        {
            Developer = developer;
            MatchedSkills = matchedSkills.AsReadOnly();
            RequiredCount = requiredCount;
        }
    }
}
