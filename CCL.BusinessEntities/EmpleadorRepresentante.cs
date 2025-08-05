using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class EmpleadorRepresentante
    {
        public Guid EmpleadorID { get; set; }

        public Int64 ContraparteID { get; set; }
        public Int16 TipoPersonaID { get; set; }
        public Int16 PersonalidadID { get; set; }
        public bool NoConcilia { get; set; }

        public bool Asiste { get; set; }
        public string NombreCompleto { get; set; }

        public string UsuarioBuzon { get; set; }
        public bool AsisteRepresentante { get; set; }
        public Int64 RepresentanteID { get; set; }
        public string RepresentanteNombre { get; set; }
        public string RepresentantePrimerAp { get; set; }
        public string RepresentanteSegundoAp { get; set; }

        // Propiedad opcional Notificado
        public bool Notificado { get; set; }

    }
}
