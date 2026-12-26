using StudentPanel.Components;
using StudentPanel.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Typed client do API: konfiguracja base URL z pliku appsettings.json ("StudentApi:BaseUrl").
// Dzięki temu żaden komponent nie tworzy własnego HttpClient.
builder.Services.AddHttpClient<IStudentApiClient, StudentApiClient>(client =>
{
    var baseUrl = builder.Configuration["StudentApi:BaseUrl"]
        ?? throw new InvalidOperationException("Brak wartości StudentApi:BaseUrl w konfiguracji.");
    client.BaseAddress = new Uri(baseUrl);
});

// Współdzielony stan obserwowanych studentów.
// Scoped, NIE Singleton: w Blazor Server każdy obwód (połączenie użytkownika)
// dostaje własną instancję - patrz obsługa ObservedStudentsService.
builder.Services.AddScoped<ObservedStudentsService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
