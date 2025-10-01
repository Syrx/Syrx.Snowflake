//  ============================================================================================================================= 
//  author       : david sexton (@sextondjc | sextondjc.com)
//  date         : 2017.09.29 (21:39)
//  modified     : 2025.09.28 (12:00)
//  licence      : This file is subject to the terms and conditions defined in file 'LICENSE.txt', which is part of this source code package.
//  =============================================================================================================================

using Snowflake.Data.Client;
using Syrx.Commanders.Databases.Settings;

namespace Syrx.Commanders.Databases.Connectors.Snowflake
{
    public class SnowflakeDatabaseConnector(ICommanderSettings settings) : DatabaseConnector(settings, () => SnowflakeDbFactory.Instance)
    {
    }
}