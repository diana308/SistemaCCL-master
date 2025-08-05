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
    public class MotivoAsesoriaController : ControllerBase
    {
        private readonly CCLContext _context;

        public MotivoAsesoriaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/MotivoAsesoria
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MotivoAsesoria>>> GetMotivoAsesoria()
        {
            return await _context.MotivoAsesoria.ToListAsync();
        }

        // GET: api/MotivoAsesoria/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MotivoAsesoria>> GetMotivoAsesoria(short id)
        {
            var motivoAsesoria = await _context.MotivoAsesoria.FindAsync(id);

            if (motivoAsesoria == null)
            {
                return NotFound();
            }

            return motivoAsesoria;
        }

        // PUT: api/MotivoAsesoria/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMotivoAsesoria(short id, MotivoAsesoria motivoAsesoria)
        {
            if (id != motivoAsesoria.MotivoAsesoriaID)
            {
                return BadRequest();
            }

            _context.Entry(motivoAsesoria).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MotivoAsesoriaExists(id))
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

        // POST: api/MotivoAsesoria
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<MotivoAsesoria>> PostMotivoAsesoria(MotivoAsesoria motivoAsesoria)
        {
            _context.MotivoAsesoria.Add(motivoAsesoria);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMotivoAsesoria", new { id = motivoAsesoria.MotivoAsesoriaID }, motivoAsesoria);
        }

        // DELETE: api/MotivoAsesoria/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMotivoAsesoria(short id)
        {
            var motivoAsesoria = await _context.MotivoAsesoria.FindAsync(id);
            if (motivoAsesoria == null)
            {
                return NotFound();
            }

            _context.MotivoAsesoria.Remove(motivoAsesoria);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MotivoAsesoriaExists(short id)
        {
            return _context.MotivoAsesoria.Any(e => e.MotivoAsesoriaID == id);
        }
    }
}
