using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class RepresentanteSolicitud
    {
        public Int64 RepresentanteSolicitudID { get; set; }
        [NotMapped]
        public Representante Representante { get; set; }
        public Int64? RepresentanteID { get; set; }
        public Guid? SolicitudID { get; set; }
        public Guid? EmpresaID { get; set; }
        public bool? EsSolicitante { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
        public Int16? Activo { get; set; }
    }
}
