using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace F.Runtime.Application.Services
{
    
    /// <summary>
    /// 
    /// </summary>
    public class AddInHandler
    {
        #region Private Members
            private List<string> dllsearchPath;
            private string searchpath;
            private string pattern;
            private string implements;
            private AddInCollection addIns;
            private Dictionary<string, Instance> instances;
        #endregion

        #region Properties

        public List<string> dllSearchPath
        {
            get
            {
                if (dllsearchPath == null)
                    dllsearchPath = new List<string>();
                return dllsearchPath;
            }
            set { dllsearchPath = value; }
        }
        

        public string SearchPath
        {
            get { return searchpath; }
            set { searchpath = value; }
        }
        

        public string Pattern
        {
            get { return pattern; }
            set { pattern = value; }
        }
        

        public string Implements
        {
            get { return implements; }
            set { implements = value; }
        }
        

        public AddInCollection AddIns
        {
            get
            {
                if (addIns == null)
                    addIns = new AddInCollection();
                return addIns;

            }
            set { addIns = value; }
        }
        

        public Dictionary<string, Instance> Instances
        {
            get
            {
                if (instances == null)
                    instances = new Dictionary<string, Instance>();
                return instances;
            }
            set { instances = value; }
        }

        public AddIn AddNewAddIn(string path)
        {
            Assembly objDLL;
            objDLL = Assembly.LoadFrom(path);
            AddIn A = ExamineAssembly(objDLL, path, implements);
            string asmName;

            if (A != null)
            {
                asmName = objDLL.GetName().Name;
                if (!AddIns.ContainsKey(asmName))
                {
                    AddIns.Add(asmName, A);
                }
                else
                {
                    AddIns[asmName] = A;
                }

            }

            return A;
        }
        public int LoadAddIns()
        {
            int r = 0;
            if (AddIns.Count > 0)
            {
                foreach (KeyValuePair<string, AddIn> a in AddIns)
                {
                    LoadAddIn(a.Key, a.Value.ClassName, a.Value.AssemblyPath, true);
                    r++;
                }
            }
            return r;
        }
        public bool LoadAddIn(string addInName, string classname, string path, bool refresh)
        {
            if (Instances.ContainsKey(classname) == false)
            {
                Instance I = CreateInstance(classname, path, dllSearchPath);
                if (I != null)
                {
                    Instances.Add(addInName, I);
                }
                return true;
            }
            else
            {
                if (refresh)
                {
                    Instance I = CreateInstance(classname, path, dllsearchPath);
                    if (I != null)
                    {
                        Instances[addInName] = I;
                    }
                    return true;
                }
            }
            return false;
        }
        public bool UnLoadAddIn(string name)
        {
            if (Instances.ContainsKey(name))
            {
                if (Instances[name] != null)
                {
                    AppDomain.Unload(Instances[name].Domain);
                    return true;
                }
            }
            return false;
        }

        public int FindAddIns(bool refresh)
        {

            string[] strDLLs;


            strDLLs = Directory.GetFileSystemEntries(searchpath, pattern);

            if (refresh)
                AddIns.Clear();

            for (int intIndex = 0; intIndex < strDLLs.Length; intIndex++)
            {
                try
                {
                    AddNewAddIn(strDLLs[intIndex]);
                }
                catch (Exception ex)
                {

                }

            }

            return AddIns.Count;
        }


        public Instance GetInstance(string name)
        {
            if (AddIns.ContainsKey(name))
            {
                return CreateInstance(AddIns[name]);
            }
            return null;
        }

        public static Instance CreateInstance(AddIn AddIN)
        {
            Assembly objDLL;
            //object objAddIn;
            Instance obj = new Instance();
            try
            {

                obj.Domain = AppDomain.CreateDomain("dmn" + AddIN.ClassName);


                objDLL = obj.Domain.Load(AssemblyName.GetAssemblyName(AddIN.AssemblyPath));

                obj.ObjectInstance = objDLL.CreateInstance(AddIN.ClassName);
                return obj;
                ////Load dll
                //objDLL = Assembly.LoadFrom(AddIN.AssemblyPath );
                ////Create and return Class instance
                //objAddIn = objDLL.CreateInstance(AddIN.ClassName );
                //return objAddIn;
            }
            catch (Exception ex)
            {


            }
            return null;
        }

        public static Instance CreateInstance(string ClassName, string AssemblyPath, List<string> dllPaths)
        {
            Assembly objDLL;
            //object objAddIn;
            Instance obj = new Instance();
            try
            {

                obj.Domain = AppDomain.CreateDomain("dmn" + ClassName);
                obj.Domain.SetShadowCopyFiles();


                objDLL = obj.Domain.Load(AssemblyName.GetAssemblyName(AssemblyPath));
                obj.ObjectInstance = objDLL.CreateInstance(ClassName);

                return obj;
                ////Load dll
                //objDLL = Assembly.LoadFrom(AssemblyPath);
                ////Create and return Class instance
                //objAddIn = objDLL.CreateInstance(ClassName);
                //return objAddIn;
            }
            catch 
            {

                return null;
            }

        }

        public static AddIn ExamineAssembly(Assembly objDLL, string Path, string InterfaceName)
        {
            Type objType;
            //Type objInterface;
            AddIn AddIN = null;
            //Loop through each type in the DLL

            foreach (object oType in objDLL.GetTypes())
            {
                objType = (Type)oType;
                //Only look at public types
                if (objType.IsPublic == true)
                {
                    if (//objType.BaseType.FullName.ToLower().Equals(InterfaceName.ToLower()) ||//**bcd** revisar si conviene quitarlo, para forzar al uso solo de interfaces
                        objType.GetInterface(InterfaceName) != null

                        )
                    {
                        AddIN = new AddIn();
                        AddIN.ClassName = objType.FullName;
                        AddIN.AssemblyPath = Path;
                    }
                }
            }
            return AddIN;
        }

        /// <summary></summary>
        public bool Install(string path)
        {
            string[] fname = path.Split('\\');
            string newPath = string.Empty;
            bool toRet = false;
            if (fname != null)
            {
                if (fname.Length > 1)
                {
                    newPath = searchpath + "\\" + fname[fname.Length - 1];
                    System.IO.File.Copy(path, newPath, true);
                    if (System.IO.File.Exists(newPath))
                    {
                        AddNewAddIn(newPath);
                    }
                    toRet = true;
                }
            }
            return toRet;
        }
        /// <summary></summary>
        public void Uninstall(string name)
        {
            if (AddIns.ContainsKey(name))
            {
                if (System.IO.File.Exists(AddIns[name].AssemblyPath))
                {
                    System.IO.File.Delete(AddIns[name].AssemblyPath);
                }
                AddIns.Remove(name);
            }
        }
        #endregion

    }
}
