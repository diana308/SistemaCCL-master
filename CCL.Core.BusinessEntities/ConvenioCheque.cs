using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class ConvenioCheque
    {
        public Int64 ConvenioChequeID { get; set; }
        public Int64? ConvenioID { get; set; }
        public string NumeroCheque { get; set; }
        public string CuentaCheque { get; set; }
        public string BancoCheque { get; set; }
        public Int16? Activo { get; set; }

    }
}
