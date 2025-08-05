using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CCL.Core.BusinessEntities
{
    public class Documento
    {
        public Documento()
        {
        }
        public int? TipoDocumentoID { get; set; }
        public string RutaDocumento { get; set; }
        public string NombreDocumento { get; set; }
        public byte[] Doc { get; set; }
        public Int16? Valido { get; set; }
        public string Observaciones { get; set; }


        [Required(ErrorMessage = "Requerido")]
        [RegularExpression(@"^\d{5}$", ErrorMessage = "Debe tener exactamente 5 dígitos")]
        public string Numero { get; set; }

        [Required(ErrorMessage = "Requerido")]
        [RegularExpression(@"^\d{4}$", ErrorMessage = "Debe tener exactamente 4 dígitos")]
        public string Anio { get; set; }

        [Required(ErrorMessage = "Requerido")]
        [RegularExpression("^[A-Z]{2}$", ErrorMessage = "Debe tener exactamente 2 letras mayúsculas")]
        public string Sede { get; set; }


        [Required(ErrorMessage = "Requerido")]
        public string DigitalizacionID { get; set; }
    }
}
