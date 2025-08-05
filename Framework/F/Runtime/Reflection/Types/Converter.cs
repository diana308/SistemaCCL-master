using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Data;

namespace F.Runtime.Reflection.Types
{
    /// <summary>
    /// Converter is a component to Objects between diferent data types
    /// </summary>
    public sealed class Converter
    {
        public static string DataTableToString(DataTable t)
        {
            string output = string.Empty;
            if (t != null)
            {
                foreach (DataRow r in t.Rows)
                {
                    output += DataRowToString(r) + "\n";
                }
            }
            return output;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="r"></param>
        /// <returns></returns>
        public static string DataRowToString(DataRow r)
        {
            string output = string.Empty;
            try
            {
                if (r != null)
                {

                    foreach (DataColumn c in r.Table.Columns)
                    {
                        output += c.ColumnName + "=" + r[c.ColumnName].ToString() + ",";
                    }
                    if (output.Length > 0)
                    {
                        output = F.Text.Input.Left(output, output.Length - 1);
                    }

                }
            }
            catch
            {

            }
            
            return output;
        }
        /// <summary>
        /// Converts a DataRow into a HashTable
        /// </summary>
        /// <param name="r"></param>
        /// <returns></returns>
        public static Hashtable DataRowToHashTable(DataRow r)
        {
            try
            {
                if (r != null)
                {
                    Hashtable ht = new Hashtable();
                    foreach (DataColumn c in r.Table.Columns)
                    {
                        ht.Add(c.ColumnName, r[c.ColumnName]);
                    }
                    return ht;
                }
            }
            catch
            {

            }
            
            return null;
        }

    }

}
