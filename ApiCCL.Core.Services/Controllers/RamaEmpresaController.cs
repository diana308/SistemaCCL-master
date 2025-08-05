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
    public class RamaEmpresaController : ControllerBase
    {
        private readonly CCLContext _context;

        public RamaEmpresaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/RamaEmpresa
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RamaEmpresa>>> GetRamaEmpresa()
        {
            return await _context.RamaEmpresa.ToListAsync();
        }

        // GET: api/RamaEmpresa/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RamaEmpresa>> GetRamaEmpresa(Int16 id)
        {
            var rama = await _context.RamaEmpresa.FindAsync(id);

            if (rama == null)
            {
                return NotFound();
            }

            return rama;
        }

        // PUT: api/RamaEmpresa/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRamaEmpresa(Int16 id, RamaEmpresa rama)
        {
            if (id != rama.RamaEmpresaID)
            {
                return BadRequest();
            }

            _context.Entry(rama).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RamaExists(id))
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

        // POST: api/RamaEmpresa
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<RamaEmpresa>> PostRamaEmpresa(RamaEmpresa rama)
        {
            _context.RamaEmpresa.Add(rama);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRamaEmpresa", new { id = rama.RamaEmpresaID }, rama);
        }

        // DELETE: api/RamaEmpresa/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRamaEmpresa(Int16 id)
        {
            var rama = await _context.RamaEmpresa.FindAsync(id);
            if (rama == null)
            {
                return NotFound();
            }

            _context.RamaEmpresa.Remove(rama);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool RamaExists(Int16 id)
        {
            return _context.RamaEmpresa.Any(e => e.RamaEmpresaID == id);
        }
    }
}
