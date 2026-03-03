using GarageSaaS.Application.Garages.Commands.CreateGarage;
using GarageSaaS.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using GarageSaaS.Application.Common.Interfaces;
using GarageSaaS.Infrastructure.Repositories;
using GarageSaaS.API.Middleware;
using GarageSaaS.Infrastructure.MultiTenancy;

var builder = WebApplication.CreateBuilder(args);

// PostgreSQL connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddScoped<ITenantProvider, TenantProvider>();
builder.Services.AddDbContext<GarageDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IApplicationDbContext>(provider =>
    provider.GetRequiredService<GarageDbContext>());
builder.Services.AddScoped<GarageSaaS.Infrastructure.MultiTenancy.TenantProvider>();
builder.Services.AddScoped<GarageSaaS.Application.Common.Interfaces.ITenantProvider>(sp =>
    sp.GetRequiredService<GarageSaaS.Infrastructure.MultiTenancy.TenantProvider>());

// Register MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateGarageCommand).Assembly));
builder.Services.AddScoped<IGarageRepository, GarageRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();






var app = builder.Build();

//middleware
app.UseMiddleware<TenantMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();