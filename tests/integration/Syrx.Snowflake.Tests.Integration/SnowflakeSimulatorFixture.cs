using Testcontainers.PostgreSql;

namespace Syrx.Snowflake.Tests.Integration
{
    /// <summary>
    /// Alternative test fixture using PostgreSQL as a Snowflake simulator
    /// for testing basic SQL operations and framework functionality
    /// </summary>
    public class SnowflakeSimulatorFixture : Fixture, IAsyncLifetime
    {
        private readonly PostgreSqlContainer _container;
        private readonly ILogger<SnowflakeSimulatorFixture> _logger;

        public SnowflakeSimulatorFixture()
        {
            _logger = LoggerFactory.Create(b => b
                .AddConsole()
                .AddSystemdConsole()
                .AddSimpleConsole()).CreateLogger<SnowflakeSimulatorFixture>();

            // Use PostgreSQL as a Snowflake simulator
            _container = new PostgreSqlBuilder()
                .WithLogger(_logger)
                .WithDatabase("snowflake_sim")
                .WithUsername("test")
                .WithPassword("test")
                .Build();
        }

        public async Task InitializeAsync()
        {
            await _container.StartAsync();
            
            var connectionString = _container.GetConnectionString();
            var alias = "Syrx.Snowflake";

            _logger.LogInformation($@"{new string('=', 150)}
Syrx: PostgreSQL Snowflake Simulator initialized. Details:
{new string('=', 150)}
Container ........ : {_container.Name}
Database ......... : {_container.GetDatabase()}
Username ......... : {_container.GetUsername()}
ConnectionString . : {connectionString}
{new string('=', 150)}");

            // Install with PostgreSQL connection but Snowflake-style setup
            Install(() => Installer.Install(alias, connectionString));

            // Setup database with Snowflake-compatible SQL
            try
            {
                var commander = base.ResolveCommander<DatabaseBuilder>();
                if (commander != null)
                {
                    Installer.SetupDatabase(commander);
                }

                // Set assertion messages for PostgreSQL behavior
                AssertionMessages.Add<Execute>(nameof(Execute.SupportsTransactionRollback), "division by zero");
                AssertionMessages.Add<Execute>(nameof(Execute.ExceptionsAreReturnedToCaller), "division by zero");
                AssertionMessages.Add<Execute>(nameof(Execute.SupportsRollbackOnParameterlessCalls), "division by zero");

                AssertionMessages.Add<ExecuteAsync>(nameof(ExecuteAsync.SupportsTransactionRollback), "division by zero");
                AssertionMessages.Add<ExecuteAsync>(nameof(ExecuteAsync.ExceptionsAreReturnedToCaller), "division by zero");
                AssertionMessages.Add<ExecuteAsync>(nameof(ExecuteAsync.SupportsRollbackOnParameterlessCalls), "division by zero");

                AssertionMessages.Add<Query>(nameof(Query.ExceptionsAreReturnedToCaller), "division by zero");
                AssertionMessages.Add<QueryAsync>(nameof(QueryAsync.ExceptionsAreReturnedToCaller), "division by zero");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to initialize Snowflake simulator database setup");
            }
        }

        public async Task DisposeAsync()
        {
            await _container.DisposeAsync();
            _logger.LogInformation("Snowflake simulator disposed");
        }
    }
}