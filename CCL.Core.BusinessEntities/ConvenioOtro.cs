using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class ConvenioOtro
    {
        public Int64 ConvenioOtroID { get; set; }
        public Int64? ConvenioID { get; set; }
        public Decimal? CantidadXIncumplimiento { get; set; }
        public DateTime? FechaPago { get; set; }
        public string Descripcion { get; set; }
        public Int16? Activo { get; set; }
    }
}
