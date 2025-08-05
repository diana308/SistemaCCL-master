using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class TipoIdentificacionEnLinea
    {
        public TipoIdentificacionEnLinea()
        {
        }

        public TipoIdentificacionEnLinea(Int16 TipoIden, string Nombre)
        {
            this.TipoIdentificacionEnLineaID = TipoIden;
            this.Nombre = Nombre;
        }
        public Int16 TipoIdentificacionEnLineaID { get; set; }

        public string Nombre { get; set; }

        public Int16? Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

    }
}
