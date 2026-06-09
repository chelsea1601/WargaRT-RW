using Warga.UI.Shared.Lib;
using Warga.UI.Shared.Services;
using Warga.UI.Web.Components;
using Warga.UI.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTelerikBlazor();
builder.Services.AddScoped(s => new HttpClient
{
    BaseAddress = new Uri(builder.Configuration["AppSettings:BackEndUrl"] ?? "https://localhost:7265/")
});

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add device-specific services used by the Warga.UI.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();
builder.Services.AddScoped<ApiLib>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(Warga.UI.Shared._Imports).Assembly);

app.Run();
