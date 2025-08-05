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
    public class EntidadController : ControllerBase
    {
        private readonly CCLContext _context;

        public EntidadController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Entidad
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Entidad>>> GetEntidad()
        {
            return await _context.Entidad.ToListAsync();
        }

        // GET: api/Entidad/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Entidad>> GetEntidad(string id)
        {
            var entidad = await _context.Entidad.FindAsync(id);

            if (entidad == null)
            {
                return NotFound();
            }

            return entidad;
        }

        // PUT: api/Entidad/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEntidad(string id, Entidad entidad)
        {
            if (id != entidad.EntidadID)
            {
                return BadRequest();
            }

            _context.Entry(entidad).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EntidadExists(id))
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

        // POST: api/Entidad
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Entidad>> PostEntidad(Entidad entidad)
        {
            _context.Entidad.Add(entidad);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (EntidadExists(entidad.EntidadID))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetEntidad", new { id = entidad.EntidadID }, entidad);
        }

        // DELETE: api/Entidad/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEntidad(string id)
        {
            var entidad = await _context.Entidad.FindAsync(id);
            if (entidad == null)
            {
                return NotFound();
            }

            _context.Entidad.Remove(entidad);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EntidadExists(string id)
        {
            return _context.Entidad.Any(e => e.EntidadID == id);
        }
    }
}
