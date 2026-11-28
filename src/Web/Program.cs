using Web.Components;
using Web.Services; // >>> Lab12, Завдання 3: Додано для ProductsApiClient

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// =========================================================================
// >>> Lab12, Завдання 2 та 3: Отримання базової адреси з конфігурації та реєстрація HttpClient
// =========================================================================
var apiBaseUrl = builder.Configuration["Api:BaseUrl"] 
    ?? throw new InvalidOperationException("Не задано Api:BaseUrl у конфігурації (appsettings.json).");

builder.Services.AddHttpClient<ProductsApiClient>(client => 
{
    client.BaseAddress = new Uri(apiBaseUrl);
});
// =========================================================================

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();