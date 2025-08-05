using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.SqlClient;


namespace F.Data.Common
{
    /// <summary>
    /// Summary description for ConnectionFactory.
    /// </summary>
    public sealed class ConnectionFactory
    {
        public enum ConnectionType
        {
            StandarSecurity = 0,
            TrustedConnection,
            PromptForUsrNPwd,
            ViaIPAddress,
            MSDataShape
        } ;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pConnectionString"></param>
        /// <param name="pUser"></param>
        /// <param name="pPass"></param>
        /// <param name="pDB"></param>
        /// <param name="pServer"></param>
        /// <param name="pPort"></param>
        /// <returns></returns>
        public static string ConfigureParameters(string pConnectionString, string pUser, string pPass, string pDB, string pServer, string pPort)
        {
            try
            {
                string NewCnnStr = pConnectionString;
                NewCnnStr = NewCnnStr.Replace("[USR]", pUser).Replace("[PWD]", pPass).Replace("[DB]", pDB).Replace("[SRV]", pServer).Replace("[PORT]", pPort);
                return NewCnnStr;
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pConnectionString"></param>
        /// <param name="pUser"></param>
        /// <param name="pPass"></param>
        /// <param name="pDB"></param>
        /// <param name="pServer"></param>
        /// <returns></returns>
        public static string ConfigureParameters(string pConnectionString, string pUser, string pPass, string pDB, string pServer)
        {
            try
            {
                string NewCnnStr = pConnectionString;
                NewCnnStr = NewCnnStr.Replace("[USR]", pUser).Replace("[PWD]", pPass).Replace("[DB]", pDB).Replace("[SRV]", pServer);
                return NewCnnStr;
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pConnectionString"></param>
        /// <param name="pDB"></param>
        /// <param name="pServer"></param>
        /// <returns></returns>
        public static string ConfigureParameters(string pConnectionString, string pDB, string pServer)
        {
            try
            {
                string NewCnnStr = pConnectionString;
                NewCnnStr = NewCnnStr.Replace("[DB]", pDB).Replace("[SRV]", pServer);
                return NewCnnStr;
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }
        /// <summary>
        /// /
        /// </summary>
        /// <param name="pConnectionType"></param>
        /// <returns></returns>
        public static string SQLMSShapeConnection(ConnectionType pConnectionType)
        {
            string ConnectionString = "";
            switch (pConnectionType)
            {
                case ConnectionType.MSDataShape:
                    ConnectionString = "Provider=MSDataShape;Data Provider=SQLOLEDB;Data Source=[SRV];Initial Catalog=[DB];User ID=[USR];Password=[PWD];";
                    break;
                default:
                    break;
            }
            ;
            return ConnectionString;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pConnectionType"></param>
        /// <returns></returns>
        public static string SQLSqlConnection(ConnectionType pConnectionType)
        {
            string ConnectionString = "";
            switch (pConnectionType)
            {
                case ConnectionType.StandarSecurity:
                    ConnectionString = "Driver={SQL Server};Server=[SRV];Database=[DB];Uid=[USR];Pwd=[PWD];";
                    break;
                case ConnectionType.TrustedConnection:
                    ConnectionString = "Driver={SQL Server};Server=[SRV];Database=[DB];Trusted_Connection=yes;";
                    break;
                case ConnectionType.PromptForUsrNPwd:
                    ConnectionString = "Driver={SQL Server};Server=[SRV];DataBase=[DB];";
                    break;
                default:
                    break;
            }
            ;
            return ConnectionString;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pConnectionType"></param>
        /// <returns></returns>
        public static string SQLOLEDBConnection(ConnectionType pConnectionType)
        {
            string ConnectionString = "";
            switch (pConnectionType)
            {
                case ConnectionType.StandarSecurity:
                    ConnectionString = "Provider=SQLOLEDB;Data Source=[SRV];Initial Catalog=[DB];User Id=[USR];Password=[PWD];";
                    break;
                case ConnectionType.TrustedConnection:
                    ConnectionString = "Provider=SQLOLEDB;Data Source=[SRV];Initial Catalog=[DB];Integrated Security=SSPI";
                    break;
                case ConnectionType.PromptForUsrNPwd:
                    ConnectionString = "Data Source=[SRV];Initial Catalog=[DB];";
                    break;
                case ConnectionType.ViaIPAddress:
                    ConnectionString = "Provider=SQLOLEDB;Data Source=[SRV],[PORT];Network Library=DBMSSOCN;Initial Catalog=[DB];User ID=[USR];Password=[PWD];";
                    break;
                default:
                    break;
            }
            ;
            return ConnectionString;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pConnectionType"></param>
        /// <returns></returns>
        public static string SQLConnection(ConnectionType pConnectionType)
        {
            string ConnectionString = "";
            switch (pConnectionType)
            {
                case ConnectionType.StandarSecurity:
                    ConnectionString = "Data Source=[SRV];Initial Catalog=[DB];User Id=[USR];Password=[PWD];";
                    break;
                case ConnectionType.TrustedConnection:
                    ConnectionString = "Data Source=[SRV];Initial Catalog=[DB];Integrated Security=SSPI";
                    break;
                case ConnectionType.PromptForUsrNPwd:
                    ConnectionString = "Data Source=[SRV];Initial Catalog=[DB];";
                    break;
                case ConnectionType.ViaIPAddress:
                    ConnectionString = "Data Source=[SRV],[PORT];Network Library=DBMSSOCN;Initial Catalog=[DB];User ID=[USR];Password=[PWD];";
                    break;
                default:
                    break;
            }
            ;
            return ConnectionString;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pConnectionType"></param>
        /// <returns></returns>
        public static string SQLOdbcConnection(ConnectionType pConnectionType)
        {
            string ConnectionString = "";
            switch (pConnectionType)
            {
                case ConnectionType.StandarSecurity:
                    ConnectionString = "Driver={SQL Server};Server=[SRV];Database=[DB];Uid=[USR];Pwd=[PWD];";
                    break;
                case ConnectionType.TrustedConnection:
                    ConnectionString = "Driver={SQL Server};Server=[SRV];Database=[DB];Trusted_Connection=yes;";
                    break;
                case ConnectionType.PromptForUsrNPwd:
                    ConnectionString = "Driver={SQL Server};Server=[SRV];DataBase=[DB];";
                    break;
                default:
                    break;
            }
            ;
            return ConnectionString;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static string PervasiveODBC()
        {
            return "Driver={Pervasive ODBC Client Interface};ServerName=[SRV];dbq=@[DB]";
        }
        /// <summary>
        /// /
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string PervasiveOLEDB(string path)
        {
            return "Provider=PervasiveOLEDB;Data Source=" + path;
        }

        /// <summary>
        /// UDL Connection String  sample "File Name=c:\myDataLink.udl;" 
        /// </summary>
        /// <param name="FileName">File name without .udl ext</param>
        /// <returns></returns>
        public static string UDL(string FileName)
        {
            string ConnectionString = "File Name=" + FileName + ".udl;";

            return ConnectionString;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pConnectionString"></param>
        /// <param name="pEx"></param>
        /// <returns></returns>
        public static bool TryToConnect(string pConnectionString, Exception pEx)
        {
            SqlConnection Connection = new SqlConnection(pConnectionString);
            bool returnValue = false;
            try
            {
                Connection.Open();
                if (Connection.State == ConnectionState.Open)
                    returnValue = true;
                else
                    returnValue = false;
                
            }
            catch (Exception ex)
            {
                pEx = ex;
                returnValue = false;
            }
            finally
            {
                if (Connection != null)
                {
                    Connection.Close();
                    Connection.Dispose();
                    Connection = null;
                }
            }

            return returnValue;

        }

    }
}
