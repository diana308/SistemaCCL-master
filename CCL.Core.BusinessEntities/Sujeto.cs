using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Sujeto
    {

        public Sujeto()
        {
        }

        public Guid SujetoID { get; set; }

        public String RepLegalNombre { get; set; }

        public string RepLegalApellido1 { get; set; }

        public string RepLegalApellido2 { get; set; }

        public string Correo { get; set; }

        public string Telefono { get; set; }
    }
}
