using System;
using CCL.BusinessEntities;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.BusinessEntities
{
    public class Audiencia2
    {
        public Audiencia2()
        {
        }
        public Guid AudienciaID { get; set; }
        public Int16? Consecutivo { get; set; }
        public string NumeroExpediente { get; set; }

        [NotMapped]
        public Solicitud Solicitud { get; set; }

        public DateTime? AudienciaInicio { get; set; }

        public DateTime? AudienciaTermino { get; set; }

        [NotMapped]
        public Sala Sala { get; set; }

        public Sala SalaMan { get; set; }

        public Sede Sede { get; set; }
        public EstatusAudiencia EstatusAudiencia { get; set; }
        public bool? AsistioSolicitante { get; set; }
        public bool? AsistioContraparte { get; set; }

        public bool SeConcilio { get; set; }

        public bool NoSeConcilio { get; set; }

        public MotivoNoConciliacion MotivoNoConciliacion { get; set; }
        public string Acuerdo { get; set; }

        public Digitalizacion Digitalizacion { get; set; }

        public Digitalizacion DigitalizacionAcuse { get; set; }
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

        public Int16 Contador { get; set; }

    }
}

