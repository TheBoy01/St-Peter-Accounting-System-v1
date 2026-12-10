using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data.EntityClient;
using System.Data.Objects;
using System.Configuration;

namespace SPASv1.DbManager.Connection
{
    public static class DbEntityManager
    {
        public static EntityConnectionStringBuilder CreateObjectContext(string configConnectionName, string entityModelName, string databaseName)
        {
            ConnectionStringSettings _conStr = ConfigurationManager.ConnectionStrings[configConnectionName];
            EntityConnectionStringBuilder entityBuilder = new EntityConnectionStringBuilder();

            string _providerConnectionString = new EntityConnectionStringBuilder(_conStr.ConnectionString).ProviderConnectionString;

            entityBuilder.Provider = "System.Data.SqlClient";
            entityBuilder.ProviderConnectionString = _providerConnectionString;
            entityBuilder.Metadata = @"res://*/" + entityModelName + ".csdl|res://*/" + entityModelName + ".ssdl|res://*/" + entityModelName + ".msl";

            return entityBuilder;
        }
    }
}
