using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace F.IO.FileSystem
{
    public class File
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string GetFileName(string path)
        {
            string[] fparts = path.Split('\\');
            if (fparts != null)
            {
                if (fparts.Length > 0)
                {
                    return fparts[fparts.Length - 1];
                }
            }
            return "";
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="SrcFile"></param>
        /// <param name="DstFile"></param>
        /// <param name="overwrite"></param>
        public static void Copy(string SrcFile, string DstFile, bool overwrite)
        {
            System.IO.File.Copy(SrcFile, DstFile, overwrite);

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="FilePath"></param>
        public static void Delete(string FilePath)
        {
            System.IO.File.Delete(FilePath);

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="FilePath"></param>
        /// <returns></returns>
        public static bool Exists(string FilePath)
        {
            return System.IO.File.Exists(FilePath);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="SrcFile"></param>
        /// <param name="DstFile"></param>
        public static void Move(string SrcFile, string DstFile)
        {
            System.IO.File.Move(SrcFile, DstFile);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pstrFile"></param>
        /// <param name="pstrPath"></param>
        /// <returns></returns>
        public static string ReadTextFile(string pstrFile, string pstrPath)
        {
            StreamReader objDoc;
            string Content = "";
            try
            {
                if (pstrPath == "")
                {
                    objDoc = new StreamReader(AppDomain.CurrentDomain.BaseDirectory + pstrFile);
                }
                else
                {
                    objDoc = new StreamReader(pstrPath + pstrFile);
                }



                Content = objDoc.ReadToEnd();
                objDoc.Close();
                objDoc = null;
                return Content;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pstrFile"></param>
        /// <param name="pstrPath"></param>
        /// <returns></returns>
        public static string ReadTextFile(string pstrFile, string pstrPath, Encoding enc)
        {
            StreamReader objDoc;
            string Content = "";
            try
            {
                if (pstrPath == "")
                {
                    objDoc = new StreamReader(AppDomain.CurrentDomain.BaseDirectory + pstrFile, enc);
                }
                else
                {
                    objDoc = new StreamReader(pstrPath + pstrFile);
                }



                Content = objDoc.ReadToEnd();
                objDoc.Close();
                objDoc = null;
                return Content;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pstrFullPath"></param>
        /// <returns></returns>
        public static string ReadTextFile(string pstrFullPath)
        {
            StreamReader objDoc;
            string Content = "";
            try
            {
                objDoc = new StreamReader(pstrFullPath);

                Content = objDoc.ReadToEnd();
                objDoc.Close();
                objDoc = null;
                return Content;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pstrFullPath"></param>
        /// <returns></returns>
        public static string ReadTextFile(string pstrFullPath, Encoding enc)
        {
            StreamReader objDoc;
            string Content = "";
            try
            {
                objDoc = new StreamReader(pstrFullPath, enc);

                Content = objDoc.ReadToEnd();
                objDoc.Close();
                objDoc = null;
                return Content;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Content"></param>
        /// <param name="pstrFile"></param>
        /// <param name="pstrPath"></param>
        public static void WriteTextFile(string Content, string pstrFile, string pstrPath)
        {
            StreamWriter objDoc;
            try
            {
                if (pstrPath == "")
                {
                    objDoc = new StreamWriter(AppDomain.CurrentDomain.BaseDirectory + pstrFile);
                }
                else
                {
                    objDoc = new StreamWriter(pstrPath);
                }
                objDoc.Write(Content);
                objDoc.Close();
                objDoc = null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Content"></param>
        /// <param name="pstrFile"></param>
        /// <param name="pstrPath"></param>
        public static void WriteTextFile(string Content, string pstrFile, string pstrPath, Encoding enc)
        {
            StreamWriter objDoc;
            try
            {
                if (pstrPath == "")
                {
                    objDoc = new StreamWriter(AppDomain.CurrentDomain.BaseDirectory + pstrFile, false, enc);
                }
                else
                {
                    objDoc = new StreamWriter(pstrPath);
                }
                objDoc.Write(Content);
                objDoc.Close();
                objDoc = null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Content"></param>
        /// <param name="pstrFullPath"></param>
        public static void WriteTextFile(string Content, string pstrFullPath)
        {
            StreamWriter objDoc;
            try
            {
                objDoc = new StreamWriter(pstrFullPath);

                objDoc.Write(Content);
                objDoc.Close();
                objDoc = null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Content"></param>
        /// <param name="pstrFullPath"></param>
        public static void WriteTextFile(string Content, string pstrFullPath, Encoding enc)
        {
            StreamWriter objDoc;
            try
            {
                objDoc = new StreamWriter(pstrFullPath, false, enc);

                objDoc.Write(Content);
                objDoc.Close();
                objDoc = null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
