using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GT1.Editor.Presets.Inspection;

/// <summary>
/// Formats directory inventory results without interpreting preset contents.
/// </summary>
public static class PresetDirectoryInventoryFormatter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never
    };

    public static string ToJson(PresetDirectoryInventory inventory)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        return JsonSerializer.Serialize(inventory, JsonOptions);
    }

    public static string ToText(PresetDirectoryInventory inventory)
    {
        ArgumentNullException.ThrowIfNull(inventory);

        var builder = new StringBuilder();
        builder.AppendLine("GT-1 PRESET DIRECTORY INVENTORY");
        builder.AppendLine("===============================");
        builder.AppendLine($"Directory:       {inventory.DirectoryPath}");
        builder.AppendLine($"Generated (UTC): {inventory.GeneratedAtUtc:O}");
        builder.AppendLine($"Files:           {inventory.TotalFiles}");
        builder.AppendLine($"Total bytes:     {inventory.TotalBytes}");
        builder.AppendLine($"Duplicate groups:{inventory.DuplicateGroups.Count}");
        builder.AppendLine();
        builder.AppendLine("FILES");
        builder.AppendLine("-----");

        foreach (var file in inventory.Files)
        {
            builder.AppendLine(file.FileName);
            builder.AppendLine($"  Path:   {file.FullPath}");
            builder.AppendLine($"  Length: {file.Length}");
            builder.AppendLine($"  SHA256: {file.Sha256}");
        }

        builder.AppendLine();
        builder.AppendLine("EXACT DUPLICATE GROUPS");
        builder.AppendLine("----------------------");

        if (inventory.DuplicateGroups.Count == 0)
        {
            builder.AppendLine("No exact duplicates found.");
        }
        else
        {
            for (var index = 0; index < inventory.DuplicateGroups.Count; index++)
            {
                builder.AppendLine($"Group {index + 1}:");
                foreach (var path in inventory.DuplicateGroups[index])
                    builder.AppendLine($"  {path}");
            }
        }

        builder.AppendLine();
        builder.AppendLine("Note: duplicate detection uses file length and SHA-256; preset data is not decoded.");
        return builder.ToString();
    }
}
