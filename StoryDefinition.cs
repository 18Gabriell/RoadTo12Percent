using System.Collections.Generic;

namespace fitness12.Models
{
    public class StoryDefinition
    {
        public string Title { get; set; } = "";
        public string StartBlock { get; set; } = "";
        public List<StateProperty> Properties { get; set; } = new();
        public List<StoryBlock> Blocks { get; set; } = new();
    }
}
