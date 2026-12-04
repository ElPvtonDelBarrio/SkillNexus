
using SkillNexus.DataStructures;
using SkillNexus.Models;

namespace SkillNexus.Data
{
    public static class SampleData
    {
        // Creates sample developers
        public static CustomLinkedList<Developer> CreateDevelopers()
        {
            var developers = new CustomLinkedList<Developer>();

            developers.Add(new Developer(
                1,
                "Developer A",
                new[] { "C#", "SQL", "Git", "API" }
            ));

            developers.Add(new Developer(
                2,
                "Developer B",
                new[] { "C#", "Git", "API", "Unity" }
            ));

            developers.Add(new Developer(
                3,
                "Developer C",
                new[] { "Git", "UI", "Python" }
            ));

            return developers;
        }

        // Creates sample project tasks
        public static CustomLinkedList<ProjectTask> CreateTasks()
        {
            var tasks = new CustomLinkedList<ProjectTask>();

            tasks.Add(new ProjectTask(
                1,
                "Login system",
                "Implement authentication logic (demo task).",
                new[] { "C#", "SQL", "Git", "API" }
            ));

            tasks.Add(new ProjectTask(
                2,
                "API integration",
                "Connect an application to an API.",
                new[] { "C#", "API" }
            ));

            tasks.Add(new ProjectTask(
                3,
                "Cloud deployment",
                "Prepare a cloud environment.",
                new[] { "AWS", "Docker", "Kubernetes", "Linux" }
            ));

            tasks.Add(new ProjectTask(
                4,
                "Unity prototype",
                "Build a basic prototype.",
                new[] { "Unity", "Shaders" }
            ));

            return tasks;
        }
    }
}
