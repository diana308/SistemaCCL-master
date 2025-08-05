using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.Reflection;
using System.Data.Common;

/*****************************************************************************
 * F.Data IS AN OPEN SOURCE DATA ACCESS LAYER
 * THIS DOES NOT REQUIRE ANY KIND OF LICENSEING
 * USERS ARE FREE TO MODIFY THE SOURCE CODE AS PER REQUIREMENT
 * ANY SUGGESTIONS ARE MOST WELCOME (SEND THE SAME TO AK.TRIPATHI@YAHOO.COM WITH F.Data AS SUBJECT LINE 
 * ---------------- AUTHOR DETAILS--------------
 * NAME     : ASHISH TRIPATHI
 * LOCATION : BANGALORE (INDIA)
 * EMAIL    : AK.TRIPATHI@YAHOO.COM
 * MOBILE   : +91 98809 46821
 ******************************************************************************/
namespace F.Data
{
    /// <summary>
    /// A Singlton class which provides and loads the necessary assembly
    /// </summary>
    public class AssemblyProvider
    {
        private static AssemblyProvider _assemblyProvider = null;
       
        private string _providerName = string.Empty;
        /// <summary>
        /// 
        /// </summary>
        public AssemblyProvider()
        {
            _providerName = Configuration.GetProviderName(Configuration.DefaultConnection) ;                       
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="providerName"></param>
        public AssemblyProvider(string providerName)
        {
            _providerName = providerName;
        }


        #region Refactored Code
        /// <summary>
        /// 
        /// </summary>
        public DbProviderFactory Factory
        {
            get
            {
                DbProviderFactory factory = DbProviderFactories.GetFactory(_providerName);
                return factory;
            }
        }

        #endregion

        #region public Methods and Properties
        /// <summary>
        /// 
        /// </summary>
        /// <param name="providerName"></param>
        /// <returns></returns>
        public static AssemblyProvider GetInstance(string providerName)
        {
            if (_assemblyProvider == null)
            {
                _assemblyProvider = new AssemblyProvider(providerName);
            }
            return _assemblyProvider;
        }
       
        #endregion


    }
}
