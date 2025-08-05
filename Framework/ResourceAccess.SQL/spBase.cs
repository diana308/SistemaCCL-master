using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;



namespace ResourceAccess.SQL
{
    /// <summary>
    /// 
    /// </summary>
    public class spBase
        : IDisposable
    {
        #region Private Members
        private SqlConnection _cnn;
        private string _cnnstr;
        private ParamCollection parameters;
        private string name;
        private bool _persistendConnection;
        #endregion

        #region Properties
        public bool UseTransaction { get; set; }
        public string salt { get; set; }
        public string pass { get; set; }

        public System.Data.SqlClient.SqlTransaction ActiveTransaction { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ConnectionString
        {
            get
            {
                return _cnnstr;
            }
            set
            {
                _cnnstr = value;
            }

        }
        /// <summary>
        /// 
        /// </summary>
        public SqlConnection DBConnection
        {
            get
            {

                return _cnn;
            }
            set { _cnn = value; }
        }
        /// <summary>
        ///
        /// </summary>
        public ParamCollection Parameters
        {
            get
            {
                if (parameters == null)
                    parameters = new ParamCollection();
                return parameters;
            }
            set { parameters = value; }
        }
        /// <summary></summary>
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        /// <summary></summary>
        public bool PersistendConnection
        {
            get { return _persistendConnection ; }
            set { _persistendConnection  = value; }
        }

        #endregion

        #region Constructors
        /// <summary>
        /// 
        /// </summary>
        public spBase()
        {
            string connectionString = DefaultCon.DefaultConString();
            DBConnection = new System.Data.SqlClient.SqlConnection();
            DBConnection.ConnectionString = connectionString;
            
        }
       
        /// <summary>
        /// 
        /// </summary>
        /// <param name="connection"></param>
        public spBase(string connection)
        {
            if (string.IsNullOrEmpty(connection))
            {
                ConnectionString = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
            }
            else
            {
                ConnectionString = connection;
            }
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Constuye el comando, si requiere parámetros utiliza su respectiva propiedad
        /// </summary>
        /// <returns></returns>
        public string GetSqlCommand() 
        {

            string command = "execute " + name + " ";
            if (Parameters != null)
            {
                foreach (SqlParameter p in Parameters.Values)
                {
                    command += p.ParameterName + "= '" + F.Text.Input.IsNothing(p.Value, "NULL").ToString() + "',"; 
                }
            }
            //asignar al comando su contenido pero quitando la última coma que se concateno al final
            command = command.Substring(0, command.Length - 1) + ";";
            return command;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="param"></param>
        public void SetParameter(string name, SqlParameter param)
        {
            if (Parameters != null)
            {
                if (Parameters.ContainsKey(name))
                {
                    Parameters[name] = param;
                }
                else
                {
                    Parameters.Add(name, param);
                }
            }
        }
        /// <summary>
        /// Asignar el nombre y valor a un parámetro
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public void SetParameterValue(string name, object value)
        {
            if (parameters != null)
            {
                if (parameters.ContainsKey(name))
                {
                    parameters[name].Value = value;
                }
            }
        }
        /// <summary>
        /// Ejecuta un Procedimiento 
        /// Si la propiedad UseTransaction esta en verdadero lo ejecuta de esta forma
        /// 
        /// </summary>
        /// <returns></returns>
        public int Execute()
        {
            int toRet = 0;
            try
            {
                if (DBConnection != null)
                {
                    if (UseTransaction)
                    {
                        if (parameters == null)
                            toRet = F.Data.SQL.DAL.ExecuteNonQuery( ActiveTransaction, CommandType.StoredProcedure,name, null);

                        else
                            toRet = F.Data.SQL.DAL.ExecuteNonQuery(ActiveTransaction, CommandType.StoredProcedure, name, parameters.ToArray());
                    }
                    else
                    {
                        OpenConnection();

                        if (parameters == null)
                            toRet = F.Data.SQL.DAL.ExecuteNonQuery(DBConnection, CommandType.StoredProcedure, name, null);

                        else
                            toRet = F.Data.SQL.DAL.ExecuteNonQuery(DBConnection, CommandType.StoredProcedure, name, parameters.ToArray());
                    }

                }
                else
                {
                    if (parameters == null)
                        toRet = F.Data.SQL.DAL.ExecuteNonQuery(ConnectionString, CommandType.StoredProcedure, name, null);
                    else
                        toRet = F.Data.SQL.DAL.ExecuteNonQuery(ConnectionString, CommandType.StoredProcedure, name, parameters.ToArray());

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                
                    CloseConnection();
                                
            }
            return toRet;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public DataTable ToDataTable()
        {
            return ToDataTable(0);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public DataTable ToDataTable(int index)
        {
            DataSet ds = null;


            ds = ToDataSet();

            if (ds != null)
            {
                if (ds.Tables.Count > 0)
                {
                    return ds.Tables[index];
                }
            }

            return null;
        }
        /// <summary>
        /// Ejecuta un Procedimiento con
        /// </summary>
        /// <returns></returns>
        /// 


        public void bulkCopy( string TableName, DataTable Table)
        {
            System.Data.SqlClient.SqlBulkCopy bulkCopy;
            //Boolean existeConexion;
            //SqlConnection conexion = null;
            bool existeConexion = false;

            try
            {
                existeConexion = true; //connectionExists();
                if (DBConnection != null)
                {
                    if (UseTransaction)
                    {
                        if (! (DBConnection.State == ConnectionState.Open)  ) {
                            DBConnection.Open();
                            
                        }
                        bulkCopy = new SqlBulkCopy(DBConnection, SqlBulkCopyOptions.TableLock, ActiveTransaction);
                    }
                    else
                    {
                        DBConnection.Open();
                        //bulkCopy = new SqlBulkCopy( DBConnection)
                        bulkCopy = new SqlBulkCopy( DBConnection , SqlBulkCopyOptions.KeepNulls, null  );
                    }
                }
                else {
                    //bulkCopy = new SqlBulkCopy(ConnectionString);
                    bulkCopy = new SqlBulkCopy( ConnectionString, SqlBulkCopyOptions.KeepNulls);
                }

                bulkCopy.BulkCopyTimeout = 0;
                bulkCopy.BatchSize = 100;
                bulkCopy.DestinationTableName = TableName;
                
                bulkCopy.WriteToServer(Table);

                if (!existeConexion)
                    DBConnection.Close();
            }
            catch (Exception ex)
            { throw ex; }
            finally
            {
                CloseConnection();
                bulkCopy = null;
                GC.Collect();
            }

        }



        public DataSet ToDataSet()
        {
            DataSet ds = null;
            try
            {
                if (UseTransaction)
                {
                    if (parameters == null)
                        ds = F.Data.SQL.DAL.ExecuteDataset(ActiveTransaction, CommandType.StoredProcedure, name, null);

                    else
                        ds = F.Data.SQL.DAL.ExecuteDataset(ActiveTransaction, CommandType.StoredProcedure, name, parameters.ToArray());

                }
                else
                {

                    if (DBConnection != null)
                    {
                        OpenConnection();

                        if (parameters == null)
                            ds = F.Data.SQL.DAL.ExecuteDataset(DBConnection, CommandType.StoredProcedure, name, null);

                        else
                            ds = F.Data.SQL.DAL.ExecuteDataset(DBConnection, CommandType.StoredProcedure, name, parameters.ToArray());

                    }
                    else
                    {
                        if (parameters == null)
                            ds = F.Data.SQL.DAL.ExecuteDataset(ConnectionString, CommandType.StoredProcedure, name, null);
                        else
                            ds = F.Data.SQL.DAL.ExecuteDataset(ConnectionString, CommandType.StoredProcedure, name, parameters.ToArray());

                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                CloseConnection();
            }



            return ds;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public SqlDataReader ToDataReader()
        {
            SqlDataReader dr = null;
            try
            {

                if (UseTransaction)
                {
                    if (parameters == null)
                        dr = F.Data.SQL.DAL.ExecuteReader(ActiveTransaction, CommandType.StoredProcedure, name, null);
                    else
                        dr = F.Data.SQL.DAL.ExecuteReader(ActiveTransaction, CommandType.StoredProcedure, name, parameters.ToArray());

                }
                else
                {

                    if (DBConnection != null)
                    {
                        OpenConnection();

                        if (parameters == null)
                            dr = F.Data.SQL.DAL.ExecuteReader(DBConnection, CommandType.StoredProcedure, name, null);
                        else
                            dr = F.Data.SQL.DAL.ExecuteReader(DBConnection, CommandType.StoredProcedure, name, parameters.ToArray());
                    }
                    else
                    {
                        if (parameters == null)
                            dr = F.Data.SQL.DAL.ExecuteReader(ConnectionString, CommandType.StoredProcedure, name, null);
                        else
                            dr = F.Data.SQL.DAL.ExecuteReader(ConnectionString, CommandType.StoredProcedure, name, parameters.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                CloseConnection();
            }
            return dr;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public object ToScalar()
        {
            object val = null;

            try
            {
                if (UseTransaction)
                {
                    if (parameters == null)
                        val = F.Data.SQL.DAL.ExecuteScalar(ActiveTransaction, CommandType.StoredProcedure, name, null);
                    else
                        val = F.Data.SQL.DAL.ExecuteScalar(ActiveTransaction, CommandType.StoredProcedure, name, parameters.ToArray());

                }
                else
                {

                    if (DBConnection != null)
                    {
                        OpenConnection();

                        if (parameters == null)
                            val = F.Data.SQL.DAL.ExecuteScalar(DBConnection, CommandType.StoredProcedure, name, null);
                        else
                            val = F.Data.SQL.DAL.ExecuteScalar(DBConnection, CommandType.StoredProcedure, name, parameters.ToArray());
                    }
                    else
                    {
                        if (parameters == null)
                            val = F.Data.SQL.DAL.ExecuteScalar(ConnectionString, CommandType.StoredProcedure, name, null);
                        else
                            val = F.Data.SQL.DAL.ExecuteScalar(ConnectionString, CommandType.StoredProcedure, name, parameters.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                CloseConnection();
            }
            return val;
        }
        #endregion

        #region Connection Handling
        /// <summary>
        /// 
        /// </summary>
        public void OpenConnection()
        {
            if (DBConnection != null)
            {
                if (DBConnection.State != ConnectionState.Open)
                {
                    DBConnection.Open();
                }
            }
        }
        /// <summary>
        /// 
        /// </summary>
        public void CloseConnection()
        {
            if (DBConnection != null)
            {
                if (DBConnection.State != ConnectionState.Closed)
                {
                    SqlConnection.ClearPool(this.DBConnection);
                    this.DBConnection.Close();
                    this.DBConnection.Dispose();
                    this.DBConnection = (SqlConnection)null;
                                     
                   
                }
            }
        }
        #endregion

        #region IDisposable Members

        public void Dispose()
        {
            CloseConnection();

        }

        #endregion

    }

}
