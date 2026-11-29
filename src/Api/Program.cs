// // // // using Api.Endpoints;
// // // // using Core.Abstractions;
// // // // using Core.Storage;
// // // // using Scalar.AspNetCore;

// // // // var builder = WebApplication.CreateBuilder(args);

// // // // // >>> Lab10, Завдання 5: OpenAPI
// // // // builder.Services.AddOpenApi();

// // // // // >>> Lab10, Завдання 7: ProblemDetails для структурованих помилок
// // // // builder.Services.AddProblemDetails();

// // // // // >>> Lab10, Завдання 6: реєстрація сховища в DI (Singleton, потокобезпечне)
// // // // builder.Services.AddSingleton<ICatalogStore, InMemoryCatalogStore>();

// // // // var app = builder.Build();

// // // // // >>> Lab10, Завдання 7: виняток не показує клієнтові stack trace
// // // // app.UseExceptionHandler();
// // // // app.UseStatusCodePages();

// // // // // >>> Lab10, Завдання 5: OpenAPI/Scalar лише в Development
// // // // if (app.Environment.IsDevelopment())
// // // // {
// // // //     app.MapOpenApi();                    // /openapi/v1.json
// // // //     app.MapScalarApiReference();         // /scalar/v1
// // // // }

// // // // app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// // // // // >>> Lab10, Завдання 2: підключення маршрутів
// // // // app.MapProducts();

// // // // app.Run();





// // // using Api.Endpoints;
// // // using Core.Abstractions;
// // // using Infrastructure;                // >>> Lab11, Завдання 5: EfCatalogStore
// // // using Infrastructure.Persistence;    // >>> Lab11, Завдання 3: AppDbContext
// // // using Microsoft.Data.Sqlite;         // >>> Lab11, Завдання 4: SqliteConnectionStringBuilder
// // // using Microsoft.EntityFrameworkCore; // >>> Lab11, Завдання 6: AddDbContext
// // // using Scalar.AspNetCore;

// // // var builder = WebApplication.CreateBuilder(args);

// // // // >>> Lab10, Завдання 5: OpenAPI
// // // builder.Services.AddOpenApi();

// // // // >>> Lab10, Завдання 7: ProblemDetails для структурованих помилок
// // // builder.Services.AddProblemDetails();

// // // // =========================================================================
// // // // >>> Lab11, Завдання 4 та 6: Налаштування EF Core + SQLite та реєстрація DI
// // // // =========================================================================
// // // var rawConnection = builder.Configuration.GetConnectionString("AppDb") ?? "Data Source=data/app.db";
// // // var csb = new SqliteConnectionStringBuilder(rawConnection);

// // // if (!Path.IsPathRooted(csb.DataSource))
// // // {
// // //     // Відносний шлях завжди від каталогу застосунку (ContentRootPath), а не від cwd
// // //     var fullPath = Path.Combine(builder.Environment.ContentRootPath, csb.DataSource);
// // //     Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
// // //     csb.DataSource = fullPath;
// // // }

// // // // >>> Lab11, Завдання 6: DbContext Scoped
// // // builder.Services.AddDbContext<AppDbContext>(options => 
// // //     options.UseSqlite(csb.ConnectionString));

// // // // >>> Lab11, Завдання 6: Заміна InMemoryCatalogStore на EfCatalogStore (тепер Scoped)
// // // builder.Services.AddScoped<ICatalogStore, EfCatalogStore>();
// // // // =========================================================================

// // // // Lab12
// // // var webOrigin = builder.Configuration["Cors:WebOrigin"] ?? "http://localhost:5090";
// // // builder.Services.AddCors(options =>
// // // {
// // //     options.AddPolicy("web", policy =>
// // //         policy.WithOrigins(webOrigin).AllowAnyHeader().AllowAnyMethod());
// // // });

// // // var app = builder.Build();

// // // // >>> Lab10, Завдання 7: виняток не показує клієнтові stack trace
// // // app.UseExceptionHandler();
// // // app.UseStatusCodePages();

// // // // >>> Lab11, Завдання 7: Автоматичне застосування міграцій (в Development)
// // // if (app.Environment.IsDevelopment())
// // // {
// // //     using (var scope = app.Services.CreateScope())
// // //     {
// // //         var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
// // //         db.Database.Migrate(); // Створює app.db та застосовує міграції
// // //     }

