using ClinicIn.Services.Config;
using ClinicIn.Services.Services.Auth;
using ClinicIn.Services.Services.Clinic;
using ClinicIn.Services.Services.Shared;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicIn.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddServicesLayer(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<JWT>(config.GetSection("JWT"));

        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IPageAccessService, PageAccessService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<ICompaniesService, CompaniesService>();
        services.AddScoped<IBranchesService, BranchesService>();
        services.AddScoped<ISystemPagesService, SystemPagesService>();
        services.AddScoped<IPatientsService, PatientsService>();
        services.AddScoped<IDoctorsService, DoctorsService>();

        return services;
    }
}
