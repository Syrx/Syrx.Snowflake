using Microsoft.Extensions.Logging;

namespace Syrx.Commanders.Databases.Tests.Integration.DatabaseCommanderTests.SnowflakeTests
{
    public class SnowflakeFixture : Fixture, IAsyncLifetime
    {
        private readonly ILogger<SnowflakeFixture> _logger;

        public SnowflakeFixture()
        {
            _logger = LoggerFactory.Create(b => b
                .AddConsole()
                .AddSystemdConsole()
                .AddSimpleConsole()).CreateLogger<SnowflakeFixture>();
        }

        public async Task DisposeAsync()
        {
            await Task.Run(() => Console.WriteLine("SnowflakeFixture disposed"));
        }

        public async Task InitializeAsync()
        {
            // Note: Snowflake doesn't have a reliable testcontainer like SQL Server,
            // so we'll use environment variables for connection settings
            var account = Environment.GetEnvironmentVariable("SNOWFLAKE_ACCOUNT");
            var user = Environment.GetEnvironmentVariable("SNOWFLAKE_USER");
            var password = Environment.GetEnvironmentVariable("SNOWFLAKE_PASSWORD");
            var database = Environment.GetEnvironmentVariable("SNOWFLAKE_DATABASE") ?? "TESTDB";
            var schema = Environment.GetEnvironmentVariable("SNOWFLAKE_SCHEMA") ?? "PUBLIC";
            var warehouse = Environment.GetEnvironmentVariable("SNOWFLAKE_WAREHOUSE") ?? "COMPUTE_WH";

            string connectionString;
            bool hasRealCredentials = !string.IsNullOrEmpty(account) && !string.IsNullOrEmpty(user) && !string.IsNullOrEmpty(password);

            if (hasRealCredentials)
            {
                connectionString = $"Account={account};User={user};Password={password};Database={database};Schema={schema};Warehouse={warehouse}";
                _logger.LogInformation($@"{new string('=', 150)}
Syrx: Snowflake connection initialized with real credentials. Details:
{new string('=', 150)}
Account .......... : {account}
Database ......... : {database}
Schema ........... : {schema}
Warehouse ........ : {warehouse}
User ............. : {user}
{new string('=', 150)}");
            }
            else
            {
                // Use mock connection string for offline testing
                connectionString = "Account=testaccount;User=testuser;Password=testpass;Database=testdb;Schema=public;Warehouse=test_warehouse";
                _logger.LogWarning("Snowflake connection environment variables not set. Using mock connection string for testing framework setup.");
            }

            var alias = "Syrx.Snowflake";

            // Always call Install() to setup the service provider, following SqlServer pattern
            Install(() => Installer.Install(alias, connectionString));

            // Setup database if connection is available and we have real credentials
            try
            {
                if (hasRealCredentials)
                {
                    var commander = base.ResolveCommander<DatabaseBuilder>();
                    if (commander != null)
                    {
                        Installer.SetupDatabase(commander);
                    }
                }

                // Set Snowflake-specific assertion messages
                AssertionMessages.Add<Execute>(nameof(Execute.SupportsTransactionRollback), "Division by zero");
                AssertionMessages.Add<Execute>(nameof(Execute.ExceptionsAreReturnedToCaller), "Division by zero");
                AssertionMessages.Add<Execute>(nameof(Execute.SupportsRollbackOnParameterlessCalls), "Division by zero");

                AssertionMessages.Add<ExecuteAsync>(nameof(ExecuteAsync.SupportsTransactionRollback), "Division by zero");
                AssertionMessages.Add<ExecuteAsync>(nameof(ExecuteAsync.ExceptionsAreReturnedToCaller), "Division by zero");
                AssertionMessages.Add<ExecuteAsync>(nameof(ExecuteAsync.SupportsRollbackOnParameterlessCalls), "Division by zero");

                AssertionMessages.Add<Query>(nameof(Query.ExceptionsAreReturnedToCaller), "Division by zero");
                AssertionMessages.Add<QueryAsync>(nameof(QueryAsync.ExceptionsAreReturnedToCaller), "Division by zero");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to initialize Snowflake test database. Tests may be skipped but framework will be available.");
            }

            await Task.CompletedTask;
        }
    }
}