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
    public class PrecapturaPersonaDomicilioController : ControllerBase
    {
        private readonly CCLContext _context;

        public PrecapturaPersonaDomicilioController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/PrecapturaPersonaDomicilio
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrecapturaPersonaDomicilio>>> GetPrecapturaPersonaDomicilio()
        {
            //Int64 ResultID = 0; // new Guid();
            //List<PrecapturaPersonaDomicilio> items = await _context.PrecapturaPersonaDomicilio.FromSqlRaw("EXECUTE [dbo].[uspPrecapturaPersonaDomicilio] {0},{1}  ", (Int16)DBAction.SELECT, ResultID).ToListAsync();

            //return items;
            return await _context.PrecapturaPersonaDomicilio.ToListAsync();

        }

        // GET: api/PrecapturaPersonaDomicilio/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PrecapturaPersonaDomicilio>> GetPrecapturaPersonaDomicilio(Guid id)
        {
            var precapturaPersonaDomicilio = await _context.PrecapturaPersonaDomicilio.FindAsync(id);

            if (precapturaPersonaDomicilio == null)
            {
                return NotFound();
            }

            return precapturaPersonaDomicilio;
        }

        // PUT: api/PrecapturaPersonaDomicilio/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPrecapturaPersonaDomicilio(Guid id, PrecapturaPersonaDomicilio precapturaPersonaDomicilio)
        {
            if (id != precapturaPersonaDomicilio.PrecapturaPersonaID)
            {
                return BadRequest();
            }

            _context.Entry(precapturaPersonaDomicilio).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrecapturaPersonaDomicilioExists(id))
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

        // POST: api/PrecapturaPersonaDomicilio
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PrecapturaPersonaDomicilio>> PostPrecapturaPersonaDomicilio(PrecapturaPersonaDomicilio precapturaPersonaDomicilio)
        {
            _context.PrecapturaPersonaDomicilio.Add(precapturaPersonaDomicilio);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPrecapturaPersonaDomicilio", new { id = precapturaPersonaDomicilio.PrecapturaPersonaID }, precapturaPersonaDomicilio);
        }

        // DELETE: api/PrecapturaPersonaDomicilio/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePrecapturaPersonaDomicilio(Guid id)
        {
            var precapturaPersonaDomicilio = await _context.PrecapturaPersonaDomicilio.FindAsync(id);
            if (precapturaPersonaDomicilio == null)
            {
                return NotFound();
            }

            precapturaPersonaDomicilio.Activo = 0;
            _context.Entry(precapturaPersonaDomicilio).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrecapturaPersonaDomicilioExists(id))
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

        private bool PrecapturaPersonaDomicilioExists(Guid id)
        {
            return _context.PrecapturaPersonaDomicilio.Any(e => e.PrecapturaPersonaID == id);
        }

    }
}
