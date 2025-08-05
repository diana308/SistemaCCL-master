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
    public class PrecapturaSolicitanteController : ControllerBase
    {
        private readonly CCLContext _context;

        public PrecapturaSolicitanteController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/PrecapturaSolicitante
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrecapturaSolicitante>>> GetPrecapturaSolicitante()
        {
            //Int64 ResultID = 0; // new Guid();
            //List<PrecapturaSolicitante> items = await _context.PrecapturaSolicitante.FromSqlRaw("EXECUTE [dbo].[uspPrecapturaSolicitante] {0},{1}  ", (Int16)DBAction.SELECT, ResultID).ToListAsync();

            //return items;
            return await _context.PrecapturaSolicitante.ToListAsync();

        }

        // GET: api/PrecapturaSolicitante/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PrecapturaSolicitante>> GetPrecapturaSolicitante(Guid id)
        {
            var precapturaSolicitante = await _context.PrecapturaSolicitante.FindAsync(id);

            if (precapturaSolicitante == null)
            {
                return NotFound();
            }

            return precapturaSolicitante;
        }

        // PUT: api/PrecapturaSolicitante/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPrecapturaSolicitante(Guid id, PrecapturaSolicitante precapturaSolicitante)
        {
            if (id != precapturaSolicitante.PrecapturaSolicitanteID)
            {
                return BadRequest();
            }

            _context.Entry(precapturaSolicitante).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrecapturaSolicitanteExists(id))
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

        // POST: api/PrecapturaSolicitante
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PrecapturaSolicitante>> PostPrecapturaSolicitante(PrecapturaSolicitante precapturaSolicitante)
        {
            _context.PrecapturaSolicitante.Add(precapturaSolicitante);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPrecapturaSolicitante", new { id = precapturaSolicitante.PrecapturaSolicitanteID }, precapturaSolicitante);
        }

        // DELETE: api/PrecapturaSolicitante/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePrecapturaSolicitante(Guid id)
        {
            var precapturaSolicitante = await _context.PrecapturaSolicitante.FindAsync(id);
            if (precapturaSolicitante == null)
            {
                return NotFound();
            }

            precapturaSolicitante.Activo = 0;
            _context.Entry(precapturaSolicitante).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrecapturaSolicitanteExists(id))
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

        private bool PrecapturaSolicitanteExists(Guid id)
        {
            return _context.PrecapturaSolicitante.Any(e => e.PrecapturaSolicitanteID == id);
        }

    }
}
