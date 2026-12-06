namespace GT1.Editor.Core.Models;

public enum ParameterDataType { Unknown, Boolean, Integer, Decimal, Enumeration, Text, Raw }

public sealed record ParameterDefinition(
    string Id,
    string DisplayName,
    ParameterDataType DataType,
    decimal? Minimum = null,
    decimal? Maximum = null,
    string? Unit = null,
    IReadOnlyList<string>? AllowedValues = null,
    string EvidenceStatus = "unverified",
    string? SourceId = null,
    int? SourcePage = null,
    string? AvailabilityCondition = null,
    string? EnumSource = null,
    string? SyncMode = null,
    IReadOnlyList<string>? TslKeys = null,
    string? TslKeyEncoding = null);
