using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Incompetencia
    {
        public Int64 IncompetenciaID { get; set; }
        [NotMapped]
        public Solicitud Solicitud { get; set; }

        public Guid SolicitudID { get; set; }

        public Int16? TipoIncompetenciaID { get; set; }
        public String Argumentos { get; set; }
        public bool Enviada { get; set; }
        public String UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public Int16? Activo { get; set; }
    }
}
