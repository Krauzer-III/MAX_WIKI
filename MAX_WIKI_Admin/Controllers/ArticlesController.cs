using MAX_WIKI_Admin.Models;
using MAX_WIKI_Admin.Services;
using MAX_WIKI_Core.Data;
using MAX_WIKI_Core.Models;
using MAX_WIKI_Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MAX_WIKI_Admin.Controllers;

[Authorize]
public class ArticlesController : Controller
{
    private readonly WikiDbContext _db;
    private readonly AdminFuzzySearchService _search;

    public ArticlesController(WikiDbContext db, AdminFuzzySearchService search)
    {
        _db = db;
        _search = search;
    }

    [HttpGet]
    public IActionResult Index(string? q, bool onlyForAdmin = false)
    {
        var articles = _db.Articles.AsNoTracking().ToList();
        var hits = _search.Search(articles, q, onlyForAdmin);

        var model = new ArticleListViewModel
        {
            Query = q?.Trim() ?? string.Empty,
            OnlyForAdmin = onlyForAdmin,
            Total = articles.Count,
            AdminOnlyTotal = articles.Count(a => a.ForAdmin),
            Articles = hits.Select(hit => new ArticleRow
            {
                Id = hit.Article.Id,
                Title = hit.Article.Title,
                Excerpt = hit.Excerpt,
                Tags = ArticleTags.Parse(hit.Article.Tags),
                ForAdmin = hit.Article.ForAdmin,
                UpdatedAt = hit.Article.UpdatedAt,
                CreatedBy = hit.Article.CreatedBy
            }).ToList()
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ArticleEditViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ArticleEditViewModel model)
    {
        ValidateContent(model);
        if (!ModelState.IsValid) return View(model);

        var now = DateTime.UtcNow;
        var article = new Article
        {
            Title = model.Title.Trim(),
            HtmlContent = model.HtmlContent,
            Tags = ArticleTags.Normalize(model.Tags),
            ForAdmin = model.ForAdmin,
            CreatedAt = now,
            UpdatedAt = now,
            CreatedBy = User.Identity?.Name
        };

        _db.Articles.Add(article);
        _db.SaveChanges();

        TempData["Success"] = model.ForAdmin
            ? "Статья создана и доступна только администраторам."
            : "Статья создана.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var article = _db.Articles.AsNoTracking().FirstOrDefault(a => a.Id == id);
        if (article is null) return NotFound();

        return View(new ArticleEditViewModel
        {
            Id = article.Id,
            Title = article.Title,
            Tags = article.Tags,
            ForAdmin = article.ForAdmin,
            HtmlContent = article.HtmlContent
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(ArticleEditViewModel model)
    {
        ValidateContent(model);
        if (!ModelState.IsValid) return View(model);

        var article = _db.Articles.FirstOrDefault(a => a.Id == model.Id);
        if (article is null) return NotFound();

        article.Title = model.Title.Trim();
        article.HtmlContent = model.HtmlContent;
        article.Tags = ArticleTags.Normalize(model.Tags);
        article.ForAdmin = model.ForAdmin;
        article.UpdatedAt = DateTime.UtcNow;

        _db.SaveChanges();

        TempData["Success"] = "Изменения сохранены.";
        return RedirectToAction(nameof(Index));
    }

    private void ValidateContent(ArticleEditViewModel model)
    {
        if (string.IsNullOrWhiteSpace(HtmlText.Strip(model.HtmlContent)))
        {
            ModelState.AddModelError(nameof(model.HtmlContent), "Добавьте текст статьи.");
        }
    }
}
