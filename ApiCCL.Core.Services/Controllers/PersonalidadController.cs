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
    public class PersonalidadController : ControllerBase
    {
        private readonly CCLContext _context;

        public PersonalidadController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Personalidad
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Personalidad>>> GetPersonalidad()
        {
            return await _context.Personalidad.ToListAsync();
        }

        // GET: api/Personalidad/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Personalidad>> GetPersonalidad(short id)
        {
            var personalidad = await _context.Personalidad.FindAsync(id);

            if (personalidad == null)
            {
                return NotFound();
            }

            return personalidad;
        }

        // PUT: api/Personalidad/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPersonalidad(short id, Personalidad personalidad)
        {
            if (id != personalidad.PersonalidadID)
            {
                return BadRequest();
            }

            _context.Entry(personalidad).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PersonalidadExists(id))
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

        // POST: api/Personalidad
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Personalidad>> PostPersonalidad(Personalidad personalidad)
        {
            _context.Personalidad.Add(personalidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPersonalidad", new { id = personalidad.PersonalidadID }, personalidad);
        }

        // DELETE: api/Personalidad/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePersonalidad(short id)
        {
            var personalidad = await _context.Personalidad.FindAsync(id);
            if (personalidad == null)
            {
                return NotFound();
            }

            _context.Personalidad.Remove(personalidad);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PersonalidadExists(short id)
        {
            return _context.Personalidad.Any(e => e.PersonalidadID == id);
        }
    }
}
