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
    public class EstatusAudienciaController : ControllerBase
    {
        private readonly CCLContext _context;

        public EstatusAudienciaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/EstatusAudiencia
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EstatusAudiencia>>> GetEstatusAudiencia()
        {
            return await _context.EstatusAudiencia.ToListAsync();
        }

        // GET: api/EstatusAudiencia/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EstatusAudiencia>> GetEstatusAudiencia(short id)
        {
            var estatusAudiencia = await _context.EstatusAudiencia.FindAsync(id);

            if (estatusAudiencia == null)
            {
                return NotFound();
            }

            return estatusAudiencia;
        }

        // PUT: api/EstatusAudiencia/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEstatusAudiencia(short id, EstatusAudiencia estatusAudiencia)
        {
            if (id != estatusAudiencia.EstatusAudienciaID)
            {
                return BadRequest();
            }

            _context.Entry(estatusAudiencia).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EstatusAudienciaExists(id))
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

        // POST: api/EstatusAudiencia
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<EstatusAudiencia>> PostEstatusAudiencia(EstatusAudiencia estatusAudiencia)
        {
            _context.EstatusAudiencia.Add(estatusAudiencia);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEstatusAudiencia", new { id = estatusAudiencia.EstatusAudienciaID }, estatusAudiencia);
        }

        // DELETE: api/EstatusAudiencia/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEstatusAudiencia(short id)
        {
            var estatusAudiencia = await _context.EstatusAudiencia.FindAsync(id);
            if (estatusAudiencia == null)
            {
                return NotFound();
            }

            _context.EstatusAudiencia.Remove(estatusAudiencia);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EstatusAudienciaExists(short id)
        {
            return _context.EstatusAudiencia.Any(e => e.EstatusAudienciaID == id);
        }
    }
}
