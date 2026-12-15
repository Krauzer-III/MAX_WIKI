namespace MAX_WIKI_Core.Models;

/// <summary>
/// Статья базы знаний. HTML-содержимое хранится одной большой строкой (LONGTEXT).
/// </summary>
public class Article
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    /// <summary>Полный HTML статьи, полученный из WYSIWYG-редактора.</summary>
    public string HtmlContent { get; set; } = string.Empty;

    /// <summary>Теги через запятую (например: "приёмка, документы, склад").</summary>
    public string Tags { get; set; } = string.Empty;

    /// <summary>
    /// true — статья доступна только администраторам и не показывается в публичной части.
    /// </summary>
    public bool ForAdmin { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
