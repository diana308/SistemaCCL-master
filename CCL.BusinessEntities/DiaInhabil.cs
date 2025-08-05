using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class DiaInhabil
    {
        public Sede Sede { get; set; }

        public DateTime Fecha { get; set; }

        public String Observaciones { get; set; }

        public bool EsParcialXConciliador { get; set; }
        public String UsuarioCaptura { get; set; }

        public DateTime FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime FechaModifico { get; set; }

        public bool Activo { get; set; }
    }
}
