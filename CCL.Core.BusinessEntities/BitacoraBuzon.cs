using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
	public class BitacoraBuzon
	{
		public Int64? BitacoraBuzonID { get; set; }
		[NotMapped]
		public Buzon Buzon { get; set; }

		public DateTime? FechaIngreso { get; set; }
		public DateTime? FechaLectura { get; set; }
		public string PaginaVisitada { get; set; }
		[NotMapped]
		public Notificacion Notificacion { get; set; }
		[NotMapped]
		public Solicitud Solicitud { get; set; }
		public bool? Activo { get; set; }
		[NotMapped]
		public Audiencia Audiencia { get; set; }
		[NotMapped]
		public Digitalizacion Digitalizacion { get; set; }

	}
}
