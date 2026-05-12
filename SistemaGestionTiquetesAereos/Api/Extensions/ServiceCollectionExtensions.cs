using AirlineTicketSystem.Api.Mappings;
namespace AirlineTicketSystem.Api.Extensions;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.AddApiMappings();
        return services;
    }
}