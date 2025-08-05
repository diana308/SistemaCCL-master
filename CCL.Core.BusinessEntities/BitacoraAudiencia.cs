using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class BitacoraAudiencia
    {
		
		public Int64 BitacoraAudienciaID { get; set; }

		public Guid? AudienciaID { get; set; }

		public string? Justificacion { get; set; }

		public Int16? ConciliadorID { get; set; }

		public Int16? EstatusID { get; set; }

		public Int16? EstatusNuevoID { get; set; }
		public DateTime? FechaModifico { get; set; }

		public string UsuarioModifico { get; set; }
		
		public Int16? Activo { get; set; }

	}
}
