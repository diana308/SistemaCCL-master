using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class DetalleValidado
    {
        public DetalleValidado()
        {
        }
        public Int64? DetalleValidadoID { get; set; }
        public Int64? DigitalizacionID { get; set; }

        public bool? Validado { get; set; }

        //[NotMapped]
        //public Solicitud Solicitud { get; set; }
        public Int16? Activo { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }

    }
}
