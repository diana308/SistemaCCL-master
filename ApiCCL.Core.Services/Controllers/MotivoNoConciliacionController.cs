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
    public class MotivoNoConciliacionController : ControllerBase
    {
        private readonly CCLContext _context;

        public MotivoNoConciliacionController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/MotivoNoConciliacion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MotivoNoConciliacion>>> GetMotivoNoConciliacion()
        {
            return await _context.MotivoNoConciliacion.ToListAsync();
        }

        // GET: api/MotivoNoConciliacion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MotivoNoConciliacion>> GetMotivoNoConciliacion(short id)
        {
            var motivoNoConciliacion = await _context.MotivoNoConciliacion.FindAsync(id);

            if (motivoNoConciliacion == null)
            {
                return NotFound();
            }

            return motivoNoConciliacion;
        }

        // PUT: api/MotivoNoConciliacion/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMotivoNoConciliacion(short id, MotivoNoConciliacion motivoNoConciliacion)
        {
            if (id != motivoNoConciliacion.MotivoNoConciliacionID)
            {
                return BadRequest();
            }

            _context.Entry(motivoNoConciliacion).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MotivoNoConciliacionExists(id))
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

        // POST: api/MotivoNoConciliacion
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<MotivoNoConciliacion>> PostMotivoNoConciliacion(MotivoNoConciliacion motivoNoConciliacion)
        {
            _context.MotivoNoConciliacion.Add(motivoNoConciliacion);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMotivoNoConciliacion", new { id = motivoNoConciliacion.MotivoNoConciliacionID }, motivoNoConciliacion);
        }

        // DELETE: api/MotivoNoConciliacion/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMotivoNoConciliacion(short id)
        {
            var motivoNoConciliacion = await _context.MotivoNoConciliacion.FindAsync(id);
            if (motivoNoConciliacion == null)
            {
                return NotFound();
            }

            _context.MotivoNoConciliacion.Remove(motivoNoConciliacion);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MotivoNoConciliacionExists(short id)
        {
            return _context.MotivoNoConciliacion.Any(e => e.MotivoNoConciliacionID == id);
        }
    }
}
