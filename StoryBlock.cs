using System.Collections.Generic;

namespace fitness12.Models
{
    public class StoryBlock
    {
        public string Id { get; set; } = "";
        public string Text { get; set; } = "";
        public bool IsFinal { get; set; } = false;
        public List<DecisionDefinition> Decisions { get; set; } = new();
    }
}
