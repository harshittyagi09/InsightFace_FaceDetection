using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace HIMS.AIAutomation.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddAIApplicationServices(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ApplicationServiceRegistration).Assembly));
        services.AddValidatorsFromAssembly(typeof(ApplicationServiceRegistration).Assembly);
        return services;
    }
}