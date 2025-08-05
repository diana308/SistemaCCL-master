using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceAccess.SQL;

namespace CCL.ResourceAccess
{
    public class Transaction
    {
        static System.Data.SqlClient.SqlConnection persistentcnn;

        public static System.Data.SqlClient.SqlTransaction BeginPersistentTransaction()
        {

            if (persistentcnn == null)
            {
                string connectionString = DefaultCon.DefaultConString(); // 14 agosto 2019
               
                //string connectionName = ConfigurationManager.AppSettings["defaultConnection"];
                persistentcnn = new System.Data.SqlClient.SqlConnection(connectionString); //ConfigurationManager.ConnectionStrings[connectionName].ConnectionString




            }
            if (persistentcnn.State != System.Data.ConnectionState.Open)
            {
                persistentcnn.Open();
            }
            return persistentcnn.BeginTransaction();
        }


        public static void ClosePersistentConnection()
        {
            if (persistentcnn != null && persistentcnn.State != System.Data.ConnectionState.Closed)
            {
                persistentcnn.Close();
                persistentcnn.Dispose();
                persistentcnn = null;
            }
        }


        public static System.Data.SqlClient.SqlTransaction BeginTransaction()
        {
            string connectionString = DefaultCon.DefaultConString();

            //string connectionName = ConfigurationManager.AppSettings["defaultConnection"];
            System.Data.SqlClient.SqlConnection cnn = new System.Data.SqlClient.SqlConnection(connectionString);//ConfigurationManager.ConnectionStrings[connectionName].ConnectionString
            cnn.Open();
            return cnn.BeginTransaction();

        }
    }
}
