namespace MAX_WIKI_User.Models;

public sealed class HomeViewModel
{
    public string Query { get; init; } = string.Empty;

    public int TotalArticles { get; init; }

    public bool IsSearchResult { get; init; }

    public IReadOnlyList<ArticleCard> Hits { get; init; } = Array.Empty<ArticleCard>();
}

public sealed class ArticleCard
{
    public int Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Excerpt { get; init; } = string.Empty;

    public IReadOnlyList<string> Tags { get; init; } = Array.Empty<string>();

    public DateTime UpdatedAt { get; init; }

    public double Score { get; init; }
}
