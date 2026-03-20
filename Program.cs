using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StressTestProject.DTOs;
using StressTestProject.Interfaces;
using StressTestProject.Services;
using System;
using System.Security.Cryptography.X509Certificates;



var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient<IAccountService, AccountService>(client =>
{
    client.BaseAddress = new Uri("https://gw.api.alphabank.eu/api/sandbox/accounts/v1/");
});
builder.Services.AddHttpClient<IPaymentService, PaymentService>(client =>
{
    client.BaseAddress = new Uri("https://gw.api.alphabank.eu/api/sandbox/payments/v1/transfers/");
});
builder.Services.AddHttpClient<IFundsConfirmation, FundsConfirmation>(client =>
{
    client.BaseAddress = new Uri("https://gw.api.alphabank.eu/api/sandbox/funds-confirmation/v1/");
});
builder.Services.AddHttpClient<IGeneralInfo, GeneralInfo>(client =>
{
    client.BaseAddress = new Uri("https://gw.api.alphabank.eu/api/sandbox/open-data/v1/");
});
builder.Services.Configure<ClientSettings>(
    builder.Configuration.GetSection("Client")
);
builder.Services.Configure<UserSettings>(
    builder.Configuration.GetSection("UsersIndividual")
);
builder.Services.Configure<UserCompSettings>(
    builder.Configuration.GetSection("UsersCompany")
);
builder.Services.Configure<JsonSettings>(
    builder.Configuration.GetSection("Json")
);
builder.Services.AddHttpClient<IAuthService, AuthService>(c =>
{
    c.BaseAddress = new Uri("https://gw.api.alphabank.eu/");
});
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IPlaywrightService, PlaywrightService>();
builder.Services.AddSingleton<IHelperMethods, HelperMethods>();

builder.Services.Configure<SigningCertificate>(
    builder.Configuration.GetSection("SigningCertificate")
);

var thumbprints = builder.Configuration.GetSection("SigningCertificate:Thumbprints").Get<List<string>>();
var signingCerts = new List<X509Certificate2>();
if (thumbprints == null || !thumbprints.Any())
{
    throw new InvalidDataException("SigningCertificate:Thumbprints is empty in application settings!");
}
builder.Services.AddSingleton<ICertificatesStore, LocalMachineCertificateStore>();
var certificatesService = builder.Services.BuildServiceProvider().GetService<ICertificatesStore>();
foreach (var thumbprint in thumbprints)
{
    var certificate = await certificatesService.GetCertificateAsync(thumbprint);
    DateTime certExpirationDateUtc = certificate.NotAfter.ToUniversalTime();
    if (!(certExpirationDateUtc <= DateTime.UtcNow))
    {
        signingCerts.Add(certificate);
    }
}

var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();