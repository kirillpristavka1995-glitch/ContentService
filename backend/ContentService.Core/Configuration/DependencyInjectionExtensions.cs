using ContentService.Core.EndpointsSettings;

namespace ContentService.Core.Configuration;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        return services
            .AddOpenApiSpec()
            .AddEndpoints(typeof(Program).Assembly);
    }

    private static IServiceCollection AddOpenApiSpec(this IServiceCollection services)
    {
        services.AddOpenApi();

        services.AddSwaggerGen();

        return services;
    }
}