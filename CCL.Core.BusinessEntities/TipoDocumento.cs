using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class TipoDocumento
    {

        public TipoDocumento()
        {
        }

        public Int16 TipoDocumentoID { get; set; }

        public string Nombre { get; set; }

        public string Abreviatura { get; set; }
        public string Observacion { get; set; }

        public bool? GeneradoSistema { get; set; }

        public bool? INC { get; set; }
        public bool? SCL { get; set; }
        public bool? CompartirPJ { get; set; }

        //public string RutaEjemplo { get; set; }

        //public string NombreEjemplo { get; set; }

        public bool Grande { get; set; }
        public Int16 TamanioMax { get; set; }
        public Int16? Validar { get; set; }

        [NotMapped]
        public bool Valido { get; set; }
        public Int16? Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }
    }
}
