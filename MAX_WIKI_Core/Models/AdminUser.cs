namespace MAX_WIKI_Core.Models;

/// <summary>Учётная запись администратора сайта.</summary>
public class AdminUser
{
    public int Id { get; set; }

    public string Login { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string? DisplayName { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? LastLoginAt { get; set; }
}
