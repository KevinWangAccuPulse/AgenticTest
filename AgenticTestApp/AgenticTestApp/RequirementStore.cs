using System.IO;
using System.Text.Json;

namespace AgenticTestApp;

/// <summary>
/// 将需求以 JSON 数组的形式持久化到本地文件。
/// </summary>
public sealed class RequirementStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public RequirementStore(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        FilePath = filePath;
    }

    public string FilePath { get; }

    public static string DefaultFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AgenticTestApp",
        "requirements.json");

    public IReadOnlyList<Requirement> Load()
    {
        if (!File.Exists(FilePath))
        {
            return [];
        }

        var json = File.ReadAllText(FilePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        return JsonSerializer.Deserialize<List<Requirement>>(json, JsonOptions) ?? [];
    }

    public Requirement Add(string title, string? description)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("需求标题不能为空。", nameof(title));
        }

        var items = Load().ToList();
        var nextId = items.Count == 0 ? 1 : items.Max(r => r.Id) + 1;
        var requirement = new Requirement(nextId, title.Trim(), description?.Trim() ?? string.Empty, DateTimeOffset.Now);
        items.Add(requirement);

        var directory = Path.GetDirectoryName(Path.GetFullPath(FilePath));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // 先写临时文件再替换，避免写入中断导致原文件损坏。
        var tempPath = FilePath + ".tmp";
        File.WriteAllText(tempPath, JsonSerializer.Serialize(items, JsonOptions));
        File.Move(tempPath, FilePath, overwrite: true);

        return requirement;
    }
}
