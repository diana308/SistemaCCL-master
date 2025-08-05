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
    public class RegimenJuridicoController : ControllerBase
    {
        private readonly CCLContext _context;

        public RegimenJuridicoController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/RegimenJuridico
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RegimenJuridico>>> GetRegimenJuridico()
        {
            return await _context.RegimenJuridico.ToListAsync();
        }

        // GET: api/RegimenJuridico/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RegimenJuridico>> GetRegimenJuridico(int id)
        {
            var regimenJuridico = await _context.RegimenJuridico.FindAsync(id);

            if (regimenJuridico == null)
            {
                return NotFound();
            }

            return regimenJuridico;
        }

        // PUT: api/RegimenJuridico/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRegimenJuridico(int id, RegimenJuridico regimenJuridico)
        {
            if (id != regimenJuridico.RegimenJuridicoID)
            {
                return BadRequest();
            }

            _context.Entry(regimenJuridico).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RegimenJuridicoExists(id))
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

        // POST: api/Rol
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<RegimenJuridico>> PostRegimenJuridico(RegimenJuridico regimenJuridico)
        {
            _context.RegimenJuridico.Add(regimenJuridico);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRegimenJuridico", new { id = regimenJuridico.RegimenJuridicoID }, regimenJuridico);
        }

        // DELETE: api/Rol/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRegimenJuridico(int id)
        {
            var regimenJuridico = await _context.RegimenJuridico.FindAsync(id);
            if (regimenJuridico == null)
            {
                return NotFound();
            }

            _context.RegimenJuridico.Remove(regimenJuridico);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool RegimenJuridicoExists(int id)
        {
            return _context.RegimenJuridico.Any(e => e.RegimenJuridicoID == id);
        }
    }
}
