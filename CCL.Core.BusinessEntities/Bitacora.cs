using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
	public class Bitacora
	{
		public Int64 BitacoraID { get; set; }
		public DateTime? Fecha { get; set; }
		public string PaginaVisitada { get; set; }
		[NotMapped]
		public Solicitud Solicitud { get; set; }

		public string Usuario { get; set; }
		public string Observaciones { get; set; }

		public Int16? SedeID { get; set; }

	}
}
