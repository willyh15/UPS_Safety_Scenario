using SafetyScenarioBlazor.Models;
using System.Text;

namespace SafetyScenarioBlazor.Services;

public class ScenarioStoryService
{
    public (string story, string talkTrack) Generate(ScenarioModel scenario)
    {
        var story = new StringBuilder();
        var talk = new StringBuilder();

        var hazards = scenario.Actions
            .Where(a => string.Equals(a.Type, "hazard", StringComparison.OrdinalIgnoreCase))
            .ToList();

        var hasZones = scenario.Actions.Any(a => string.Equals(a.Type, "zone", StringComparison.OrdinalIgnoreCase));
        var hasArrows = scenario.Actions.Any(a => string.Equals(a.Type, "arrow", StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(scenario.RouteContext))
        {
            story.AppendLine($"Route context: {scenario.RouteContext}.");
        }

        if (!string.IsNullOrWhiteSpace(scenario.SituationContext))
        {
            story.AppendLine($"Situation: {scenario.SituationContext}.");
        }

        if (string.IsNullOrWhiteSpace(scenario.RouteContext) && string.IsNullOrWhiteSpace(scenario.SituationContext))
        {
            story.AppendLine("You are approaching an area that may appear quiet, but conditions can change quickly.");
        }

        story.AppendLine();
        story.AppendLine("Hazard summary:");

        if (hazards.Count == 0)
        {
            story.AppendLine("- No hazard pins placed yet.");
        }
        else
        {
            foreach (var line in SummarizeHazards(hazards))
            {
                story.AppendLine($"- {line}");
            }
        }

        story.AppendLine();
        story.AppendLine("Scenario coaching:");

        var coachingLines = BuildCoachingLines(hazards, hasZones, hasArrows);

        foreach (var line in coachingLines)
        {
            story.AppendLine($"- {line}");
        }

        story.AppendLine();
        story.AppendLine("Finish:");
        story.AppendLine("- Best response: see it early, slow to own the space, communicate when needed, and never let the scene rush you.");

        talk.AppendLine("Morning safety talk:");
        talk.AppendLine();

        talk.AppendLine("What could go wrong here?");
        if (hazards.Count == 0)
        {
            talk.AppendLine("1. Quiet roads can still hide fast-developing problems.");
        }
        else
        {
            var summary = SummarizeHazards(hazards).ToList();
            for (var i = 0; i < summary.Count; i++)
            {
                talk.AppendLine($"{i + 1}. {summary[i]}");
            }
        }

        talk.AppendLine();
        talk.AppendLine("What should the driver do?");
        for (var i = 0; i < coachingLines.Count; i++)
        {
            talk.AppendLine($"{i + 1}. {coachingLines[i]}");
        }

        talk.AppendLine();
        talk.AppendLine("Key takeaway:");
        talk.AppendLine("See it early. Slow down. Own the space. Do not let the scene rush you.");

        return (story.ToString().Trim(), talk.ToString().Trim());
    }

    private static IEnumerable<string> SummarizeHazards(List<DrawAction> hazards)
    {
        return hazards
            .Where(h => h.HazardType.HasValue)
            .GroupBy(h => h.HazardType!.Value)
            .Select(g => $"{g.Count()} x {ToLabel(g.Key)}");
    }

    private static List<string> BuildCoachingLines(List<DrawAction> hazards, bool hasZones, bool hasArrows)
    {
        var lines = new List<string>();

        if (hazards.Count == 0)
        {
            lines.Add("Keep eyes moving: far ahead, mirror check, roadside check, and back to the path of travel.");
            lines.Add("Slow enough to manage the unknown before it becomes the emergency.");
        }

        foreach (var hazard in hazards)
        {
            if (!hazard.HazardType.HasValue)
            {
                continue;
            }

            lines.Add(hazard.HazardType.Value switch
            {
                HazardType.BlindDriveway => "A vehicle could nose out from a blind driveway with very little warning. Clear the driveway early with eye movement and horn if needed.",
                HazardType.Pedestrian => "A pedestrian, child, or resident could enter the roadway unexpectedly. Reduce speed and keep your path open.",
                HazardType.HiddenVehicle => "A hidden vehicle may be parked or moving where visibility is reduced. Do not assume the shoulder area is clear.",
                HazardType.VisibilityObstruction => "Trees, brush, and roadside clutter can take away reaction time. Slow down before the sightline disappears.",
                HazardType.MailboxStop => "A stop position can create exposure from behind and from driveways. Set up the stop so you protect your space before exiting.",
                HazardType.OncomingDrift => "An oncoming vehicle may drift toward center on a narrow road. Keep enough cushion to avoid mirror or side contact.",
                HazardType.NarrowRoad => "Limited shoulder means very little recovery area. Speed control and lane discipline matter more here.",
                HazardType.BackingRisk => "Backing in a tight area multiplies risk quickly. Look for a setup that avoids backing or shortens it dramatically.",
                HazardType.SurfaceHazard => "Broken pavement, potholes, gravel, or soft edges can upset the vehicle or change stopping distance.",
                _ => "There is a developing hazard in this scene that requires earlier recognition and controlled speed."
            });
        }

        if (hasZones)
        {
            lines.Add("The highlighted zone shows where multiple hazards could stack up at once.");
        }

        if (hasArrows)
        {
            lines.Add("The arrows show where your eyes or vehicle setup should be directed before the hazard fully develops.");
        }

        return lines.Distinct().ToList();
    }

    private static string ToLabel(HazardType type) =>
        type switch
        {
            HazardType.BlindDriveway => "Blind Driveway",
            HazardType.Pedestrian => "Pedestrian Risk",
            HazardType.HiddenVehicle => "Hidden Vehicle",
            HazardType.VisibilityObstruction => "Visibility Obstruction",
            HazardType.MailboxStop => "Mailbox / Stop Position",
            HazardType.OncomingDrift => "Oncoming Vehicle Drift",
            HazardType.NarrowRoad => "Narrow Road / No Shoulder",
            HazardType.BackingRisk => "Backing Risk",
            HazardType.SurfaceHazard => "Surface / Pothole",
            _ => type.ToString()
        };
}