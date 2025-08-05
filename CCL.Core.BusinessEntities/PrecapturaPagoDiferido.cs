using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class PrecapturaPagoDiferido
    {
        public Int64 PrecapturaPagoDiferidoID { get; set; }
        public Guid? PrecapturaRatificacionID { get; set; }
        public Int16? Numero { get; set; }
        //[Required(ErrorMessage = "Ingrese fecha de notificación.")]
        //[Range(typeof(DateTime), "01/01/0001 12:00:01 a. m.", "01/01/3000 23:59:59 p. m.",
        //ErrorMessage = "Campo requerido")]

        public DateTime? FechaPago { get; set; }
        [Range(1, 999999999999, ErrorMessage = "La cantidad debe ser mayor a 0.")]
        public Double Monto { get; set; }

        public Int16? Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }
    }

    public class PrecapturaPagoDiferidos
    {
        public Int64 PrecapturaPagoDiferidoID { get; set; }
        public Guid? PrecapturaRatificacionID { get; set; }
        public Int16? Numero { get; set; }
        //[Required(ErrorMessage = "Ingrese fecha de notificación.")]
        //[Range(typeof(DateTime), "01/01/0001 12:00:01 a. m.", "01/01/3000 23:59:59 p. m.",
        //ErrorMessage = "Campo requerido")]

        public DateTime? FechaPago { get; set; }
        [Range(1, 999999999999, ErrorMessage = "La cantidad debe ser mayor a 0.")]
        public Double Monto { get; set; }

        public Int16? Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }
         public string MsgMonto { get; set; }
        public string MsgFechaPago { get; set; }
    }
}
