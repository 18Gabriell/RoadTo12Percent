namespace fitness12.Models
{
    public class EffectDefinition
    {
        public string Type { get; set; } = "ADD"; // ADD or SET
        public string Property { get; set; } = "";
        public double Value { get; set; }
    }
}
