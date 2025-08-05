using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace F.Runtime.Application.Services
{
    /// <summary>
    /// This class represents a living object created from a Plug-in
    /// </summary>
    public class Instance
    {

        #region Private Members
            private AppDomain domain;
            private object objectInstance;
        #endregion

        #region Properties
            /// <summary>
            /// 
            /// </summary>
            public object ObjectInstance
            {
                get { return objectInstance; }
                set { objectInstance = value; }
            }
            
            /// <summary>
            /// 
            /// </summary>
            public AppDomain Domain
            {
                get
                {
                    return domain;
                }
                set { domain = value; }
            }
        #endregion


    }
}
