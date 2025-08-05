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
    public class OcupacionController : ControllerBase
    {
        private readonly CCLContext _context;

        public OcupacionController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Ocupacion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ocupacion>>> GetOcupacion()
        {
            return await _context.Ocupacion.ToListAsync();
        }

        // GET: api/Ocupacion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Ocupacion>> GetOcupacion(short? id)
        {
            var ocupacion = await _context.Ocupacion.FindAsync(id);

            if (ocupacion == null)
            {
                return NotFound();
            }

            return ocupacion;
        }

        // PUT: api/Ocupacion/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOcupacion(short? id, Ocupacion ocupacion)
        {
            if (id != ocupacion.OcupacionID)
            {
                return BadRequest();
            }

            _context.Entry(ocupacion).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OcupacionExists(id))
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

        // POST: api/Ocupacion
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Ocupacion>> PostOcupacion(Ocupacion ocupacion)
        {
            _context.Ocupacion.Add(ocupacion);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOcupacion", new { id = ocupacion.OcupacionID }, ocupacion);
        }

        // DELETE: api/Ocupacion/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOcupacion(short? id)
        {
            var ocupacion = await _context.Ocupacion.FindAsync(id);
            if (ocupacion == null)
            {
                return NotFound();
            }

            _context.Ocupacion.Remove(ocupacion);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OcupacionExists(short? id)
        {
            return _context.Ocupacion.Any(e => e.OcupacionID == id);
        }
    }
}
