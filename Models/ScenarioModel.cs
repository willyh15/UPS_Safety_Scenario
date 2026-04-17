namespace SafetyScenarioBlazor.Models;

public class ScenarioModel
{
    public int? Id { get; set; }
    public string Title { get; set; } = "Untitled Scenario";
    public string ImagePath { get; set; } = string.Empty;
    public string RouteContext { get; set; } = string.Empty;
    public string SituationContext { get; set; } = string.Empty;
    public string GeneratedStory { get; set; } = "No scenario generated yet.";
    public string GeneratedTalkTrack { get; set; } = "Add hazards, then generate a scenario.";
    public List<DrawAction> Actions { get; set; } = [];
}