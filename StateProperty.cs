namespace fitness12.Models
{
    public class StateProperty
    {
        public string Key { get; set; } = "";
        public string HudLabel { get; set; } = "";
        public double Min { get; set; }
        public double Max { get; set; }
        public double Initial { get; set; }
        public bool VisibleInHud { get; set; } = true;
        public int HudOrder { get; set; } = 99;
        public string? OnMinBlock { get; set; }
        public string? OnMaxBlock { get; set; }
    }
}
