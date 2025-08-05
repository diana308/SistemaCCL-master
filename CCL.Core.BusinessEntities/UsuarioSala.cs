using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class UsuarioSala
    {
        public Int32 UsuarioSalaID { get; set; }
       

        public Int16? SalaID { get; set; }

        public Int64? UsuarioID { get; set; }

        [NotMapped]
        public Sala Sala { get; set; }
        [NotMapped]

        public Usuario Usuario { get; set; }

        public Int16? Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }
    }
}
