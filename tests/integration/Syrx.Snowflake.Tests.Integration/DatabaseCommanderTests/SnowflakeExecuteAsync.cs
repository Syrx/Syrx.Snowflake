namespace Syrx.Commanders.Databases.Tests.Integration.DatabaseCommanderTests.SnowflakeTests
{
    [Collection(nameof(SnowflakeFixtureCollection))]
    public class SnowflakeExecuteAsync(SnowflakeFixture fixture) : ExecuteAsync(fixture) { }
}