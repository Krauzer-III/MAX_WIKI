namespace MAX_WIKI_Core.Services;

/// <summary>Разбор строки тегов, приходящей из формы (теги через запятую).</summary>
public static class ArticleTags
{
    public static IReadOnlyList<string> Parse(string? tags)
    {
        if (string.IsNullOrWhiteSpace(tags)) return Array.Empty<string>();

        return tags
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static string Normalize(string? tags) => string.Join(", ", Parse(tags));
}
