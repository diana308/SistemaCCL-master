using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CCL.BusinessLogic;
using CCL.Core.BusinessEntities;

namespace SistemaCCL.Helpers
{
    public static class BuzonHelper
    {

        public static Buzon GenerarBuzon(Int16 TipoPersonaID, Personas Per, Empresa Emp, string UsuModifico)
        {
            BuzonBL BBL = new BuzonBL();

            Buzon B = new Buzon();
            string Psw = "";
            string NombreUsuario = TipoPersonaID.ToString() != string.Empty && TipoPersonaID == 1 ? Per.CURP : Emp.RFC;

            string Clave = TipoPersonaID.ToString() != string.Empty && TipoPersonaID == 1 ? Per.CURP : Emp.RFC;
            string Nombre = NombreUsuario;
            string PApellido = TipoPersonaID.ToString() != string.Empty && TipoPersonaID == 1 ? Per.PrimerApellido : "";
            string SApellido = TipoPersonaID.ToString() != string.Empty && TipoPersonaID == 1 ? Per.SegundoApellido : "";

            B.Contrasena = GenerarContrasena(Clave, Nombre, PApellido, SApellido, TipoPersonaID, out Psw);
            B.Psw = Psw;
            B.Usuario = TipoPersonaID.ToString() != string.Empty && TipoPersonaID == 1 ? Per.CURP : Emp.RFC;
            B.FechaCaptura = DateTime.Now;
            B.FechaModifico = DateTime.Now;
            B.UsuarioCaptura = UsuModifico;
            B.UsuarioModifico = UsuModifico;
            B.Activo = 1;
            B.TipoPersonaID = TipoPersonaID.ToString() != string.Empty ? TipoPersonaID : 0;
            B.PropietarioID = B.TipoPersonaID == 1 ? Per.PersonaID : Emp.EmpresaID;

            return B;
        }


        public static string GenerarContrasena(string Clave, string Nombre, string PrimerApellido,
            string SegundoApellido, Int16 TipoPersona, out string psw)
        {
            string contrasena = "";
            string Mes, Dia;
            string Anio;

            psw = "";

            Clave = Clave.Replace('_', '&');

            if (TipoPersona == 1)
            {
                //clave es CURP
                Anio = Clave.Substring(4, 2);
                Mes = Clave.Substring(6, 2);
                Dia = Clave.Substring(8, 2);

                string mm = Mes.Length == 1 ? "0" + Mes.ToString() :
                            Mes.Length == 0 ? "00" : Mes.ToString();

                string dd = Dia.Length == 1 ? "0" + Dia.ToString() :
                            Dia.Length == 0 ? "00" : Dia.ToString();

                contrasena = mm + dd + Nombre.Substring(0, 1).ToUpper() + PrimerApellido.Substring(0, 1).ToLower() +
                    (SegundoApellido != null && SegundoApellido.Trim() != string.Empty ? SegundoApellido.Substring(0, 1).ToLower() : "X");


                contrasena = contrasena + GeneraCaracter(true) + GeneraCaracter(true) + GeneraCaracter(false) + GeneraCaracter(false);

            }
            if (TipoPersona == 2)
            {
                //clave es RFC
                Anio = Clave.Substring(3, 2);
                Mes = Clave.Substring(5, 2);
                Dia = Clave.Substring(7, 2);

                string mm = Mes.ToString().Length == 1 ? "0" + Mes.ToString() :
                            Mes.ToString().Length == 0 ? "00" : Mes.ToString();
                string dd = Dia.ToString().Length == 1 ? "0" + Dia.ToString() :
                            Dia.ToString().Length == 0 ? "00" : Dia.ToString();

                contrasena = mm + dd + Nombre.Substring(0, 1).ToUpper() + Nombre.Substring(1, 1).ToLower() +
                    Nombre.Substring(2, 1).ToLower();

                contrasena = contrasena + GeneraCaracter(true) + GeneraCaracter(true) + GeneraCaracter(false) + GeneraCaracter(false);

            }

            if (contrasena != null && contrasena.Length > 1)
            {
                psw = contrasena;
                contrasena = CCL.BusinessLogic.Encrypt.GetSHA256(contrasena);
            }


            return contrasena;
        }

        private static string GeneraCaracter(bool GeneraLetra)
        {

            Random rand = new Random();
            string caracter = "";



            if (GeneraLetra)
            {
                int numero = rand.Next(26);

                char letra = (char)(((int)'A') + numero);
                caracter = letra.ToString();
            }
            else
            {
                int numero = rand.Next(10);
                caracter = numero.ToString();
            }

            return caracter;

        }

    }
}
