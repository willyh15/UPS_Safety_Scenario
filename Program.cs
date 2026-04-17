using Microsoft.EntityFrameworkCore;
using SafetyScenarioBlazor.Data;
using SafetyScenarioBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=safety_scenarios.db"));

builder.Services.AddScoped<FileStorageService>();
builder.Services.AddScoped<ScenarioStateService>();
builder.Services.AddScoped<ScenarioStoryService>();
builder.Services.AddScoped<ScenarioRepository>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<SafetyScenarioBlazor.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();