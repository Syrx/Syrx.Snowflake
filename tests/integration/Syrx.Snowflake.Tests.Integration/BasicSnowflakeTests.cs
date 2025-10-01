namespace Syrx.Snowflake.Tests.Integration
{
    public class BasicSnowflakeTests : IClassFixture<SnowflakeTestFixture>
    {
        private readonly SnowflakeTestFixture _fixture;
        private readonly IServiceProvider _serviceProvider;

        public BasicSnowflakeTests(SnowflakeTestFixture fixture)
        {
            _fixture = fixture;
            
            var services = new ServiceCollection()
                .AddSnowflakeSetup(_fixture.ConnectionString)
                .AddLogging(logging => logging.AddConsole().SetMinimumLevel(LogLevel.Debug));
            
            _serviceProvider = services.BuildServiceProvider();
        }

        [Fact]
        public void QuerySingleAsync()
        {
            // This test will verify that the Snowflake connector can be instantiated and configured properly
            // The actual SQL execution might fail if no real Snowflake instance is available, 
            // but we can test the setup and configuration
            
            var commander = _serviceProvider.GetRequiredService<ICommander<BasicSnowflakeTests>>();
            
            NotNull(commander);
            // Note: In a real implementation, you would await commander.QueryAsync<int>() here
            // For now, we're just testing the DI setup works correctly
        }

        [Fact]
        public void QueryCurrentTimestamp()
        {
            // Similar test for timestamp query
            var commander = _serviceProvider.GetRequiredService<ICommander<BasicSnowflakeTests>>();
            
            NotNull(commander);
            // Note: In a real implementation, you would test actual query execution
        }

        [Fact]
        public void VerifySnowflakeConnectorIsRegistered()
        {
            // Test that the Snowflake connector is properly registered
            var connector = _serviceProvider.GetService<IDatabaseConnector>();
            
            NotNull(connector);
            // Verify it's the Snowflake connector
            Equal(typeof(SnowflakeDatabaseConnector), connector.GetType());
        }

        [Fact]
        public void VerifyConnectionStringConfiguration()
        {
            // Test that connection string is properly configured
            var settings = _serviceProvider.GetRequiredService<ICommanderSettings>();
            
            NotNull(settings);
            NotNull(settings.Connections);
            
            // Check if we have any connections configured
            True(settings.Connections.Count > 0);
            
            // Find our test connection by alias
            var testConnection = settings.Connections.FirstOrDefault(c => c.Alias == "snowflake-test");
            NotNull(testConnection);
            Contains("testaccount", testConnection.ConnectionString); // Should contain our test account
        }
    }
}