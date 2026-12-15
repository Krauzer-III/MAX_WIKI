using MAX_WIKI_Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MAX_WIKI_Admin.Controllers;

[Authorize]
public class PwaController : Controller
{
    private const string Readme =
        "Приложение «Поддержка УПЦ — Администрирование»\r\n" +
        "==============================================\r\n\r\n" +
        "В архиве — файлы PWA: manifest.webmanifest, service worker sw.js,\r\n" +
        "скрипт регистрации js/pwa.js и иконки. Это копия файлов приложения;\r\n" +
        "установка выполняется из браузера по адресу, где развёрнута админка.\r\n\r\n" +
        "Как установить:\r\n" +
        "  Android (Chrome): меню ⋮ -> «Установить приложение» или\r\n" +
        "                    «Добавить на главный экран».\r\n" +
        "  iPhone/iPad (Safari): «Поделиться» -> «На экран „Домой“».\r\n" +
        "  Windows (Chrome/Edge): иконка установки в адресной строке\r\n" +
        "                    или меню -> «Установить приложение».\r\n";

    private readonly IWebHostEnvironment _environment;

    public PwaController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Download()
    {
        var package = PwaPackage.Build(_environment.WebRootPath, Readme);
        return File(package, "application/zip", "pwa-admin.zip");
    }
}
