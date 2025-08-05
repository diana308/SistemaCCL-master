using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class ActaNotificacion
    {
        public ActaNotificacion()
        {

        }

        public Int64? ActaNotificacionID { get; set; }
        public Guid AudienciaID { get; set; }

        public Int64 DigitalizacionID { get; set; }

        public Int16 TipoActaNotificacionID { get; set; }

        public Int16 MotivoAbstencionID { get; set; }

        public Int16 TipoCitadoID { get; set; }

        public Int16 NotificadorID { get; set; }
        public DateTime FechaNotificacion { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public Int16? Activo { get; set; }
    }
}
