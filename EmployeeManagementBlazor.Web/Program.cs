using EmployeeManagementBlazor.Business.Interfaces;
using EmployeeManagementBlazor.DataAccess.Authentication;
using EmployeeManagementBlazor.DataAccess.Services;
using EmployeeManagementBlazor.Web.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<IApiAccessTokenProvider, EntraApiAccessTokenProviderPlaceholder>();

var apiBaseUrl = builder.Configuration["EmployeeApi:BaseUrl"]
    ?? throw new InvalidOperationException("Configure EmployeeApi:BaseUrl in appsettings.json.");

builder.Services.AddHttpClient<IEmployeeApiService, EmployeeApiService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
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
