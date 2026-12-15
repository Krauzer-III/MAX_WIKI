using System.Diagnostics;
using MAX_WIKI_Core.Data;
using MAX_WIKI_Core.Services;
using MAX_WIKI_User.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MAX_WIKI_User.Controllers;

public class HomeController : Controller
{
    private readonly WikiDbContext _db;
    private readonly FuzzySearchService _search;

    public HomeController(WikiDbContext db, FuzzySearchService search)
    {
        _db = db;
        _search = search;
    }

    [HttpGet]
    public IActionResult Index(string? q)
    {
        var articles = _db.Articles.AsNoTracking().Where(a => !a.ForAdmin).ToList();
        var hits = _search.Search(articles, q);

        var model = new HomeViewModel
        {
            Query = q?.Trim() ?? string.Empty,
            TotalArticles = articles.Count,
            IsSearchResult = !string.IsNullOrWhiteSpace(q),
            Hits = hits.Select(ToCard).ToList()
        };

        return View(model);
    }

    /// <summary>Частичное представление для живого поиска (AJAX).</summary>
    [HttpGet]
    public IActionResult Search(string? q)
    {
        var articles = _db.Articles.AsNoTracking().Where(a => !a.ForAdmin).ToList();
        var hits = _search.Search(articles, q, 40);
        return PartialView("_ArticleCards", hits.Select(ToCard).ToList());
    }

    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private static ArticleCard ToCard(SearchHit hit) => new()
    {
        Id = hit.Article.Id,
        Title = hit.Article.Title,
        Excerpt = hit.Excerpt,
        Tags = ArticleTags.Parse(hit.Article.Tags),
        UpdatedAt = hit.Article.UpdatedAt,
        Score = hit.Score
    };
}
