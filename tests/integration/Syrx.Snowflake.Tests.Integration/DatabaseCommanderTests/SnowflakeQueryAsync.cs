namespace Syrx.Commanders.Databases.Tests.Integration.DatabaseCommanderTests.SnowflakeTests
{
    [Collection(nameof(SnowflakeFixtureCollection))]
    public class SnowflakeQueryAsync(SnowflakeFixture fixture) : QueryAsync(fixture) { }
}