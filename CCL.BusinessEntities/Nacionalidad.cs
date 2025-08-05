using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class Nacionalidad
    {
        public Nacionalidad()
        {

        }

        public Nacionalidad(Int32 NacID, string Nombre)
        {
            NacionalidadID = NacID;
            this.Nombre = Nombre;
        }
        public Int32 NacionalidadID { get; set; }
        public string Nombre { get; set; }


        public Int16 Activo { get; set; }
        public string UsuarioCaptura { get; set; }

        public DateTime FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime FechaModifico { get; set; }


    }
}
