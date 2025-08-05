using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CCL.Core.BusinessEntities
{
    public class SolicitudEnLinea
    {
        public SolicitudEnLinea()
        {

        }
        [Key]
        public Int64 SolicitudEnLineaID { get; set; }
        public Guid? PrecapturaSolicitudID { get; set; }
        public Guid? SolicitudID { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
        public Int16? Activo { get; set; }

        [NotMapped]
        public Solicitud Solicitud { get; set; }

    }

}