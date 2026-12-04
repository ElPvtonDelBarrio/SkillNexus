
using System;
using System.Collections.Generic;

namespace SkillNexus.Models
{
    public sealed class Developer
    {
        // Properties
        public int Id { get; }
        public string Name { get; }
        public IReadOnlyList<string> Skills { get; }

        // Constructor
        public Developer(int id, string name, IEnumerable<string> skills)
        {
            Id = id;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Skills = SkillSet.Normalize(skills).AsReadOnly();
        }

        // Checks whether the developer has a specific skill
        public bool HasSkill(string skill)
        {
            if (string.IsNullOrWhiteSpace(skill))
            {
                return false;
            }

            foreach (string value in Skills)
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
