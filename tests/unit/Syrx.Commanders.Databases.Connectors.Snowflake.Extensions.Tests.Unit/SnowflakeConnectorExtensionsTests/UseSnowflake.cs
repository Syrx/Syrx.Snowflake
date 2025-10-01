namespace Syrx.Commanders.Databases.Connectors.Snowflake.Extensions.Tests.Unit.SnowflakeConnectorExtensionsTests
{
    public class UseSnowflake
    {
        private IServiceCollection _services;

        public UseSnowflake()
        {
            _services = new ServiceCollection();
        }

        [Fact]
        public void Successful()
        {
            _services.UseSyrx(a => a
                .UseSnowflake(b => b
                    .AddCommand(c => c
                        .ForType<UseSnowflake>(d => d
                            .ForMethod(nameof(Successful), e => e.UseCommandText("test-command").UseConnectionAlias("test-alias"))))));

            var provider = _services.BuildServiceProvider();
            var connector = provider.GetService<IDatabaseConnector>();
            IsType<SnowflakeDatabaseConnector>(connector);
        }
    }
}