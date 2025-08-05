using System;
using System.Reflection;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace F.Runtime.Application.Services
{
    public class TypeCollection : Dictionary<string, Type>
    {
    }
    public class PropertyCollection : Dictionary<string, PropertyInfo>
    {
    }
    public class MethodCollection : Dictionary<string, MethodInfo>
    {
    }
    public class MemberCollection : Dictionary<string, MemberInfo>
    {
    }
    public sealed class AssemblyNavigator
    {
        public static object Copy(object obj)
        {
            object newobj = null;
            if (obj != null)
            {
                newobj = obj.GetType().Assembly.CreateInstance(obj.GetType().FullName);
                foreach (PropertyInfo P in newobj.GetType().GetProperties())
                {
                    try
                    {
                        newobj.GetType().GetProperty(P.Name).SetValue(newobj, P.GetValue(obj, null), null);
                    }
                    catch { }
                }

            }
            return newobj;
        }
        public static object GetPropertyValue(object Obj, string propertyName)
        {
            PropertyInfo p = Obj.GetType().GetProperty(propertyName);
            if (p != null)
            {
                p.GetValue(Obj, null);
            }
            return null;
        }
        public static object CreateIntance(Type T)
        {
            return T.Assembly.CreateInstance(T.FullName);
        }
        public static bool GetMembers(Type T, ref MemberCollection members)
        {
            bool toRet = false;

            if (T != null)
            {
                if (members == null)
                    members = new MemberCollection();
                members.Clear();
                foreach (MemberInfo M in T.GetMembers())
                {
                    members.Add(M.Name, M);
                    toRet = true;
                }
            }

            return toRet;
        }
        public static bool GetProperties(Type T, ref PropertyCollection properties)
        {
            bool toRet = false;

            if (T != null)
            {
                if (properties == null)
                    properties = new PropertyCollection();
                properties.Clear();
                foreach (PropertyInfo P in T.GetProperties())
                {
                    properties.Add(P.Name, P);
                    toRet = true;
                }
            }

            return toRet;
        }

        public static bool GetMethods(Type T, ref MethodCollection methods)
        {
            bool toRet = false;

            if (T != null)
            {
                if (methods == null)
                    methods = new MethodCollection();
                methods.Clear();
                foreach (MethodInfo M in T.GetMethods())
                {
                    methods.Add(M.Name, M);
                    toRet = true;
                }
            }

            return toRet;
        }

        public static bool GetTypes(string asmName, ref TypeCollection plugins, string interfaceName)
        {
            Assembly asm = Assembly.Load(asmName);
            return GetTypes(asm, ref plugins, interfaceName);
        }
        public static bool GetTypes(Assembly objDLL, ref TypeCollection plugins, string interfaceName)
        {
            bool toRet = false;
            Type objType;
            if (objDLL != null)
            {
                if (plugins == null)
                    plugins = new TypeCollection();
                plugins.Clear();

                foreach (object oType in objDLL.GetTypes())
                {
                    objType = (Type)oType;
                    //Only look at public types
                    if (objType.IsPublic == true)
                    {
                        if (objType.BaseType != null)
                        {
                            if (objType.BaseType.FullName.ToLower().Equals(interfaceName.ToLower()) ||
                                objType.GetInterface(interfaceName) != null)
                            {
                                plugins.Add(objType.Name, objType);

                                toRet = true;
                            }
                        }
                    }
                }
            }
            return toRet;
        }
    }
}
