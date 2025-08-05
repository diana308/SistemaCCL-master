using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class ContraparteNoConcilia
    {
        

        public Int64 ContraparteNoConciliaID { get; set; }
		public Int64 NoConciliacionID { get; set; }
		public Int64 ContraparteID { get; set; }
		public Int16 PersonalidadID { get; set; }
		public bool AceptaNoConcilia { get; set; }
		public bool Asiste { get; set; }
		public bool AsisteRepresentante { get; set; }

		public string NombreRep { get; set; }

		public string PrimerApeRep { get; set; }

		public string SegundoApeRep { get; set; }

		public Int16 Activo { get; set; }

		public string UsuarioCaptura { get; set; }

		public DateTime FechaCaptura { get; set; }

		public string UsuarioModifico { get; set; }

		public DateTime FechaModifico { get; set; }

		public bool Notificado { get; set; }

	}
}
