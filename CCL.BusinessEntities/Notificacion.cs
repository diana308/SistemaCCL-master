using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace CCL.BusinessEntities
{
    public class Notificacion
    {

        public Notificacion()
        {
        }

        public Guid NotificacionID { get; set; }

        public Audiencia Audiencia { get; set; }
        public Guid DestinatarioID { get; set; }

        public Persona Persona { get; set; }

        public Empresa Empresa { get; set; }

        //22 DIC 2021  Cuando no esta validada la contraparte
        public Int64 ContraparteID { get; set; }

        public string Clave { get; set; }

        public string Nombre { get; set; }
        public Solicitud Solicitud { get; set; }

        public Domicilio Domicilio { get; set; }
        public Int64 Consecutivo { get; set; }

        public Int64 DigitalizacionID { get; set; }

        public DateTime FechaAsignacion { get; set; }

        public DateTime FechaNotificacion { get; set; }

        public string Observacion { get; set; }

        public Usuario Notificador { get; set; }
        public Usuario NotificadorNuevo { get; set; }

        public EstatusNotificacion EstatusNotificacion { get; set; }

        public TipoNotificacion TipoNotificacion { get; set; }

        public Buzon Buzon { get; set; }

        public TipoSujeto TipoDestinatario { get; set; }

        public string Citatorio { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string Acta { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string ObservacionActa { get; set; }

        public string ImgUrl { get; set; }

        public Int16 Activo { get; set; }

        public string UsuarioCaptura { get; set; }

        public DateTime FechaCaptura { get; set; }

        public string UsuarioModifico { get; set; }

        public DateTime FechaModifico { get; set; }

        public Guid SolicitudID { get; set; }
        public Int64 DomicilioID { get; set; }
        public Int16 EstatusNotificacionID { get; set; }
        public RamaEmpresa RamaEmpresa { get; set; }
        public GiroEmpresa GiroEmpresa { get; set; }
        public Int32 Diferencia { get; set; }
        public Contraparte Contraparte { get; set; }
        public Digitalizacion Digitalizacion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string UsrCaptura { get; set; }
        public string UsrModifico { get; set; }
        public byte[] Documento { get; set; }


    }
}