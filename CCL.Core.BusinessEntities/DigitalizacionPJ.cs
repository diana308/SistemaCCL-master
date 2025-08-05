using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class DigitalizacionPJ
    {
        public DigitalizacionPJ()
        {
           
        }
        public Int64? DigitalizacionID { get; set; }

        public Int16? Orden { get; set; }

        public Int16? TipoDocumentoID { get; set; }
      
        public string NumeroExpediente { get; set; }
        public String Nombre { get; set; }
                

        [NotMapped]
        public byte[] Documento { get; set; }

    }
}
