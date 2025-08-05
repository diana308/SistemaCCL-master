using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class TipoNotificacion
    {
        public Int16 TipoNotificacionID { get; set; }
        public string Nombre { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
        public bool? Activo { get; set; }

    }
}
