using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiCCL.Core.Services.Data;
using CCL.Core.BusinessEntities;
using Microsoft.AspNetCore.Authorization;

namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NoLaboraController : ControllerBase
    {
        private readonly CCLContext _context;

        public NoLaboraController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/NoLabora
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NoLabora>>> GetNoLabora()
        {
            return await _context.NoLabora.ToListAsync();
        }


        // GET: api/nolabora/5
        [HttpGet("{id}")]
        public async Task<ActionResult<NoLabora>> GetNoLabora(Int16? id)
        {
            var nolabora = await _context.NoLabora.FindAsync(id);

            if (nolabora == null)
            {
                return NotFound();
            }

            return nolabora;
        }

        [HttpGet]
        [Route("GetNoLaboraAgenda/{conciliadorID}/{agenda}/{activo}/{fecha}")]
        public async Task<ActionResult<NoLabora>> GetNoLaboraAgenda(Int16 conciliadorID, Boolean agenda, Int16 activo, DateTime fecha)
        {
            //return await _context.Conciliador.FromSqlRaw("EXECUTE [dbo].[uspConciliador] {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", (Int16)DBAction.BUSCAR, null,null,null,null, sedeId,null,null,null,null,activo).ToListAsync();

            NoLabora NoLa = new NoLabora();

            var nolab = from NL in _context.NoLabora
                        join C in _context.Set<Conciliador>() on NL.ConciliadorID equals C.ConciliadorID
                        where NL.ConciliadorID == conciliadorID && NL.Agenda == agenda && C.Activo == activo && NL.Activo == 1 &&
                             NL.Fecha.Value.Year == fecha.Date.Year && NL.Fecha.Value.Month == fecha.Date.Month &&
                             NL.Fecha.Value.Day == fecha.Date.Day
                        select new NoLabora()
                        {
                            Activo = NL.Activo,
                            Agenda = NL.Agenda,
                            ConciliadorID = C.ConciliadorID,
                            Fecha = NL.Fecha,
                            FechaCaptura = NL.FechaCaptura,
                            FechaModifico = NL.FechaModifico,
                            Motivo = NL.Motivo,
                            NoLaboraID = NL.NoLaboraID,
                            UsuarioCaptura = NL.UsuarioCaptura,
                            Reagenda = NL.Reagenda,
                            UsuarioModifico = NL.UsuarioModifico
                        };


            if (nolab.Any())
            {
                List<NoLabora> lstNoLa = await nolab.ToListAsync();
                NoLa = lstNoLa.FirstOrDefault();
            }

            return NoLa;
        }


        [HttpGet]
        [Route("GetNoLaboraReagenda/{conciliadorID}/{reagenda}/{activo}/{fecha}")]
        public async Task<ActionResult<NoLabora>> GetNoLaboraReagenda(Int16 conciliadorID, Boolean reagenda, Int16 activo, DateTime fecha)
        {
            //return await _context.Conciliador.FromSqlRaw("EXECUTE [dbo].[uspConciliador] {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", (Int16)DBAction.BUSCAR, null,null,null,null, sedeId,null,null,null,null,activo).ToListAsync();

            NoLabora NoLa = new NoLabora();

            var nolab = from NL in _context.NoLabora
                        join C in _context.Set<Conciliador>() on NL.ConciliadorID equals C.ConciliadorID
                        where NL.ConciliadorID == conciliadorID && NL.Reagenda == reagenda && NL.Activo == activo && C.Activo == activo &&
                             NL.Fecha.Value.Year == fecha.Date.Year && NL.Fecha.Value.Month == fecha.Date.Month &&
                             NL.Fecha.Value.Day == fecha.Date.Day
                        select new NoLabora()
                        {
                            Activo = NL.Activo,
                            Agenda = NL.Agenda,
                            ConciliadorID = C.ConciliadorID,
                            Fecha = NL.Fecha,
                            FechaCaptura = NL.FechaCaptura,
                            FechaModifico = NL.FechaModifico,
                            Motivo = NL.Motivo,
                            NoLaboraID = NL.NoLaboraID,
                            UsuarioCaptura = NL.UsuarioCaptura,
                            Reagenda = NL.Reagenda,
                            UsuarioModifico = NL.UsuarioModifico
                        };


            if (nolab.Any())
            {
                List<NoLabora> lstNoLa = await nolab.ToListAsync();
                NoLa = lstNoLa.FirstOrDefault();
            }

            return NoLa;
        }


        [HttpGet]
        [Route("GetNoLaboraAgendaReagenda/{agenda}/{reagenda}/{activo}")]
        public async Task<ActionResult<IEnumerable<NoLabora>>> GetNoLaboraAgendaReagenda(Boolean agenda, Boolean reagenda, Int16 activo)
        {
            //return await _context.Conciliador.FromSqlRaw("EXECUTE [dbo].[uspConciliador] {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", (Int16)DBAction.BUSCAR, null,null,null,null, sedeId,null,null,null,null,activo).ToListAsync();

            List<NoLabora> LstNoLa = new List<NoLabora>();

            var nolab = from NL in _context.NoLabora
                                join C in _context.Set<Conciliador>() on NL.ConciliadorID equals C.ConciliadorID                                 
                                where NL.Agenda == agenda && NL.Reagenda == reagenda && C.Activo == activo
                                select new NoLabora()
                                {
                                    Activo = NL.Activo,
                                    Agenda = NL.Agenda,
                                    ConciliadorID = C.ConciliadorID,
                                    Fecha = NL.Fecha,
                                    FechaCaptura = NL.FechaCaptura,
                                    FechaModifico = NL.FechaModifico,
                                    Motivo = NL.Motivo,
                                    NoLaboraID = NL.NoLaboraID,
                                    UsuarioCaptura = NL.UsuarioCaptura,
                                    Reagenda = NL.Reagenda 
                                };


            if (nolab.Any())
            {
                LstNoLa = await nolab.ToListAsync();
            }

            return LstNoLa;
        }

    }
}
