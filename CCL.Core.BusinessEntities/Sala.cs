using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Sala
    {
        public Int16 SalaID { get; set; }

        public String Nombre { get; set; }

        public Int16? SedeID { get; set; }
        [NotMapped]
        public Conciliador Conciliador { get; set; }

        public Int16 ConciliadorID { get; set; }

        public bool? Ultima { get; set; }
        public Int16? Activo { get; set; }

        public string UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }

        [NotMapped]
        public Int16 Orden { get; set; }

    }
}
