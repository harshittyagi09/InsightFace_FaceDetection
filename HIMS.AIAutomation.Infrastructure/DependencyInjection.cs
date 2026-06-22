using HIMS.AIAutomation.Application.Common.Interfaces;
using HIMS.AIAutomation.Infrastructure.Persistence;
using HIMS.AIAutomation.Infrastructure.Repositories;
using HIMS.AIAutomation.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HIMS.AIAutomation.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddFaceRecognitionServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        // MongoDB context (replaces DapperDbContext)
        services.AddSingleton<MongoDbContext>();

        // Repositories
        services.AddScoped<IFaceEncodingRepository, FaceEncodingRepository>();
        services.AddScoped<IFaceMatchLogRepository, FaceMatchLogRepository>();
        services.AddScoped<IFaceRecognitionConfigRepository,
            FaceRecognitionConfigRepository>();

        // Face encoding service via HTTP sidecar
        services.AddHttpClient<IFaceEncodingService, FaceEncodingService>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        return services;
    }
}
