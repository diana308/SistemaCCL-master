using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class NoConciliacion
    {
        public Int64 NoConciliacionID { get; set; }
        public Guid AudienciaID { get; set; }

		public DateTime FechaHora { get; set; }

		public Int16 NumeroCitados { get; set; }

		public DateTime FechaConflicto { get; set; }

		public MotivoNoConciliacion MotivoNoConciliacion { get; set; }

		public Asistencia Asistencia { get; set; }


		public ObjetoConciliacion ObjetoConciliacion { get; set; }


		public Prescripcion Prescripcion { get; set; }


		public TipoMotivacion TipoMotivacion { get; set; }

        public Int16 Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime FechaModifico { get; set; }
    }
}
