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
    public class ApoyoConciliatorioController : ControllerBase
    {
        private readonly CCLContext _context;

        public ApoyoConciliatorioController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/ApoyoConciliatorio
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ApoyoConciliatorio>>> GetApoyoConciliatorio()
        {
            return await _context.ApoyoConciliatorio.ToListAsync();
        }

        // GET: api/ApoyoConciliatorio/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApoyoConciliatorio>> GetApoyoConciliatorio(long id)
        {
            var apoyoConciliatorio = await _context.ApoyoConciliatorio.FindAsync(id);

            if (apoyoConciliatorio == null)
            {
                return NotFound();
            }

            return apoyoConciliatorio;
        }

        // PUT: api/ApoyoConciliatorio/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutApoyoConciliatorio(long id, ApoyoConciliatorio apoyoConciliatorio)
        {
            if (id != apoyoConciliatorio.ApoyoConciliatorioID)
            {
                return BadRequest();
            }

            _context.Entry(apoyoConciliatorio).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ApoyoConciliatorioExists(id))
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

        // POST: api/ApoyoConciliatorio
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ApoyoConciliatorio>> PostApoyoConciliatorio(ApoyoConciliatorio apoyoConciliatorio)
        {
            _context.ApoyoConciliatorio.Add(apoyoConciliatorio);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetApoyoConciliatorio", new { id = apoyoConciliatorio.ApoyoConciliatorioID }, apoyoConciliatorio);
        }

        // DELETE: api/ApoyoConciliatorio/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteApoyoConciliatorio(long id)
        {
            var apoyoConciliatorio = await _context.ApoyoConciliatorio.FindAsync(id);
            if (apoyoConciliatorio == null)
            {
                return NotFound();
            }

            _context.ApoyoConciliatorio.Remove(apoyoConciliatorio);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ApoyoConciliatorioExists(long id)
        {
            return _context.ApoyoConciliatorio.Any(e => e.ApoyoConciliatorioID == id);
        }
    }
}
