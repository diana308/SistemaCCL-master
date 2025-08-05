using System;
using System.Collections.Generic;
using System.Text;

namespace CCL.BusinessEntities
{
    public class AuthorizeData
    {
        public String Usuario
        {
            get; set;
        }
        public String Clave
        {
            get; set;
        }

        public String Token { get; set; }
    }
}


