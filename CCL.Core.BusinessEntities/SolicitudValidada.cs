using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class SolicitudValidada
    {
		public Int64 SolicitudValidadaID { get; set; }
		public Guid SolicitudID { get; set; }
		public Int16 Validado { get; set; }		
		public Int16 Activo { get; set; }

		public string UsuarioCaptura { get; set; }
		
		public DateTime FechaCaptura { get; set; }

		public string UsuarioModifico { get; set; }

		public DateTime FechaModifico { get; set; }
	}
}
