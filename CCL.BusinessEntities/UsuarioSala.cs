using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    /// <summary>
    /// Se asigna relación entre usuarios que se encargar de llevar
    /// la agenda de citas de audiencias para cada sala de la Sede
    /// El usuario debe ser de la misma SEDE que la Sala a la que se le relaciona
    /// </summary>
    public class UsuarioSala
    {
        public int UsuarioSalaID { get; set; }

        public Sala Sala { get; set; }

        public Usuario Usuario { get; set; }

        public Int16 Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime FechaModifico { get; set; }
    }
}