// // //     // >>> Lab10, Завдання 5: OpenAPI/Scalar лише в Development
// // //     app.MapOpenApi();                    // /openapi/v1.json
// // //     app.MapScalarApiReference();         // /scalar/v1
// // // }

// // // app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// // // // >>> Lab10, Завдання 2: підключення маршрутів
// // // app.MapProducts();

// // // app.Run();






// // using Api.Endpoints;
// // using Core.Abstractions;
// // using Infrastructure;
// // using Infrastructure.Persistence;
// // using Microsoft.Data.Sqlite;
// // using Microsoft.EntityFrameworkCore;
// // using Scalar.AspNetCore;

// // var builder = WebApplication.CreateBuilder(args);

// // // =========================================================================
// // // 1. Налаштування сервісів (DI)
// // // =========================================================================

// // // >>> Lab10, Завдання 5: OpenAPI
// // builder.Services.AddOpenApi();

// // // >>> Lab10, Завдання 7: ProblemDetails для структурованих помилок
// // builder.Services.AddProblemDetails();

// // // >>> Lab11, Завдання 4 та 6: Налаштування EF Core + SQLite
// // var rawConnection = builder.Configuration.GetConnectionString("AppDb") ?? "Data Source=data/app.db";
// // var csb = new SqliteConnectionStringBuilder(rawConnection);
// // if (!Path.IsPathRooted(csb.DataSource))
// // {
// //     var fullPath = Path.Combine(builder.Environment.ContentRootPath, csb.DataSource);
// //     Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
// //     csb.DataSource = fullPath;
// // }

// // builder.Services.AddDbContext<AppDbContext>(options => 
// //     options.UseSqlite(csb.ConnectionString));

// // builder.Services.AddScoped<ICatalogStore, EfCatalogStore>();

// // // >>> Lab12, Завдання 4: Налаштування CORS-політики для Web-клієнта
// // var webOrigin = builder.Configuration["Cors:WebOrigin"] ?? "http://localhost:5090";
// // builder.Services.AddCors(options =>
// // {
// //     options.AddPolicy("web", policy =>
// //         policy.WithOrigins(webOrigin)
// //               .AllowAnyHeader()
// //               .AllowAnyMethod());
// // });

// // var app = builder.Build();

// // // =========================================================================
// // // 2. Конвеєр обробки запитів (Middleware Pipeline)
// // // =========================================================================

// // // >>> Lab10, Завдання 7: Перехоплення винятків (приховує stack trace)
// // app.UseExceptionHandler();
// // app.UseStatusCodePages();

// // // >>> Lab11, Завдання 7 та Lab10, Завдання 5: Налаштування для Development
// // if (app.Environment.IsDevelopment())
// // {
// //     // Автоматичне застосування міграцій при старті
// //     using (var scope = app.Services.CreateScope())
// //     {
// //         var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
// //         db.Database.Migrate(); 
// //     }

// //     app.MapOpenApi();                    // /openapi/v1.json
// //     app.MapScalarApiReference();         // /scalar/v1
// // }

// // // >>> Lab12, Завдання 4: Увімкнення CORS (ОБОВ'ЯЗКОВО до маршрутів!)
// // app.UseCors("web");

// // // =========================================================================
// // // 3. Маршрути (Endpoints)
// // // =========================================================================

// // app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// // // >>> Lab10, Завдання 2: Підключення маршрутів Products
// // app.MapProducts();

// // app.Run();






// using System.Text.Json;
// using Api.Endpoints;
// using Core.Abstractions;
// using Infrastructure;
// using Infrastructure.Persistence;
// using Microsoft.Data.Sqlite;
// using Microsoft.EntityFrameworkCore;
// using Scalar.AspNetCore;

// var builder = WebApplication.CreateBuilder(args);

// // =========================================================================
// // 1. Налаштування сервісів (DI)
// // =========================================================================

// // >>> Lab13, Завдання 2.1: Єдиний стиль імен JSON (camelCase)
// builder.Services.ConfigureHttpJsonOptions(options =>
// {
//     options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
// });

