using MAX_WIKI_Core.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MAX_WIKI_User.Controllers;

public class ArticlesController : Controller
{
    private readonly WikiDbContext _db;

    public ArticlesController(WikiDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var article = _db.Articles.AsNoTracking()
            .FirstOrDefault(a => a.Id == id && !a.ForAdmin);
        if (article is null) return NotFound();
        return View(article);
    }
}
