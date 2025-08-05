using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class LocalidadMX
    {
        public LocalidadMX()
        {
        }

        public Int64 LocalidadID { get; set; }

        public string EntidadID { get; set; }

        public string MunicipioID { get; set; }

        public string TipoCobertura { get; set; }

        public string ClaveLocalidad { get; set; }

        public string NombreLocalidad { get; set; }

        public int? PoblacionTotal { get; set; }

        public int? VivienParticHabitadas { get; set; }

        public int? NoDisponeAguaEntubada { get; set; }

        public int? NoDisponenDrenaje { get; set; }

        public int? NoDisponenEnergiaElec { get; set; }

        public int? ConPisoTierra { get; set; }

        public int? VivieParticHabitadasNOSanitario { get; set; }

        public string GradoMarginacion { get; set; }

        public string Estatus { get; set; }
        public string Iter2010 { get; set; }

        public string CreaPosterior2010 { get; set; }

        public string CoberturaPDZP { get; set; }

        public string Ambito { get; set; }

        public string GradoRezagoSocial { get; set; }

        public String UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public Int16? Activo { get; set; }
    }
}
