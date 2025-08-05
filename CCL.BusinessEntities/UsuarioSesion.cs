using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class UsuarioSesion
    {
        #region Constructors
        public UsuarioSesion()
        {

        }
        #endregion

        public String Usr { get; set; }

        public String Psw { get; set; }

        public bool Logeado { get; set; }
        public string Token { get; set; }

        public bool Codificado { get; set; } // 14 Jun 2023

    }
}
