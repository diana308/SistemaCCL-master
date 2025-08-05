using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Core.BusinessEntities
{
    public class PrecapturaSolicitud
    {
        public Guid PrecapturaSolicitudID { get; set; }     
        public string FolioSolicitud { get; set; }
        public string NumeroExpediente { get; set; }
        [DataType(DataType.Date)]
        [Range(typeof(DateTime), "1753-01-01", "9999-12-31", ErrorMessage = "La fecha debe estar entre 1753-01-01 y 9999-12-31.")]
        public DateTime? FechaConflicto { get; set; }
        public string ModoConflicto { get; set; }
        public string LugarConflicto { get; set; }
        public Int16? TipoConflictoID { get; set; }
        public Int16? EsCompetenciaCentro { get; set; }
        public Boolean? SePresentaronAmbos { get; set; }
        public Boolean? SolicitanteEntregaCitatorio { get; set; }
        public Boolean? EsCasoExcepcion { get; set; }
        public string MotivoNoCompetencia { get; set; }
        public Int16? ExcepcionID { get; set; } 
        public string Ocupacion { get; set; }
        public Int16? EstatusSolicitudID { get; set; }
        [DataType(DataType.Date)]
        [Range(typeof(DateTime), "1753-01-01", "9999-12-31", ErrorMessage = "La fecha debe estar entre 1753-01-01 y 9999-12-31.")]
        public DateTime? FechaHoraSolicitud { get; set; }
        public Int16? SedeOrigenID { get; set; }
        public Int16? SedeCompetenciaID { get; set; }
        public Int16? Activo { get; set; }
        public String UsuarioCaptura { get; set; }
        [DataType(DataType.Date)]
        [Range(typeof(DateTime), "1753-01-01", "9999-12-31", ErrorMessage = "La fecha debe estar entre 1753-01-01 y 9999-12-31.")]
        public DateTime? FechaCaptura { get; set; }
        public String UsuarioModifico { get; set; }
        [DataType(DataType.Date)]
        [Range(typeof(DateTime), "1753-01-01", "9999-12-31", ErrorMessage = "La fecha debe estar entre 1753-01-01 y 9999-12-31.")]
        public DateTime? FechaModifico { get; set; }
    }

    public class PrecapturaSolicitudes
    {
        [Key]
        public Guid PrecapturaSolicitudID { get; set; }

        [NotMapped]
        public List<PrecapturaSolicitantes> PrecapturaSolicitantes { get; set; }
        [NotMapped]
        public List<PrecapturaContrapartes> PrecapturaContrapartes { get; set; }
        public string FolioSolicitud { get; set; }

        public string NumeroExpediente { get; set; }

        [Required(ErrorMessage = "Debe capturar una Fecha de Conflicto.")]
        public DateTime? FechaConflicto { get; set; }

        [Required(ErrorMessage = "Debe capturar la narración del conflicto.")]
        public string ModoConflicto { get; set; }
        public string BreveNarracion { get; set; }
        public string LugarConflicto { get; set; }
        [NotMapped]
        public TipoConflicto TipoConflicto { get; set; }
        public Int16? EsCompetenciaCentro { get; set; }
        public bool EsTrabajador { get; set; }
        public string MotivoNoCompetencia { get; set; }
        [NotMapped]
        public Excepcion Excepcion { get; set; }  //agregar a BE, BL

        //Se solicito no pedir la actividad y quitar el catalogo
        //Primer reunión con Delegados

        // Ocupación se pide en solicitud, ya que esta puede variar a lo largo de los trabajos que se desempeñan y es propia de la solicitud que se presenta
        //se solicita texto abierto por parte de Delegados
        public string Ocupacion { get; set; }
        [NotMapped]
        public EstatusSolicitud EstatusSolicitud { get; set; }
        public string Servicio { get; set; }

        public Int16? EstatusSolicitudID { get; set; }
        //public DateTime? FechaHoraSolicitud { get; set; }
        public DateTime? FechaHoraSolicitud { get; set; }
        [NotMapped]
        public Sede SedeOrigen { get; set; }
        [NotMapped]
        public Sede SedeCompetencia { get; set; }
        public Boolean? SePresentaronAmbos { get; set; }
        //Si entrega citatorio la notificación no se distribuyen
        public Boolean? SolicitanteEntregaCitatorio { get; set; }

        public Boolean? EsCasoExcepcion { get; set; }

        public String UsuarioCaptura { get; set; }
        public string Solicitante { get; set; }
        public DateTime? FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime? FechaModifico { get; set; }

        public Int16? Activo { get; set; }
        [NotMapped]
        [Required]
        public PrecapturaPersonas PrecapturaPersona { get; set; }
        public PrecapturaEmpresas PrecapturaEmpresa { get; set; }
    }
}
