using System.Security.Cryptography;
using System.Text;

namespace GT1.Editor.Presets.Inspection;

/// <summary>
/// Read-only diagnostics for preset files. This class deliberately does not interpret
/// the GT-1 file format and never modifies the supplied bytes.
/// </summary>
public static class PresetBinaryInspector
{
    public static BinaryInspectionReport Inspect(
        ReadOnlyMemory<byte> source,
        int maxDumpBytes = 256,
        int bytesPerLine = 16)
    {
        if (maxDumpBytes < 0)
            throw new ArgumentOutOfRangeException(nameof(maxDumpBytes));
        if (bytesPerLine is < 1 or > 64)
            throw new ArgumentOutOfRangeException(nameof(bytesPerLine));

        var bytes = source.Span;
        var sha256 = Convert.ToHexString(SHA256.HashData(bytes));
        var distinctValues = new bool[256];
        var distinctCount = 0;

        var longestRun = 0;
        long longestRunOffset = -1;
        byte? longestRunValue = null;
        var currentRun = 0;
        var currentRunStart = 0;

        for (var i = 0; i < bytes.Length; i++)
        {
            var value = bytes[i];
            if (!distinctValues[value])
            {
                distinctValues[value] = true;
                distinctCount++;
            }

            if (i == 0 || value != bytes[i - 1])
            {
                currentRun = 1;
                currentRunStart = i;
            }
            else
            {
                currentRun++;
            }

            if (currentRun > longestRun)
            {
                longestRun = currentRun;
                longestRunOffset = currentRunStart;
                longestRunValue = value;
            }
        }

        var dumpLength = Math.Min(bytes.Length, maxDumpBytes);
        var dump = BuildHexDump(bytes[..dumpLength], bytesPerLine);
        var truncated = dumpLength < bytes.Length;
        if (truncated)
            dump += $"{Environment.NewLine}... {bytes.Length - dumpLength} byte(s) omitted";

        return new BinaryInspectionReport(
            bytes.Length,
            sha256,
            dump,
            distinctCount,
            longestRun,
            longestRunOffset,
            longestRunValue,
            truncated);
    }

    private static string BuildHexDump(ReadOnlySpan<byte> bytes, int bytesPerLine)
    {
        if (bytes.IsEmpty)
            return string.Empty;

        var builder = new StringBuilder();
        for (var offset = 0; offset < bytes.Length; offset += bytesPerLine)
        {
            var count = Math.Min(bytesPerLine, bytes.Length - offset);
            builder.Append(offset.ToString("X8"));
            builder.Append("  ");

            for (var column = 0; column < bytesPerLine; column++)
            {
                if (column < count)
                    builder.Append(bytes[offset + column].ToString("X2"));
                else
                    builder.Append("  ");

                builder.Append(' ');
            }

            builder.Append(" |");
            for (var column = 0; column < count; column++)
            {
                var value = bytes[offset + column];
                builder.Append(value is >= 0x20 and <= 0x7E ? (char)value : '.');
            }
            builder.Append('|');

            if (offset + count < bytes.Length)
                builder.AppendLine();
        }

        return builder.ToString();
    }
}
