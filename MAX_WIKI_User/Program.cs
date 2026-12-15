using MAX_WIKI_Core.Data;
using MAX_WIKI_Core.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<FuzzySearchService>();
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

var app = builder.Build();

// Создаём базу данных и таблицы при первом запуске, если их ещё нет.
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
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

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
