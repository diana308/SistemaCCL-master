using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Digitalizacion
    {
        public Digitalizacion()
        {
        }
        public Int64? DigitalizacionID { get; set; }

        [NotMapped]
        public bool? Reemplazar { get; set; }
        public Int16? Orden { get; set; }

        public Int16? TipoDocumentoID { get; set; }
        
        [NotMapped]
        public TipoDocumento TipoDocumento { get; set; }
        

        public Guid? SolicitudID { get; set; }
        public string NumeroExpediente { get; set; }
        public String Nombre { get; set; }

        public Int16? Activo { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }

        [NotMapped]
        public DetalleValidado DetalleValidado { get; set; }
    }
}
