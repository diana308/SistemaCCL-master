using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.Common;
using System.Linq;
using System.Text;


namespace F.Data.Common
{
    public sealed class DataObjectsHelper
    {

        #region Create SQL Parameters
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="dtype"></param>
        /// <param name="Value"></param>
        /// <returns></returns>
        public static SqlParameter CreateSqlParameter(string name, DbType dtype, object Value)
        {
            SqlParameter p;


            p = new SqlParameter();


            if (p != null)
            {
                p.DbType = dtype;
                p.ParameterName = name;
                p.Value = Value;
            }
            return p;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="dtype"></param>
        /// <param name="Value"></param>
        /// <param name="Direction"></param>
        /// <returns></returns>
        public static SqlParameter CreateSqlParameter(string name, DbType dtype, object Value, ParameterDirection Direction)
        {
            SqlParameter p;

            p = new SqlParameter();
            if (p != null)
            {
                p.DbType = dtype;
                p.ParameterName = name;
                p.Value = Value;
                p.Direction = Direction;
            }

            return p;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="dtype"></param>
        /// <param name="Value"></param>
        /// <param name="Size"></param>
        /// <returns></returns>
        public static SqlParameter CreateSqlParameter(string name, DbType dtype, object Value, int Size)
        {
            SqlParameter p;

            p = new SqlParameter();
            if (p != null)
            {
                p.DbType = dtype;
                p.ParameterName = name;
                p.Value = Value;
                p.Size = Size;
            }

            return p;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="dtype"></param>
        /// <param name="Value"></param>
        /// <param name="Direction"></param>
        /// <param name="Size"></param>
        /// <returns></returns>
        public static SqlParameter CreateSqlParameter(string name, DbType dtype, object Value, ParameterDirection Direction, int Size)
        {
            SqlParameter p;

            p = new SqlParameter();
            if (p != null)
            {
                p.DbType = dtype;
                p.ParameterName = name;
                p.Value = Value;
                p.Size = Size;
                p.Direction = Direction;
            }

            return p;
        }
        #endregion

        #region Create DB Parameters
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Provider"></param>
        /// <param name="name"></param>
        /// <param name="dtype"></param>
        /// <param name="Value"></param>
        /// <returns></returns>
        public static DbParameter CreateDbParameter(DataProviders Provider, string name, DbType dtype, object Value)
        {
            DbParameter p;

            switch (Provider)
            {
                case DataProviders.MSSQL:
                    p = new SqlParameter();
                    break;
               
                default: p = null;
                    break;

            }
            if (p != null)
            {
                p.DbType = dtype;
                p.ParameterName = name;
                p.Value = Value;
            }
            return p;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Provider"></param>
        /// <param name="name"></param>
        /// <param name="dtype"></param>
        /// <param name="Value"></param>
        /// <param name="Direction"></param>
        /// <returns></returns>
        public static DbParameter CreateDbParameter(DataProviders Provider, string name, DbType dtype, object Value, ParameterDirection Direction)
        {
            DbParameter p;
            switch (Provider)
            {
                case DataProviders.MSSQL:
                    p = new SqlParameter();
                    break;
                
                default: p = null;
                    break;

            }
            if (p != null)
            {
                p.DbType = dtype;
                p.ParameterName = name;
                p.Value = Value;
                p.Direction = Direction;
            }

            return p;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Provider"></param>
        /// <param name="name"></param>
        /// <param name="dtype"></param>
        /// <param name="Value"></param>
        /// <param name="Size"></param>
        /// <returns></returns>
        public static DbParameter CreateDbParameter(DataProviders Provider, string name, DbType dtype, object Value, int Size)
        {
            DbParameter p;
            switch (Provider)
            {
                case DataProviders.MSSQL:
                    p = new SqlParameter();
                    break;
                
                default: p = null;
                    break;

            }
            if (p != null)
            {
                p.DbType = dtype;
                p.ParameterName = name;
                p.Value = Value;
                p.Size = Size;
            }

            return p;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Provider"></param>
        /// <param name="name"></param>
        /// <param name="dtype"></param>
        /// <param name="Value"></param>
        /// <param name="Direction"></param>
        /// <param name="Size"></param>
        /// <returns></returns>
        public static DbParameter CreateDbParameter(DataProviders Provider, string name, DbType dtype, object Value, ParameterDirection Direction, int Size)
        {
            DbParameter p;
            switch (Provider)
            {
                case DataProviders.MSSQL:
                    p = new SqlParameter();
                    break;
                
                default: p = null;
                    break;

            }
            if (p != null)
            {
                p.DbType = dtype;
                p.ParameterName = name;
                p.Value = Value;
                p.Size = Size;
                p.Direction = Direction;
            }

            return p;
        }
        #endregion

        #region DataTable handling methods
        public static List<T> ToList<T>(DataTable dt, T instance) {
            List<T> list = null;
            string typename = instance.GetType().FullName;
            if (TableHasRecords(dt))
            {
                list = new List<T>();
                foreach (DataRow r in dt.Rows)
                {
                    T be = (T) instance.GetType ().Assembly.CreateInstance (typename);
                    F.Runtime.Reflection.Reflecter.BindColumns(be, r);
                    list.Add(be);
                }
            }
            return list;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dt"></param>
        /// <param name="column"></param>
        /// <returns></returns>
        public static T[] ColumnToArray<T>(DataTable dt, string column)
        {
            T[] t = null;

            if (F.Data.Common.DataObjectsHelper.TableHasThisColumns(dt, column))
            {
                t = new T[dt.Rows.Count];
                int i = 0;
                foreach (DataRow r in dt.Rows)
                {
                    try
                    {
                        t[i] = (T)r[column];

                    }
                    catch
                    {


                    }
                    i++;
                }
            }

            return t;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dt"></param>
        /// <param name="column"></param>
        /// <returns></returns>
        public static List<T> ColumnToList<T>(DataTable dt, string column)
        {
            List<T> t = null;

            if (F.Data.Common.DataObjectsHelper.TableHasThisColumns(dt, column))
            {
                t = new List<T>();

                foreach (DataRow r in dt.Rows)
                {
                    try
                    {
                        t.Add((T)r[column]);

                    }
                    catch
                    {


                    }

                }
            }

            return t;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="DT"></param>
        /// <returns></returns>
        public static bool TableHasRecords(DataTable DT)
        {
            try
            {
                if (Text.Input.IsNotNull(DT))
                {
                    if (DT.Rows.Count > 0)
                        return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="DT"></param>
        /// <param name="columns"></param>
        /// <returns></returns>
        public static bool TableHasThisColumns(DataTable DT, string columns)
        {
            if (TableHasRecords(DT))
            {
                int i = 0;
                int t = 0;
                string[] cols = columns.Split(',');
                if (cols != null)
                {
                    t = cols.Length;
                    for (int j = 0; j < t; j++)
                    {
                        if (DT.Columns.Contains(cols[j].Trim()))
                        {
                            i++;
                        }
                    }
                    return t == i;
                }
            }
            return false;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="DS"></param>
        /// <returns></returns>
        public static DataTable GetTableFromDataSource(object DS)
        {
            return ((DataTable)(DS));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Key"></param>
        /// <param name="DT"></param>
        /// <returns></returns>
        public static DataRow GetRowFromTable(object Key, DataTable DT)
        {
            return DT.Rows.Find(Key);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Key"></param>
        /// <param name="DT"></param>
        /// <returns></returns>
        public static DataRow GetRowFromTable(object[] Key, DataTable DT)
        {
            return DT.Rows.Find(Key);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="t"></param>
        /// <param name="row"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        public static object GetFieldValue(DataTable t, int row, string field)
        {
            if (t != null)
            {
                if (t.Rows.Count > row)
                {
                    if (t.Columns.Contains(field))
                    {
                        return (t.Rows[row][field]);
                    }
                }
            }
            return null;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="tab"></param>
        /// <param name="field"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static DataTable FilterTableUsingLike(DataTable tab, string field, string key)
        {
            try
            {
                int i;


                DataTable Table = new DataTable();
                Table = tab.Clone();
                for (i = 0; i <= tab.Rows.Count - 1; i++)
                {
                    string strFieldValue = (string)tab.Rows[i][field];
                    if (strFieldValue.LastIndexOf(key) > 0 || key.LastIndexOf(strFieldValue) > 0)
                    {
                        Table.Rows.Add(tab.Rows[i]);
                    }
                }
                return Table;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

    }
}
