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
    public class PrecapturaContraparteController : ControllerBase
    {
        private readonly CCLContext _context;

        public PrecapturaContraparteController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/PrecapturaContraparte
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrecapturaContraparte>>> GetPrecapturaContraparte()
        {
            //Int64 ResultID = 0; // new Guid();
            //List<PrecapturaContraparte> items = await _context.PrecapturaContraparte.FromSqlRaw("EXECUTE [dbo].[uspPrecapturaContraparte] {0},{1}  ", (Int16)DBAction.SELECT, ResultID).ToListAsync();

            //return items;
           return await _context.PrecapturaContraparte.ToListAsync();

        }



        // GET: api/PrecapturaContraparte/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PrecapturaContraparte>> GetPrecapturaContraparte(Int64 id)
        {
            var precapturaContraparte = await _context.PrecapturaContraparte.FindAsync(id);

            if (precapturaContraparte == null)
            {
                return NotFound();
            }

            return precapturaContraparte;
        }

        // PUT: api/PrecapturaContraparte/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPrecapturaContraparte(Int64 id, PrecapturaContraparte precapturaContraparte)
        {
            if (id != precapturaContraparte.PrecapturaContraparteID)
            {
                return BadRequest();
            }

            _context.Entry(precapturaContraparte).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrecapturaContraparteExists(id))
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

        // POST: api/PrecapturaContraparte
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PrecapturaContraparte>> PostPrecapturaContraparte(PrecapturaContraparte precapturaContraparte)
        {
            _context.PrecapturaContraparte.Add(precapturaContraparte);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPrecapturaContraparte", new { id = precapturaContraparte.PrecapturaContraparteID }, precapturaContraparte);
        }

        // DELETE: api/PrecapturaContraparte/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePrecapturaContraparte(Int64 id)
        {
            var precapturaContraparte = await _context.PrecapturaContraparte.FindAsync(id);
            if (precapturaContraparte == null)
            {
                return NotFound();
            }

            precapturaContraparte.Activo = 0;
            _context.Entry(precapturaContraparte).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrecapturaContraparteExists(id))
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

        private bool PrecapturaContraparteExists(Int64 id)
        {
            return _context.PrecapturaContraparte.Any(e => e.PrecapturaContraparteID == id);
        }       

    }
}
