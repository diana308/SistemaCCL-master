using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Common.Entities;
using System.IO;

namespace System.Common
{
 public   class CreateXML
    {
   
     #region variables
     public static XmlDocument documento;
     private static String path;
     #endregion

         /// <summary>
         /// 
         /// </summary>
         /// <param name="Ruta"></param>
         public CreateXML(String Ruta) { 
             path = Ruta;
         }
         /// <summary>
         /// 
         /// </summary>
         public CreateXML() {
             path = "DataMasterConfigured.xml";
         }
        /// <summary>
        /// Crear el archivo Xml
        /// </summary>
        /// <param name="path"></param>
        public static void CreateXml(String path, String nodoR)
        {
            XDocument document = new XDocument(new XDeclaration("1.0", "utf-8", null));

            //Crear el nodo raiz y lo añadimos al documento
            XElement nodoRaiz = new XElement(nodoR);
            document.Add(nodoRaiz);

            document.Save(path);

        }
     /// <summary>
     /// 
     /// </summary>
     /// <param name="be"></param>
     /// <returns></returns>
        private XmlNode CrearNodoXml(DataMasterConfigured be)
        {
            //Crear el nodo que deseamos insertar.
            XmlElement DataMaster = documento.CreateElement("DataMaster");

            //Crear el elemento Id.
            XmlElement Id = documento.CreateElement("Id");
            Id.InnerText = be.Id.ToString();
            DataMaster.AppendChild(Id);

            //Crear el elemento ClassName.
            XmlElement ClassName = documento.CreateElement("ClassName");
            ClassName.InnerText = be.ClassName;
            DataMaster.AppendChild(ClassName);
            //Crear el elemento ClassName.
            XmlElement ClassNameType = documento.CreateElement("ClassNameType");
            ClassNameType.InnerText = be.ClassNameType;
            DataMaster.AppendChild(ClassNameType);

            //Crear el elemento Identifier.
            XmlElement Identifier = documento.CreateElement("Identifier");
            Identifier.InnerText = be.Identifier;
            DataMaster.AppendChild(Identifier);

            //Crear el elemento Usuario.
            XmlElement Usuario  = documento.CreateElement("User");
            Usuario.InnerText = be.UserName;
            DataMaster.AppendChild(Usuario);

            //Crear el elemento DAte.
            XmlElement Date = documento.CreateElement("Date");
            Date.InnerText = be.DateConfig.ToString();
            DataMaster.AppendChild(Date);

            return DataMaster;
        }
        private Int32 createIdDataMaster()
        {

            List<DataMasterConfigured> DataMasterConfigured = new List<DataMasterConfigured>();
            Int32 Posicion;
            Int32 Secuencia = 0;
            DataMasterConfigured = LoadXmlToList(path);
            Posicion = DataMasterConfigured.Count();

            if (Posicion >= 1)
            {
                Posicion = Posicion - 1;
                Secuencia = DataMasterConfigured[Posicion].Id;

            }

            Secuencia = Secuencia + 1;

            return Secuencia;
        }

        public List<DataMasterConfigured> getCollection() {

            return LoadXmlToList(path);
        
        }
        private void InsertarFileXml(DataMasterConfigured dataMaster, String path)
        {

            if (!File.Exists(path))
            {
                CreateXml(path, "DataMasterConfigured");
                //File.Create(Server.MapPath("") + "\\Blogger\\BitacoraCambio.xml");

            }
            //Cargamos el documento XML.
            documento = new XmlDocument();


            documento.Load(path);

            //Crear el nodo a insertar.
            XmlNode cambio = this.CrearNodoXml(dataMaster);

            //Obtener el nodo raiz del documento.
            XmlNode nodoRaiz = documento.DocumentElement;

            //Insertar el nodo cambio al final del archivo
            nodoRaiz.InsertAfter(cambio, nodoRaiz.LastChild);   //***

            documento.Save(path);
        }
        private List<DataMasterConfigured> LoadXmlToList(String path)
        {
            List<DataMasterConfigured> lista = new List<DataMasterConfigured>();
            try
            {
                XmlDocument xml = new XmlDocument();

                xml.Load(path);

                XmlNodeList resultado = xml.GetElementsByTagName("DataMasterConfigured");
                XmlNodeList cambio = ((XmlElement)resultado[0]).GetElementsByTagName("DataMaster");
                foreach (XmlElement nodo in cambio)
                {
                    int i = 0;

                    DataMasterConfigured be = new DataMasterConfigured
                    {
                        Id = Convert.ToInt32(nodo["Id"].InnerText)
                      ,
                        ClassName = nodo["ClassName"].InnerText
                      ,
                        UserName = nodo["User"].InnerText
                      ,
                        DateConfig = Convert.ToDateTime(nodo["Date"].InnerText)

                      , ClassNameType = nodo["ClassNameType"].InnerText

                      ,
                        Identifier = nodo["Identifier"].InnerText



                    };
                    lista.Add(be);
                }
            }
            catch  { }
            return lista;
        }

       
        public List<DataMasterConfigured>  InsertXml(DataMasterConfigured dataMaster) {

            DataMasterConfigured newRow = new DataMasterConfigured();
            
            System.Security.Principal.WindowsIdentity user;
            user = System.Security.Principal.WindowsIdentity.GetCurrent();


            newRow.Id = createIdDataMaster();
            newRow.ClassName = dataMaster.ClassName;
            newRow.ClassNameType = dataMaster.ClassNameType;
            newRow.Identifier = dataMaster.Identifier;
            newRow.UserName = user.Name.ToString();
            newRow.DateConfig = DateTime.Now;

            InsertarFileXml(newRow,path);

            return LoadXmlToList(path);


        
        }
        public List<DataMasterConfigured> deleteDataConfigured( DataMasterConfigured DataMaster)
        {

            //Cargamos el documento XML.
            documento = new XmlDocument();
            documento.Load(path);

            //Obtenemos el nodo raiz del documento.
            XmlElement DataMasterConfigured = documento.DocumentElement;

            //Obtenemos la lista de todos los cambios.
            XmlNodeList listaData = documento.SelectNodes("DataMasterConfigured/DataMaster");

            foreach (XmlNode item in listaData)
            {
                //Determinamos el nodo a modificar por medio del id de empleado.
                if (item.FirstChild.InnerText == DataMaster.Id.ToString())
                {
                    
                    XmlNode nodoOld = item;
                   
                    DataMasterConfigured.RemoveChild(nodoOld);
                }
            }

            //Salvamos el documento.
            documento.Save(path);

            return LoadXmlToList(path);
        }
        
    }
}
