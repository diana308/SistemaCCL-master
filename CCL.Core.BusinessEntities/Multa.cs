using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Multa
    {

        public Int64 MultaID { get; set; }
        public Int64 DigitalizacionID { get; set; } 
        public Int16 MultaCausaID { get; set; }

        public String UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public Int16? Activo { get; set; }

        [NotMapped]
        public string Observacion { get; set; }
        [NotMapped]
        public Decimal? Monto { get; set; }
        [NotMapped]
        public string ArchivoMulta { get; set; }
        [NotMapped]
        public Solicitud Solicitud { get; set; }
        [NotMapped]
        public Audiencia Audiencia { get; set; }
    }
}
