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
    public class RatificacionEnLineaController : ControllerBase
    {
        private readonly CCLContext _context;

        public RatificacionEnLineaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/RatificacionEnLinea
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RatificacionEnLinea>>> GetSolicitudEnLinea()
        {
            return await _context.RatificacionEnLinea.ToListAsync();
        }

        // GET: api/RatificacionEnLinea/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RatificacionEnLinea>> GetRatificacionEnLinea(Int64 id)
        {
            var ratificacionEnLinea = await _context.RatificacionEnLinea.FindAsync(id);

            if (ratificacionEnLinea == null)
            {
                return NotFound();
            }

            return ratificacionEnLinea;
        }

        // GET: api/RatificacionEnLinea/5
        [HttpGet]
        [Route("GetByPrecapturaRatID/{PrecapturaRatificacionID}")]
        public async Task<ActionResult<RatificacionEnLinea>> GetByPrecapturaRatID(string PrecapturaRatificacionID)
        {
            Guid PreRatificacionID = new Guid("00000000-0000-0000-0000-000000000000");
            string NumExp = PrecapturaRatificacionID.Replace('_', '/');
            try
            {
                PreRatificacionID = Guid.Parse(PrecapturaRatificacionID);
            }
            catch { }

            var ratificacionEnLinea = from RL in _context.RatificacionEnLinea
                                      join R in _context.Set<Ratificacion>() on RL.RatificacionID equals R.RatificacionID
                                      where (RL.PrecapturaRatificacionID == PreRatificacionID || R.NumeroExpediente == NumExp) && RL.Activo == 1
                                      select new RatificacionEnLinea()
                                      {
                                          PrecapturaRatificacionID = RL.PrecapturaRatificacionID,
                                          Activo = RL.Activo,
                                          RatificacionEnLineaID = RL.RatificacionEnLineaID,
                                          RatificacionID = RL.RatificacionID,
                                          FechaCaptura = RL.FechaCaptura,
                                          FechaModifico = RL.FechaModifico,
                                          UsuarioCaptura = RL.UsuarioCaptura,
                                          UsuarioModifico = RL.UsuarioModifico,
                                          Ratificacion = new Ratificacion() { NumeroExpediente = R.NumeroExpediente }

                                      };

            RatificacionEnLinea rl = new RatificacionEnLinea();
            if (ratificacionEnLinea.Any())
            {
                var r = await ratificacionEnLinea.ToListAsync();
                rl = ratificacionEnLinea.FirstOrDefault();

            }

            return rl;
        }


        // PUT: api/RatificacionEnLinea/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRatificacionEnLinea(Int64 id, RatificacionEnLinea ratificacionEnLinea)
        {
            if (id != ratificacionEnLinea.RatificacionEnLineaID)
            {
                return BadRequest();
            }

            _context.Entry(ratificacionEnLinea).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RatificacionEnLineaExists(id))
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

        // POST: api/RatificacionEnLinea
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<RatificacionEnLinea>> PostRatificacionEnLinea(RatificacionEnLinea ratificacionEnLinea)
        {
            _context.RatificacionEnLinea.Add(ratificacionEnLinea);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRatificacionEnLinea", new { id = ratificacionEnLinea.RatificacionEnLineaID }, ratificacionEnLinea);
        }


        private bool RatificacionEnLineaExists(Int64 id)
        {
            return _context.RatificacionEnLinea.Any(e => e.RatificacionEnLineaID == id);
        }
    }
}
