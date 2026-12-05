using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text;

namespace GT1.Editor.Presets.Inspection;

/// <summary>
/// Formats raw comparison results for review and archival.
/// The output describes byte differences and does not infer preset semantics.
/// </summary>
public static class BinaryComparisonReportFormatter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never
    };

    public static string ToJson(BinaryComparisonReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        return JsonSerializer.Serialize(report, JsonOptions);
    }

    public static string ToText(BinaryComparisonReport report)
    {
        ArgumentNullException.ThrowIfNull(report);

        var builder = new StringBuilder();
        builder.AppendLine("GT-1 RAW BINARY COMPARISON");
        builder.AppendLine("=========================");
        builder.AppendLine($"Left length:          {report.LeftLength}");
        builder.AppendLine($"Right length:         {report.RightLength}");
        builder.AppendLine($"Left SHA-256:         {report.LeftSha256}");
        builder.AppendLine($"Right SHA-256:        {report.RightSha256}");
        builder.AppendLine($"Common prefix:        {report.CommonPrefixLength} byte(s)");
        builder.AppendLine($"Different byte count: {report.DifferentByteCount}");
        builder.AppendLine($"Identical:            {report.AreIdentical}");
        builder.AppendLine();
        builder.AppendLine("DIFFERENCE RANGES");
        builder.AppendLine("-----------------");

        if (report.DifferenceRanges.Count == 0)
        {
            builder.AppendLine("No differences.");
        }
        else
        {
            foreach (var range in report.DifferenceRanges)
            {
                builder.AppendLine(
                    $"Offset 0x{range.Offset:X8} ({range.Offset}), length {range.Length}");
                builder.AppendLine($"  Left : {FormatHex(range.LeftHex)}");
                builder.AppendLine($"  Right: {FormatHex(range.RightHex)}");
            }
        }

        builder.AppendLine();
        builder.AppendLine("Note: offsets and byte values are raw observations, not decoded GT-1 fields.");
        return builder.ToString();
    }

    private static string FormatHex(string value) =>
        string.IsNullOrEmpty(value)
            ? "(no bytes)"
            : string.Join(" ", Enumerable.Range(0, value.Length / 2)
                .Select(index => value.Substring(index * 2, 2)));
}
