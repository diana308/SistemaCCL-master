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
    public class IncompetenciaEnviadaController : ControllerBase
    {
        private readonly CCLContext _context;

        public IncompetenciaEnviadaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Conciliador
        [HttpGet]
        public async Task<ActionResult<IEnumerable<IncompetenciaEnviada>>> GetIncompetenciaEnviada()
        {
            return await _context.IncompetenciaEnviada.ToListAsync();
        }

        // GET: api/Conciliador/1/1
        [HttpGet]
        [Route("GetIncompetenciaEnviadaXSolID/{SolicitudID}/{activo}")]
        public async Task<ActionResult<IncompetenciaEnviada>> GetIncompetenciaEnviadaXSolID(Guid SolicitudID, Int16 activo)
        {
           
            IncompetenciaEnviada Incomp = new IncompetenciaEnviada();

            var Incompetencia = from IE in _context.IncompetenciaEnviada
                                join Sol in _context.Set<Solicitud>() on IE.SolicitudID equals Sol.SolicitudID into LeftSol
                                from S in LeftSol.DefaultIfEmpty()
                                join U in _context.Set<Usuario>() on S.UsuarioModifico equals U.Usr
                                join Sed in _context.Set<Sede>() on S.SedeCompetenciaID equals Sed.SedeID
                                where IE.SolicitudID == SolicitudID && IE.Activo == activo
                                select new IncompetenciaEnviada()
                                {
                                    IncompetenciaEnviadaID = IE.IncompetenciaEnviadaID,
                                    SolicitudID = IE.SolicitudID,
                                    Enviada = IE.Enviada,
                                    Solicitud = new Solicitud() 
                                    { 
                                        SolicitudID = IE.SolicitudID, 
                                        NumeroIncompetencia = (S != null && !string.IsNullOrEmpty (S.NumeroIncompetencia) ? S.NumeroIncompetencia : "" ),
                                        SedeCompetencia = new Sede() 
                                        { 
                                            SedeID = Int16.Parse (S != null ? S.SedeCompetenciaID.ToString() : "0"),                                             
                                            Nombre = (Sed != null && Sed.Nombre != null ? Sed.Nombre  :"")
                                        },
                                    },
                                    UsuarioCaptura = IE.UsuarioCaptura,
                                    FechaCaptura = IE.FechaCaptura,
                                    UsuarioModifico = IE.UsuarioModifico,
                                    FechaModifico = IE.FechaModifico,
                                    Activo = IE.Activo,                                                                        

                                };


            if (Incompetencia.Any())
            {
                var LstIncom = await Incompetencia.ToListAsync();
                if (LstIncom.Any())
                { 
                    Incomp = LstIncom[0];
                }
            }

            return Incomp;
        }

        // GET: api/IncompetenciaEnviada/5
        [HttpGet("{id}")]
        public async Task<ActionResult<IncompetenciaEnviada>> GetIncompetenciaEnviada(Int64 id)
        {
            var incompetenciaEnviada = await _context.IncompetenciaEnviada.FindAsync(id);

            if (incompetenciaEnviada == null)
            {
                return NotFound();
            }

            return incompetenciaEnviada;
        }

        [HttpGet]
        [Route("GetIncompetenciaEnviadaPorUsu/{nomusuario}")]
        public async Task<ActionResult<List<IncompetenciaEnviada>>> GetConciliadorPorUsu(string nomusuario)
        {
            var Incompetencia = from IE in _context.IncompetenciaEnviada
                                join Sol in _context.Set<Solicitud>() on IE.SolicitudID equals Sol.SolicitudID into LeftSol
                                from S in LeftSol.DefaultIfEmpty()
                                join U in _context.Set<Usuario>() on S.UsuarioModifico equals U.Usr
                                join Sed in _context.Set<Sede>() on S.SedeCompetenciaID equals Sed.SedeID
                                where IE.UsuarioModifico == nomusuario
                                select new IncompetenciaEnviada()
                                {
                                    IncompetenciaEnviadaID = IE.IncompetenciaEnviadaID,
                                    SolicitudID = IE.SolicitudID,
                                    Enviada = IE.Enviada,
                                    Solicitud = new Solicitud()
                                    {
                                        SolicitudID = IE.SolicitudID,
                                        NumeroIncompetencia = (S != null && !string.IsNullOrEmpty(S.NumeroIncompetencia) ? S.NumeroIncompetencia : ""),
                                        SedeCompetencia = new Sede()
                                        {
                                            SedeID = Int16.Parse(S != null ? S.SedeCompetenciaID.ToString() : "0"),
                                            Nombre = (Sed != null && Sed.Nombre != null ? Sed.Nombre : "")
                                        },
                                    },
                                    UsuarioCaptura = IE.UsuarioCaptura,
                                    FechaCaptura = IE.FechaCaptura,
                                    UsuarioModifico = IE.UsuarioModifico,
                                    FechaModifico = IE.FechaModifico,
                                    Activo = IE.Activo,

                                };


            List<IncompetenciaEnviada> lstIncomp = new List<IncompetenciaEnviada>();
            
            lstIncomp = await Incompetencia.ToListAsync();
              

            return lstIncomp;
        }

        // PUT: api/Conciliador/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutIncompetenciaEnviada(short? id, IncompetenciaEnviada Incomp)
        {
            if (id != Incomp.IncompetenciaEnviadaID)
            {
                return BadRequest();
            }

            _context.Entry(Incomp).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!IncompetenciaEnviadaExists(id))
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
        public async Task<ActionResult<Conciliador>> PostIncompetenciaEnviada(IncompetenciaEnviada Incomp)
        {
            _context.IncompetenciaEnviada.Add(Incomp);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetIncompetenciaEnviada", new { id = Incomp.IncompetenciaEnviadaID }, Incomp);

        }

        // DELETE: api/IncompetenciaEnviada/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIncompetenciaEnviada(Int64? id)
        {
            var Incomp = await _context.IncompetenciaEnviada.FindAsync(id);
            if (Incomp == null)
            {
                return NotFound();
            }

            _context.IncompetenciaEnviada.Remove(Incomp);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool IncompetenciaEnviadaExists(short? id)
        {
            return _context.IncompetenciaEnviada.Any(e => e.IncompetenciaEnviadaID == id);
        }


       

    }
}
