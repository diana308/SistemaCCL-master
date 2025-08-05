using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class SolicitudDuplicada
    {
        public SolicitudDuplicada()
        {

        }
        [Key]
        public Int64 SolicitudDuplicadaID { get; set; }
        public Guid? SolicitudID { get; set; }
        public Guid? SolicitudDupID { get; set; }
        public String UsuarioCaptura { get; set; }
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        public DateTime? FechaModifico { get; set; }
        public Int16? Activo { get; set; }

        [NotMapped]
        public Solicitud Solicitud { get; set; }
    }
}
