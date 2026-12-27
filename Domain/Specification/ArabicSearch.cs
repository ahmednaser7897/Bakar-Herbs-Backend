namespace Domain.Specification;

// People type "اكل" for "أكل" and "حلبه" for "حلبة", so names are compared after unifying these letters.
// The same rules run in SQL (a stored computed column) and here (for the text the user typed).
public static class ArabicSearch
{
    private static readonly (string From, string To)[] Letters =
        [("أ", "ا"), ("إ", "ا"), ("آ", "ا"), ("ة", "ه"), ("ى", "ي")];

    public static string Normalize(string? text)
    {
        text = (text ?? "").Trim().ToLowerInvariant();
        foreach (var (from, to) in Letters) text = text.Replace(from, to);
        return text;
    }

    public static string ComputedColumn(params string[] columns)
    {
        // BIN2 compares letter codes exactly, so SQL sees أ and ا as different letters and can replace them
        var sql = $"LOWER(CONCAT({string.Join(", N' ', ", columns.Select(c => $"[{c}]"))}, N'')) COLLATE Latin1_General_100_BIN2";
        foreach (var (from, to) in Letters) sql = $"REPLACE({sql}, N'{from}', N'{to}')";
        return sql;
    }
}
