using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class ContraparteConvenio
    {
        public Int64 ContraparteConvenioID  { get; set; }
        public Int64 ConvenioID { get; set; }
        public Guid ContraparteValidadoID { get; set; }
        public Int16  TipoPersonaID { get; set; }
        public Int16 Activo { get; set; }

        public Persona Persona { get; set; }

        public Empresa Empresa { get; set; }
    }
}
