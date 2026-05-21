using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductionTracking.Application.Interfaces.Persistence;
using ProductionTracking.Application.Interfaces.Security;
using ProductionTracking.Application.Interfaces.Services;
using ProductionTracking.Infrastructure.Persistence;
using ProductionTracking.Infrastructure.Security;
using ProductionTracking.Infrastructure.Services;

namespace ProductionTracking.Infrastructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

        services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IStationRepository, StationRepository>();
        services.AddScoped<IProductionOrderRepository, ProductionOrderRepository>();
        services.AddScoped<IWindowRepository, WindowRepository>();
        services.AddScoped<IWindowMovementRepository, WindowMovementRepository>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<IQrCodeService, QrCodeService>();

        return services;
    }
}
