using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.Core.BusinessEntities
{
    public class Solicitud
    {

        public Solicitud()
        {
        }

        public Guid SolicitudID { get; set; }
        [NotMapped]
        public List<Solicitante> Solicitantes { get; set; }
        [NotMapped]
        public List<Contraparte> Contrapartes { get; set; }
        public string FolioSolicitud { get; set; }

        public string NumeroExpediente { get; set; }

        public string NumeroIncompetencia { get; set; }


        [Required(ErrorMessage = "Debe capturar una Fecha de Conflicto.")]
        
        public DateTime? FechaConflicto { get; set; }

        [NotMapped]
        public bool? EsTrabajador { get; set; }



        [Required(ErrorMessage = "Debe capturar la narración del conflicto.")]
        public string ModoConflicto { get; set; }

        public string LugarConflicto { get; set; }

        public Int16 TipoConflictoID { get; set; }

        [NotMapped]
        public TipoConflicto TipoConflicto { get; set; }

        
        public Int16? EsCompetenciaCentro { get; set; }

        public string MotivoNoCompetencia { get; set; }
        
        public Int16? ExcepcionID { get; set; }

        [NotMapped]
        public Excepcion Excepcion { get; set; }  //agregar a BE, BL

        //Se solicito no pedir la actividad y quitar el catalogo
        //Primer reunión con Delegados
        
        // Ocupación se pide en solicitud, ya que esta puede variar a lo largo de los trabajos que se desempeñan y es propia de la solicitud que se presenta
        //se solicita texto abierto por parte de Delegados
        public string Ocupacion { get; set; }

        [NotMapped]
        public EstatusSolicitud EstatusSolicitud { get; set; }

       
        public Int16? EstatusSolicitudID { get; set; }

    
        public DateTime? FechaHoraSolicitud { get; set; }


        public Int16 SedeOrigenID { get; set; }


        public Int16 SedeCompetenciaID { get; set; }

        [NotMapped]
        public Sede SedeOrigen { get; set; }
        [NotMapped]
        public Sede SedeCompetencia { get; set; }

        [NotMapped]
        //Servicio para generar expediente
        public string Servicio { get; set; }

        public Boolean? SePresentaronAmbos { get; set; }
        //Si entrega citatorio la notificación no se distribuyen


        public Boolean? SolicitanteEntregaCitatorio { get; set; }

        public Boolean? EsCasoExcepcion { get; set; }

        public String UsuarioCaptura { get; set; }

        //[NotMapped]
        public DateTime? FechaCaptura { get; set; }

     
        public String UsuarioModifico { get; set; }

        //[NotMapped]
        public DateTime? FechaModifico { get; set; }

        
        public Int16? Activo { get; set; }


        //agregados para reporte
        [NotMapped]
        public bool? EstaActivo { get; set; }

        [NotMapped]
        public DateTime? FechaInicio { get; set; }
        [NotMapped]
        public DateTime? FechaFin { get; set; }
        [NotMapped]
        public Int16? Hombre { get; set; }
        [NotMapped]
        public Int16? Mujer { get; set; }
        [NotMapped]
        public Int16? Otro { get; set; }
        [NotMapped]
        public Int16? Moral { get; set; }
        [NotMapped]
        public string UsrCaptura { get; set; }
        [NotMapped]
        public string UsrModifico { get; set; }
        [NotMapped]
        public string Solicitante { get; set; }

        [NotMapped]
        public Audiencia? Audiencia { get; set; }

        [NotMapped]
        public string DiasTramite { get; set; }

        [NotMapped]
        public string DiasTramiteAlDia { get; set; }

        [NotMapped]
        public Int16? TotalSolicitanteEntregaCitatorio { get; set; }
        [NotMapped]
        public Int16? TotalAutoridadEntregaCitatorio { get; set; }
        
        [NotMapped]
        public string ContraparteSinValidar { get; set; }
        [NotMapped]
        public string ContraparteValidado { get; set; }

        //[NotMapped]
        //public SolicitudValidada SolicitudValidada { get; set; }
        public Boolean? Pagado { get; set; }
        public SolicitudValidada SolicitudValidada { get; set; }
    }
}
