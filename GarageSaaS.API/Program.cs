using System.Security.Cryptography.X509Certificates;
using GarageSaaS.API.Middleware;
using GarageSaaS.Application.Common.Interfaces;
using GarageSaaS.Application.Garages.Commands.CreateGarage;
using GarageSaaS.Infrastructure;
using GarageSaaS.Infrastructure.MultiTenancy;
using GarageSaaS.Infrastructure.Repositories;
using MediatR;
using GarageSaaS.Application;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// -------------------- Certificate --------------------
var pfxPath = Path.Combine(builder.Environment.ContentRootPath, "certs", "localhost-wildcard.pfx");
if (!File.Exists(pfxPath))
    throw new FileNotFoundException($"Missing cert: {pfxPath}");

var cert = X509CertificateLoader.LoadPkcs12FromFile(pfxPath, "devpass");
Console.WriteLine($"✅ Cert loaded: {cert.Subject}");
Console.WriteLine($"✅ Cert SANs: {string.Join(", ", cert.Extensions
    .OfType<System.Security.Cryptography.X509Certificates.X509SubjectAlternativeNameExtension>()
    .SelectMany(e => e.EnumerateDnsNames()))}");
Console.WriteLine($"✅ PFX Path: {pfxPath}");
Console.WriteLine($"✅ PFX Exists: {File.Exists(pfxPath)}");

builder.WebHost.ConfigureKestrel(options =>
{
    options.Listen(System.Net.IPAddress.Loopback, 7209, listen =>
    {
        listen.UseHttps(https =>
        {
            https.ServerCertificate = cert; // reuse, don't load twice
        });
    });
});

// -------------------- DB --------------------
builder.Services.AddDbContext<GarageDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<GarageDbContext>());

// -------------------- Multi-tenancy --------------------
builder.Services.AddScoped<TenantProvider>();
builder.Services.AddScoped<ITenantProvider>(sp => sp.GetRequiredService<TenantProvider>());

// -------------------- MediatR --------------------
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreateGarage).Assembly));

// -------------------- Repositories --------------------
builder.Services.AddScoped<IGarageRepository, GarageRepository>();

// -------------------- Controllers + Swagger --------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseRouting();
app.UseMiddleware<TenantMiddleware>();
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();