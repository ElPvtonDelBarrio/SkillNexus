
using System;
using System.Collections.Generic;

namespace SkillNexus.Models
{
    internal static class SkillSet
    {
        // Normalizes skills by removing invalid and duplicate values
        public static List<string> Normalize(IEnumerable<string> values)
        {
            var result = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (values == null)
            {
                return result;
            }

            foreach (string value in values)
            {
                if (!string.IsNullOrWhiteSpace(value) && seen.Add(value.Trim()))
                {
                    result.Add(value.Trim());
                }
            }

            return result;
        }
    }
}
