using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CCL.BusinessEntities
{
    public class EstatusSolicitud
    {

        public EstatusSolicitud()
        {
        }

        public Int16 EstatusSolicitudID { get; set; }
        public string Nombre { get; set; }
        public Int16 Activo { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime FechaModifico { get; set; }
    }
}