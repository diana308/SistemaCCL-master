using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CCL.Core.BusinessEntities
{
    public class PrecapturaRepresentanteEmpresa
    {
        [Key]
        public Guid PrecapturaEmpresaID { get; set; }
        public Int64? PrecapturaRepresentanteID { get; set; }
    }
}
