namespace Syrx.Commanders.Databases.Tests.Integration.DatabaseCommanderTests.SnowflakeTests
{
    public static class SnowflakeCommandStrings
    {
        public static class Setup
        {
            public const string CreateDatabase = @"
                CREATE TABLE IF NOT EXISTS poco (
                    id INTEGER IDENTITY PRIMARY KEY,
                    name VARCHAR(50),
                    value VARCHAR(36)
                )";

            public const string DropTableCreatorProcedure = "-- No stored procedures needed for Snowflake";
            public const string CreateTableCreatorProcedure = "-- No stored procedures needed for Snowflake";
            public const string CreateTable = "-- Table creation handled in CreateDatabase";
            public const string ClearTable = "DELETE FROM poco";
            public const string Populate = @"
                INSERT INTO poco (name, value) 
                SELECT 'name.' || seq4() as name, UUID_STRING() as value 
                FROM TABLE(GENERATOR(ROWCOUNT => 100))";
        }

        public static class Query
        {
            public static class Multimap
            {
                public const string ExceptionsAreReturnedToCaller = "SELECT 1/0 as result";
                public const string SingleType = "SELECT id, name, value FROM poco WHERE id <= 10";
                public const string SingleTypeWithParameters = "SELECT id, name, value FROM poco WHERE id = ?";
                public const string TwoTypes = @"
                    SELECT id, name, value FROM poco WHERE id <= 5;
                    SELECT id, name, value FROM poco WHERE id > 5 AND id <= 10";
                public const string TwoTypesWithParameters = @"
                    SELECT id, name, value FROM poco WHERE id <= ?;
                    SELECT id, name, value FROM poco WHERE id > ? AND id <= (? * 2)";
            }

            public static class Multiple
            {
                public const string OneTypeMultiple = "SELECT id, name, value FROM poco WHERE id <= 10";
                public const string TwoTypeMultiple = @"
                    SELECT id, name, value FROM poco WHERE id <= 5;
                    SELECT id, name, value FROM poco WHERE id > 5 AND id <= 10";
            }
        }

        public static class Execute
        {
            public const string ExceptionsAreReturnedToCaller = "SELECT 1/0 as result";
            public const string SupportParameterlessCalls = "INSERT INTO poco (name, value) VALUES ('test', UUID_STRING())";
            public const string Successful = "INSERT INTO poco (name, value) VALUES (?, ?)";
            public const string SingleType = "INSERT INTO poco (name, value) VALUES (?, ?)";
        }
    }
}