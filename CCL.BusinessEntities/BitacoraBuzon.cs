using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class BitacoraBuzon
    {
		public Int64 BitacoraBuzonID { get; set; }
		public Buzon Buzon { get; set; }
		
		public DateTime FechaIngreso { get; set; }
		public DateTime FechaLectura { get; set; }
		public string PaginaVisitada { get; set; }

		public Notificacion Notificacion { get; set; }
		public Solicitud Solicitud { get; set; }
		public bool Activo { get; set; }
		public Audiencia Audiencia { get; set; }

		public Digitalizacion Digitalizacion { get; set; }

	}
}
