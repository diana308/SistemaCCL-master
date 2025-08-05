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
    public class SedeMunicipioController : ControllerBase
    {
        private readonly CCLContext _context;

        public SedeMunicipioController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/SedeMunicipio
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SedeMunicipio>>> GetSedeMunicipio()
        {
            return await _context.SedeMunicipio.ToListAsync();
        }

        // GET: api/SedeMunicipio/5
        [HttpGet("{MunicipioID}")]
        public async Task<ActionResult<IEnumerable<SedeMunicipio>>> GetSedeMunicipio(string MunicipioID)
        {
            var sm = from S in _context.SedeMunicipio
                       where S.MunicipioID == MunicipioID
                       select new SedeMunicipio()
                       {
                           MunicipioID = S.MunicipioID,
                           SedeID = S.SedeID,                           

                       };
            var sedeMunicipio = await sm.ToListAsync();
            //var sedeMunicipio = await _context.SedeMunicipio.FindAsync(id);

            if (sedeMunicipio == null)
            {
                return NotFound();
            }

            return sedeMunicipio;
        }

        // PUT: api/SedeMunicipio/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSedeMunicipio(string id, SedeMunicipio sedeMunicipio)
        {
            if (id != sedeMunicipio.MunicipioID)
            {
                return BadRequest();
            }

            _context.Entry(sedeMunicipio).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SedeMunicipioExists(id))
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

        // POST: api/SedeMunicipio
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<SedeMunicipio>> PostSedeMunicipio(SedeMunicipio sedeMunicipio)
        {
            _context.SedeMunicipio.Add(sedeMunicipio);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetSedeMunicipio", new { id = sedeMunicipio.MunicipioID }, sedeMunicipio);
        }

        // DELETE: api/SedeMunicipio/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSedeMunicipio(string id)
        {
            var sedeMunicipio = await _context.SedeMunicipio.FindAsync(id);
            if (sedeMunicipio == null)
            {
                return NotFound();
            }

            _context.SedeMunicipio.Remove(sedeMunicipio);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SedeMunicipioExists(string id)
        {
            return _context.SedeMunicipio.Any(e => e.MunicipioID == id);
        }
    }
}
