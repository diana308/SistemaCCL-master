using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CCL.Core.BusinessEntities
{
    public class RepresentanteEmpresa
    {
        [Key]
        public Guid EmpresaID { get; set; }
        public Int64? RepresentanteID { get; set; }
    }
}
