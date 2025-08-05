using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Audiencia
    {

        public Audiencia()
        {
        }
        public Guid AudienciaID { get; set; }
        public Int16? Consecutivo { get; set; }

        public Guid SolicitudID { get; set; }

        [NotMapped]
        public string NumeroExpediente { get; set; }

        [NotMapped]
        public Solicitud Solicitud { get; set; }

        public DateTime? AudienciaInicio { get; set; }

        public DateTime? AudienciaTermino { get; set; }

        public Int16? SalaID { get; set; }

        [NotMapped]
        public Sala Sala { get; set; }

        //Revisar cuando mapear
        [NotMapped]
        public Sala SalaMan { get; set; }

        public Int16? SedeID { get; set; }

        [NotMapped]
        public Sede Sede { get; set; }

        public Int16 EstatusAudienciaID { get; set;  }

        [NotMapped]
        public EstatusAudiencia EstatusAudiencia { get; set; }
        public bool? AsistioSolicitante { get; set; }
        public bool? AsistioContraparte { get; set; }

        [NotMapped]
        public bool? SeConcilio { get; set; }

        [NotMapped]
        public bool? NoSeConcilio { get; set; }

        
        public String Acuerdo { get; set; }

        public Int64? DigitalizacionID { get; set; }

        public Int64? DigitalizacionIDAcuse { get; set; }
        
        [NotMapped]
        public Digitalizacion Digitalizacion { get; set; }

        [NotMapped]
        public Digitalizacion DigitalizacionAcuse { get; set; }
        public string Observaciones { get; set; }

        public DateTime? FechaAudManual { get; set; }
        public String SalaAudManual { get; set; }

        public Int16? SalaAudID { get; set; }

        public Int16? MotivoNoConciliacionID { get; set; }

        [NotMapped]
        public MotivoNoConciliacion MotivoNoConciliacion { get; set; }

        public Int16? Activo { get; set; }
        
        //[NotMapped]
        //public bool? ActivoBool { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        //[NotMapped]
        //public Contraparte Contraparte { get; set; }

        [NotMapped] //no existe en la tabla es control interno Clau 26/01/2023
        public Int32? Contador { get; set; }  //Int16?

        public Int16? ConciliadorID { get; set; }

        [NotMapped]
        public Int64? ActaID { get; set; }

        [NotMapped]
        public Convenio Convenio { get; set; }

    }
}
