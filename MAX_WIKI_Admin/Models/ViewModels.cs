using System.ComponentModel.DataAnnotations;

namespace MAX_WIKI_Admin.Models;

public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Укажите логин")]
    [Display(Name = "Логин")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите пароль")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

public sealed class ArticleEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите заголовок статьи")]
    [StringLength(300, ErrorMessage = "Заголовок не должен превышать 300 символов")]
    [Display(Name = "Заголовок")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Список тегов слишком длинный")]
    [Display(Name = "Теги")]
    public string Tags { get; set; } = string.Empty;

    [Display(Name = "Только для администраторов")]
    public bool ForAdmin { get; set; }

    [Display(Name = "Содержимое статьи")]
    public string HtmlContent { get; set; } = string.Empty;

    public bool IsNew => Id == 0;
}

public sealed class AdminEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите логин")]
    [StringLength(150, ErrorMessage = "Логин не должен превышать 150 символов")]
    [Display(Name = "Логин")]
    public string Login { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "Имя не должно превышать 200 символов")]
    [Display(Name = "Отображаемое имя")]
    public string? DisplayName { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string? Password { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Повторите пароль")]
    [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
    public string? PasswordConfirm { get; set; }

    public bool IsNew => Id == 0;
}

public sealed class ArticleRow
{
    public int Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Excerpt { get; init; } = string.Empty;

    public IReadOnlyList<string> Tags { get; init; } = Array.Empty<string>();

    public bool ForAdmin { get; init; }

    public DateTime UpdatedAt { get; init; }

    public string? CreatedBy { get; init; }
}

public sealed class ArticleListViewModel
{
    public string Query { get; init; } = string.Empty;

    public bool OnlyForAdmin { get; init; }

    public IReadOnlyList<ArticleRow> Articles { get; init; } = Array.Empty<ArticleRow>();

    public int Total { get; init; }

    public int AdminOnlyTotal { get; init; }
}

public sealed class AdminRow
{
    public int Id { get; init; }

    public string Login { get; init; } = string.Empty;

    public string? DisplayName { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTime? LastLoginAt { get; init; }

    public bool IsCurrent { get; init; }
}

public sealed class AdminListViewModel
{
    public IReadOnlyList<AdminRow> Admins { get; init; } = Array.Empty<AdminRow>();
}
