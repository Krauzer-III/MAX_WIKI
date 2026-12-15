using System.Security.Claims;
using MAX_WIKI_Admin.Models;
using MAX_WIKI_Core.Data;
using MAX_WIKI_Core.Models;
using MAX_WIKI_Core.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MAX_WIKI_Admin.Controllers;

[Authorize]
public class AdminsController : Controller
{
    private readonly WikiDbContext _db;

    public AdminsController(WikiDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var currentId = CurrentAdminId();

        var model = new AdminListViewModel
        {
            Admins = _db.AdminUsers
                .AsNoTracking()
                .OrderBy(a => a.Login)
                .ToList()
                .Select(a => new AdminRow
                {
                    Id = a.Id,
                    Login = a.Login,
                    DisplayName = a.DisplayName,
                    CreatedAt = a.CreatedAt,
                    LastLoginAt = a.LastLoginAt,
                    IsCurrent = a.Id == currentId
                })
                .ToList()
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new AdminEditViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(AdminEditViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Задайте пароль.");
        }

        var login = model.Login.Trim();
        if (_db.AdminUsers.Any(a => a.Login == login))
        {
            ModelState.AddModelError(nameof(model.Login), "Администратор с таким логином уже существует.");
        }

        if (!ModelState.IsValid) return View(model);

        _db.AdminUsers.Add(new AdminUser
        {
            Login = login,
            DisplayName = string.IsNullOrWhiteSpace(model.DisplayName) ? null : model.DisplayName.Trim(),
            PasswordHash = PasswordHasher.Hash(model.Password!),
            CreatedAt = DateTime.UtcNow
        });
        _db.SaveChanges();

        TempData["Success"] = $"Администратор «{login}» добавлен.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var admin = _db.AdminUsers.AsNoTracking().FirstOrDefault(a => a.Id == id);
        if (admin is null) return NotFound();

        return View(new AdminEditViewModel
        {
            Id = admin.Id,
            Login = admin.Login,
            DisplayName = admin.DisplayName
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(AdminEditViewModel model)
    {
        var admin = _db.AdminUsers.FirstOrDefault(a => a.Id == model.Id);
        if (admin is null) return NotFound();

        var login = model.Login.Trim();
        if (_db.AdminUsers.Any(a => a.Id != model.Id && a.Login == login))
        {
            ModelState.AddModelError(nameof(model.Login), "Администратор с таким логином уже существует.");
        }

        if (!ModelState.IsValid) return View(model);

        admin.Login = login;
        admin.DisplayName = string.IsNullOrWhiteSpace(model.DisplayName) ? null : model.DisplayName.Trim();

        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            admin.PasswordHash = PasswordHasher.Hash(model.Password);
        }

        _db.SaveChanges();

        TempData["Success"] = "Данные администратора обновлены.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var admin = _db.AdminUsers.FirstOrDefault(a => a.Id == id);
        if (admin is null) return NotFound();

        if (id == CurrentAdminId())
        {
            TempData["Error"] = "Нельзя удалить собственную учётную запись.";
            return RedirectToAction(nameof(Index));
        }

        if (_db.AdminUsers.Count() <= 1)
        {
            TempData["Error"] = "Нельзя удалить последнего администратора.";
            return RedirectToAction(nameof(Index));
        }

        _db.AdminUsers.Remove(admin);
        _db.SaveChanges();

        TempData["Success"] = $"Администратор «{admin.Login}» удалён.";
        return RedirectToAction(nameof(Index));
    }

    private int CurrentAdminId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id) ? id : 0;
    }
}
