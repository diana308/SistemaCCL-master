using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class ContraparteConvenio
    {
        public Int64 ContraparteConvenioID { get; set; }
        public Int64? ConvenioID { get; set; }
        public Guid? ContraparteValidadoID { get; set; }
        public Int16? TipoPersonaID { get; set; }
        public Int16? Activo { get; set; }
        [NotMapped]
        public Persona Persona { get; set; }
        [NotMapped]
        public Empresa Empresa { get; set; }
    }
}
