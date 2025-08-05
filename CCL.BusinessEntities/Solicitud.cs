
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;


namespace CCL.BusinessEntities
{
    public class Solicitud
    {

        public Solicitud()
        {
        }

        public Guid SolicitudID { get; set; }

        public List<Solicitante> Solicitantes { get; set; }

        public List<Contraparte> Contrapartes { get; set; }
        public string FolioSolicitud { get; set; }

        public string NumeroExpediente { get; set; }

        public string NumeroIncompetencia { get; set; }

        public string BreveNarracion { get; set; }

        [Required(ErrorMessage = "Debe capturar una Fecha de Conflicto.")]
        public DateTime FechaConflicto { get; set; }

        public bool EsTrabajador { get; set; }



        [Required(ErrorMessage = "Debe capturar la narración del conflicto.")]
        public string ModoConflicto { get; set; }

        public string LugarConflicto { get; set; }

        public TipoConflicto TipoConflicto { get; set; }

        public Int16 EsCompetenciaCentro { get; set; }

        public string MotivoNoCompetencia { get; set; }

        //21-3-2023 para generar Tipo DE Documento No Competencia y tipo Formato
        public Int16 TipoNoCompetencia { get; set; }

        public Excepcion Excepcion { get; set; }  //agregar a BE, BL

        //Se solicito no pedir la actividad y quitar el catalogo
        //Primer reunión con Delegados
        public Int16 ActividadID { get; set; }  //Verificar si es actividad del solicitante y debe ir en Persona o empresa

        // Ocupación se pide en solicitud, ya que esta puede variar a lo largo de los trabajos que se desempeñan y es propia de la solicitud que se presenta
        //se solicita texto abierto por parte de Delegados
        public string Ocupacion { get; set; }

        public EstatusSolicitud EstatusSolicitud { get; set; }

        public DateTime FechaHoraSolicitud { get; set; }

        public Sede SedeOrigen { get; set; }

        public Sede SedeCompetencia { get; set; }

        //Servicio para generar expediente
        public string Servicio { get; set; }

        public Boolean SePresentaronAmbos { get; set; }
        //Si entrega citatorio la notificación no se distribuyen


        public Boolean SolicitanteEntregaCitatorio { get; set; }

        public Boolean EsCasoExcepcion { get; set; }

        public String UsuarioCaptura { get; set; }

        public DateTime FechaCaptura { get; set; }

        public String UsuarioModifico { get; set; }

        public DateTime FechaModifico { get; set; }

        public Int16 Activo { get; set; }

        public bool EstaActivo { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public Int16 Hombre { get; set; }
        public Int16 Mujer { get; set; }
        public Int16 Otro { get; set; }
        public Int16 Moral { get; set; }
        public string UsrCaptura { get; set; }
        public string UsrModifico { get; set; }
        public string Solicitante { get; set; }
        public Audiencia Audiencia { get; set; }


        public string DiasTramite { get; set; }

        public string DiasTramiteAlDia { get; set; }

        public Int16 TotalSolicitanteEntregaCitatorio { get; set; }
        public Int16 TotalAutoridadEntregaCitatorio { get; set; }
        public string ContraparteSinValidar { get; set; }
        public string ContraparteValidado { get; set; }
        public Usuario Usuario { get; set; }
        public Boolean Pagado { get; set; }
        public Int64 SolicitudValidada { get; set; }
        public string Validador { get; set; }
        public DateTime FechaValidacion { get; set; }
        public Boolean Procuraduria { get; set; }
    }
}