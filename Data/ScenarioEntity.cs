namespace SafetyScenarioBlazor.Data;

public class ScenarioEntity
{
    public int Id { get; set; }
    public string Title { get; set; } = "Untitled Scenario";
    public string ImagePath { get; set; } = string.Empty;
    public string RouteContext { get; set; } = string.Empty;
    public string SituationContext { get; set; } = string.Empty;
    public string GeneratedStory { get; set; } = string.Empty;
    public string GeneratedTalkTrack { get; set; } = string.Empty;
    public string ActionsJson { get; set; } = "[]";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
}