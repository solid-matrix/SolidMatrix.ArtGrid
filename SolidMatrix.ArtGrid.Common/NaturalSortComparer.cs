using System.Text.RegularExpressions;

namespace SolidMatrix.ArtGrid.Common;

public sealed class NaturalSortComparer : IComparer<string>
{
    public static readonly NaturalSortComparer Instance = new();

    public int Compare(string? x, string? y)
    {
        if (x is null) return y is null ? 0 : -1;
        if (y is null) return 1;

        var xParts = SplitParts(x);
        var yParts = SplitParts(y);
        var max = Math.Min(xParts.Length, yParts.Length);

        for (var i = 0; i < max; i++)
        {
            var cmp = xParts[i] is string xs && yParts[i] is string ys
                ? string.Compare(xs, ys, StringComparison.OrdinalIgnoreCase)
                : xParts[i] is long xn && yParts[i] is long yn
                    ? xn.CompareTo(yn)
                    : xParts[i] is string xstr
                        ? 1
                        : -1;

            if (cmp != 0) return cmp;
        }

        return xParts.Length.CompareTo(yParts.Length);
    }

    private static object[] SplitParts(string s)
    {
        var parts = new List<object>();
        var pos = 0;

        foreach (Match m in Regex.Matches(s, @"\d+"))
        {
            if (m.Index > pos)
                parts.Add(s[pos..m.Index]);
            parts.Add(long.Parse(m.Value));
            pos = m.Index + m.Length;
        }

        if (pos < s.Length)
            parts.Add(s[pos..]);

        return parts.ToArray();
    }
}