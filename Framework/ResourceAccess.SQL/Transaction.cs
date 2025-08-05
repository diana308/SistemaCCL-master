using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;

namespace ResourceAccess.SQL
{
    public class Transaction
    {


        public static System.Data.SqlClient.SqlTransaction BeginTransaction()
        {
            string connectionName = ConfigurationManager.AppSettings["defaultConnection"];
            System.Data.SqlClient.SqlConnection cnn = new System.Data.SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings[connectionName].ConnectionString);
            cnn.Open();
            return cnn.BeginTransaction();
        }


    }
}
