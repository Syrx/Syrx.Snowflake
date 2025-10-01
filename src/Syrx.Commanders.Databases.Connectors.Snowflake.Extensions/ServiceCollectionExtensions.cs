// ========================================================================================================================================================
// author      : david sexton (@sextondjc | sextondjc.com)
// modified    : 2025.09.28 (12:00)
// site        : https://www.github.com/syrx
// ========================================================================================================================================================

using Microsoft.Extensions.DependencyInjection;

namespace Syrx.Commanders.Databases.Connectors.Snowflake.Extensions
{
    public static class ServiceCollectionExtensions
    {
        internal static IServiceCollection AddSnowflake(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Transient)
        {
            return services.TryAddToServiceCollection(
                typeof(IDatabaseConnector),
                typeof(SnowflakeDatabaseConnector),
                lifetime);
        }
    }
}