using Mapster;
using MapsterMapper;
namespace AirlineTicketSystem.Api.Mappings;
public static class MappingConfig
{
    public static IServiceCollection AddApiMappings(this IServiceCollection services)
    {
        var config = TypeAdapterConfig.GlobalSettings;
        config.Default.IgnoreNullValues(true);
        services.AddSingleton(config);
        services.AddScoped<IMapper, ServiceMapper>();
        return services;
    }
}