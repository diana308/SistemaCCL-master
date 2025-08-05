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
    public class PrecapturaEmpresaDomicilioController : ControllerBase
    {
        private readonly CCLContext _context;

        public PrecapturaEmpresaDomicilioController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/PrecapturaEmpresaDomicilio
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrecapturaEmpresaDomicilio>>> GetPrecapturaEmpresaDomicilio()
        {
            //Int64 ResultID = 0; // new Guid();
            //List<PrecapturaEmpresaDomicilio> items = await _context.PrecapturaEmpresaDomicilio.FromSqlRaw("EXECUTE [dbo].[uspPrecapturaEmpresaDomicilio] {0},{1}  ", (Int16)DBAction.SELECT, ResultID).ToListAsync();

            //return items;
            return await _context.PrecapturaEmpresaDomicilio.ToListAsync();

        }

        // GET: api/PrecapturaEmpresaDomicilio/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PrecapturaEmpresaDomicilio>> GetPrecapturaEmpresaDomicilio(Guid id)
        {
            var pContraparte = await _context.PrecapturaEmpresaDomicilio.FindAsync(id);

            if (pContraparte == null)
            {
                return NotFound();
            }

            return pContraparte;
        }

        // PUT: api/PrecapturaEmpresaDomicilio/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPrecapturaEmpresaDomicilio(Guid id, PrecapturaEmpresaDomicilio precapturaEmpresaDomicilio)
        {
            if (id != precapturaEmpresaDomicilio.PrecapturaEmpresaID)
            {
                return BadRequest();
            }

            _context.Entry(precapturaEmpresaDomicilio).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrecapturaEmpresaDomicilioExists(id))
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

        // POST: api/PrecapturaEmpresaDomicilio
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PrecapturaEmpresaDomicilio>> PostPrecapturaEmpresaDomicilio(PrecapturaEmpresaDomicilio precapturaEmpresaDomicilio)
        {
            _context.PrecapturaEmpresaDomicilio.Add(precapturaEmpresaDomicilio);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPrecapturaEmpresaDomicilio", new { id = precapturaEmpresaDomicilio.PrecapturaEmpresaID }, precapturaEmpresaDomicilio);
        }

        // DELETE: api/PrecapturaEmpresaDomicilio/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePrecapturaEmpresaDomicilio(Guid id)
        {
            var precapturaEmpresaDomicilio = await _context.PrecapturaEmpresaDomicilio.FindAsync(id);
            if (precapturaEmpresaDomicilio == null)
            {
                return NotFound();
            }

            precapturaEmpresaDomicilio.Activo = 0;
            _context.Entry(precapturaEmpresaDomicilio).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrecapturaEmpresaDomicilioExists(id))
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

        private bool PrecapturaEmpresaDomicilioExists(Guid id)
        {
            return _context.PrecapturaEmpresaDomicilio.Any(e => e.PrecapturaEmpresaID == id);
        }

    }
}
