namespace Syrx.Commanders.Databases.Tests.Integration.DatabaseCommanderTests.SnowflakeTests
{
    public static class SnowflakeSetupExtensions
    {
        public static SyrxBuilder SetupSnowflake(this SyrxBuilder builder, string alias, string connectionString)
        {
            return builder.UseSnowflake(
                            b => b
                            .AddConnectionString(alias, connectionString)
                            .AddSetupBuilderOptions(alias)
                            .AddQueryMultimap(alias)
                            .AddQueryMultiple(alias)
                            .AddExecute(alias));
        }

        public static CommanderSettingsBuilder AddSetupBuilderOptions(this CommanderSettingsBuilder builder, string alias)
        {
            return builder.AddCommand(
                a => a.ForType<DatabaseBuilder>(
                    b => b
                    .ForMethod(
                        nameof(DatabaseBuilder.CreateDatabase), c => c
                        .UseConnectionAlias(alias)
                        .UseCommandText(SnowflakeCommandStrings.Setup.CreateDatabase))
                    .ForMethod(
                        nameof(DatabaseBuilder.DropTableCreatorProcedure), c => c
                        .UseConnectionAlias(alias)
                        .UseCommandText(SnowflakeCommandStrings.Setup.DropTableCreatorProcedure))
                    .ForMethod(
                        nameof(DatabaseBuilder.CreateTableCreatorProcedure), c => c
                        .UseConnectionAlias(alias)
                        .UseCommandText(SnowflakeCommandStrings.Setup.CreateTableCreatorProcedure))
                    .ForMethod(
                        nameof(DatabaseBuilder.CreateTable), c => c
                        .UseConnectionAlias(alias)
                        .UseCommandText(SnowflakeCommandStrings.Setup.CreateTable))
                    .ForMethod(
                        nameof(DatabaseBuilder.DropIdentityTesterProcedure), c => c
                        .UseConnectionAlias(alias)
                        .UseCommandText(SnowflakeCommandStrings.Setup.DropTableCreatorProcedure))
                    .ForMethod(
                        nameof(DatabaseBuilder.CreateIdentityTesterProcedure), c => c
                        .UseConnectionAlias(alias)
                        .UseCommandText(SnowflakeCommandStrings.Setup.CreateTableCreatorProcedure))
                    .ForMethod(
                        nameof(DatabaseBuilder.DropBulkInsertProcedure), c => c
                        .UseConnectionAlias(alias)
                        .UseCommandText(SnowflakeCommandStrings.Setup.DropTableCreatorProcedure))
                    .ForMethod(
                        nameof(DatabaseBuilder.CreateBulkInsertProcedure), c => c
                        .UseConnectionAlias(alias)
                        .UseCommandText(SnowflakeCommandStrings.Setup.CreateTableCreatorProcedure))
                    .ForMethod(
                        nameof(DatabaseBuilder.DropBulkInsertAndReturnProcedure), c => c
                        .UseConnectionAlias(alias)
                        .UseCommandText(SnowflakeCommandStrings.Setup.DropTableCreatorProcedure))
                    .ForMethod(
                        nameof(DatabaseBuilder.CreateBulkInsertAndReturnProcedure), c => c
                        .UseConnectionAlias(alias)
                        .UseCommandText(SnowflakeCommandStrings.Setup.CreateTableCreatorProcedure))
                    .ForMethod(
                        nameof(DatabaseBuilder.DropTableClearingProcedure), c => c
                        .UseConnectionAlias(alias)
                        .UseCommandText(SnowflakeCommandStrings.Setup.DropTableCreatorProcedure))
                    .ForMethod(
                        nameof(DatabaseBuilder.CreateTableClearingProcedure), c => c
                        .UseConnectionAlias(alias)
                        .UseCommandText(SnowflakeCommandStrings.Setup.CreateTableCreatorProcedure))
                    .ForMethod(
                        nameof(DatabaseBuilder.ClearTable), c => c
                        .UseConnectionAlias(alias)
                        .UseCommandText(SnowflakeCommandStrings.Setup.ClearTable))
                    .ForMethod(
                        nameof(DatabaseBuilder.Populate), c => c
                        .UseConnectionAlias(alias)
                        .UseCommandText(SnowflakeCommandStrings.Setup.Populate))
                    ));
        }

