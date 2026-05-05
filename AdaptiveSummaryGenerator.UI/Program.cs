using AdaptiveSummaryGenerator.UI.Services;
using AdaptiveSummaryGenerator.UI.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<AppState>();

//builder.Services.AddScoped<ISummaryService, DummySummaryService>();
builder.Services.AddHttpClient<ISummaryService, RealSummaryService>(client =>
{
    var baseUrl = builder.Configuration["BackendApi:BaseUrl"]
                  ?? "http://localhost:5183/";
    client.BaseAddress = new Uri(baseUrl);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
