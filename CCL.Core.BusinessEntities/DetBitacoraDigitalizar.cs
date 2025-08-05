using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
    public class DetBitacoraDigitalizar
    {
        public Int64 DetBitacoraDigitalizarID { get; set; }
        public Int64 BitacoraEncabezadoID { get; set; }
        
        public bool? Descargado { get; set; }

        public string NumeroExpediente { get; set; }
        
        public string NombreArchivo { get; set; }

        public bool? LePertenece { get; set; }
        public Int16? TipoDocumentoID { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public Int16? Activo { get; set; }
    }
}
