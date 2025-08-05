using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class Bitacora
    {
		public Int64 BitacoraID { get; set; }		
		public DateTime Fecha { get; set; }
		public string PaginaVisitada { get; set; }		
		public Solicitud Solicitud { get; set; }
		
		public string Usuario { get; set; }
		public string Observaciones { get; set; }

		public Int16 SedeID { get; set; }

	}
}
