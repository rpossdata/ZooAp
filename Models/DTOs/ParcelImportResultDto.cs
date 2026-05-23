namespace ZooAPI.Models.DTOs;

public class ParcelImportResultDto
{
    public int ImportedCount { get; set; }
    public int SkippedCount { get; set; }
    public IReadOnlyList<string> Errors { get; set; } = Array.Empty<string>();
}
