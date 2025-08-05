using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
	public class ParametroCita
	{
		public ParametroCita()
		{
		}
		[Key]
		public Int16 ParametroCitaID { get; set; }
		public DateTime? HoraInicio { get; set; }
		public DateTime? HoraFin { get; set; }
		public DateTime? Rango { get; set; }
		public Int16? SedeID { get; set; }
		public Int16? Activo { get; set; }
		public string UsuarioCaptura { get; set; }
		public DateTime? FechaCaptura { get; set; }
		public string UsuarioModifico { get; set; }
		public DateTime? FechaModifico { get; set; }
		public Int16? DiaDisponible { get; set; }
	}
}