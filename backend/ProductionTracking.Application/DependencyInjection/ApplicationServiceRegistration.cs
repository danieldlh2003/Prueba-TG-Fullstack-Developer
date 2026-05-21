using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ProductionTracking.Application.Services;
using ProductionTracking.Application.Validators;

namespace ProductionTracking.Application.DependencyInjection;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProductionOrderService, ProductionOrderService>();
        services.AddScoped<IWindowService, WindowService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IStationService, StationService>();

        return services;
    }
}
