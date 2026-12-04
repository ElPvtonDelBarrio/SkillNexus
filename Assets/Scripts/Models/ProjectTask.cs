
using System;
using System.Collections.Generic;

namespace SkillNexus.Models
{
    public sealed class ProjectTask
    {
        // Properties
        public int Id { get; }
        public string Title { get; }
        public string Description { get; }
        public IReadOnlyList<string> RequiredSkills { get; }

        // Constructor
        public ProjectTask(
            int id,
            string title,
            string description,
            IEnumerable<string> requiredSkills)
        {
            Id = id;
            Title = title ?? throw new ArgumentNullException(nameof(title));
            Description = description ?? string.Empty;
            RequiredSkills = SkillSet.Normalize(requiredSkills).AsReadOnly();
        }

        // Checks whether the task requires a specific skill
        public bool RequiresSkill(string skill)
        {
            if (string.IsNullOrWhiteSpace(skill))
            {
                return false;
            }

            foreach (string value in RequiredSkills)
            {
                if (string.Equals(
                    value,
                    skill.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
