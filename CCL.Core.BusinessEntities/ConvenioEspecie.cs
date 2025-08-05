using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class ConvenioEspecie
    {
        public Int64 ConvenioEspecieID { get; set; }
        public Int64? ConvenioID { get; set; }
        public Decimal? CantidadXIncumplimiento { get; set; }
        public DateTime? FechaPago { get; set; }
        public Decimal? Cantidad { get; set; }
        public string Descripcion { get; set; }
        public Int16? Activo { get; set; }
    }
}
