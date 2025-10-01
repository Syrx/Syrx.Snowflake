# Snowflake Testing Guide

## Option 1: Snowflake Trial Account (Recommended)

1. **Sign up for free trial**: https://trial.snowflake.com/
   - 30-day free trial with $400 credit
   - Full Snowflake functionality
   - No Docker required

2. **Set environment variables**:
   ```powershell
   $env:SNOWFLAKE_ACCOUNT="your-account-locator"
   $env:SNOWFLAKE_USER="your-username"
   $env:SNOWFLAKE_PASSWORD="your-password"
   $env:SNOWFLAKE_DATABASE="TEST_DB"
   $env:SNOWFLAKE_SCHEMA="PUBLIC"
   $env:SNOWFLAKE_WAREHOUSE="COMPUTE_WH"
   ```

3. **Run integration tests**:
   ```powershell
   dotnet test tests\integration\Syrx.Snowflake.Tests.Integration\
   ```

## Option 2: Mock Testing (Current Implementation)

The integration tests already support mock testing with fake connection strings:
- Tests framework initialization ✅
- Tests dependency injection ✅  
- Tests configuration setup ✅
- Connection-dependent tests will be skipped

## Option 3: Alternative Databases for Development

For local development, you could test the framework patterns using:

### PostgreSQL (Similar SQL Syntax)
```powershell
docker run -d --name test-postgres -e POSTGRES_PASSWORD=test -p 5432:5432 postgres:15
```

### SQL Server (Existing Implementation)
```powershell
docker run -d --name test-sqlserver -e 'ACCEPT_EULA=Y' -e 'SA_PASSWORD=TestPass123!' -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
```

## Current Test Status

✅ **Framework Integration**: Working correctly
✅ **Basic Tests**: 4/4 passing  
✅ **Dependency Injection**: Properly configured
⚠️ **SQL Command Coverage**: Limited (can be expanded)
❌ **Database Connection**: Requires real Snowflake instance

## Why No Docker for Snowflake?

- Snowflake is cloud-native SaaS only
- No on-premise or containerized version
- Architecture is distributed across cloud providers
- Uses proprietary columnar storage format