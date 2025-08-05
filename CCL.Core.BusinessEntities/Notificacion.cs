using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Notificacion
    {

        public Notificacion()
        {
        }

        public Guid NotificacionID { get; set; }
        [NotMapped]
        public Audiencia Audiencia { get; set; }
        public Guid? DestinatarioID { get; set; }
        [NotMapped]
        public Persona Persona { get; set; }
        [NotMapped]
        public Empresa Empresa { get; set; }

        public string Clave { get; set; }

        public string Nombre { get; set; }
        [NotMapped]
        public Solicitud Solicitud { get; set; }
        [NotMapped]
        public Domicilio Domicilio { get; set; }
        public Int64? Consecutivo { get; set; }

        public Int64? DigitalizacionID { get; set; }

        public DateTime? FechaAsignacion { get; set; }

        public DateTime? FechaNotificacion { get; set; }

        [NotMapped]
        public Int64? ContraparteID { get; set; }
        public string Observacion { get; set; }
        [NotMapped]
        public Usuario Notificador { get; set; }
        [NotMapped]
        public Usuario NotificadorNuevo { get; set; }
        [NotMapped]
        public EstatusNotificacion EstatusNotificacion { get; set; }
        [NotMapped]
        public TipoNotificacion TipoNotificacion { get; set; }
        [NotMapped]
        public Buzon Buzon { get; set; }
        [NotMapped]
        public TipoSujeto TipoDestinatario { get; set; }

        public string Citatorio { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string Acta { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string ObservacionActa { get; set; }

        [NotMapped]
        public string ImgUrl { get; set; }

        public Int16? Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime? FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public Guid? SolicitudID { get; set; }
        public Int64? DomicilioID { get; set; }
        public Int16? EstatusNotificacionID { get; set; }
        [NotMapped]
        public RamaEmpresa RamaEmpresa { get; set; }
        [NotMapped]
        public GiroEmpresa GiroEmpresa { get; set; }
        [NotMapped]
        public Int32? Diferencia { get; set; }
        [NotMapped]
        public Contraparte Contraparte { get; set; }
        [NotMapped]
        public Digitalizacion Digitalizacion { get; set; }
    }
}
