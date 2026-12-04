
using System;
using System.Collections.Generic;
using SkillNexus.DataStructures;
using SkillNexus.Models;

namespace SkillNexus.Matching
{
    // Possible recommendation states
    public enum RecommendationStatus
    {
        Recommended,
        Tie,
        BelowThreshold,
        NoDevelopers,
        NoRequiredSkills
    }

    // Stores the complete evaluation results
    public sealed class MatchEvaluation
    {
        public CustomLinkedList<MatchResult> Results { get; }
        public MatchResult Recommended { get; }
        public RecommendationStatus Status { get; }

        internal MatchEvaluation(
            CustomLinkedList<MatchResult> results,
            MatchResult recommended,
            RecommendationStatus status)
        {
            Results = results;
            Recommended = recommended;
            Status = status;
        }
    }

    // Main matching algorithm
    public sealed class TaskMatcher
    {
        // Calculates compatibility for a single developer
        public MatchResult CalculateMatch(
            ProjectTask task,
            Developer developer)
        {
            if (task == null)
            {
                throw new ArgumentNullException(nameof(task));
            }

            if (developer == null)
            {
                throw new ArgumentNullException(nameof(developer));
            }

            var matched = new List<string>();

            foreach (string skill in task.RequiredSkills)
            {
                if (developer.HasSkill(skill))
                {
                    matched.Add(skill);
                }
            }

            return new MatchResult(
                developer,
                matched,
                task.RequiredSkills.Count);
        }

        // Evaluates all developers and selects a recommendation
        public MatchEvaluation Evaluate(
            ProjectTask task,
            CustomLinkedList<Developer> developers)
        {
            if (task == null)
            {
                throw new ArgumentNullException(nameof(task));
            }

            if (developers == null)
            {
                throw new ArgumentNullException(nameof(developers));
            }

            var results = new CustomLinkedList<MatchResult>();

            MatchResult best = null;
            int topCount = 0;

            developers.Traverse(developer =>
            {
                MatchResult result = CalculateMatch(task, developer);

                results.Add(result);

                // Compare the number of matching skills
                if (best == null ||
                    result.MatchedSkills.Count > best.MatchedSkills.Count)
                {
                    best = result;
                    topCount = 1;
                }
                else if (
                    result.MatchedSkills.Count == best.MatchedSkills.Count)
                {
                    topCount++;
                }
            });

            // Check whether the task has required skills
            if (task.RequiredSkills.Count == 0)
            {
                return new MatchEvaluation(
                    results,
                    null,
                    RecommendationStatus.NoRequiredSkills);
            }

            // Check whether developers are available
            if (best == null)
            {
                return new MatchEvaluation(
                    results,
                    null,
                    RecommendationStatus.NoDevelopers);
            }

            // Check the minimum compatibility threshold
            if (!best.IsSuitable)
            {
                return new MatchEvaluation(
                    results,
                    null,
                    RecommendationStatus.BelowThreshold);
            }

            // Check whether multiple developers share the highest score
            if (topCount > 1)
            {
                return new MatchEvaluation(
                    results,
                    null,
                    RecommendationStatus.Tie);
            }

            // Return the best suitable developer
            return new MatchEvaluation(
                results,
                best,
                RecommendationStatus.Recommended);
        }
    }
}
