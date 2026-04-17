using SafetyScenarioBlazor.Models;

namespace SafetyScenarioBlazor.Services;

public class ScenarioStateService
{
    public ScenarioModel CurrentScenario { get; private set; } = new();

    public void Reset()
    {
        CurrentScenario = new ScenarioModel();
    }

    public void Replace(ScenarioModel scenario)
    {
        CurrentScenario = scenario;
    }

    public void SetImage(string imagePath)
    {
        CurrentScenario.ImagePath = imagePath;
    }

    public void SetActions(List<DrawAction> actions)
    {
        CurrentScenario.Actions = actions;
    }

    public void Undo()
    {
        if (CurrentScenario.Actions.Count > 0)
        {
            CurrentScenario.Actions.RemoveAt(CurrentScenario.Actions.Count - 1);
        }
    }

    public void ClearActions()
    {
        CurrentScenario.Actions.Clear();
    }
}