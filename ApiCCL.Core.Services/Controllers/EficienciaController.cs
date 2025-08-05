using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiCCL.Core.Services.Data;
using CCL.Core.BusinessEntities;

namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EficienciaController : ControllerBase
    {
        private readonly CCLContext _context;

        public EficienciaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Eficiencia
        [HttpGet]
        [Route("GetEficienciaResueltos/{FechaInicio}/{FechaFin}")]
        public async Task<ActionResult<IEnumerable<Eficiencia>>> GetEficienciaResueltos(DateTime FechaInicio, DateTime FechaFin)
        {
            var efic = (from S in _context.Set<Solicitud>()
                         join A in _context.Set<Audiencia>() on S.SolicitudID equals A.SolicitudID                              
                         where (A.FechaAudManual.Value.Date >= FechaInicio.Date && A.FechaAudManual.Value.Date <= FechaFin.Date) && S.SedeCompetenciaID != 5 && S.Activo==1 && S.SedeCompetenciaID != 5 &&
                         (A.EstatusAudienciaID == (Int16)DBEstatusAudiencia.CONCILIADA || A.EstatusAudienciaID == (Int16)DBEstatusAudiencia.NO_CONCILIADA || A.EstatusAudienciaID == (Int16)DBEstatusAudiencia.ARCHIVADA) 
                                                          
                        select new Eficiencia()
                         {
                             NumeroExpediente = S.NumeroExpediente,
                             Servicio = "SCL"
                         }).Union(from R in _context.Ratificacion where R.FechaCaptura.Value.Date >= FechaInicio.Date && R.FechaCaptura.Value.Date <= FechaFin.Date && R.SedeCompetenciaID != 5 && R.Activo == 1 select new Eficiencia { NumeroExpediente= R.NumeroExpediente, Servicio = "RCV" } ) ;

            return await efic.ToListAsync();
        }


        [HttpGet]
        [Route("GetEficienciaUniverso/{FechaInicio}/{FechaFin}")]
        public async Task<ActionResult<Int64>> GetEficienciaUniverso(DateTime FechaInicio, DateTime FechaFin)
        {
            var efic = from S in _context.Set<Solicitud>()
                        join A in _context.Set<Audiencia>() on S.SolicitudID equals A.SolicitudID
                        where (A.FechaAudManual.Value.Date >= FechaInicio.Date && A.FechaAudManual.Value.Date <= FechaFin.Date) && S.SedeCompetenciaID != 5 && S.Activo == 1 &&
                        (S.EstatusSolicitudID != (Int16)DBEstatusSolicitud.CANCELADO)
                        group S by new { S.NumeroExpediente } into g
                        select new { NumeroExpediente = g.Key, Servicio = "SCL" };

            Int64 Contador = await efic.CountAsync();

            var Rati = from R in _context.Ratificacion where (R.FechaCaptura.Value.Date >= FechaInicio.Date && R.FechaCaptura.Value.Date <= FechaFin.Date) &&
                       R.SedeCompetenciaID != 5 && R.Activo == 1
                       select new Eficiencia { NumeroExpediente = R.NumeroExpediente, Servicio = "RCV" };

            Int64 ContadorRati = await Rati.CountAsync();

            return Contador + ContadorRati;
        }

        

        [HttpGet]
        [Route("GetEficienciaUniversoXSede/{SedeID}/{FechaInicio}/{FechaFin}")]
        public async Task<ActionResult<Int32>> GetEficienciaUniversoXSede(Int16 SedeID, DateTime FechaInicio, DateTime FechaFin)
        {
            var efic = from S in _context.Set<Solicitud>()
                        join A in _context.Set<Audiencia>() on S.SolicitudID equals A.SolicitudID
                        where (A.FechaAudManual.Value.Date >= FechaInicio.Date && A.FechaAudManual.Value.Date <= FechaFin.Date) && S.SedeCompetenciaID == SedeID && 
                                S.Activo == 1 && S.EstatusSolicitudID != (Int16)DBEstatusSolicitud.CANCELADO
                        group S by new { S.NumeroExpediente } into g
                        select new { NumeroExpediente = g.Key, Contador = g.Sum(A => A.Activo) };


            //.Union(from R in _context.Ratificacion where R.FechaCaptura >= FechaInicio && R.FechaCaptura <= FechaFin select new Eficacia { NumeroExpediente = R.NumeroExpediente, Servicio = "RCV" });
            Int32 Contador = await efic.CountAsync();
            return Contador;
        }

        [HttpGet]
        [Route("GetEficienciaPendientesXSede/{SedeID}/{FechaInicio}/{FechaFin}")]
        public async Task<ActionResult<Int32>> GetEficienciaPendientesXSede(Int16 SedeID, DateTime FechaInicio, DateTime FechaFin)
        {
            var efic = from S in _context.Set<Solicitud>()
                       join A in _context.Set<Audiencia>() on S.SolicitudID equals A.SolicitudID
                       where (S.FechaHoraSolicitud.Value.Date >= FechaInicio.Date && S.FechaHoraSolicitud.Value.Date <= FechaFin.Date) && S.SedeCompetenciaID == SedeID &&
                               S.Activo == 1 && S.EstatusSolicitudID <=2 && S.EsCompetenciaCentro ==1
                       group S by new { S.SolicitudID } into g
                       select new { SolicitudID = g.Key, Contador = g.Sum(A => A.Activo) };


            //.Union(from R in _context.Ratificacion where R.FechaCaptura >= FechaInicio && R.FechaCaptura <= FechaFin select new Eficacia { NumeroExpediente = R.NumeroExpediente, Servicio = "RCV" });
            Int32 Contador = await efic.CountAsync();
            return Contador;
        }

        [HttpGet]
        [Route("GetEficienciaResueltosXSede/{SedeID}/{FechaInicio}/{FechaFin}")]
        public async Task<ActionResult<IEnumerable<Eficiencia>>> GetEficienciaResueltosXSede(Int16 SedeID, DateTime FechaInicio, DateTime FechaFin)
        {
            var efic = (from S in _context.Set<Solicitud>()
                        join A in _context.Set<Audiencia>() on S.SolicitudID equals A.SolicitudID
                        join SE in _context.Set<Sede>() on S.SedeCompetenciaID equals SE.SedeID
                        where (A.EstatusAudienciaID == (Int16)DBEstatusAudiencia.CONCILIADA || A.EstatusAudienciaID == (Int16)DBEstatusAudiencia.NO_CONCILIADA || A.EstatusAudienciaID == (Int16)DBEstatusAudiencia.ARCHIVADA) &&
                            S.SedeCompetenciaID == SedeID && A.FechaAudManual.Value.Date >= FechaInicio.Date && A.FechaAudManual.Value.Date <= FechaFin.Date && S.Activo==1 
                        select new Eficiencia()
                        {
                            NumeroExpediente = S.NumeroExpediente,
                            Servicio = "SCL"
                        }).Union(from R in _context.Ratificacion where R.FechaCaptura.Value.Date >= FechaInicio && R.FechaCaptura.Value.Date <= FechaFin.Date && R.SedeCompetenciaID == SedeID && R.Activo==1 select new Eficiencia { NumeroExpediente = R.NumeroExpediente, Servicio = "RCV" });

            return await efic.ToListAsync();
        }

       


        // GET: api/Eficacia
        // Conciliadas más Ratificaciones (Int16)DBEstatusAudiencia.CONCILIADA 
        [HttpGet]
        [Route("GetExpedientesXEstatus/{EstatusAudienciaID}/{FechaInicio}/{FechaFin}")]
        public async Task<ActionResult<IEnumerable<Eficiencia>>> GetExpedientesXEstatus(Int16 EstatusAudienciaID, DateTime FechaInicio, DateTime FechaFin)
        {
            var efic = from S in _context.Set<Solicitud>()
                        join A in _context.Set<Audiencia>() on S.SolicitudID equals A.SolicitudID
                        where (A.EstatusAudienciaID == EstatusAudienciaID) && A.FechaAudManual.Value.Date >= FechaInicio.Date && A.FechaAudManual.Value.Date <= FechaFin.Date && S.SedeCompetenciaID != 5 && S.Activo == 1 
                        select new Eficiencia()
                        {
                            NumeroExpediente = S.NumeroExpediente,
                            Servicio = "SCL"
                        };

            return await efic.ToListAsync();
        }

        // Conciliadas más Ratificaciones (Int16)DBEstatusAudiencia.CONCILIADA 
        [HttpGet]
        [Route("GetRatificaciones/{FechaInicio}/{FechaFin}")]
        public async Task<ActionResult<IEnumerable<Eficiencia>>> GetRatificaciones( DateTime FechaInicio, DateTime FechaFin)
        {
            var efic = (from R in _context.Ratificacion where R.FechaCaptura.Value.Date >= FechaInicio.Date && R.FechaCaptura.Value.Date <= FechaFin.Date && R.SedeCompetenciaID != 5 && R.Activo==1 select new Eficiencia { NumeroExpediente = R.NumeroExpediente, Servicio = "RCV" });

            return await efic.ToListAsync();
        }

        [HttpGet]
        [Route("GetRatificacionesXSede/{SedeID}/{FechaInicio}/{FechaFin}")]
        public async Task<ActionResult<IEnumerable<Eficiencia>>> GetRatificacionesXSede(Int16 SedeID, DateTime FechaInicio, DateTime FechaFin)
        {
            var efic = (from R in _context.Ratificacion where R.FechaCaptura.Value.Date >= FechaInicio.Date && R.FechaCaptura.Value.Date <= FechaFin.Date && R.SedeCompetenciaID ==SedeID && R.Activo == 1 select new Eficiencia { NumeroExpediente = R.NumeroExpediente, Servicio = "RCV" });

            return await efic.ToListAsync();
        }


        [HttpGet]
        [Route("GetExpedientesXEstatusXSede/{SedeID}/{EstatusAudienciaID}/{FechaInicio}/{FechaFin}")]
        public async Task<ActionResult<IEnumerable<Eficiencia>>> GGetExpedientesXEstatusXSede(Int16 SedeID, Int16 EstatusAudienciaID, DateTime FechaInicio, DateTime FechaFin)
        {
            var efic = from S in _context.Solicitud
                       join A in _context.Set<Audiencia>() on S.SolicitudID equals A.SolicitudID
                       join SE in _context.Set<Sede>() on S.SedeCompetenciaID equals SE.SedeID
                       where (A.EstatusAudienciaID == EstatusAudienciaID) && S.SedeCompetenciaID == SedeID &&
                               A.FechaAudManual.Value.Date >= FechaInicio.Date && A.FechaAudManual.Value.Date <= FechaFin.Date && S.Activo == 1
                       select new Eficiencia()
                       {
                           NumeroExpediente = S.NumeroExpediente,
                           Servicio = "SCL"
                       };

            return await efic.ToListAsync();
        }



        [HttpGet]
        [Route("GetEficienciaNoConciliadas/{MotivoID}/{FechaInicio}/{FechaFin}")]
        ///NO Conciliación POR Motivo INCOMPARECENCIA 2, 6
        /////(A.MotivoNoConciliacionID == 2 || A.MotivoNoConciliacionID == 6)
        public async Task<ActionResult<IEnumerable<Eficiencia>>> GetEficienciaNoConciliadas(Int16 MotivoID, DateTime FechaInicio, DateTime FechaFin)
        {
            var efic = from S in _context.Set<Solicitud>()
                        join A in _context.Set<Audiencia>() on S.SolicitudID equals A.SolicitudID
                        where (A.EstatusAudienciaID == (Int16)DBEstatusAudiencia.NO_CONCILIADA && A.MotivoNoConciliacionID == MotivoID) &&
                                A.FechaAudManual.Value.Date >= FechaInicio.Date && A.FechaAudManual.Value.Date <= FechaFin.Date && S.SedeCompetenciaID != 5 && S.Activo == 1
                       select new Eficiencia()
                        {
                            NumeroExpediente = S.NumeroExpediente,
                            Servicio = "SCL"
                        };

            return await efic.ToListAsync();
        }

        

        [HttpGet]
        [Route("GetEficienciaNoConcXSede/{SedeID}/{MotivoID}/{FechaInicio}/{FechaFin}")]
        ///NO Conciliación POR Motivo INCOMPARECENCIA 2, 6
        public async Task<ActionResult<IEnumerable<Eficiencia>>> GetEficienciaNoConcXSede(Int16 SedeID, Int16 MotivoID, DateTime FechaInicio, DateTime FechaFin)
        {
            var efic = from S in _context.Set<Solicitud>()
                       join A in _context.Set<Audiencia>() on S.SolicitudID equals A.SolicitudID
                       where (A.EstatusAudienciaID == (Int16)DBEstatusAudiencia.NO_CONCILIADA && A.MotivoNoConciliacionID == MotivoID) &&
                                S.SedeCompetenciaID == SedeID && A.FechaAudManual.Value.Date >= FechaInicio.Date && A.FechaAudManual.Value.Date <= FechaFin.Date  && S.Activo == 1
                       select new Eficiencia()
                       {
                           NumeroExpediente = S.NumeroExpediente,
                           Servicio = "SCL"
                       };

            return await efic.ToListAsync();
        }

       
    }
}
