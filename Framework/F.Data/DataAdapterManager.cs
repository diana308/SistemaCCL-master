using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Reflection;
using System.Data.SqlClient;
using System.Data.Common;


/*****************************************************************************
 * F.Data IS AN OPEN SOURCE DATA ACCESS LAYER
 * THIS DOES NOT REQUIRE ANY KIND OF LICENSEING
 * USERS ARE FREE TO MODIFY THE SOURCE CODE AS PER REQUIREMENT
 * ANY SUGGESTIONS ARE MOST WELCOME (SEND THE SAME TO AK.TRIPATHI@YAHOO.COM WITH F.Data AS SUBJECT LINE 
 * ---------------- AUTHOR DETAILS--------------
 * NAME     : ASHISH TRIPATHI
 * LOCATION : BANGALORE (INDIA)
 * EMAIL    : AK.TRIPATHI@YAHOO.COM
 * MOBILE   : +91 98809 46821
 ******************************************************************************/
namespace F.Data
{
    public class DataAdapterManager
    {
        private CommandFactory _commandBuilder = null;
        private AssemblyProvider _assemblyProvider = null;
        private string _providerName = string.Empty;
        /// <summary>
        /// 
        /// </summary>
        public DataAdapterManager()
        {
            this._providerName = Configuration.GetProviderName(Configuration.DefaultConnection);
            _commandBuilder = new CommandFactory(_providerName);
            _assemblyProvider = new AssemblyProvider(_providerName);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="providerName"></param>
        public DataAdapterManager(string providerName)
        {
            this._providerName = providerName;
            _commandBuilder = new CommandFactory(providerName);
            _assemblyProvider = new AssemblyProvider(_providerName);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlCommand"></param>
        /// <param name="connection"></param>
        /// <returns></returns>
        public DbDataAdapter GetDataAdapter(string sqlCommand, IDbConnection connection)
        {
            return GetDataAdapter(sqlCommand, connection, CommandType.Text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlCommand"></param>
        /// <param name="connection"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <returns></returns>
        public DbDataAdapter GetDataAdapter(string sqlCommand, IDbConnection connection, DBParameter param, CommandType commandType)
        {
            DbDataAdapter adapter = null;
            IDbCommand command = _commandBuilder.GetCommand(sqlCommand, connection, param , commandType);
            adapter = GetDataAdapter(command);
            return adapter;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlCommand"></param>
        /// <param name="connection"></param>
        /// <param name="paramCollection"></param>
        /// <param name="commandType"></param>
        /// <returns></returns>
        public DbDataAdapter GetDataAdapter(string sqlCommand, IDbConnection connection, DBParameterCollection paramCollection, CommandType commandType)
        {
            DbDataAdapter adapter = null;
            IDbCommand command = _commandBuilder.GetCommand(sqlCommand, connection, paramCollection, commandType);
            adapter = GetDataAdapter(command);            
            return adapter;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlCommand"></param>
        /// <param name="connection"></param>
        /// <param name="commandType"></param>
        /// <returns></returns>
        public DbDataAdapter GetDataAdapter(string sqlCommand, IDbConnection connection, CommandType commandType)
        {
            DbDataAdapter adapter = null;
            IDbCommand command = _commandBuilder.GetCommand(sqlCommand, connection, commandType);
            adapter = GetDataAdapter(command);           
            return adapter;
        } 
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlCommand"></param>
        /// <param name="paramCollection"></param>
        /// <param name="connection"></param>
        /// <param name="tableName"></param>
        /// <param name="commandType"></param>
        /// <returns></returns>
        public DataTable GetDataTable(string sqlCommand, DBParameterCollection paramCollection, IDbConnection connection, string tableName, CommandType commandType)
        {
            DataTable table = null;

            if(tableName != string.Empty)
                table = new DataTable(tableName);
            else
                table = new DataTable();

            IDbCommand command = null;
            if (paramCollection != null)
            {
                if(paramCollection.Parameters.Count > 0)
                    command = _commandBuilder.GetCommand(sqlCommand, connection, paramCollection, commandType);
                else
                    command = _commandBuilder.GetCommand(sqlCommand, connection, commandType);
            }
            else
                command = _commandBuilder.GetCommand(sqlCommand, connection, commandType);


            DbDataAdapter adapter = GetDataAdapter(command);          
            ConstructorInfo constructor = adapter.GetType().GetConstructor(new Type[] { command.GetType() });
            adapter = (DbDataAdapter)constructor.Invoke(new object[] { command });
            MethodInfo method = adapter.GetType().GetMethod("Fill", new Type[] { typeof(DataTable) });

            try
            {
                method.Invoke(adapter, new object[] { table });
            }
            catch (Exception err)
            {
                throw err;
            }
            return table;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlCommand"></param>
        /// <param name="param"></param>
        /// <param name="connection"></param>
        /// <param name="tableName"></param>
        /// <param name="commandType"></param>
        /// <returns></returns>
        public DataTable GetDataTable(string sqlCommand, DBParameter param, IDbConnection connection, string tableName, CommandType commandType)
        {
            DBParameterCollection paramCollection = new DBParameterCollection();
            paramCollection.Add(param);
            return GetDataTable(sqlCommand, paramCollection , connection, tableName, commandType);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlCommand"></param>
        /// <param name="connection"></param>
        /// <param name="tableName"></param>
        /// <param name="commandType"></param>
        /// <returns></returns>
        public DataTable GetDataTable(string sqlCommand, IDbConnection connection, string tableName, CommandType commandType)
        {            
            return GetDataTable(sqlCommand, new DBParameterCollection(), connection, tableName, commandType);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlCommand"></param>
        /// <param name="connection"></param>
        /// <param name="commandType"></param>
        /// <returns></returns>
        public DataTable GetDataTable(string sqlCommand, IDbConnection connection, CommandType commandType)
        {
            return GetDataTable(sqlCommand, new DBParameterCollection(), connection, string.Empty, commandType);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlCommand"></param>
        /// <param name="connection"></param>
        /// <returns></returns>
        public DataTable GetDataTable(string sqlCommand, IDbConnection connection)
        {
            return GetDataTable(sqlCommand, new DBParameterCollection(), connection, string.Empty, CommandType.Text);
        }
      
        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        private DbDataAdapter GetDataAdapter(IDbCommand command)
        {                        
            //DbDataAdapter adapter = AssemblyProvider.GetInstance(this._providerName).Factory.CreateDataAdapter();
            DbDataAdapter adapter = _assemblyProvider.Factory.CreateDataAdapter();
            adapter.SelectCommand = (DbCommand)command;            
            return adapter;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlCommand"></param>
        /// <param name="paramCollection"></param>
        /// <param name="connection"></param>
        /// <param name="tableName"></param>
        /// <param name="commandType"></param>
        /// <returns></returns>
        public DataSet GetDataSet(string sqlCommand, DBParameterCollection paramCollection, IDbConnection connection, CommandType commandType)
        {
            DataSet  table = null;

            table = new DataSet();

            IDbCommand command = null;
            if (paramCollection != null)
            {
                if (paramCollection.Parameters.Count > 0)
                    command = _commandBuilder.GetCommand(sqlCommand, connection, paramCollection, commandType);
                else
                    command = _commandBuilder.GetCommand(sqlCommand, connection, commandType);
            }
            else
                command = _commandBuilder.GetCommand(sqlCommand, connection, commandType);


            DbDataAdapter adapter = GetDataAdapter(command);
            ConstructorInfo constructor = adapter.GetType().GetConstructor(new Type[] { command.GetType() });
            adapter = (DbDataAdapter)constructor.Invoke(new object[] { command });
            MethodInfo method = adapter.GetType().GetMethod("Fill", new Type[] { typeof(DataSet ) });

            try
            {
                method.Invoke(adapter, new object[] { table });
            }
            catch (Exception err)
            {
                throw err;
            }
            return table;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlCommand"></param>
        /// <param name="param"></param>
        /// <param name="connection"></param>
        /// <param name="tableName"></param>
        /// <param name="commandType"></param>
        /// <returns></returns>
        public DataSet GetDataSet(string sqlCommand, DBParameter param, IDbConnection connection, string tableName, CommandType commandType)
        {
            DBParameterCollection paramCollection = new DBParameterCollection();
            paramCollection.Add(param);
            return GetDataSet(sqlCommand, paramCollection, connection,  commandType);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlCommand"></param>
        /// <param name="connection"></param>
        /// <param name="tableName"></param>
        /// <param name="commandType"></param>
        /// <returns></returns>
        public DataSet GetDataSet(string sqlCommand, IDbConnection connection, string tableName, CommandType commandType)
        {
            return GetDataSet(sqlCommand, new DBParameterCollection(), connection, commandType);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlCommand"></param>
        /// <param name="connection"></param>
        /// <param name="commandType"></param>
        /// <returns></returns>
        public DataSet GetDataSet(string sqlCommand, IDbConnection connection, CommandType commandType)
        {
            return GetDataSet(sqlCommand, new DBParameterCollection(), connection,  commandType);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlCommand"></param>
        /// <param name="connection"></param>
        /// <returns></returns>
        public DataSet GetDataSet(string sqlCommand, IDbConnection connection)
        {
            return GetDataSet(sqlCommand, new DBParameterCollection(), connection,  CommandType.Text);
        }
    }
}
