using System.Text.Json;

namespace QuizForge;

// File adapter for sequential demo operations; concurrent writers are outside its contract.
public sealed class ProgressStore : IProgressStore
{
    private readonly string _filePath;

    public ProgressStore(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<StoredProgress?> LoadAsync(string learnerId, string courseId,
        CancellationToken ct)
    {
        var records = await ReadAsync(ct);
        return records.SingleOrDefault(record =>
            record.LearnerId == learnerId && record.CourseId == courseId
        );
    }

    public async Task SaveAsync(StoredProgress progress, CancellationToken ct)
    {
        var records = await ReadAsync(ct);
        var updated = records
            .Where(record => record.LearnerId != progress.LearnerId ||
                             record.CourseId != progress.CourseId)
            .Append(progress).ToArray();

        var temporaryPath = _filePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            await File.WriteAllTextAsync(temporaryPath, JsonSerializer.Serialize(updated), ct);

            ct.ThrowIfCancellationRequested();

            File.Move(temporaryPath, _filePath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }

    private async Task<StoredProgress[]> ReadAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string json;
        try
        {
            json = await File.ReadAllTextAsync(_filePath, cancellationToken);
        }
        catch (FileNotFoundException)
        {
            return Array.Empty<StoredProgress>();
        }
        return JsonSerializer.Deserialize<StoredProgress[]>(json)
            ?? throw new JsonException("Expected a progress array.");
    }
}
