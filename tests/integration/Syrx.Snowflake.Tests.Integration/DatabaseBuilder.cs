namespace Syrx.Commanders.Databases.Tests.Integration.DatabaseCommanderTests.SnowflakeTests
{
    public class DatabaseBuilder
    {
        private readonly ICommander<DatabaseBuilder> _commander;

        public DatabaseBuilder(ICommander<DatabaseBuilder> commander)
        {
            _commander = commander;
        }

        public void Build()
        {
            CreateDatabase();
            Populate();
        }

        public void CreateDatabase() => _commander.Execute<int>();
        public void DropTableCreatorProcedure() => _commander.Execute<int>();
        public void CreateTableCreatorProcedure() => _commander.Execute<int>();
        public void CreateTable() => _commander.Execute<int>();
        public void DropIdentityTesterProcedure() => _commander.Execute<int>();
        public void CreateIdentityTesterProcedure() => _commander.Execute<int>();
        public void DropBulkInsertProcedure() => _commander.Execute<int>();
        public void CreateBulkInsertProcedure() => _commander.Execute<int>();
        public void DropBulkInsertAndReturnProcedure() => _commander.Execute<int>();
        public void CreateBulkInsertAndReturnProcedure() => _commander.Execute<int>();
        public void DropTableClearingProcedure() => _commander.Execute<int>();
        public void CreateTableClearingProcedure() => _commander.Execute<int>();
        public void ClearTable() => _commander.Execute<int>();
        public void Populate() => _commander.Execute<int>();
    }
}