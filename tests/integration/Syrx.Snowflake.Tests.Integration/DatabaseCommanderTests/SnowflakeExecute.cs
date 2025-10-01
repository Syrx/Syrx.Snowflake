namespace Syrx.Commanders.Databases.Tests.Integration.DatabaseCommanderTests.SnowflakeTests
{
    [Collection(nameof(SnowflakeFixtureCollection))]
    public class SnowflakeExecute(SnowflakeFixture fixture) : Execute(fixture) { }
}