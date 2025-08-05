using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class Sala
    {
        public Int16 SalaID { get; set; }

        public String Nombre { get; set; }

        public Int16 SedeID { get; set; }

        public Conciliador Conciliador { get; set; }

        public bool Ultima { get; set; }
        public bool Activo { get; set; }

        public string UsuarioCaptura { get; set; }
        public DateTime FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }
        public DateTime FechaModifico { get; set; }
        public Sede Sede { get; set; }

    }
}
