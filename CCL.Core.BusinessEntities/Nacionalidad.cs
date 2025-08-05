using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Nacionalidad
    {
        public Nacionalidad()
        {

        }

        public Nacionalidad(Int16 NacID, string Nombre)
        {
            NacionalidadID = NacID;
            this.Nombre = Nombre;
        }
        public Int16? NacionalidadID { get; set; }
        public string Nombre { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public Int16? Activo { get; set; }

    }
}
