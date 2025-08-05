using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class Digitalizacion
    {
        public Digitalizacion()
        {
        }
        public Int64 DigitalizacionID {get; set;}

        public bool Reemplazar { get; set; }
        public Int16 Orden { get; set; }

        public Int16 TipoDocumentoID { get; set; }
        public TipoDocumento TipoDocumento { get; set; }

        public Guid SolicitudID { get; set; }
        public string NumeroExpediente { get; set; }
        public String Nombre { get; set; }
        public Int16 Activo { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime FechaModifico { get; set; }


    }
}
