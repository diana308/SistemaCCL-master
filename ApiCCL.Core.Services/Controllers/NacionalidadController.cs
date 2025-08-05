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
    public class NacionalidadController : ControllerBase
    {
        private readonly CCLContext _context;

        public NacionalidadController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Nacionalidad
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Nacionalidad>>> GetNacionalidad()
        {
            return await _context.Nacionalidad.ToListAsync();
        }

       
        // GET: api/Nacionalidad/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Nacionalidad>> GetNacionalidad(Int16? id)
        {
            var nacionalidad = await _context.Nacionalidad.FindAsync(id);

            if (nacionalidad == null)
            {
                return NotFound();
            }

            return nacionalidad;
        }

        // PUT: api/Nacionalidad/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutNacionalidad(Int16? id, Nacionalidad nacionalidad)
        {
            if (id != nacionalidad.NacionalidadID)
            {
                return BadRequest();
            }

            _context.Entry(nacionalidad).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NacionalidadExists(id))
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

        // POST: api/Nacionalidad
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Nacionalidad>> PostNacionalidad(Nacionalidad nacionalidad)
        {
            _context.Nacionalidad.Add(nacionalidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetNacionalidad", new { id = nacionalidad.NacionalidadID }, nacionalidad);
        }

        // DELETE: api/Nacionalidad/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNacionalidad(Int16? id)
        {
            var nacionalidad = await _context.Nacionalidad.FindAsync(id);
            if (nacionalidad == null)
            {
                return NotFound();
            }

            _context.Nacionalidad.Remove(nacionalidad);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool NacionalidadExists(Int16? id)
        {
            return _context.Nacionalidad.Any(e => e.NacionalidadID == id);
        }
    }
}
