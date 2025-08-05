using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Common.Entities;
using System.Reflection;
using System.Data;

namespace System.Common
{
    public class MasterData
    {

        public MasterData()
        {

        }

        #region Public Methods
        /// <summary>
        /// 
        /// </summary>
        /// <param name="txtSearch"></param>
        /// <returns></returns>
        public static List<DataMasterConfigured> findAllDataMasterConfigured(String txtSearch)
        {

            String strValue;
            strValue = txtSearch.ToString().ToLower();

            List<DataMasterConfigured> dmcList = getListDataMasterConfigured().FindAll(p => F.Text.Input.IsNothing(p.ClassName, "").ToString().ToLower().Contains(strValue) ||
                                                                                           F.Text.Input.IsNothing(p.Identifier, "").ToString().ToLower().Contains(strValue) ||
                                                                                           F.Text.Input.IsNothing(p.DateConfig, "").ToString().ToLower().Contains(strValue) ||
                                                                                           F.Text.Input.IsNothing(p.UserName, "").ToString().ToLower().Contains(strValue)
                                                                                        );
            return dmcList;

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="txtSearch"></param>
        /// <returns></returns>
        public static List<MasterDataInfo> FindAllDataMasterInfo(String txtSearch)
        {

            String strValue;
            strValue = txtSearch.ToString().ToLower();

            List<MasterDataInfo> dmiList = getListDataMaster().FindAll(p => F.Text.Input.IsNothing(p.Name, "").ToString().ToLower().Contains(strValue) ||
                                                                                           F.Text.Input.IsNothing(p.Identifier, "").ToString().ToLower().Contains(strValue)
                                                                                           );
            return dmiList;

        }
        /// <summary>
        /// Encontrar un elemento en la lista de Datos Maestros Configurados
        /// </summary>
        /// <param name="be"></param>
        /// <returns></returns>
        public static DataMasterConfigured FindDataMasterConfigured(DataMasterConfigured be)
        {


            DataMasterConfigured dmc = getListDataMasterConfigured().Find(p => p.ClassName == be.ClassName ||
                                                                                 p.ClassNameType == be.ClassNameType ||
                                                                                 p.Identifier == be.Identifier ||
                                                                                 p.UserName == p.UserName
                                                                                 );
            return dmc;

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public List<DataMasterConfigured> addDataConfigured(DataMasterConfigured data)
        {
            CreateXML xml = new CreateXML();
            DataMasterConfigured dataMaster = new DataMasterConfigured();
            System.Security.Principal.WindowsIdentity user;
            user = System.Security.Principal.WindowsIdentity.GetCurrent();
            Logger log = new Logger();

            dataMaster.ClassName = data.ClassName;
            dataMaster.ClassNameType = data.ClassNameType;
            dataMaster.Identifier = data.Identifier;
            dataMaster.UserName = user.Name.ToString();
            dataMaster.DateConfig = DateTime.Now;


            //Escribe el cambio en la bitacora de cambios
            log.writeChangeLog(dataMaster, dataMaster);
            //return xml.InsertXml(dataMaster);
            return InsertBD(dataMaster);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dmc"></param>
        /// <returns></returns>
        private   List<DataMasterConfigured> InsertBD(DataMasterConfigured dmc)
        {
            String command;
            command = "Insert into DATAMASTERCONFIGURED (classname,classnametype,identifier,username,dateConfig)values ('" + dmc.ClassName + "','" + dmc.ClassNameType + "','" + dmc.Identifier + "','" + dmc.UserName + "',to_date('"+dmc.DateConfig.ToShortDateString()+"','dd/mm/yyyy'))";
            
            try
            {

                F.Data.DBFactory factory = new F.Data.DBFactory();
                factory.ExecuteDataTable(command);

                return getListDataMasterConfigured();

            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                return null;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static List<DataMasterConfigured> getListDataMasterConfigured()
        {
            List<DataMasterConfigured> list = new List<DataMasterConfigured>();
            //CreateXML xml = new CreateXML();
            //list = xml.getCollection();
            list = getCollectionMasterDataConfigured();
            return list;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static List<DataMasterConfigured> getCollectionMasterDataConfigured()
        {
            List<DataMasterConfigured> list = new List<DataMasterConfigured>();
            String command;
            command = "Select *  from DATAMASTERCONFIGURED";
            try
            {

                F.Data.DBFactory factory = new F.Data.DBFactory();

                DataTable ds = factory.ExecuteDataTable(command);

                foreach (DataRow dr in ds.Rows)
                {
                    DataMasterConfigured dmcObject = new DataMasterConfigured();
                    dmcObject.ClassName = Convert.ToString(dr["ClassName"]);
                    dmcObject.ClassNameType = Convert.ToString(dr["ClassNameType"]);
                    dmcObject.Identifier = Convert.ToString(dr["Identifier"]);
                    dmcObject.DateConfig = Convert.ToDateTime(dr["DateConfig"]);
                    dmcObject.Id = Convert.ToInt32(dr["IdDataMaster"]);

                    list.Add(dmcObject);

                }

            }
            catch (Exception ex)
            {
                return null;
            }
            
            return list;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="DataMasterConfigured"></param>
        /// <returns></returns>
        public static List<DataMasterConfigured> DeleteDataConfigured(DataMasterConfigured DataMasterConfigured)
        {
            //CreateXML xml = new CreateXML();
            //return xml.deleteDataConfigured(DataMasterConfigured);
            String command;
            command = "Delete from datamasterconfigured where iddatamaster = " + DataMasterConfigured.Id;

            try {
                F.Data.DBFactory factory = new F.Data.DBFactory();
                factory.ExecuteDataTable(command);

                return getListDataMasterConfigured();

            }catch(Exception ex){};

            return null;
        }
        /// <summary>
        /// Método que obtiene los datos de la lista de Datos Maestros Configurados
        /// que no esta en la lista de datos maestros.
        /// </summary>
        /// <param name="MdIList"></param>
        /// <param name="MdcList"></param>
        /// <returns></returns>
        public static List<MasterDataInfo> refreshListDataMasterInfo(List<MasterDataInfo> MdIList, List<DataMasterConfigured> MdcList)
        {


            var listRefresh = (from item1 in MdIList
                               where !(MdcList.Any(item2 => item2.ClassNameType == item1.ClassType.FullName))
                               select item1);

            List<MasterDataInfo> list = listRefresh.ToList();


            return list;

        }
        /// <summary>
        /// Método que regresa una lista de todos los datos maestros
        /// </summary>   
        public static List<MasterDataInfo> getListDataMaster()
        {
            List<MasterDataInfo> MasterDataInfoList = new List<MasterDataInfo>();

            MasterDataInfo BussinessentityAssambly = new MasterDataInfo();

            try
            {
                foreach (Type tipo in GetTypesInNamespace(BussinessentityAssambly.GetType().Assembly, "Entities"))
                {
                    MasterDataInfo info = GetInfoDataMaster(tipo);
                    if (info != null)
                    {
                        info.ClassType = tipo;
                        MasterDataInfoList.Add(info);
                    }
                }
                return MasterDataInfoList;
            }
            catch (Exception ex)
            {

            };
            return null;
        }
        /// <summary>
        /// Método que regresa los atributos de una clase configurada como Datos Maestros.
        /// </summary>
        /// <param name="classInfo"></param>
        /// <returns></returns>
        private static MasterDataInfo GetInfoDataMaster(Type classInfo)
        {
            object[] array = classInfo.GetCustomAttributes(typeof(MasterDataInfo), true);
            if (array.Length > 0)
                return (MasterDataInfo)array[0];
            else
                return null;
        }
        /// <summary>
        /// Metodo que regresa un arreglo de 
        /// </summary>
        /// <param name="assembly"></param>
        /// <param name="nameSpace"></param>
        /// <returns></returns>
        static private Type[] GetTypesInNamespace(Assembly assembly, string nameSpace)
        {

            return assembly.GetTypes().Where(t => t.Namespace.StartsWith(nameSpace)).ToArray();

        }
        #endregion
       
    }//end MasterData

}
