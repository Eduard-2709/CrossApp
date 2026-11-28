// using Api.Endpoints;
// using Core.Abstractions;
// using Core.Storage;
// using Scalar.AspNetCore;

// var builder = WebApplication.CreateBuilder(args);

// // >>> Lab10, Завдання 5: OpenAPI
// builder.Services.AddOpenApi();

// // >>> Lab10, Завдання 7: ProblemDetails для структурованих помилок
// builder.Services.AddProblemDetails();

// // >>> Lab10, Завдання 6: реєстрація сховища в DI (Singleton, потокобезпечне)
// builder.Services.AddSingleton<ICatalogStore, InMemoryCatalogStore>();

// var app = builder.Build();

// // >>> Lab10, Завдання 7: виняток не показує клієнтові stack trace
// app.UseExceptionHandler();
// app.UseStatusCodePages();

// // >>> Lab10, Завдання 5: OpenAPI/Scalar лише в Development
// if (app.Environment.IsDevelopment())
// {
//     app.MapOpenApi();                    // /openapi/v1.json
//     app.MapScalarApiReference();         // /scalar/v1
// }

// app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// // >>> Lab10, Завдання 2: підключення маршрутів
// app.MapProducts();

// app.Run();





using Api.Endpoints;
using Core.Abstractions;
using Infrastructure;                // >>> Lab11, Завдання 5: EfCatalogStore
using Infrastructure.Persistence;    // >>> Lab11, Завдання 3: AppDbContext
using Microsoft.Data.Sqlite;         // >>> Lab11, Завдання 4: SqliteConnectionStringBuilder
using Microsoft.EntityFrameworkCore; // >>> Lab11, Завдання 6: AddDbContext
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// >>> Lab10, Завдання 5: OpenAPI
builder.Services.AddOpenApi();

// >>> Lab10, Завдання 7: ProblemDetails для структурованих помилок
builder.Services.AddProblemDetails();

// =========================================================================
// >>> Lab11, Завдання 4 та 6: Налаштування EF Core + SQLite та реєстрація DI
// =========================================================================
var rawConnection = builder.Configuration.GetConnectionString("AppDb") ?? "Data Source=data/app.db";
var csb = new SqliteConnectionStringBuilder(rawConnection);

if (!Path.IsPathRooted(csb.DataSource))
{
    // Відносний шлях завжди від каталогу застосунку (ContentRootPath), а не від cwd
    var fullPath = Path.Combine(builder.Environment.ContentRootPath, csb.DataSource);
    Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
    csb.DataSource = fullPath;
}

// >>> Lab11, Завдання 6: DbContext Scoped
builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseSqlite(csb.ConnectionString));

// >>> Lab11, Завдання 6: Заміна InMemoryCatalogStore на EfCatalogStore (тепер Scoped)
builder.Services.AddScoped<ICatalogStore, EfCatalogStore>();
// =========================================================================

var app = builder.Build();

// >>> Lab10, Завдання 7: виняток не показує клієнтові stack trace
app.UseExceptionHandler();
app.UseStatusCodePages();

// >>> Lab11, Завдання 7: Автоматичне застосування міграцій (в Development)
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate(); // Створює app.db та застосовує міграції
    }

    // >>> Lab10, Завдання 5: OpenAPI/Scalar лише в Development
    app.MapOpenApi();                    // /openapi/v1.json
    app.MapScalarApiReference();         // /scalar/v1
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// >>> Lab10, Завдання 2: підключення маршрутів
app.MapProducts();

app.Run();