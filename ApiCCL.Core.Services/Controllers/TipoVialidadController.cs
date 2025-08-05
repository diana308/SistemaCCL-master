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
    public class TipoVialidadController : ControllerBase
    {
        private readonly CCLContext _context;

        public TipoVialidadController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/TipoVialidad
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoVialidad>>> GetTipoVialidad()
        {
            return await _context.TipoVialidad.ToListAsync();
        }

        // GET: api/TipoVialidad/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoVialidad>> GetTipoVialidad(int id)
        {
            var tipoVialidad = await _context.TipoVialidad.FindAsync(id);

            if (tipoVialidad == null)
            {
                return NotFound();
            }

            return tipoVialidad;
        }

        // PUT: api/TipoVialidad/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoVialidad(int id, TipoVialidad tipoVialidad)
        {
            if (id != tipoVialidad.TipoVialidadID)
            {
                return BadRequest();
            }

            _context.Entry(tipoVialidad).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoVialidadExists(id))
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

        // POST: api/TipoVialidad
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TipoVialidad>> PostTipoVialidad(TipoVialidad tipoVialidad)
        {
            _context.TipoVialidad.Add(tipoVialidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTipoVialidad", new { id = tipoVialidad.TipoVialidadID }, tipoVialidad);
        }

        // DELETE: api/TipoVialidad/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTipoVialidad(int id)
        {
            var tipoVialidad = await _context.TipoVialidad.FindAsync(id);
            if (tipoVialidad == null)
            {
                return NotFound();
            }

            _context.TipoVialidad.Remove(tipoVialidad);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TipoVialidadExists(int id)
        {
            return _context.TipoVialidad.Any(e => e.TipoVialidadID == id);
        }
    }
}