// // >>> Lab10, Завдання 5: OpenAPI
// builder.Services.AddOpenApi();

// // >>> Lab10, Завдання 7 та Lab13, Завдання 2.2: ProblemDetails для структурованих помилок
// builder.Services.AddProblemDetails();

// // >>> Lab11, Завдання 4 та 6: Налаштування EF Core + SQLite
// var rawConnection = builder.Configuration.GetConnectionString("AppDb") ?? "Data Source=data/app.db";
// var csb = new SqliteConnectionStringBuilder(rawConnection);
// if (!Path.IsPathRooted(csb.DataSource))
// {
//     var fullPath = Path.Combine(builder.Environment.ContentRootPath, csb.DataSource);
//     Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
//     csb.DataSource = fullPath;
// }

// builder.Services.AddDbContext<AppDbContext>(options =>
//     options.UseSqlite(csb.ConnectionString));

// builder.Services.AddScoped<ICatalogStore, EfCatalogStore>();

// // >>> Lab12, Завдання 4: Налаштування CORS-політики для Web-клієнта
// var webOrigin = builder.Configuration["Cors:WebOrigin"] ?? "http://localhost:5090";
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("web", policy =>
//         policy.WithOrigins(webOrigin)
//               .AllowAnyHeader()
//               .AllowAnyMethod());
// });

// var app = builder.Build();

// // =========================================================================
// // 2. Конвеєр обробки запитів (Middleware Pipeline)
// // =========================================================================

// // >>> Lab13, Завдання 2.4: Приховування stack trace в Production
// if (!app.Environment.IsDevelopment())
// {
//     app.UseExceptionHandler();
// }
// else
// {
//     // У Development ми можемо дозволити показ деталей для дебагу
//     app.UseExceptionHandler();
// }

// app.UseStatusCodePages();

// // >>> Lab11, Завдання 7 та Lab10, Завдання 5: Налаштування для Development
// if (app.Environment.IsDevelopment())
// {
//     // Автоматичне застосування міграцій при старті
//     using (var scope = app.Services.CreateScope())
//     {
//         var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//         db.Database.Migrate();
//     }

//     app.MapOpenApi();                    // /openapi/v1.json
//     app.MapScalarApiReference();         // /scalar/v1
// }

// // >>> Lab12, Завдання 4: Увімкнення CORS (ОБОВ'ЯЗКОВО до маршрутів!)
// app.UseCors("web");

// // =========================================================================
// // 3. Маршрути (Endpoints)
// // =========================================================================

// app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// // >>> Lab10, Завдання 2: Підключення маршрутів Products
// app.MapProducts();

// app.Run();






using System.Text.Json;
using Api.Endpoints;
using Core.Abstractions;
using Infrastructure;
using Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// =========================================================================
// 1. Налаштування сервісів (DI)
// =========================================================================

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

var rawConnection = builder.Configuration.GetConnectionString("AppDb") ?? "Data Source=data/app.db";
var csb = new SqliteConnectionStringBuilder(rawConnection);
if (!Path.IsPathRooted(csb.DataSource))
{
    var fullPath = Path.Combine(builder.Environment.ContentRootPath, csb.DataSource);
    Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
    csb.DataSource = fullPath;
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(csb.ConnectionString));

builder.Services.AddScoped<ICatalogStore, EfCatalogStore>();

var webOrigin = builder.Configuration["Cors:WebOrigin"] ?? "http://localhost:5090";
builder.Services.AddCors(options =>
{
    options.AddPolicy("web", policy =>
        policy.WithOrigins(webOrigin)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// =========================================================================
// 2. Конвеєр обробки запитів (Middleware Pipeline)
// =========================================================================

app.UseExceptionHandler();
app.UseStatusCodePages();

// =========================================================================
// >>> Lab14, Завдання 4: Застосування міграцій (винесено з умови Development)
// =========================================================================
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate(); // Створює app.db та застосовує міграції
}
// =========================================================================

// >>> Lab10, Завдання 5: OpenAPI/Scalar лише в Development
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                    // /openapi/v1.json
    app.MapScalarApiReference();         // /scalar/v1
}

app.UseCors("web");

// =========================================================================
// 3. Маршрути (Endpoints)
// =========================================================================

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapProducts();

app.Run();