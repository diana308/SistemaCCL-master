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
    public class TipoSujetoController : ControllerBase
    {
        private readonly CCLContext _context;

        public TipoSujetoController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/TipoSujeto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoSujeto>>> GetTipoSujeto()
        {
            return await _context.TipoSujeto.ToListAsync();
        }

        // GET: api/TipoSujeto/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoSujeto>> GetTipoSujeto(short id)
        {
            var tipoSujeto = await _context.TipoSujeto.FindAsync(id);

            if (tipoSujeto == null)
            {
                return NotFound();
            }

            return tipoSujeto;
        }

        // PUT: api/TipoSujeto/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoSujeto(short id, TipoSujeto tipoSujeto)
        {
            if (id != tipoSujeto.TipoSujetoID)
            {
                return BadRequest();
            }

            _context.Entry(tipoSujeto).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoSujetoExists(id))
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

        // POST: api/TipoSujeto
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TipoSujeto>> PostTipoSujeto(TipoSujeto tipoSujeto)
        {
            _context.TipoSujeto.Add(tipoSujeto);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTipoSujeto", new { id = tipoSujeto.TipoSujetoID }, tipoSujeto);
        }

        // DELETE: api/TipoSujeto/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTipoSujeto(short id)
        {
            var tipoSujeto = await _context.TipoSujeto.FindAsync(id);
            if (tipoSujeto == null)
            {
                return NotFound();
            }

            _context.TipoSujeto.Remove(tipoSujeto);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TipoSujetoExists(short id)
        {
            return _context.TipoSujeto.Any(e => e.TipoSujetoID == id);
        }
    }
}
