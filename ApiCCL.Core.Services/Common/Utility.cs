using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ApiCCL.Core.Services.Data;
using CCL.Core.BusinessEntities;
using System.Data;
using System.Reflection;
using System.Data.Common;

namespace ApiCCL.Core.Services.Common
{
    public sealed class Utility
    {
        public static string ConnectionString { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>

        public static bool IsNumeric(string value)
        {
            bool isNumeric = false;
            double d = 0;
            if (double.TryParse(value, out d))
            {
                isNumeric = true;   
            }
            else
            {
                isNumeric = false;
            }
            return isNumeric;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="rowid"></param>
        /// <param name="column"></param>
        /// <returns></returns>
        public static object GetFieldValue(DataTable dt, int rowid, string column)
        {
            object value=null;

            if (dt != null && rowid>=0 && dt.Rows.Count > rowid && dt.Columns.Contains(column) )
            {
                value = dt.Rows[rowid][column];
            }
            return value;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static object IsNothing(object value, object defaultValue)
        {
            if (value == null)
            {
                return defaultValue;
            }
            else
            {
                return value;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="user"></param>
        /// <param name="ID"></param>
        /// <param name="itm"></param>
        public static async  void SaveRecordVersion<T>(string user, int ID,T itm )
        {
            try
            {

                

                var optionsBuilder = new DbContextOptionsBuilder<CCLContext>();
                optionsBuilder.UseSqlServer(ConnectionString);

                

                using (CCLContext _context = new CCLContext(optionsBuilder.Options))
                {
                    /*CIRP
                    CHANGELOG change = new CHANGELOG();
                    
                    change.ROWID = ID;
                    change.FECHACREACION = DateTime.Now;
                    change.ENTIDAD = itm.GetType().Name;
                    change.USUARIOCREACION = user;
                    change.TUPLA = ToJSON(itm);
                    
                    _context.CHANGELOG.Add(change);
                    await _context.SaveChangesAsync ();
                    */
                }
            }
            catch (Exception ex)
            {

            }
        }
        public static string ToJSON<T>(T obj)
        {
            
            return Newtonsoft.Json.JsonConvert.SerializeObject(obj);

        }

        public static string UUID = "C6A41FF4-0430-418C-B23E-3D3753F34C15";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="foto"></param>
        /// <param name="ext"></param>
        /// <returns></returns>
        public static string ImageBytesEncoded(byte[] foto ,string ext)
        {
            string fotostr = string.Empty;
            try
            {
                var base64 = Convert.ToBase64String(foto);
                fotostr = String.Format("data:image/" + ext + ";base64,{0}", base64);
            }
            catch(Exception ex)
            {
                fotostr = string.Empty;
            }
           

            return fotostr;
        }
        /// <summary>
        /// Get a DataType from a string Value, this will try to find the best fit
        /// </summary>
        /// <param name="value">value</param>
        /// <returns></returns>
        public static Type GetClosestDataType(string value)
        {
            Type result = value.GetType();


            int v1;
            double v2;
            Single v3;
            DateTime v4;
            bool v5;
            float v6;



            if (int.TryParse(value, out v1))
            {
                result = v1.GetType();
            }
            else
                if (double.TryParse(value, out v2))
            {
                result = v2.GetType();
            }
            else
                    if (Single.TryParse(value, out v3))
            {
                result = v3.GetType();
            }
            else
                        if (DateTime.TryParse(value.ToString(), out v4))
            {
                result = v4.GetType();
            }
            else
                            if (bool.TryParse(value, out v5))
            {
                result = v5.GetType();
            }
            else
                                if (float.TryParse(value, out v6))
            {
                result = v6.GetType();
            }
            else
            {
                result = typeof(string);
            }

            return result;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="Property"></param>
        /// <returns></returns>
        public static object GetPropertyValue(object obj, string Property)
        {
            try
            {
                PropertyInfo pr =
                obj.GetType().GetProperty(Property);
                if (pr != null)
                {
                    return pr.GetValue(obj, null);
                }
            }
            catch (Exception)
            {

            }
            return null;
        }
        /// <summary>
        /// Coloca un valor a una propiedad
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="Property"></param>
        /// <param name="value"></param>
        public static void SetPropertyValue(object obj, string Property, object value)
        {
            try
            {
                PropertyInfo pr =
                obj.GetType().GetProperty(Property);
                if (pr != null)
                {
                    pr.SetValue(obj, value, null);
                }
            }
            catch (Exception)
            {

            }
        }

        /// <summary>
        /// Represents an object into XML file
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string ObjectToXML(object obj, string path)
        {
            System.IO.StreamWriter S = new System.IO.StreamWriter(path);
            System.Xml.Serialization.XmlSerializer X = new System.Xml.Serialization.XmlSerializer(obj.GetType());
            X.Serialize(S, obj);
            return S.ToString();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dr"></param>
        /// <param name="l"></param>
        /// <param name="instance"></param>
        public static void DataReaderToList<T>(System.Data.Common.DbDataReader dr, List<T> l, T instance)
        {
            if (dr != null)
            {
                if (!dr.IsClosed && dr.HasRows)
                {
                    if (l == null)
                        l = new List<T>();

                    while (dr.Read())
                    {
                        object objT = new object();
                        objT = instance.GetType().Assembly.CreateInstance(instance.GetType().FullName);
                        BindColumns(objT, dr);
                        l.Add((T)objT);
                    }
                }
            }
        }

        /// <summary>
        /// Bild a List of Objects From 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dt"></param>
        /// <param name="l"></param>
        /// <param name="instance"></param>
        public static void DataTableToList<T>(DataTable dt, List<T> l, T instance)
        {
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    if (l == null)
                        l = new List<T>();

                    foreach (DataRow r in dt.Rows)
                    {
                        object objT = new object();
                        objT = instance.GetType().Assembly.CreateInstance(instance.GetType().FullName);
                        BindColumns(objT, r);
                        l.Add((T)objT);
                    }
                }
            }
        }

        /// <summary>
        /// Copy Properties from One object to other object 
        /// </summary>
        /// <param name="targetObj"></param>
        /// <param name="sourceObj"></param>
        public static void BindColumns(object targetObj, object sourceObj, string srcPrefix = "")
        {
            if (targetObj != null)
            {
                PropertyInfo[] targetprops = targetObj.GetType().GetProperties();
                Dictionary<string, PropertyInfo> sourceprops = new Dictionary<string, PropertyInfo>();

                foreach (PropertyInfo P in sourceObj.GetType().GetProperties())
                {
                    if (!sourceprops.ContainsKey(P.Name.ToLower()))
                    {
                        sourceprops.Add(P.Name.ToLower(), P);
                    }
                }

                foreach (PropertyInfo P in targetprops)
                {

                    try
                    {
                        if (sourceprops.ContainsKey((srcPrefix + P.Name).ToLower()))
                        {
                            if (sourceprops[(srcPrefix + P.Name).ToLower()].PropertyType.Equals(P.PropertyType) || (P.PropertyType.Name.StartsWith("Nullable") && P.PropertyType.IsValueType && P.PropertyType.IsGenericType))
                            {
                                P.SetValue(targetObj, sourceprops[(srcPrefix + P.Name).ToLower()].GetValue(sourceObj, null), null);
                            }
                        }
                    }
                    catch
                    {

                    }
                }
            }

        }

        /// <summary>
        /// Bind columns method to set columns of a DataRow into properties of an object
        /// </summary>
        /// <param name="obj">Object to be setted</param>
        /// <param name="r">DataRow to be mapped</param>
        public static void BindColumns(object obj, DataRow r)
        {
            if (obj != null)
            {

                foreach (PropertyInfo P in obj.GetType().GetProperties())
                {

                    try
                    {
                        if (r.Table.Columns.Contains(P.Name))
                        {
                            if (!DBNull.Value.Equals(r[P.Name]) && r[P.Name] != null)
                            {
                                if (P.PropertyType.Name.StartsWith("Nullable") && P.PropertyType.IsValueType && P.PropertyType.IsGenericType)
                                {
                                    obj.GetType().GetProperty(P.Name).SetValue(obj, r[P.Name], null);
                                }
                                else
                                {
                                    obj.GetType().GetProperty(P.Name).SetValue(obj, Convert.ChangeType(r[P.Name], P.PropertyType), null);

                                }

                            }
                        }
                    }
                    catch
                    {

                    }
                }
            }

        }

        /// <summary>
        /// Bind columns method to set columns of a DataRow into properties of an object
        /// </summary>
        /// <param name="obj">Object to be setted</param>
        /// <param name="r">DataRow to be mapped</param>
        public static void BindColumns(object obj, DbDataReader r)
        {
            if (obj != null)
            {

                foreach (PropertyInfo P in obj.GetType().GetProperties())
                {

                    try
                    {
                        if (r.GetSchemaTable().Columns.Contains(P.Name))
                        {
                            if (!DBNull.Value.Equals(r[P.Name]) && r[P.Name] != null)
                            {
                                if (P.PropertyType.Name.StartsWith("Nullable") && P.PropertyType.IsValueType && P.PropertyType.IsGenericType)
                                {
                                    obj.GetType().GetProperty(P.Name).SetValue(obj, r[P.Name], null);
                                }
                                else
                                {
                                    obj.GetType().GetProperty(P.Name).SetValue(obj, Convert.ChangeType(r[P.Name], P.PropertyType), null);

                                }

                            }
                        }
                    }
                    catch
                    {

                    }
                }
            }

        }

        /// <summary>
        /// Clone object method, clones only the 
        /// </summary>
        /// <param name="obj">Object to be cloned</param>
        /// <returns></returns>
        public static object Clone(object obj)
        {

            object obj2 = obj.GetType().Assembly.CreateInstance(obj.GetType().FullName);


            foreach (FieldInfo f in obj.GetType().GetFields())
            {
                try
                {
                    obj2.GetType().GetField(f.Name).SetValue(obj2, f.GetValue(obj));
                }
                catch
                {

                }
            }

            foreach (PropertyInfo P in obj.GetType().GetProperties())
            {
                try
                {
                    obj2.GetType().GetField(P.Name).SetValue(obj2, P.GetValue(obj, null));
                }
                catch
                {

                }
            }

            return obj2;

        }
        /// <summary>
        /// Converts object properties into array of values
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="T"></param>
        /// <returns></returns>
        public static object[] ToArray(object obj)
        {
            int i = 0;
            object val;
            object[] values = new object[obj.GetType().GetFields().Length];

            foreach (FieldInfo f in obj.GetType().GetFields())
            {
                try
                {
                    val = f.GetValue(obj);
                    values[i] = val;
                }
                catch
                {
                    values[i] = null;
                }
                i++;
            }
            return values;
        }
        /// <summary>
        /// Converts object properties into array of values
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="T"></param>
        /// <returns></returns>
        public static Dictionary<string, object> PropertiesToDictionary(object obj)
        {
            int i = 0;

            Dictionary<string, object> values = new Dictionary<string, object>();

            foreach (PropertyInfo p in obj.GetType().GetProperties())
            {
                try
                {
                    values.Add(p.Name, p.GetValue(obj, null));
                }
                catch
                {
                }
                i++;
            }
            return values;
        }

        /// <summary>
        /// Discover the property names from one object
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string[] PropertiesNames(object obj)
        {
            int i = 0;

            string[] names = new string[obj.GetType().GetProperties().Length];

            foreach (PropertyInfo p in obj.GetType().GetProperties())
            {
                try
                {

                    names[i] = p.Name;
                }
                catch
                {
                    names[i] = null;
                }
                i++;
            }
            return names;
        }
        /// <summary>
        /// Converts object properties into array of values
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="T"></param>
        /// <returns></returns>
        public static object[] PropertiesToArray(object obj)
        {
            int i = 0;
            object val;
            object[] values = new object[obj.GetType().GetProperties().Length];

            foreach (PropertyInfo p in obj.GetType().GetProperties())
            {
                try
                {
                    val = p.GetValue(obj, null);
                    values[i] = val;
                }
                catch
                {
                    values[i] = null;
                }
                i++;
            }
            return values;
        }
        /// <summary>
        /// Build a DataTable Definition from an object properties definition
        /// </summary>
        /// <param name="obj">Object</param>
        /// <returns></returns>
        public static DataTable BuildDataTable(object obj)
        {
            DataTable T = new DataTable();
            if (obj != null)
            {
                foreach (FieldInfo f in obj.GetType().GetFields())
                {
                    T.Columns.Add(f.Name, f.FieldType);
                }
            }
            return T;
        }
        /// <summary>
        /// Build a Data table from one Object
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static DataTable BuildDataTableByProperties(object obj)
        {
            DataTable T = new DataTable();
            if (obj != null)
            {
                foreach (PropertyInfo f in obj.GetType().GetProperties())
                {
                    T.Columns.Add(f.Name, f.PropertyType);
                }
            }
            return T;
        }
        /// <summary>
        /// Add a DataRow to a DataTable taking as parameter an object
        /// </summary>
        /// <param name="obj"></param>        
        public static void AddRow(object obj, DataTable T)
        {
            T.Rows.Add(ToArray(obj));
        }
        /// <summary>
        /// Add a DataRow to a DataTable taking as parameter an object
        /// </summary>
        /// <param name="obj"></param>        
        public static void AddRowByProperties(object obj, DataTable T)
        {
            T.Rows.Add(PropertiesToArray(obj));
        }
        /// <summary>
        /// Convert an object into a DataRow
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static DataRow ToDataRow(object obj)
        {
            DataRow Dr;
            DataTable T = BuildDataTable(obj);
            Dr = T.NewRow();
            Dr.ItemArray = ToArray(obj);
            return Dr;
        }
        /// <summary>
        /// Convert an object collection into a DataTable
        /// </summary>
        /// <param name="Collection"></param>
        /// <returns></returns>
        public static DataTable ToDataTable(object[] Collection)
        {
            DataTable T = null;

            if (Collection != null)
            {
                if (Collection.Length > 0)
                {
                    T = BuildDataTable(Collection[0]);
                    foreach (object obj in Collection)
                    {
                        AddRow(obj, T);
                    }
                }
            }

            return T;
        }
        /// <summary>
        /// Converts an object array into a datatable using the object properties
        /// </summary>
        /// <param name="Collection">collection of objects</param>
        /// <returns></returns>
        public static DataTable ToDataTableByProperties(object[] Collection)
        {
            DataTable T = null;

            if (Collection != null)
            {
                if (Collection.Length > 0)
                {
                    T = BuildDataTableByProperties(Collection[0]);
                    foreach (object obj in Collection)
                    {
                        AddRowByProperties(obj, T);
                    }
                }
            }

            return T;
        }
    }
}
