namespace SafetyScenarioBlazor.Models;

public class DrawAction
{
    public string Type { get; set; } = string.Empty; // hazard, arrow, zone, text
    public double X1 { get; set; }
    public double Y1 { get; set; }
    public double X2 { get; set; }
    public double Y2 { get; set; }
    public string Text { get; set; } = string.Empty;
    public HazardType? HazardType { get; set; }
}