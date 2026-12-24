using System.Text.Json.Serialization;
using BillingService.Api;
using BillingService.Application;
using BillingService.Infrastructure;

// BillingService: PaymentService'in yerini alacak yeni ödeme servisi.
// PaymentService ile AYNI HTTP sözleşmesini sunar (POST /payments, GET /payments, GET /payments/terms),
// böylece OrderService, bir flag ile çağrılarını bu servise kaydırabilir.
var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services
    .AddApplication()
    .AddInfrastructure();

var app = builder.Build();

app.MapPaymentEndpoints();

app.Run();
