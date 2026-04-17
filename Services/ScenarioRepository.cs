using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SafetyScenarioBlazor.Data;
using SafetyScenarioBlazor.Models;

namespace SafetyScenarioBlazor.Services;

public class ScenarioRepository
{
    private readonly AppDbContext _db;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ScenarioRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ScenarioEntity>> GetAllAsync()
    {
        return await _db.Scenarios
            .OrderByDescending(x => x.UpdatedUtc)
            .ToListAsync();
    }

    public async Task<ScenarioEntity?> GetByIdAsync(int id)
    {
        return await _db.Scenarios.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<int> SaveAsync(ScenarioModel model, int? id = null)
    {
        ScenarioEntity entity;

        if (id.HasValue)
        {
            entity = await _db.Scenarios.FirstOrDefaultAsync(x => x.Id == id.Value)
                     ?? new ScenarioEntity();
        }
        else
        {
            entity = new ScenarioEntity
            {
                CreatedUtc = DateTime.UtcNow
            };
            _db.Scenarios.Add(entity);
        }

        entity.Title = string.IsNullOrWhiteSpace(model.Title) ? "Untitled Scenario" : model.Title.Trim();
        entity.ImagePath = model.ImagePath;
        entity.RouteContext = model.RouteContext;
        entity.SituationContext = model.SituationContext;
        entity.GeneratedStory = model.GeneratedStory;
        entity.GeneratedTalkTrack = model.GeneratedTalkTrack;
        entity.ActionsJson = JsonSerializer.Serialize(model.Actions, _jsonOptions);
        entity.UpdatedUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return entity.Id;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _db.Scenarios.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return false;
        }

        _db.Scenarios.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }

    public ScenarioModel ToModel(ScenarioEntity entity)
    {
        var actions = JsonSerializer.Deserialize<List<DrawAction>>(entity.ActionsJson, _jsonOptions) ?? [];

        return new ScenarioModel
        {
            Title = entity.Title,
            ImagePath = entity.ImagePath,
            RouteContext = entity.RouteContext,
            SituationContext = entity.SituationContext,
            GeneratedStory = string.IsNullOrWhiteSpace(entity.GeneratedStory)
                ? "No scenario generated yet."
                : entity.GeneratedStory,
            GeneratedTalkTrack = string.IsNullOrWhiteSpace(entity.GeneratedTalkTrack)
                ? "Add hazards, then generate a scenario."
                : entity.GeneratedTalkTrack,
            Actions = actions
        };
    }
}