using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class RepresentanteSolicitud
    {
        public Int64 RepresentanteSolicitudID { get; set; }
        public Representante Representante { get; set; }
        public Guid SolicitudID { get; set; }
        public Guid EmpresaID { get; set; }
        public Int16 TipoPersonaID { get; set; }
        public bool EsSolicitante { get; set; }        
        public String UsuarioCaptura { get; set; }
        public DateTime FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime FechaModifico { get; set; }
        public Int16 Activo { get; set; }
    }
}
