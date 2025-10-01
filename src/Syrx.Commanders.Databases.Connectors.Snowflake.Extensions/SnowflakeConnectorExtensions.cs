// ========================================================================================================================================================
// author      : david sexton (@sextondjc | sextondjc.com)
// modified    : 2025.09.28 (12:00)
// site        : https://www.github.com/syrx
// ========================================================================================================================================================

using Microsoft.Extensions.DependencyInjection;

namespace Syrx.Commanders.Databases.Connectors.Snowflake.Extensions
{
    public static class SnowflakeConnectorExtensions
    {
        public static SyrxBuilder UseSnowflake(
            this SyrxBuilder builder,
            Action<CommanderSettingsBuilder> factory,
            ServiceLifetime lifetime = ServiceLifetime.Transient)
        {
            var options = CommanderSettingsBuilderExtensions.Build(factory);
            builder.ServiceCollection
                .AddTransient<ICommanderSettings, CommanderSettings>(a => options)
                .AddReader(lifetime) // add reader
                .AddSnowflake(lifetime) // add connector
                .AddDatabaseCommander(lifetime);
            
            return builder;
        }
        
    }
}