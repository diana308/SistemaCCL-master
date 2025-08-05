
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;




namespace CCL.BusinessEntities
{
    public class Entidad
    {

        public Entidad()
        {
        }

        public Entidad(string EntID, string Nombre)
        {
            this.EntidadID = EntID;
            this.Nombre = Nombre;
        }

        public string EntidadID { get; set; }

        public string Nombre { get; set; }

        public string Abreviatura { get; set; }

        public string CapID { get; set; }

        public string Capital { get; set; }

        public string CveCURP { get; set; }

        public int PobTot { get; set; }

        public int PobMas { get; set; }

        public int PobFem { get; set; }
        public Int16 Activo { get; set; }
        public string UsuarioCaptura { get; set; }

        public DateTime FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime FechaModifico { get; set; }

        public int VersionRegistro { get; set; }

        public bool EstatusRegistro { get; set; }
    }
}