        public static CommanderSettingsBuilder AddQueryMultimap(this CommanderSettingsBuilder builder, string alias)
        {
            return builder.AddCommand(
                    b => b.ForType<Query>(
                        c => c
                        .ForMethod(
                            nameof(Query.ExceptionsAreReturnedToCaller), d => d
                            .UseConnectionAlias(alias)
                            .UseCommandText(SnowflakeCommandStrings.Query.Multimap.ExceptionsAreReturnedToCaller))
                        .ForMethod(
                            nameof(Query.SingleType), d => d
                            .UseConnectionAlias(alias)
                            .UseCommandText(SnowflakeCommandStrings.Query.Multimap.SingleType))
                        .ForMethod(
                            nameof(Query.SingleTypeWithParameters), d => d
                            .UseConnectionAlias(alias)
                            .UseCommandText(SnowflakeCommandStrings.Query.Multimap.SingleTypeWithParameters))
                        .ForMethod(
                            nameof(Query.TwoTypes), d => d
                            .UseConnectionAlias(alias)
                            .UseCommandText(SnowflakeCommandStrings.Query.Multimap.TwoTypes))
                        .ForMethod(
                            nameof(Query.TwoTypesWithParameters), d => d
                            .UseConnectionAlias(alias)
                            .UseCommandText(SnowflakeCommandStrings.Query.Multimap.TwoTypesWithParameters))));
        }

        public static CommanderSettingsBuilder AddQueryMultiple(this CommanderSettingsBuilder builder, string alias)
        {
            return builder.AddCommand(
                b => b.ForType<Query>(c => c
                .ForMethod(
                    nameof(Query.OneTypeMultiple), d => d
                    .UseConnectionAlias(alias)
                    .UseCommandText(SnowflakeCommandStrings.Query.Multiple.OneTypeMultiple))
                .ForMethod(
                    nameof(Query.TwoTypeMultiple), d => d
                    .UseConnectionAlias(alias)
                    .UseCommandText(SnowflakeCommandStrings.Query.Multiple.TwoTypeMultiple))));
        }

        public static CommanderSettingsBuilder AddExecute(this CommanderSettingsBuilder builder, string alias)
        {
            return builder.AddCommand(
                b => b.ForType<Execute>(c => c
                .ForMethod(
                    nameof(Execute.ExceptionsAreReturnedToCaller), d => d
                    .UseConnectionAlias(alias)
                    .UseCommandText(SnowflakeCommandStrings.Execute.ExceptionsAreReturnedToCaller))
                .ForMethod(
                    nameof(Execute.SupportParameterlessCalls), d => d
                    .UseConnectionAlias(alias)
                    .UseCommandText(SnowflakeCommandStrings.Execute.SupportParameterlessCalls))
                .ForMethod(
                    nameof(Execute.Successful), d => d
                    .UseConnectionAlias(alias)
                    .UseCommandText(SnowflakeCommandStrings.Execute.Successful))
                .ForMethod(
                    nameof(Execute.SingleType), d => d
                    .UseConnectionAlias(alias)
                    .UseCommandText(SnowflakeCommandStrings.Execute.SingleType))));
        }
    }
}

namespace Syrx.Snowflake.Tests.Integration
{
    public static class BasicSnowflakeSetupExtensions
    {
        public static IServiceCollection AddSnowflakeSetup(this IServiceCollection services, string connectionString)
        {
            return services.UseSyrx(syrx => syrx
                .UseSnowflake(snowflake => snowflake
                    .AddConnectionString("snowflake-test", connectionString)
                    .AddBasicCommands()));
        }

        private static CommanderSettingsBuilder AddBasicCommands(this CommanderSettingsBuilder builder)
        {
            return builder.AddCommand(types => types
                .ForType<BasicSnowflakeTests>(methods => methods
                    .ForMethod(nameof(BasicSnowflakeTests.QuerySingleAsync), command => command
                        .UseConnectionAlias("snowflake-test")
                        .UseCommandText("SELECT 1 as Number"))
                    .ForMethod(nameof(BasicSnowflakeTests.QueryCurrentTimestamp), command => command
                        .UseConnectionAlias("snowflake-test")
                        .UseCommandText("SELECT CURRENT_TIMESTAMP() as CurrentTime"))));
        }
    }
}