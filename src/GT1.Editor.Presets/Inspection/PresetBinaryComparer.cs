using System.Security.Cryptography;

namespace GT1.Editor.Presets.Inspection;

/// <summary>
/// Compares raw bytes without assuming any GT-1 file structure.
/// No input data is modified.
/// </summary>
public static class PresetBinaryComparer
{
    public static BinaryComparisonReport Compare(
        ReadOnlyMemory<byte> left,
        ReadOnlyMemory<byte> right)
    {
        var a = left.Span;
        var b = right.Span;
        var commonLength = Math.Min(a.Length, b.Length);
        var ranges = new List<ByteDifferenceRange>();
        long differentCount = 0;
        long commonPrefix = 0;

        while (commonPrefix < commonLength &&
               a[(int)commonPrefix] == b[(int)commonPrefix])
        {
            commonPrefix++;
        }

        var index = 0;
        while (index < commonLength)
        {
            if (a[index] == b[index])
            {
                index++;
                continue;
            }

            var start = index;
            while (index < commonLength && a[index] != b[index])
            {
                differentCount++;
                index++;
            }

            var count = index - start;
            ranges.Add(new ByteDifferenceRange(
                start,
                count,
                Convert.ToHexString(a.Slice(start, count)),
                Convert.ToHexString(b.Slice(start, count))));
        }

        if (a.Length != b.Length)
        {
            var tailStart = commonLength;
            var leftTailLength = a.Length - commonLength;
            var rightTailLength = b.Length - commonLength;
            differentCount += Math.Max(leftTailLength, rightTailLength);

            var leftTailHex = Convert.ToHexString(a[tailStart..]);
            var rightTailHex = Convert.ToHexString(b[tailStart..]);
            var tailRangeLength = Math.Max(leftTailLength, rightTailLength);

            if (ranges.Count > 0 &&
                ranges[^1].Offset + ranges[^1].Length == tailStart)
            {
                var previous = ranges[^1];
                ranges[^1] = previous with
                {
                    Length = previous.Length + tailRangeLength,
                    LeftHex = previous.LeftHex + leftTailHex,
                    RightHex = previous.RightHex + rightTailHex
                };
            }
            else
            {
                ranges.Add(new ByteDifferenceRange(
                    tailStart,
                    tailRangeLength,
                    leftTailHex,
                    rightTailHex));
            }
        }

        return new BinaryComparisonReport(
            a.Length,
            b.Length,
            Convert.ToHexString(SHA256.HashData(a)),
            Convert.ToHexString(SHA256.HashData(b)),
            commonPrefix,
            differentCount,
            ranges);
    }
}
