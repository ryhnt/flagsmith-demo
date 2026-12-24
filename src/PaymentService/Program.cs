using System.Text.Json.Serialization;
using PaymentService.Api;
using PaymentService.Application;
using PaymentService.Infrastructure;
using PaymentService.Infrastructure.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddGoogleSecretManager();

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.MapPaymentEndpoints();

app.Run();
