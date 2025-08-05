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
    public class EscolaridadController : ControllerBase
    {
        private readonly CCLContext _context;

        public EscolaridadController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Escolaridad
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Escolaridad>>> GetEscolaridad()
        {
            return await _context.Escolaridad.ToListAsync();
        }

        // GET: api/Escolaridad/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Escolaridad>> GetEscolaridad(short? id)
        {
            var escolaridad = await _context.Escolaridad.FindAsync(id);

            if (escolaridad == null)
            {
                return NotFound();
            }

            return escolaridad;
        }

        // PUT: api/Escolaridad/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEscolaridad(short? id, Escolaridad escolaridad)
        {
            if (id != escolaridad.EscolaridadID)
            {
                return BadRequest();
            }

            _context.Entry(escolaridad).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EscolaridadExists(id))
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

        // POST: api/Escolaridad
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Escolaridad>> PostEscolaridad(Escolaridad escolaridad)
        {
            _context.Escolaridad.Add(escolaridad);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEscolaridad", new { id = escolaridad.EscolaridadID }, escolaridad);
        }

        // DELETE: api/Escolaridad/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEscolaridad(short? id)
        {
            var escolaridad = await _context.Escolaridad.FindAsync(id);
            if (escolaridad == null)
            {
                return NotFound();
            }

            _context.Escolaridad.Remove(escolaridad);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EscolaridadExists(short? id)
        {
            return _context.Escolaridad.Any(e => e.EscolaridadID == id);
        }
    }
}
