using MAX_WIKI_Core.Models;
using MAX_WIKI_Core.Services;

namespace MAX_WIKI_Admin.Services;

public sealed class AdminSearchHit
{
    public required Article Article { get; init; }

    public required double Score { get; init; }

    public required string Excerpt { get; init; }
}

/// <summary>
/// Поиск статей для админ-панели. Дублирует основной поиск публичного сайта,
/// но с оговоркой: умеет показывать только статьи, помеченные как «только для админов».
/// </summary>
public sealed class AdminFuzzySearchService
{
    private const double FuzzyThreshold = 0.72;
    private const double MinScore = 1.0;

    private static readonly char[] TokenSeparators =
    {
        ' ', ',', ';', '.', ':', '!', '?', '(', ')', '[', ']', '{', '}',
        '"', '\'', '«', '»', '/', '\\', '|', '-', '—', '–', '\n', '\r', '\t'
    };

    public IReadOnlyList<AdminSearchHit> Search(
        IEnumerable<Article> articles,
        string? query,
        bool onlyForAdmin,
        int maxResults = 200)
    {
        var source = (onlyForAdmin ? articles.Where(a => a.ForAdmin) : articles).ToList();

        var normalizedQuery = HtmlText.Normalize(query);

        if (normalizedQuery.Length == 0)
        {
            return source
                .OrderByDescending(a => a.UpdatedAt)
                .Take(maxResults)
                .Select(a => new AdminSearchHit
                {
                    Article = a,
                    Score = 0,
                    Excerpt = HtmlText.Snippet(a.HtmlContent, 220)
                })
                .ToList();
        }

        var tokens = Tokenize(normalizedQuery);
        if (tokens.Count == 0)
        {
            return Search(source, null, onlyForAdmin: false, maxResults);
        }

        var results = new List<AdminSearchHit>();

        foreach (var article in source)
        {
            var title = HtmlText.Normalize(article.Title);
            var tags = HtmlText.Normalize(article.Tags);
            var body = HtmlText.Normalize(HtmlText.Strip(article.HtmlContent));

            var titleWords = Tokenize(title);
            var tagWords = Tokenize(tags);

            var score = 0d;
            foreach (var token in tokens)
            {
                score += ScoreToken(token, title, titleWords, tags, tagWords, body);
            }

            if (tokens.All(t => title.Contains(t, StringComparison.Ordinal) || tags.Contains(t, StringComparison.Ordinal)))
            {
                score += 6;
            }

            if (score >= MinScore)
            {
                results.Add(new AdminSearchHit
                {
                    Article = article,
                    Score = Math.Round(score, 2),
                    Excerpt = BuildExcerpt(article.HtmlContent, tokens)
                });
            }
        }

        return results
            .OrderByDescending(r => r.Score)
            .ThenByDescending(r => r.Article.UpdatedAt)
            .Take(maxResults)
            .ToList();
    }

    private static double ScoreToken(
        string token,
        string title,
        List<string> titleWords,
        string tags,
        List<string> tagWords,
        string body)
    {
        var score = 0d;

        if (title.Contains(token, StringComparison.Ordinal))
        {
            score += 14;
        }
        else if (titleWords.Any(w => w.StartsWith(token, StringComparison.Ordinal)))
        {
            score += 7;
        }

        if (tagWords.Contains(token))
        {
            score += 10;
        }
        else if (tags.Contains(token, StringComparison.Ordinal))
        {
            score += 4;
        }

        if (body.Contains(token, StringComparison.Ordinal))
        {
            score += 3;
        }

        score += BestSimilarity(token, titleWords) * 10;
        score += BestSimilarity(token, tagWords) * 8;

        return score;
    }

    private static double BestSimilarity(string token, List<string> words)
    {
        if (token.Length < 3) return 0;

        var best = 0d;
        foreach (var word in words)
        {
            if (word.Length < 3) continue;

            var similarity = Similarity(token, word);
            if (similarity > best) best = similarity;
        }

        return best >= FuzzyThreshold ? best : 0;
    }

    private static double Similarity(string a, string b)
    {
        if (a == b) return 1;

        var distance = Levenshtein(a, b);
        var max = Math.Max(a.Length, b.Length);
        return max == 0 ? 1 : 1d - (double)distance / max;
    }

    private static int Levenshtein(string a, string b)
    {
        var previous = new int[b.Length + 1];
        var current = new int[b.Length + 1];

        for (var j = 0; j <= b.Length; j++) previous[j] = j;

        for (var i = 1; i <= a.Length; i++)
        {
            current[0] = i;
            for (var j = 1; j <= b.Length; j++)
            {
                var cost = a[i - 1] == b[j - 1] ? 0 : 1;
                current[j] = Math.Min(
                    Math.Min(current[j - 1] + 1, previous[j] + 1),
                    previous[j - 1] + cost);
            }

            (previous, current) = (current, previous);
        }

        return previous[b.Length];
    }

    private static List<string> Tokenize(string value) => value
        .Split(TokenSeparators, StringSplitOptions.RemoveEmptyEntries)
        .Where(token => token.Length >= 2)
        .Distinct(StringComparer.Ordinal)
        .ToList();

    private static string BuildExcerpt(string? html, IReadOnlyList<string> tokens)
    {
        var text = HtmlText.Strip(html);
        if (text.Length <= 240) return text;

        var lower = text.ToLowerInvariant();
        var index = -1;
        foreach (var token in tokens)
        {
            index = lower.IndexOf(token, StringComparison.Ordinal);
            if (index >= 0) break;
        }

        if (index < 0) return HtmlText.Snippet(html, 240);

        var start = Math.Max(0, index - 80);
        var length = Math.Min(240, text.Length - start);
        var segment = text.Substring(start, length).Trim();

        var prefix = start > 0 ? "…" : string.Empty;
        var suffix = start + length < text.Length ? "…" : string.Empty;
        return prefix + segment + suffix;
    }
}
