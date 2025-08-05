using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class ConvenioDiferido
    {
        public Int64 ConvenioDiferidoID { get; set; }
        public Int64? ConvenioID { get; set; }
        public Decimal? CantidadXIncumplimiento { get; set; }
        public DateTime? FechaPago { get; set; }
        public Decimal? CantidadPago { get; set; }
        public Int16? Activo { get; set; }
    }
}
