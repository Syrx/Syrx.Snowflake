namespace Syrx.Commanders.Databases.Tests.Integration.DatabaseCommanderTests.SnowflakeTests
{
    [Collection(nameof(SnowflakeFixtureCollection))]
    public class SnowflakeQuery(SnowflakeFixture fixture) : Query(fixture) { }
}