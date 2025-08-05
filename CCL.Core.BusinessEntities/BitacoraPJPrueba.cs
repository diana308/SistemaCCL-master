using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
	public class BitacoraPJPrueba
	{
		public Int64 BitacoraPJPruebaID { get; set; }
		public DateTime? Fecha { get; set; }
		public string NumeroExpediente { get; set; }

		public Int16 Anio { get; set; }

		public string Servicio { get; set; }

		public Int16 SedeID { get; set; }

		public string Usuario { get; set; }
		public string Observaciones { get; set; }

		//[NotMapped]
		public Int16 CantidadArchivos { get; set; }

		//	[NotMapped]
		public Int16 CantidadSinArchivos { get; set; }

		//[NotMapped]
		public string NombreDocumento { get; set; }

		//[NotMapped]
		public Guid SolicitanteID { get; set; }

		[NotMapped]
		public Sede Sede { get; set; }

	}
}
