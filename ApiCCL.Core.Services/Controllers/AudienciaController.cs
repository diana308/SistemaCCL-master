using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiCCL.Core.Services.Data;
using CCL.Core.BusinessEntities;

namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AudienciaController : ControllerBase
    {
        private readonly CCLContext _context;

        public AudienciaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Conciliador
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Audiencia>>> GetAudiencia()
        {
            return await _context.Audiencia.ToListAsync();
        }

		/// <summary>
		/// FALTA
		/// Hacer left join con empresa, permitir asignar los valores de empresa en solicitante
		/// </summary>
		/// <param name="sedeId"></param>
		/// <param name="activo"></param>
		/// <returns></returns>
        // GET: api/Conciliador/1/1
        [HttpGet]
        [Route("GetAudienciaCatalogSedeActivo/{sedeId}/{activo}")]
        public async Task<ActionResult<IEnumerable<Audiencia>>> GetAudienciaCatalogSedeActivo(Int16 sedeId, Int16 activo)
        {
            //return await _context.Audiencia.FromSqlRaw("EXECUTE [dbo].[uspAudiencia] {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", (Int16)DBAction.BUSCAR, null, null, null, null, sedeId, null, null, null, null, activo).ToListAsync();
            try
            {

                var contador = from a in _context.Audiencia
                               join s in _context.Solicitud on a.SolicitudID equals s.SolicitudID
                               where a.EstatusAudienciaID != 6 && a.Activo == 0
                               group s by new { s.SolicitudID } into g
                               select new { SolicitudID = g.Key, Contador = g.Sum(a => a.Activo) };

                //Guid.Parse(g.Key != null ? g.Key.ToString() : "00000000-0000-0000-0000-000000000000")

                //var audienciasContador = contador.ToList();


                var audiencias = from Aud in _context.Audiencia 
								 join S in _context.Set<Solicitud>() on Aud.SolicitudID equals S.SolicitudID
								 join Soli in _context.Set<Solicitante>() on S.SolicitudID equals Soli.SolicitudID
								 join EA in _context.Set<EstatusAudiencia>() on Aud.EstatusAudienciaID equals EA.EstatusAudienciaID
								 join SA in _context.Set<Sala>() on Aud.SalaID equals SA.SalaID
								 join SE in _context.Set<Sede>() on Aud.SedeID equals SE.SedeID
								 join MNC in _context.Set<MotivoNoConciliacion>() on Aud.MotivoNoConciliacionID equals MNC.MotivoNoConciliacionID
								 join P in _context.Set<Persona>() on Soli.SolicitanteID equals P.PersonaID
							 
							 

								 //join Cont in query on Aud.SolicitudID equals Guid.Parse (Cont.SolicitudID.ToString())
								 join Emp in _context.Set<Empresa>() on Soli.SolicitanteID equals Emp.EmpresaID into AudDefault
								 from datos in AudDefault.DefaultIfEmpty()
								 where Aud.SedeID == sedeId && Aud.Activo == activo
							

								 select new Audiencia()
								 {
									 //Contador = (Int16)Cont.Contador,
									 AudienciaID = Aud.AudienciaID,
									 SolicitudID = Aud.SolicitudID,
									 Consecutivo = Aud.Consecutivo,
									 AudienciaInicio = Aud.AudienciaInicio,
									 AudienciaTermino = Aud.AudienciaTermino,

									 EstatusAudienciaID = Aud.EstatusAudienciaID,
									 EstatusAudiencia = new EstatusAudiencia() { EstatusAudienciaID = Aud.EstatusAudienciaID, Nombre = EA.Nombre },
									 AsistioSolicitante = Aud.AsistioSolicitante,
									 AsistioContraparte = Aud.AsistioContraparte,

									 Acuerdo = Aud.Acuerdo,
									 Digitalizacion = new Digitalizacion() { DigitalizacionID = Aud.DigitalizacionID },
									 DigitalizacionAcuse = new Digitalizacion() { DigitalizacionID = Aud.DigitalizacionIDAcuse },

									 DigitalizacionID = Aud.DigitalizacionID,
									 DigitalizacionIDAcuse = Aud.DigitalizacionIDAcuse,
									 Observaciones = Aud.Observaciones,
									 FechaAudManual = Aud.FechaAudManual,

									 SalaAudID = (Int16)Aud.SalaAudID,
									 SalaAudManual = SA.Nombre,
									 SedeID = Aud.SedeID,
									 SalaID = (Int16)Aud.SalaID,
									 Sala = new Sala() { SalaID = SA.SalaID, Nombre = SA.Nombre, Activo = SA.Activo, SedeID = SA.SedeID },
									 Sede = new Sede() { SedeID = Aud.SedeID, Nombre = SE.Nombre },
									 ConciliadorID = Aud.ConciliadorID,

                                     Solicitud = new Solicitud()
                                     {
                                         SolicitudID = Aud.SolicitudID,
                                         NumeroExpediente = S.NumeroExpediente,
                                         FolioSolicitud = S.FolioSolicitud,
                                         EstatusSolicitudID = S.EstatusSolicitudID,
                                         FechaHoraSolicitud = S.FechaHoraSolicitud,
                                         Solicitantes = new List<Solicitante>()
                                         {
                                             new Solicitante()
                                             {
                                                 //SolicitanteID = Soli.SolicitanteID,
                                                 SolicitudID = Aud.SolicitudID,
                                                 Persona = new Personas() { CURP = P.CURP, Nombre = P.Nombre, PrimerApellido = P.PrimerApellido, SegundoApellido = P.SegundoApellido, PersonaID = P.PersonaID },
                                                 Empresa = new Empresa() { RFC ="", NombreComercial = "", RazonSocial= "", EmpresaID = new Guid("0")}
                                             }
                                         },
                                     },


                                     MotivoNoConciliacionID = Aud.MotivoNoConciliacionID,
									 //MotivoNoConciliacion = new MotivoNoConciliacion() { MotivoNoConciliacionID = Aud.MotivoNoConciliacionID, Nombre = MNC.Nombre },

									 Activo = Aud.Activo,
									 UsuarioCaptura = Aud.UsuarioCaptura,
									 FechaCaptura = Aud.FechaCaptura,
									 UsuarioModifico = Aud.UsuarioModifico,
									 FechaModifico = Aud.FechaModifico,
								
								 };

				var lstAudiencias = await audiencias.ToListAsync();
                //	  (SELECT MAX(FechaAudManual) FechaAudManual, SolicitudID FROM Audiencia A WITH(NOLOCK) WHERE A.EstatusAudienciaID<>6 AND Activo = 1 GROUP BY SolicitudID ) AudFecha ON Audiencia.SolicitudID = AudFecha.SolicitudID


                //if (lstAudiencias != null && audienciasContador != null)
                //{
                //    foreach (Audiencia a in lstAudiencias)
                //    {
                //        try
                //        {
                //            var contadorSoli = audienciasContador.Find(ac => Guid.Parse(ac.SolicitudID.ToString()) == a.SolicitudID);

                //            if (contadorSoli != null)
                //            {
                //                a.Contador = Int16.Parse(contadorSoli.Contador.ToString());
                //            }

                //        }
                //        catch (Exception ex) { }

                //    }
                //}
                return audiencias.ToList();

			}
            catch (Exception ex) { return null; }

			
					

	
	//	Solicitante.TipoPersonaID,
	//	(
	//	  SELECT COUNT(A.AudienciaID)
	//	  FROM Audiencia A
	//	  WHERE DATEDIFF(DAY, A.AudienciaInicio, Audiencia.AudienciaInicio) = 0 AND

	//			A.SalaID = Audiencia.SalaID AND A.SedeID = Audiencia.SedeID AND
	//			A.Activo = ISNULL(@Activo, Audiencia.Activo)
	//	  GROUP BY DAY(A.AudienciaInicio), A.SalaID, A.SedeID
	//	  ) Contador,
	//	  DATEDIFF(DAY, Solicitud.FechaHoraSolicitud, GETDATE()) DiasTramiteAlDia,
	//	  DATEDIFF(DAY, Solicitud.FechaHoraSolicitud, ISNULL(AudFecha.FechaAudManual, Solicitud.FechaHoraSolicitud)) DiasTramite,
	

	//	--Contraparte.ContraparteValidadoID,
	//	--Contraparte.DomicilioValidadoID


	// FROM A
	//	  Sala SMan WITH(NOLOCK) ON Audiencia.SalaAudID = SMan.SalaID LEFT JOIN
	//	  Conciliador C WITH(NOLOCK) ON SMan.ConciliadorID = c.ConciliadorID LEFT JOIN
	//	  Sede WITH(NOLOCK) ON Audiencia.SedeID = Sede.SedeID LEFT JOIN
	//	  EstatusAudiencia WITH(NOLOCK) ON Audiencia.EstatusAudienciaID = EstatusAudiencia.EstatusAudienciaID LEFT JOIN
	//	  MotivoNoConciliacion MNC WITH(NOLOCK) ON Audiencia.MotivoNoConciliacionID = MNC.MotivoNoConciliacionID  LEFT JOIN
	//	  (SELECT MAX(FechaAudManual) FechaAudManual, SolicitudID FROM Audiencia A WITH(NOLOCK) WHERE A.EstatusAudienciaID<>6 AND Activo = 1 GROUP BY SolicitudID ) AudFecha ON Audiencia.SolicitudID = AudFecha.SolicitudID





		}

		// GET: api/Conciliador/1/1
		//Regresa sala y conciliador de sala
		[HttpGet]
        [Route("GetSalaConciliador/{ConciliadorId}")]
        public async Task<ActionResult<Sala>> GetSalaConciliador(Int16 ConciliadorId)
        {
            var cnolab = from C in _context.Conciliador
                         join S in _context.Set<Sala>() on C.ConciliadorID equals S.ConciliadorID
                         where C.ConciliadorID == ConciliadorId && S.Activo == 1
                         select new Conciliador()
                         {
                             ConciliadorID = C.ConciliadorID,
                             Sala = new Sala() { SalaID = S.SalaID, Nombre = S.Nombre, Activo = S.Activo, SedeID = S.SedeID, UsuarioCaptura = S.UsuarioCaptura }
                         };

            Sala sala = new Sala();
            if (cnolab.Any())
            {
                var con = await cnolab.ToListAsync();
                sala = con.FirstOrDefault().Sala;
                sala.Conciliador = new Conciliador();
                sala.Conciliador.ConciliadorID = ConciliadorId;
                sala.ConciliadorID = ConciliadorId;
            }


            return sala;
        }

        [HttpGet]
        [Route("GetAudienciasNueva/{SolicitudId}/{Activo}")]
        public async Task<ActionResult<List<Audiencia>>> GetAudienciasNueva(Guid SolicitudId, Int16 Activo)
        {
            var audiencias = from A in _context.Audiencia                         
                         where A.SolicitudID == SolicitudId && A.Activo == Activo
                         select new Audiencia()
                         {
                             AudienciaID = A.AudienciaID,
                             EstatusAudienciaID = A.EstatusAudienciaID,
                             AudienciaInicio = A.AudienciaInicio,
                             AudienciaTermino = A.AudienciaTermino,
                             FechaAudManual = A.FechaAudManual,
                             Activo = A.Activo,
                             UsuarioCaptura = A.UsuarioCaptura, 
                             UsuarioModifico = A.UsuarioModifico,   
                             FechaCaptura = A.FechaCaptura, 
                             FechaModifico = A.FechaModifico,   
                             AsistioContraparte = A.AsistioContraparte,
                             AsistioSolicitante = A.AsistioSolicitante,
                             Consecutivo = A.Consecutivo,   
                             Observaciones = A.Observaciones,
                             SedeID = A.SedeID,
                             SolicitudID = A.SolicitudID,
                             SalaAudID = A.SalaAudID,
                             SalaID = A.SalaID,
                             Sala = new Sala() { SalaID = A.SalaAudID??0},
                         };


            var lstAudiencias = audiencias.ToList();


            return lstAudiencias;
        }

        [HttpGet]
        [Route("GetAudienciasXSol/{SolicitudId}/{Activo}")]
        public async Task<ActionResult<List<Audiencia>>> GetAudienciasXSol(Guid SolicitudId, Int16 Activo)
        {
            var audiencias = from A in _context.Audiencia
                             where A.SolicitudID == SolicitudId && A.Activo == Activo && 
                                    A.EstatusAudienciaID != (Int16)DBEstatusAudiencia.CANCELADA
                             select new Audiencia()
                             {
                                 AudienciaID = A.AudienciaID,
                                 EstatusAudienciaID = A.EstatusAudienciaID,
                                 AudienciaInicio = A.AudienciaInicio,
                                 AudienciaTermino = A.AudienciaTermino,
                                 FechaAudManual = A.FechaAudManual,
                                 Activo = A.Activo,
                                 UsuarioCaptura = A.UsuarioCaptura,
                                 UsuarioModifico = A.UsuarioModifico,
                                 FechaCaptura = A.FechaCaptura,
                                 FechaModifico = A.FechaModifico,
                                 AsistioContraparte = A.AsistioContraparte,
                                 AsistioSolicitante = A.AsistioSolicitante,
                                 Consecutivo = A.Consecutivo,
                                 Observaciones = A.Observaciones,
                                 SedeID = A.SedeID,
                                 SolicitudID = A.SolicitudID,
                                 SalaAudID = A.SalaAudID,
                                 SalaID = A.SalaID,
                                 Sala = new Sala() { SalaID = A.SalaAudID ?? 0 },
                             };


            var lstAudiencias = await audiencias.ToListAsync();


            return lstAudiencias;
        }





    }
}
