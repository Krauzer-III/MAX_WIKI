using System.Net;
using System.Text.RegularExpressions;

namespace MAX_WIKI_Core.Services;

/// <summary>Помощники для извлечения текста из HTML и нормализации строк поиска.</summary>
public static partial class HtmlText
{
    [GeneratedRegex(@"<(script|style)[^>]*>.*?</\1\s*>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex ScriptStyleRegex();

    [GeneratedRegex("<[^>]+>", RegexOptions.Singleline)]
    private static partial Regex TagRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();

    /// <summary>Убирает HTML-разметку и возвращает читаемый текст.</summary>
    public static string Strip(string? html)
    {
        if (string.IsNullOrWhiteSpace(html)) return string.Empty;

        var text = ScriptStyleRegex().Replace(html, " ");
        text = TagRegex().Replace(text, " ");
        text = WebUtility.HtmlDecode(text);
        text = WhitespaceRegex().Replace(text, " ").Trim();
        return text;
    }

    /// <summary>Нижний регистр, «ё» → «е», схлопнутые пробелы.</summary>
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        return WhitespaceRegex().Replace(value.ToLowerInvariant().Replace('ё', 'е'), " ").Trim();
    }

    /// <summary>Короткий фрагмент текста для карточки статьи.</summary>
    public static string Snippet(string? html, int maxLength = 200)
    {
        var text = Strip(html);
        if (text.Length <= maxLength) return text;

        var cut = text.LastIndexOf(' ', maxLength);
        if (cut < maxLength / 2) cut = maxLength;
        return text[..cut].TrimEnd() + "…";
    }
}
