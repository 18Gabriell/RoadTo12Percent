using System.Collections.Generic;

namespace fitness12.Models
{
    public class ConditionDefinition
    {
        public string Type { get; set; } = "COMPARISON"; // COMPARISON, AND, OR
        public string? Property { get; set; }
        public string? Operator { get; set; }
        public double Value { get; set; }
        public List<ConditionDefinition>? Conditions { get; set; }
    }
}
