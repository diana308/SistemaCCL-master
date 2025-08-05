using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace System.Common.Entities
{
  public  class Account
    {
       

        private String _Numcuenta;
        private String _NombreCuenta;
        private String _propietario;
        private Int32 _Numero;

        public Int32 Numero
        {
            get { return _Numero; }
            set { _Numero = value; }
        }
        public String NumCuenta {
            get { return _Numcuenta; }
            set { _Numcuenta = value; }
        }

        public String NombreCuenta
        {
            get { return _NombreCuenta; }
            set { _NombreCuenta = value; }
        }

        public String Propietario {
            get { return _propietario; }
            set { _propietario = value; }
        }
    }
}
