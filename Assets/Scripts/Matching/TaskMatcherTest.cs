
using System;
using SkillNexus.Data;
using SkillNexus.DataStructures;
using SkillNexus.Models;
using UnityEngine;

namespace SkillNexus.Matching
{
    public static class TaskMatcherTest
    {
        // Checks whether a test condition is satisfied
        private static void Check(bool condition, string name)
        {
            if (!condition)
            {
                throw new InvalidOperationException("Failed: " + name);
            }

            Debug.Log("PASS: " + name);
        }

        // Executes all matching tests
        public static bool Run()
        {
            try
            {
                var matcher = new TaskMatcher();
                var developers = SampleData.CreateDevelopers();
                var tasks = SampleData.CreateTasks();

                int index = 0;

                tasks.Traverse(task =>
                {
                    var evaluation = matcher.Evaluate(task, developers);

                    Check(
                        evaluation.Results.Count == 3,
                        task.Title + ": all scores");

                    switch (index++)
                    {
                        // Test 1: Unique recommended developer
                        case 0:
                            Check(
                                evaluation.Recommended != null &&
                                evaluation.Recommended.Developer.Id == 1 &&
                                evaluation.Recommended.Score == 100,
                                "Unique winner at 100%");

                            double[] expected = { 100, 75, 25 };
                            int i = 0;

                            evaluation.Results.Traverse(r =>
                                Check(
                                    r.Score == expected[i++],
                                    "Login score " + r.Developer.Name));

                            break;

                        // Test 2: Tie between developers
                        case 1:
                            Check(
                                evaluation.Status == RecommendationStatus.Tie &&
                                evaluation.Recommended == null,
                                "Tie at maximum");

                            break;

                        // Test 3: No suitable developer
                        case 2:
                            Check(
                                evaluation.Status == RecommendationStatus.BelowThreshold &&
                                evaluation.Recommended == null,
                                "No suitable candidate");

                            break;

                        // Test 4: Exactly 50% compatibility
                        case 3:
                            Check(
                                evaluation.Recommended != null &&
                                evaluation.Recommended.Developer.Id == 2 &&
                                evaluation.Recommended.Score == 50,
                                "Exactly 50% is suitable");

                            break;
                    }
                });

                // Test 5: Task without required skills
                var emptyTask = new ProjectTask(5, "Empty", "", null);

                Check(
                    matcher.Evaluate(emptyTask, developers).Status ==
                    RecommendationStatus.NoRequiredSkills,
                    "No required skills");

                var taskWithSkills = new ProjectTask(
                    6,
                    "Test",
                    "",
                    new[] { " C# ", "c#", "Git" });

                // Test 6: Empty developer list
                Check(
                    matcher.Evaluate(
                        taskWithSkills,
                        new CustomLinkedList<Developer>()).Status ==
                    RecommendationStatus.NoDevelopers,
                    "No developers");

                // Test 7: Developer without skills
                Check(
                    matcher.CalculateMatch(
                        taskWithSkills,
                        new Developer(4, "Empty", null)).Score == 0,
                    "No developer skills");

                // Test 8: Skill normalization
                Check(
                    matcher.CalculateMatch(
                        taskWithSkills,
                        new Developer(
                            5,
                            "Normalized",
                            new[] { "c#", "GIT" })).Score == 100,
                    "Case, whitespace and duplicates");

                // Test 9: Null-safe linked list
                var list = new CustomLinkedList<string>();

                list.Add(null);

                Check(
                    list.Find(null) &&
                    list.Remove(null) &&
                    list.IsEmpty(),
                    "Null-safe linked list");

                Debug.Log("SkillNexus: all matching checks passed.");

                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
                return false;
            }
        }
    }
}
