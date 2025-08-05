using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using System.Xml;

namespace F.Xml
{
    public class Serializer
    {
        #region Private Members and Properties
        private string xmlText;
        /// <summary>
        /// Xml Text Body
        /// </summary>
        public string XmlText
        {
            get { return xmlText; }
            set { xmlText = value; }
        }

        private string fileHeader = "<?xml version=\"1.0\" encoding=\"utf-8\" ?>\n";
        #endregion

        #region Public Methods
        /// <summary>
        /// Render an object property as a XML attribute
        /// </summary>
        /// <param name="P">PropertyInfo instance</param>
        /// <param name="obj">Propety owner object instance</param>
        /// <returns></returns>
        public string RenderAttribute(PropertyInfo P, object obj)
        {
            string tRet = string.Empty;

            if (P != null)
            {

                tRet = "<#name# type=\"attribute\" datatype=\"#type#\">#value#</#name#>\n";

                tRet = tRet.Replace("#name#", P.Name);
                tRet = tRet.Replace("#type#", P.PropertyType.FullName);

                if (obj != null)
                {

                    object val = null;
                    try
                    {
                        val = P.GetValue(obj, null);
                    }
                    catch
                    {

                    }


                    if (val == null)
                    {
                        tRet = tRet.Replace("#value#", "");
                    }
                    else
                    {
                        tRet = tRet.Replace("#value#", val.ToString());
                    }


                }
                else
                {
                    tRet = tRet.Replace("#value#", string.Empty);
                }
            }

            return tRet;
        }
        /// <summary>
        /// Creates a XmlDocument with a XML Object Model from an object Intance
        /// </summary>
        /// <param name="obj">Object Instance</param>
        /// <returns></returns>
        public XmlDocument RenderObject(object obj)
        {
            string tRet = string.Empty;

            if (obj != null)
            {
                string atts = string.Empty;
                Type T = obj.GetType();

                tRet = "<#name# type=\"object\" datatype=\"#type#\">\n#attributes#</#name#>";

                tRet = tRet.Replace("#name#", T.Name);
                tRet = tRet.Replace("#type#", T.FullName);

                foreach (PropertyInfo P in T.GetProperties())
                {
                    atts += RenderAttribute(P, obj);
                }

                tRet = fileHeader + tRet.Replace("#attributes#", atts);

            }
            xmlText = tRet;
            if (xmlText != null)
            {
                if (xmlText.Length > 0)
                {
                    XmlDocument x = new XmlDocument();
                    x.LoadXml(xmlText);
                    return x;
                }
            }

            return null;
        }
        /// <summary>
        /// Load XML object model to an object instance, from XmlDocument Object
        /// </summary>
        /// <param name="xDoc">XmlDocument Instance</param>
        /// <param name="obj">Object instance</param>
        /// <returns></returns>
        public object LoadXmlIntoObject(XmlDocument xDoc, object obj)
        {
            if (xDoc != null)
            {
                if (xDoc.ChildNodes != null)
                {
                    if (xDoc.ChildNodes.Count > 0)
                    {
                        Type T = obj.GetType();
                        Type Tp = null;
                        PropertyInfo P = null;
                        foreach (XmlNode n in xDoc.ChildNodes)
                        {
                            if (n.HasChildNodes)
                            {
                                if (n.Name.ToLower() == T.Name.ToLower())
                                {
                                    foreach (XmlNode c in n.ChildNodes)
                                    {
                                        P = T.GetProperty(c.Name);

                                        if (P != null)
                                        {
                                            try
                                            {
                                                if (c.InnerText != null)
                                                    if (c.InnerText.Length > 0)
                                                    {
                                                        Tp = Type.GetType(c.Attributes.GetNamedItem("datatype").Value);
                                                        if (Tp != null)
                                                        {
                                                            if (Tp.IsEnum)
                                                            {
                                                                P.SetValue(obj,
                                                                    Enum.Parse(Tp, c.InnerText)
                                                                    , null);
                                                            }
                                                            else
                                                            {
                                                                P.SetValue(obj,
                                                                    Convert.ChangeType(c.InnerText,
                                                                    Tp),
                                                                    null);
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
                            }
                        }
                    }
                }
            }
            return obj;
        }
        /// <summary>
        /// Load XML object model to an object instance, from XML File
        /// </summary>
        /// <param name="path">Path for source XML file</param>
        /// <param name="obj">Object to map against XML file</param>
        /// <returns></returns>
        public object LoadXmlIntoObject(string path, object obj)
        {

            if (System.IO.File.Exists(path))
            {
                if (path.Contains(".xml"))
                {
                    XmlDocument xDoc = new XmlDocument();
                    xDoc.Load(path);
                    LoadXmlIntoObject(xDoc, obj);
                }
            }
            return obj;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="o"></param>
        /// <returns></returns>
        public static string Serialize<T>(T o)
        {
            System.Xml.Serialization.XmlSerializer
                xml = new System.Xml.Serialization.XmlSerializer(o.GetType());
            System.Text.StringBuilder sb = new StringBuilder();
            xml.Serialize(new System.IO.StringWriter(sb), o);
            
            return sb.ToString();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="xmlStr"></param>
        /// <returns></returns>
        public static T Deserialize<T>(string xmlStr)
        {
            System.Xml.Serialization.XmlSerializer
                    xml = new System.Xml.Serialization.XmlSerializer(typeof(T));
            return (T)xml.Deserialize(new System.IO.StringReader(xmlStr));
            

        }
        #endregion
    }
}
