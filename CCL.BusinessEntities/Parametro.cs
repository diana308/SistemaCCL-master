using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
	public class Parametro
	{
		public Parametro()
		{
		}
		public Int16 CitaSePresentanAmbos { get; set; }
		public Int16 CitaNormal { get; set; }
		public Int16 Multa { get; set; }

		public TimeSpan RangoCita { get; set; }

		public TimeSpan RangoConsulta { get; set; }
		public TimeSpan HoraInicio { get; set; }
		public TimeSpan HoraFin { get; set; }

		public TimeSpan HoraInicioReagenda { get; set; }
		public TimeSpan HoraFinReagenda { get; set; }
		public Int16 SedeID { get; set; }
		public Int16 Activo { get; set; }
		public string UsuarioCaptura { get; set; }
		public DateTime FechaCaptura { get; set; }
		public string UsuarioModifico { get; set; }
		public DateTime FechaModifico { get; set; }
		public TimeSpan HoraInicioSistema { get; set; }
		public TimeSpan HoraFinSistema { get; set; }
		public Int16 Sabado { get; set; }
		public Int16 Domingo { get; set; }


	}
}
