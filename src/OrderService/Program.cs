using System.Text.Json.Serialization;
using OrderService.Api;
using OrderService.Api.Dashboard;
using OrderService.Application;
using OrderService.Infrastructure;
using OrderService.Infrastructure.Configuration;
using OrderService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddGoogleSecretManager();

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Dashboard sayfası: Pages/Index.cshtml
builder.Services.AddRazorPages();

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

var app = builder.Build();

await app.InitializeDatabaseAsync();

app.UseStaticFiles();

app.MapRazorPages();
app.MapOrderEndpoints();
app.MapDashboardEndpoints();

app.Run();
