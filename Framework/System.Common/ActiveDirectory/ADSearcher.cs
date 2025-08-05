using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace System.Common
{
    public class ADSearcher
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="domain"></param>
        /// <param name="filter"></param>
        /// <returns></returns>
        public static DataTable SearchUsersInActiveDirectory(string domain, string filter)
        {
            F.Net.ActiveDirectory.Query adq = new F.Net.ActiveDirectory.Query();
            //Configurar el filtro

            filter = filter.Replace(" ", "*");
            filter = filter.Replace(",", "*");
            while (filter.IndexOf("**") >= 0)
            {
                filter = filter.Replace("**", "*");
            }
            if (domain.Trim() != "default" && domain.Trim().Length > 0)
            {
                adq.Domain = domain;
            }

            adq.AddFilter(F.Net.ActiveDirectory.ADColumns.name + "=*" + filter + "*");
            adq.AddFilter(F.Net.ActiveDirectory.ADColumns.sAMAccountName + "=*" + filter + "*");
            adq.AddFilter(F.Net.ActiveDirectory.ADColumns.sn + "=*" + filter + "*");
            adq.AddFilter(F.Net.ActiveDirectory.ADColumns.givenName + "=*" + filter + "*");
            adq.AddFilter(F.Net.ActiveDirectory.ADColumns.mail + "=*" + filter + "*");
            //Configurar el resultado de la consulta

            adq.AddResultColumn(F.Net.ActiveDirectory.ADColumns.sAMAccountName);
            adq.AddResultColumn(F.Net.ActiveDirectory.ADColumns.name);
            adq.AddResultColumn(F.Net.ActiveDirectory.ADColumns.givenName);
            adq.AddResultColumn(F.Net.ActiveDirectory.ADColumns.mail);
            adq.AddResultColumn(F.Net.ActiveDirectory.ADColumns.sn);
            adq.AddResultColumn(F.Net.ActiveDirectory.ADColumns.userPrincipalName );

            adq.GetAllColumns = false;

            DataTable dt = adq.Search ();

            return dt;
        }
    }
}
