using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CCL.BusinessEntities
{
    public class Pago
    {
        public Int64 PagoID { get; set; }
        public Guid RatificacionID { get; set; }
        public Guid PatronID { get; set; }
        public Int16 TipoPagoID { get; set; }
        public DateTime FechaPago { get; set; }
        [Range(1, 999999999999, ErrorMessage = "La cantidad debe ser mayor a 0.")]
        public Double Monto { get; set; }
        public String Cheque { get; set; }
        public string Cuenta { get; set; }
        public string Banco { get; set; }
        public Double SalarioDiario { get; set; }

        public Int16 Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime FechaModifico { get; set; }        
       
        public string FechaPagoMsj { get; set; }
        public string MontoMsj { get; set; }
        public string NumeroChequeMsj { get; set; }
        public string NumeroCuentaMsj { get; set; }
        public string BancoMsj { get; set; }
        public string DiferidoMsj { get; set; }
        public string SalarioDiarioMsj { get; set; }
        public string EnEspecieMsj { get; set; }
        public string OtroMsj { get; set; }
        public string NumeroPagosMsj { get; set; }
        public Int32 PagoValidado { get; set; }
        public string MontoLetra { get; set; }
        public string SalarioDiarioLetra { get; set; }
    }
}