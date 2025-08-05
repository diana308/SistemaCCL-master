using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
    public class Pago
    {
        public Int64 PagoID { get; set; }
        public Guid? RatificacionID { get; set; }
        public Guid? PatronID { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public Decimal? Monto { get; set; }
        [MaxLength(100)]
        public String Cheque { get; set; }
        [MaxLength(100)]
        public String Cuenta { get; set; }
        [MaxLength(100)]
        public String Banco { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public Decimal? SalarioDiario { get; set; }
        public Int16? TipoPagoID { get; set; }       
        public Int16? Activo { get; set; }
        public string UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
    }

    public class Pagos
    {
        [Key]
        public Int64 PagoID { get; set; }
        public Guid? RatificacionID { get; set; }
        public Guid? PatronID { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public Decimal? Monto { get; set; }
        public String Cheque { get; set; }
        public String Cuenta { get; set; }
        public String Banco { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public Decimal? SalarioDiario { get; set; }
        public TipoPago TipoPago { get; set; }
        public Int16? Activo { get; set; }
        public string UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
    }
}
