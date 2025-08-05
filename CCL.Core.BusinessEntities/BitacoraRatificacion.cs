using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
	public class BitacoraRatificacion
	{
		public Int64 BitacoraRatificacionID { get; set; }
		public Guid? RatificacionID { get; set; }
		public String Justificacion { get; set; }
		public DateTime? FechaModifico { get; set; }
		public String UsuarioModifico { get; set; }		
		public bool? Activo { get; set; }

	}
}
