using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Testigo
    {
        public Int64 TestigoID { get; set; }
        public Guid? RatificacionID { get; set; }
        public String Nombre { get; set; }
        public String PrimerApellido { get; set; }

        public String SegundoApellido { get; set; }

        public Int16? Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }
        public Int64? DigitalizacionID { get; set; }
        [NotMapped]
        public Digitalizacion Digitalizacion { get; set; }
    }
}
