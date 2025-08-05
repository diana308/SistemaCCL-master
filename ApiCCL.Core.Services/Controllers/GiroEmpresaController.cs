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
    public class GiroEmpresaController : ControllerBase
    {
        private readonly CCLContext _context;

        public GiroEmpresaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/GiroEmpresa
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GiroEmpresa>>> GetGiroEmpresa()
        {
            return await _context.GiroEmpresa.ToListAsync();
        }


        // GET: api/GiroEmpresa/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GiroEmpresa>> GetGiroEmpresa(int id)
        {
            var giro = await _context.GiroEmpresa.FindAsync(id);

            if (giro == null)
            {
                return NotFound();
            }

            return giro;
        }
        // GET: api/GiroEmpresa/5
        [HttpGet("ByRamaEmpresa/{RamaEmpresaID}")]
        public async Task<ActionResult<List<GiroEmpresa>>> GetGiroEmpresa(Int16 RamaEmpresaID)
        {
            var g = from G in _context.GiroEmpresa
                    where G.RamaEmpresaID == RamaEmpresaID
                    select new GiroEmpresa()
                    {
                        GiroEmpresaID = G.GiroEmpresaID,
                        Nombre = G.Nombre

                    };
            var lstG = await g.ToListAsync();

            if (g == null)
            {
                return NotFound();
            }

            return lstG;
        }

        // PUT: api/GiroEmpresa/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutGiroEmpresa(int id, GiroEmpresa giro)
        {
            if (id != giro.GiroEmpresaID)
            {
                return BadRequest();
            }

            _context.Entry(giro).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GiroExists(id))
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


        // POST: api/GiroEmpresa
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<GiroEmpresa>> PostGiroEmpresa(GiroEmpresa giro)
        {
            _context.GiroEmpresa.Add(giro);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetGiroEmpresa", new { id = giro.GiroEmpresaID }, giro);
        }

        // DELETE: api/GiroEmpresa/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGiroEmpresa(int id)
        {
            var giro = await _context.GiroEmpresa.FindAsync(id);
            if (giro == null)
            {
                return NotFound();
            }

            _context.GiroEmpresa.Remove(giro);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool GiroExists(int id)
        {
            return _context.GiroEmpresa.Any(e => e.GiroEmpresaID == id);
        }

    }
}
