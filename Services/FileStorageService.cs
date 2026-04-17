using Microsoft.AspNetCore.Components.Forms;

namespace SafetyScenarioBlazor.Services;

public class FileStorageService
{
    private readonly IWebHostEnvironment _environment;

    public FileStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> SaveImageAsync(IBrowserFile file, CancellationToken cancellationToken = default)
    {
        var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsPath);

        var extension = Path.GetExtension(file.Name);
        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = ".png";
        }

        var safeFileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(uploadsPath, safeFileName);

        await using var readStream = file.OpenReadStream(15 * 1024 * 1024, cancellationToken);
        await using var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);

        await readStream.CopyToAsync(fileStream, cancellationToken);

        return $"/uploads/{safeFileName}";
    }
}