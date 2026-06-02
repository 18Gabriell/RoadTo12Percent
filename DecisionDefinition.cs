using System.Collections.Generic;

namespace fitness12.Models
{
    public class DecisionDefinition
    {
        public string Text { get; set; } = "";
        public string TargetBlock { get; set; } = "";
        public ConditionDefinition? Condition { get; set; }
        public List<EffectDefinition> Effects { get; set; } = new();
    }
}
