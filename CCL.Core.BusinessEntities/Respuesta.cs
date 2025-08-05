using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Respuesta
    {
        public bool? resultado { get; set; }
        public string mensaje { get; set; }
        public string token { get; set; }
    }
}
