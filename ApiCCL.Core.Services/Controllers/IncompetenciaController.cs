using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiCCL.Core.Services.Data;
using CCL.Core.BusinessEntities;
using System.Globalization;


namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class IncompetenciaController : ControllerBase
    {
        private readonly CCLContext _context;

        public IncompetenciaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Incompetencia
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Incompetencia>>> GetIncompetencia()
        {
            return await _context.Incompetencia.ToListAsync();
        }

        // GET: api/Incompetencia/1/1
        [HttpGet]
        [Route("GetIncompetenciaSede/{sedeId}/{activo}")]
        public async Task<ActionResult<IEnumerable<Incompetencia>>> GetIncompetenciaSede(Int16 sedeId, Int16 activo)
        {
            //return await _context.Conciliador.FromSqlRaw("EXECUTE [dbo].[uspConciliador] {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", (Int16)DBAction.BUSCAR, null,null,null,null, sedeId,null,null,null,null,activo).ToListAsync();

            List<Incompetencia> LstIncom = new List<Incompetencia>();

            var incompetencias = from I in _context.Incompetencia
                                join S in _context.Set<Solicitud>() on I.SolicitudID equals S.SolicitudID into LeftSol
                                from S in LeftSol.DefaultIfEmpty()                                
                                join Sed in _context.Set<Sede>() on S.SedeCompetenciaID equals Sed.SedeID
                                where Sed.SedeID == sedeId && I.Activo == activo
                                select new Incompetencia()
                                {
                                    IncompetenciaID = I.IncompetenciaID,
                                    Solicitud = new Solicitud { SolicitudID = (S != null ? S.SolicitudID : Guid.Parse("")), 
                                                                NumeroExpediente = (S != null ? S.NumeroExpediente : ""),
                                                                Activo = (S != null ? S.Activo : 0)
                                    },
                                    Enviada = I.Enviada,
                                    TipoIncompetenciaID = I.TipoIncompetenciaID,
                                                                        
                                    UsuarioCaptura = I.UsuarioCaptura,
                                    FechaCaptura = I.FechaCaptura,
                                    UsuarioModifico = I.UsuarioModifico,
                                    FechaModifico = I.FechaModifico,
                                    Activo = I.Activo,                                                                      

                                };

            if (incompetencias.Any())
            {
                LstIncom = await incompetencias.ToListAsync();
            }

            return LstIncom;
        }

       

        /// <summary>
        /// Conciliadores de la sede , activo, que si laboran en la fecha recibida
        /// </summary>
        /// <param name="sedeId"></param>
        /// <param name="activo"></param>
        /// <param name="fecha"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetConciliadorSedeLabora/{sedeId}/{activo}/{anio}/{mes}/{dia}")]
        public async Task<ActionResult<IEnumerable<Conciliador>>> GetConciliadorSedeLabora(Int16 sedeId, Int16 activo, Int16 anio, Int16 mes, Int16 dia)
        {
            long ticks = new DateTime(anio, mes, dia, 12, 0, 0, new CultureInfo("en-US", false).Calendar).Ticks;
            DateTime fecha = new DateTime(ticks);

            //new DateTime( anio, mes, dia)

            //conciliadores que no laboran en la fecha
            var cnolab = from NL in _context.NoLabora
                         join C in _context.Set<Conciliador>() on NL.ConciliadorID equals C.ConciliadorID
                         join S in _context.Set<Sala>() on C.ConciliadorID equals S.ConciliadorID
                         where NL.Fecha.Value.Year == fecha.Year && NL.Fecha.Value.Month == fecha.Month && NL.Fecha.Value.Day == fecha.Day
                         where NL.Activo == activo && S.Activo.Value == activo && C.SedeID == sedeId && S.SedeID == sedeId
                         select new Conciliador()
                         {
                             ConciliadorID = C.ConciliadorID,
                             Nombre = C.Nombre,
                             PrimerApellido = C.PrimerApellido,
                             SegundoApellido = C.SegundoApellido,
                             NombreCompleto = C.Nombre + ' ' + C.PrimerApellido + ' ' + C.SegundoApellido,
                             UsuarioID = C.UsuarioID,
                             SedeID = C.SedeID,
                             UsuarioCaptura = C.UsuarioCaptura,
                             FechaCaptura = C.FechaCaptura,
                             UsuarioModifico = C.UsuarioModifico,
                             FechaModifico = C.FechaModifico,
                             Activo = C.Activo
                         };

            var con = await cnolab.ToListAsync();

            var conciliadores = from C in _context.Set<Conciliador>()
                                join S in _context.Set<Sala>() on C.ConciliadorID equals S.ConciliadorID
                                //join NL in _context.Set<NoLabora>() on C.ConciliadorID equals NL.ConciliadorID
                                //ON Conciliador.ConciliadorID = NL.ConciliadorID  AND DATEDIFF(DAY, NL.Fecha, @Fecha) <> 0
                                orderby C.ConciliadorID descending
                                where C.SedeID == sedeId && S.SedeID == sedeId && S.Activo == 1   // solo salas activas
                                where !con.Contains(C)
                                select new Conciliador()
                                {
                                    ConciliadorID = C.ConciliadorID,
                                    Nombre = C.Nombre,
                                    PrimerApellido = C.PrimerApellido,
                                    SegundoApellido = C.SegundoApellido,
                                    NombreCompleto = C.Nombre + ' ' + C.PrimerApellido + ' ' + C.SegundoApellido,
                                    UsuarioID = C.UsuarioID,
                                    SedeID = C.SedeID,
                                    UsuarioCaptura = C.UsuarioCaptura,
                                    FechaCaptura = C.FechaCaptura,
                                    UsuarioModifico = C.UsuarioModifico,
                                    FechaModifico = C.FechaModifico,
                                    Activo = C.Activo
                                };


            var concil = await conciliadores.ToListAsync();

            // var c = await conciliadores.Except(cnolab).ToListAsync();
            //conciliadores.Except(cnolab).ToListAsync();
            return concil;
        }

        // GET: api/Incompetencia/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Incompetencia>> GetIncompetencia(short? id)
        {
            var incomp = await _context.Incompetencia.FindAsync(id);

            if (incomp == null)
            {
                return NotFound();
            }

            return incomp;
        }

        [HttpGet]
        [Route("GetIncompetenciaXSolID/{SolicitudID}")]
        public async Task<ActionResult<Incompetencia>> GetIncompetenciaXSolID(string SolicitudID)
        {
            var inc = from I in _context.Incompetencia
                      join S in _context.Set<Solicitud>() on I.SolicitudID equals S.SolicitudID
                      where I.SolicitudID == Guid.Parse(SolicitudID)
                         select new Incompetencia()
                         {
                             IncompetenciaID = I.IncompetenciaID,
                             TipoIncompetenciaID = I.TipoIncompetenciaID,
                             Argumentos = I.Argumentos,
                             Activo = I.Activo,
                             FechaCaptura = I.FechaCaptura,
                             FechaModifico = I.FechaModifico,
                             Enviada = I.Enviada,
                             UsuarioCaptura = I.UsuarioCaptura,
                             UsuarioModifico = I.UsuarioModifico,
                             SolicitudID = I.SolicitudID,
                             Solicitud = new Solicitud() { SolicitudID = S.SolicitudID,  Activo = S.Activo, SedeCompetenciaID = S.SedeCompetenciaID },

                         };

            Incompetencia incomp = new Incompetencia();
            if (inc.Any())
            {
                var lstcon = await inc.ToListAsync();
                incomp = lstcon.FirstOrDefault();

            }

            return incomp;
        }

        // PUT: api/Conciliador/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutIncompetencia(short? id, Incompetencia incomp)
        {
            if (id != incomp.IncompetenciaID)
            {
                return BadRequest();
            }

            _context.Entry(incomp).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!IncompetenciaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Conciliador
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Incompetencia>> PostIncompetencia(Incompetencia incomp)
        {
            _context.Incompetencia.Add(incomp);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetIncompetencia", new { id = incomp.IncompetenciaID }, incomp);
        }

        [HttpPost]
        [Route("PostUpdIncompetencia")]
        public async Task<ActionResult<Incompetencia>> PostUpdIncompetencia(Incompetencia incomp)
        {

            var incompetencias = from I in _context.Incompetencia 
                         where I.SolicitudID == incomp.SolicitudID
                         select new Incompetencia
                         {
                             IncompetenciaID = I.IncompetenciaID,
                             Enviada = I.Enviada,
                             SolicitudID = I.SolicitudID,
                             Activo = I.Activo ,
                             Argumentos = I.Argumentos,
                             FechaCaptura = I.FechaCaptura ,
                             FechaModifico = I.FechaModifico ,
                             UsuarioCaptura = I.UsuarioCaptura ,
                             UsuarioModifico = I.UsuarioModifico 

                         };

            var lsti = await incompetencias.ToListAsync();
            Incompetencia incompetencia = new Incompetencia();

            if (lsti != null && lsti.Count > 0)
            {
                incompetencia = lsti[0];
                incomp.IncompetenciaID = incompetencia.IncompetenciaID;
            }

            if (incomp.IncompetenciaID > 0)
            {
                _context.Entry(incomp).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();

            return CreatedAtAction("GetIncompetencia", new { id = incomp.IncompetenciaID }, incomp);


        }

        // DELETE: api/Incompetencia/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIncompetencia(short? id)
        {
            var incompetencia = await _context.Incompetencia.FindAsync(id);
            if (incompetencia == null)
            {
                return NotFound();
            }

            _context.Incompetencia.Remove(incompetencia);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool IncompetenciaExists(short? id)
        {
            return _context.Incompetencia.Any(e => e.IncompetenciaID == id);
        }



    }
}
