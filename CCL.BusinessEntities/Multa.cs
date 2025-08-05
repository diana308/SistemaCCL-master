using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class Multa
    {

        public Int64 MultaID { get; set; }
        public string Observacion { get; set; }

        public Decimal Monto { get; set; }

        public string ArchivoMulta { get; set; }
        public Solicitud Solicitud { get; set; }

        public Audiencia Audiencia { get; set; }

        public String UsuarioCaptura { get; set; }

        public DateTime FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime FechaModifico { get; set; }

        public Int16 Activo { get; set; }
    }
}
