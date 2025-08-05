using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiCCL.Core.Services.Data;
using CCL.Core.BusinessEntities;

namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BitacoraAudienciaController : ControllerBase
    {
        private readonly CCLContext _context;

        public BitacoraAudienciaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/BitacoraAudiencia
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BitacoraAudiencia>>> GetBitacoraAudiencia()
        {
            return await _context.BitacoraAudiencia.ToListAsync();
        }

        // GET: api/BitacoraAudiencia/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BitacoraAudiencia>> GetBitacoraAudiencia(long id)
        {
            var bitacoraAudiencia = await _context.BitacoraAudiencia.FindAsync(id);

            if (bitacoraAudiencia == null)
            {
                return NotFound();
            }

            return bitacoraAudiencia;
        }

        // PUT: api/BitacoraAudiencia/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBitacoraAudiencia(long id, BitacoraAudiencia bitacoraAudiencia)
        {
            if (id != bitacoraAudiencia.BitacoraAudienciaID)
            {
                return BadRequest();
            }

            _context.Entry(bitacoraAudiencia).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BitacoraAudienciaExists(id))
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

        // POST: api/BitacoraAudiencia
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<BitacoraAudiencia>> PostBitacoraAudiencia(BitacoraAudiencia bitacoraAudiencia)
        {
            _context.BitacoraAudiencia.Add(bitacoraAudiencia);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBitacoraAudiencia", new { id = bitacoraAudiencia.BitacoraAudienciaID }, bitacoraAudiencia);
        }

        // DELETE: api/BitacoraAudiencia/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBitacoraAudiencia(long id)
        {
            var bitacoraAudiencia = await _context.BitacoraAudiencia.FindAsync(id);
            if (bitacoraAudiencia == null)
            {
                return NotFound();
            }

            _context.BitacoraAudiencia.Remove(bitacoraAudiencia);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BitacoraAudienciaExists(long id)
        {
            return _context.BitacoraAudiencia.Any(e => e.BitacoraAudienciaID == id);
        }
    }
}
