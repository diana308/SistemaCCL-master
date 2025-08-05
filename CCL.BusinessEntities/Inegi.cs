using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessEntities
{
    public class Inegi
    {
        public Int64 InegiID { get; set; }
        public string NombreSede { get; set; }
        public string NumeroExpediente { get; set; }
        public Int16 ClaveEstadistica { get; set; }
        public string MesRegistro { get; set; }
        public Int16 AnioRegistro { get; set; }
        public Int16 EntidadRegistro { get; set; }
        public string MunicipioRegistro { get; set; }
        public string MunicipioUbicacion { get; set; }
        public string TotalTrabajador { get; set; }
        public string TotalHombre { get; set; }
        public string TotalMujer { get; set; }
        public string TotalSexoNoEspecificado { get; set; }
        public string ActividadEconomica { get; set; }
        public string RazonSocial { get; set; }
        public Int16 MotivoConvenio { get; set; }
        public Int16 ModalidadContrato { get; set; }
        public Int16 ClaseContrato { get; set; }
        public Double MontoPago { get; set; }
        public Int16 EstatusExpediente { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        public DateTime FechaModifico { get; set; }
    }
}
