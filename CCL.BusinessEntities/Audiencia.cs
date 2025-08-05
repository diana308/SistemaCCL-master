using System;
using CCL.BusinessEntities;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.BusinessEntities
{
    public class Audiencia
    {
        public Audiencia()
        {
        }
        public Guid AudienciaID { get; set; }
        public Int16 Consecutivo { get; set; }
        //Para reporte
        public string DiasTramite { get; set; }
        public Double Monto { get; set; }
        //Para reporte
        public string NumeroExpediente { get; set; }

        [NotMapped]
        public Solicitud Solicitud { get; set; }

        public DateTime AudienciaInicio { get; set; }

        public DateTime AudienciaTermino { get; set; }

        [NotMapped]
        public Sala Sala { get; set; }

        public Sala SalaMan { get; set; }

        public Sede Sede { get; set; }
        public EstatusAudiencia EstatusAudiencia { get; set; }
        public bool AsistioSolicitante { get; set; }
        public bool AsistioContraparte { get; set; }

        public bool SeConcilio { get; set; }

        public bool NoSeConcilio { get; set; }

        public MotivoNoConciliacion MotivoNoConciliacion { get; set; }
        public string Acuerdo { get; set; }

        public Int64 ActaID { get; set; }

        public Digitalizacion Digitalizacion { get; set; }

        public Digitalizacion DigitalizacionAcuse { get; set; }

        public Digitalizacion DigitalizacionActa { get; set; }
        public string Observaciones { get; set; }

        public DateTime FechaAudManual { get; set; }
        public String SalaAudManual { get; set; }

        public Int16 SalaAudID { get; set; }
        public Int16 Activo { get; set; }
        public bool ActivoBool { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime FechaModifico { get; set; }

        public Contraparte Contraparte { get; set; }

        public string Prescripcion { get; set; }
        public Int16 Contador { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Conciliador { get; set; }

        //30/03/2022 adelanto de conciliaciones
        public DateTime FechaReagendo { get; set; }
        public string UsrCaptura { get; set; }
        public string UsrModifico { get; set; }
        public string SalaNombre { get; set; }
        public String DetalleEstatus {get; set;}
        public Convenio Convenio { get; set; }
        public Int16 ConciliadorID { get; set; }

        public string Justificacion { get; set; }
        public string ContraparteC { get; set; }
        public string SolicitanteC { get; set; }
        public string ActaDiligencia { get; set; }

    }
}
