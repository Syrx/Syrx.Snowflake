namespace Syrx.Snowflake.Tests.Integration;

public class SnowflakeTestFixture : IAsyncLifetime
{
    private string? _connectionString;

    /// <summary>
    /// Gets the connection string for the test Snowflake instance.
    /// Since Snowflake doesn't have a public Docker image, this will use environment variables
    /// or return a mock connection string for offline testing.
    /// </summary>
    public string ConnectionString => _connectionString ?? GetTestConnectionString();

    public async Task InitializeAsync()
    {
        // Check if we have real Snowflake credentials in environment variables
        var account = Environment.GetEnvironmentVariable("SNOWFLAKE_TEST_ACCOUNT");
        var user = Environment.GetEnvironmentVariable("SNOWFLAKE_TEST_USER");
        var password = Environment.GetEnvironmentVariable("SNOWFLAKE_TEST_PASSWORD");
        var database = Environment.GetEnvironmentVariable("SNOWFLAKE_TEST_DATABASE");
        var schema = Environment.GetEnvironmentVariable("SNOWFLAKE_TEST_SCHEMA");
        var warehouse = Environment.GetEnvironmentVariable("SNOWFLAKE_TEST_WAREHOUSE");

        if (!string.IsNullOrEmpty(account) && !string.IsNullOrEmpty(user) && !string.IsNullOrEmpty(password))
        {
            // Use real Snowflake connection
            _connectionString = $"Account={account};User={user};Password={password};Database={database ?? "TESTDB"};Schema={schema ?? "PUBLIC"};Warehouse={warehouse ?? "COMPUTE_WH"}";
            return;
        }

        // Use mock connection string for offline testing
        _connectionString = GetTestConnectionString();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        // Clean up resources if needed
        await Task.CompletedTask;
    }

    private static string GetTestConnectionString()
    {
        // Return a mock connection string for offline testing
        return "Account=testaccount;User=testuser;Password=testpass;Database=testdb;Schema=public;Warehouse=test_warehouse";
    }
}