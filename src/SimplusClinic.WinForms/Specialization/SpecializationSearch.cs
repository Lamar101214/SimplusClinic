namespace SimplusClinic.WinForms;

internal static class SpecializationSearch
{
    public static string[] Find(IEnumerable<string> names, string text)
    {
        string query = text.Trim().ToLowerInvariant();
        if (query.Length == 0) return names.ToArray();
        int tolerance = query.Length < 4 ? 0 : query.Length < 8 ? 1 : 2;
        return names.Select(name => (Name: name, Score: Score(name, query)))
            .Where(x => x.Score <= 2 + tolerance)
            .OrderBy(x => x.Score).ThenBy(x => x.Name)
            .Select(x => x.Name).ToArray();
    }

    private static int Score(string name, string query)
    {
        string value = name.ToLowerInvariant();
        if (value == query) return 0;
        if (value.StartsWith(query, StringComparison.Ordinal)) return 1;
        if (value.Contains(query, StringComparison.Ordinal)) return 2;
        // Compare words as well as the full name, so long subspecialties remain searchable.
        return 2 + value.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Append(value).Min(word => Distance(query, word));
    }

    private static int Distance(string a, string b)
    {
        int[] previous = Enumerable.Range(0, b.Length + 1).ToArray();
        for (int i = 1; i <= a.Length; i++)
        {
            int[] current = new int[b.Length + 1];
            current[0] = i;
            for (int j = 1; j <= b.Length; j++)
                current[j] = Math.Min(Math.Min(current[j - 1] + 1, previous[j] + 1),
                    previous[j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
            previous = current;
        }
        return previous[b.Length];
    }
}
