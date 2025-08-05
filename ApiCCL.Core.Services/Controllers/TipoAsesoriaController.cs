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
    public class TipoAsesoriaController : ControllerBase
    {
        private readonly CCLContext _context;

        public TipoAsesoriaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/TipoAsesoria
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoAsesoria>>> GetTipoAsesoria()
        {
            return await _context.TipoAsesoria.ToListAsync();
        }

        // GET: api/TipoAsesoria/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoAsesoria>> GetTipoAsesoria(short id)
        {
            var tipoAsesoria = await _context.TipoAsesoria.FindAsync(id);

            if (tipoAsesoria == null)
            {
                return NotFound();
            }

            return tipoAsesoria;
        }

        // PUT: api/TipoAsesoria/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoAsesoria(short id, TipoAsesoria tipoAsesoria)
        {
            if (id != tipoAsesoria.TipoAsesoriaID)
            {
                return BadRequest();
            }

            _context.Entry(tipoAsesoria).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoAsesoriaExists(id))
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

        // POST: api/TipoAsesoria
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TipoAsesoria>> PostTipoAsesoria(TipoAsesoria tipoAsesoria)
        {
            _context.TipoAsesoria.Add(tipoAsesoria);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTipoAsesoria", new { id = tipoAsesoria.TipoAsesoriaID }, tipoAsesoria);
        }

        // DELETE: api/TipoAsesoria/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTipoAsesoria(short id)
        {
            var tipoAsesoria = await _context.TipoAsesoria.FindAsync(id);
            if (tipoAsesoria == null)
            {
                return NotFound();
            }

            _context.TipoAsesoria.Remove(tipoAsesoria);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TipoAsesoriaExists(short id)
        {
            return _context.TipoAsesoria.Any(e => e.TipoAsesoriaID == id);
        }
    }
}
