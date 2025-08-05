using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class ObjetoConciliacion
    {
        public Int16 ObjetoConciliacionID { get; set; }
        public string Nombre { get; set; }
        public Int16 Activo { get; set; }
        public string UsuarioCaptura { get; set; }
        public DateTime FechaCaptura { get; set; }
        public string UsuarioModifico { get; set; }
        public DateTime FechaModifico { get; set; }

    }

}
