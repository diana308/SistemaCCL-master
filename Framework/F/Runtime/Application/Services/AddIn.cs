using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace F.Runtime.Application.Services
{
    /// <summary>
    /// This class represents a Add-In entry for the AddInCollection type, this stores the class name and the path to the containing assembly
    /// </summary>
    public class AddIn
    {
        #region Private Members
            private string assemblypath;
            private string className;
        #endregion

        #region Properties
            public string ClassName
            {
                get { return className; }
                set { className = value; }
            }
            public string AssemblyPath
            {
                get { return assemblypath; }
                set { assemblypath = value; }
            }
        #endregion
    }
}
