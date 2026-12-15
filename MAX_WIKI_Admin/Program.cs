using MAX_WIKI_Admin.Services;
using MAX_WIKI_Core.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<AdminFuzzySearchService>();

// Статья с картинками (base64 внутри HTML) уходит одним полем формы.
// По умолчанию ASP.NET Core ограничивает значение поля 4 МБ (FormOptions.ValueLengthLimit),
// а тело запроса — ~28,6 МБ (Kestrel). Превышение даёт HTTP 400 ещё до контроллера
// (антифоргери читает форму), поэтому в логе нет исключения. Поднимаем лимиты до 100 МБ.
const long MaxArticleRequestBytes = 100L * 1024 * 1024;
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.ValueLengthLimit = (int)MaxArticleRequestBytes;
    options.MultipartBodyLengthLimit = MaxArticleRequestBytes;
    options.MultipartHeadersLengthLimit = 64 * 1024;
});
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = MaxArticleRequestBytes;
});
builder.Services.Configure<Microsoft.AspNetCore.Builder.IISServerOptions>(options =>
{
    options.MaxRequestBodySize = MaxArticleRequestBytes;
});
builder.Services.AddHostedService<DbKeepAliveService>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Строка подключения 'DefaultConnection' не найдена.");

var serverVersion = DetectServerVersion(connectionString);

builder.Services.AddDbContext<WikiDbContext>(options =>
    options.UseMySql(connectionString, serverVersion,
        mySql => mySql.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(3),
            errorNumbersToAdd: null)));

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.Cookie.Name = "upc.admin.auth";
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

var app = builder.Build();

// Создаём базу данных, таблицы и стартового администратора при первом запуске.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WikiDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
    DbInitializer.Initialize(db, message => logger.LogInformation("{Message}", message));
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Account/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Articles}/{action=Index}/{id?}");

app.Run();

// Версия MySQL определяется один раз при старте: AutoDetect внутри лямбды AddDbContext
// выполнялся бы на каждый запрос и открывал бы новое соединение.
static ServerVersion DetectServerVersion(string connectionString)
{
    for (var attempt = 1; ; attempt++)
    {
        try
        {
            return ServerVersion.AutoDetect(connectionString);
        }
        catch when (attempt < 5)
        {
            Thread.Sleep(TimeSpan.FromSeconds(3));
        }
    }
}
