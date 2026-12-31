using System.Text;
using ClinicIn.Domain.Entities.AUTH;
using ClinicIn.Domain.IRepositories;
using ClinicIn.Domain.Utilities;
using ClinicIn.Infrastructure.Context;
using ClinicIn.Infrastructure.Identity;
using ClinicIn.Infrastructure.Repositories;
using ClinicIn.Services.Services.Shared;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;

namespace ClinicIn.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureLayer(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = GetConnectionString(config);

        services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<SeedDataService>();

        services.AddIdentityCore<AppUser>(options =>
        {
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;
            options.User.RequireUniqueEmail = false;
        })
        .AddEntityFrameworkStores<AppDbContext>();

        services.RemoveAll<IUserValidator<AppUser>>();
        services.AddScoped<IUserValidator<AppUser>, TenantUsernameValidator>();

        var key = config["JWT:Key"];
        if (string.IsNullOrEmpty(key) || Encoding.UTF8.GetByteCount(key) < 32)
            throw new InvalidOperationException("JWT:Key must be at least 32 characters. Set it with: dotnet user-secrets set JWT:Key <value> --project ClinicIn");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidIssuer = config["JWT:Issuer"],
                ValidAudience = config["JWT:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
            };
            options.Events = new JwtBearerEvents { OnTokenValidated = TokenValidation.ValidateAsync };
        });

        return services;
    }

    private static string GetConnectionString(IConfiguration config)
    {
        var name = ConnectionStringsKeys.CurrentConnection;
        if (name == ConnectionStringsKeys.AutoChoose)
            name = string.IsNullOrWhiteSpace(config.GetConnectionString(ConnectionStringsKeys.Production))
                ? ConnectionStringsKeys.Default
                : ConnectionStringsKeys.Production;

        var connectionString = config.GetConnectionString(name);
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException($"Connection string '{name}' not found.");

        // Production is always stored encrypted.
        return name == ConnectionStringsKeys.Production
            ? AesService.Decrypt(connectionString, AesService.ConnectionKey)
            : connectionString;
    }
}
