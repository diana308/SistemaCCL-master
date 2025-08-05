using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class DigitalizacionPJ
    {
        public DigitalizacionPJ()
        {

        }
        public Int64 DigitalizacionID { get; set; }

        public Int16? Orden { get; set; }

        public Int16? TipoDocumentoID { get; set; }
        [NotMapped]
        public String NombreTipoDocumento { get; set; }
        public string NumeroExpediente { get; set; }
        public String Nombre { get; set; }

        [NotMapped]
        public Int16? Activo { get; set; }

        [NotMapped]
        public byte[] Documento { get; set; }

    }
}
