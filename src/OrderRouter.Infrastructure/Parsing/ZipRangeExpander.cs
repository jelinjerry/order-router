using OrderRouter.Domain.Entities;

namespace OrderRouter.Infrastructure.Parsing;

public sealed class ZipRangeExpander
{
    private const int EXPAND_THRESHOLD = 500;

    public ZipParseResult Parse(string rawZipString)
    {
        var exactZips = new List<string>();
        var ranges = new List<ZipRange>();

        if (string.IsNullOrWhiteSpace(rawZipString))
            return new ZipParseResult(exactZips, ranges);

        var tokens = rawZipString.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        foreach (var token in tokens)
        {
            if (TryParseRange(token, out var range))
            {
                int rangeSize = range.End - range.Start + 1;
                if (rangeSize <= EXPAND_THRESHOLD && range.Start != 100 && range.End != 99999) // Never expand "00100-99999"
                {
                    for (int zip = range.Start; zip <= range.End; zip++)
                    {
                        exactZips.Add(zip.ToString("D5"));
                    }
                }
                else
                {
                    ranges.Add(range);
                }
            }
            else
            {
                exactZips.Add(token);
            }
        }

        return new ZipParseResult(exactZips, ranges);
    }

    private static bool TryParseRange(string token, out ZipRange range)
    {
        range = default;

        var parts = token.Split('-', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2)
            return false;

        if (!int.TryParse(parts[0], out var start) || !int.TryParse(parts[1], out var end))
            return false;

        if (start > end)
            return false;

        range = new ZipRange(start, end);
        return true;
    }
}

public readonly record struct ZipParseResult(IReadOnlyList<string> ExactZips, IReadOnlyList<ZipRange> Ranges);