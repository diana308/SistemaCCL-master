using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
	public class Sede
	{
		public Sede()
		{

		}
		public Int16? SedeID { get; set; }
		public string Nombre { get; set; }
		public string Abreviatura { get; set; }
		[NotMapped]
		public Domicilio Domicilio { get; set; }
		public Int64 DomicilioID { get; set; }
		public Int16? Activo { get; set; }
		public string UsuarioCaptura { get; set; }
		public DateTime? FechaCaptura { get; set; }
		public string UsuarioModifico { get; set; }
		public DateTime? FechaModifico { get; set; }
	}
}
