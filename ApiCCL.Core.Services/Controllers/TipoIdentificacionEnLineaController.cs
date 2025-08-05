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
    public class TipoIdentificacionEnLineaController : ControllerBase
    {
        private readonly CCLContext _context;

        public TipoIdentificacionEnLineaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/TipoIdentificacion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoIdentificacionEnLinea>>> GetTipoIdentificacionEnLinea()
        {
            return await _context.TipoIdentificacionEnLinea.ToListAsync();
        }

        // GET: api/TipoIdentificacion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoIdentificacionEnLinea>> GetTipoIdentificacionEnLinea(int? id)
        {
            var tipoIdentificacionEnLinea = await _context.TipoIdentificacionEnLinea.FindAsync(id);

            if (tipoIdentificacionEnLinea == null)
            {
                return NotFound();
            }

            return tipoIdentificacionEnLinea;
        }

        // PUT: api/TipoIdentificacion/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoIdentificacionEnLinea(int? id, TipoIdentificacionEnLinea tipoIdentificacionEnLinea)
        {
            if (id != tipoIdentificacionEnLinea.TipoIdentificacionEnLineaID)
            {
                return BadRequest();
            }

            _context.Entry(tipoIdentificacionEnLinea).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoIdentificacionEnLineaExists(id))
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

        // POST: api/TipoIdentificacion
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TipoIdentificacionEnLinea>> PostTipoIdentificacionEnLinea(TipoIdentificacionEnLinea tipoIdentificacionEnLinea)
        {
            _context.TipoIdentificacionEnLinea.Add(tipoIdentificacionEnLinea);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTipoIdentificacionEnLinea", new { id = tipoIdentificacionEnLinea.TipoIdentificacionEnLineaID }, tipoIdentificacionEnLinea);
        }

        // DELETE: api/TipoIdentificacion/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTipoIdentificacionEnLinea(int? id)
        {
            var tipoIdentificacionEnLinea = await _context.TipoIdentificacionEnLinea.FindAsync(id);
            if (tipoIdentificacionEnLinea == null)
            {
                return NotFound();
            }

            _context.TipoIdentificacionEnLinea.Remove(tipoIdentificacionEnLinea);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TipoIdentificacionEnLineaExists(int? id)
        {
            return _context.TipoIdentificacionEnLinea.Any(e => e.TipoIdentificacionEnLineaID == id);
        }
    }
}
