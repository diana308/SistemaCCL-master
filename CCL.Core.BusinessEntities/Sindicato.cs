using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Sindicato
    {
        public Sindicato()
        {
        }

        public Guid SindicatoID { get; set; }

        public string Nombre { get; set; }

        public string Telefono { get; set; }
        public string Email { get; set; }



    }
}
