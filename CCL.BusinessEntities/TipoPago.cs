using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace CCL.BusinessEntities
{
    public class TipoPago
    {

        public TipoPago()
        {
        }

        public Int16 TipoPagoID { get; set; }
        public String Nombre { get; set; }
        public Int16 Activo { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime FechaModifico { get; set; }
    }
}