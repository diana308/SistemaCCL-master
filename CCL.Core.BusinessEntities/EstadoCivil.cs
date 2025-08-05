using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class EstadoCivil
    {
        public Int16 EstadoCivilID { get; set; }
        public String Nombre { get; set; }
        public Int16? Activo { get; set; }
        public string UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
    }
}
