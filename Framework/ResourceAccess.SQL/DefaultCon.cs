using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;


namespace ResourceAccess.SQL
{
    public static class DefaultCon
    {

        public static string DefaultConString()
        {
            string ConnectionString = string.Empty;
            try
            {

                string connectionName = ConfigurationManager.AppSettings["defaultConnection"]; //Cfdi | CfdiTest

                /*
                ConnectionString = ConfigurationManager.ConnectionStrings[connectionName].ConnectionString;
                               //Data Source=10.254.119.2 c3JvY2hh  Y3lzLTE5ODI=
                             //Data Source=LAPTOP-QVB80LJ5\\SQLEXPRESS   dWFwaWNjbA==   TVNTUUxTZXJ2ZXJfMjAyMQ==

                */

                /*
                 
                  LAPTOP-QVB80LJ5\\SQLEXPRESS
                  DESKTOP-7T7IM91    Local Claudia
                 
                */


                //ConnectionString = "Data Source=DESKTOP-SG3STJE;Initial Catalog=CCL;" +
                //    base64Decode("VXNlciBJZA==") + "=" + base64Decode("dWFwaWNjbA==") + ";" + base64Decode("UGFzc3dvcmQ=") + " = " + "MSSQLServer_2021" + ";Pooling = true; Max Pool Size = 100; ";


                /*
                ConnectionString = "Data Source=LAPTOP-QVB80LJ5\\SQLEXPRESS;Initial Catalog=CCL;" +
                    base64Decode("VXNlciBJZA==") + "=" + base64Decode("dWFwaWNjbA==") + ";" + base64Decode("UGFzc3dvcmQ=") + " = " + "MSSQLServer_2021" + ";Pooling = true; Max Pool Size = 100; ";
                */

                /*
                ConnectionString = "Data Source=LAPTOP-LLHBPSU6;Initial Catalog=CCL;" +
                    base64Decode("VXNlciBJZA==") + "=" + base64Decode("dWFwaWNjbA==") + ";" + base64Decode("UGFzc3dvcmQ=") + " = " + "MSSQLServer_2021" + ";Pooling = true; Max Pool Size = 100; ";
                */


                /*uccl: prod*/
                ConnectionString = "Data Source=172.31.113.158,56393\\CCLDB;Initial Catalog=CCL;" +
                  base64Decode("VXNlciBJZA==") + "=" + base64Decode("dWNjbGFwaQ==") + ";" +
                  base64Decode("UGFzc3dvcmQ=") + " = " + base64Decode("VWFwaWNjbCUyMDIy") + ";Pooling=true;Max Pool Size=100; ";



                /*productivo
                ConnectionString = "Data Source=10.254.119.2;Initial Catalog=CCL;" +
                    base64Decode("VXNlciBJZA==") + "=" + base64Decode("c3JvY2hh") +  ";" + base64Decode( "UGFzc3dvcmQ=") + " = " + base64Decode("Y3lzLTE5ODI=") + ";Pooling = true; Max Pool Size = 100; ";
                */
                // azure
                /* ConnectionString = "Data Source=srvccl.database.windows.net;Initial Catalog=CCL;" +
                    base64Decode("VXNlciBJZA==") + "=" + base64Decode("c3J2Y2NsdWFkbWlu") + ";" + base64Decode("UGFzc3dvcmQ=") + " = " + base64Decode("U0MzNzRVQ1QzWHhZY2Rw") + ";Pooling = true; Max Pool Size = 100; ";
                */

                //ConnectionString = "Data Source=srvccl.database.windows.net;Initial Catalog=CCL;User Id=srvccluadmin;Password=SC374UCT3XxYcdp;Pooling = true; Max Pool Size = 100; ";

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ConnectionString;
        }

        public static string ObtenerDatosConString(out string Server, out string User, out string Psw)
        {
            Server = string.Empty;
            User = string.Empty;
            Psw = string.Empty;

            string ConnectionString = string.Empty;
            try
            {

                DataSet dataSet = new DataSet("Con");
                //DataSet dataSetVal = new DataSet("Val");

                string connectionName = ConfigurationManager.AppSettings["defaultConnection"];
                ConnectionString = ConfigurationManager.ConnectionStrings[connectionName].ConnectionString;


            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ConnectionString;
        }

        public static string base64Decode(string data)
        {
            try
            {
                System.Text.UTF8Encoding encoder = new System.Text.UTF8Encoding();
                System.Text.Decoder utf8Decode = encoder.GetDecoder();

                byte[] todecode_byte = Convert.FromBase64String(data);
                int charCount = utf8Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
                char[] decoded_char = new char[charCount];
                utf8Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
                string result = new String(decoded_char);
                return result;
            }
            catch (Exception e)
            {
                throw new Exception("Error en base64Decode" + e.Message);
            }
        }

    }
}