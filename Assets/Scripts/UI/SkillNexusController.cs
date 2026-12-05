
using SkillNexus.Data;
using SkillNexus.DataStructures;
using SkillNexus.Matching;
using SkillNexus.Models;

namespace SkillNexus.UI
{
    public sealed class SkillNexusController
    {
        // Stores the available developers
        public CustomLinkedList<Developer> Developers { get; }
            = SampleData.CreateDevelopers();

        // Stores the available project tasks
        public CustomLinkedList<ProjectTask> Tasks { get; }
            = SampleData.CreateTasks();

        // Matching algorithm instance
        private readonly TaskMatcher matcher = new TaskMatcher();

        // Evaluates developers for the selected task
        public MatchEvaluation Evaluate(ProjectTask task)
        {
            return matcher.Evaluate(task, Developers);
        }
    }
}
