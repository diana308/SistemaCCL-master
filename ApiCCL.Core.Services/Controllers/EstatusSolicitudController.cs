using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiCCL.Core.Services.Data;
using CCL.Core.BusinessEntities;

namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EstatusSolicitudController : ControllerBase
    {
        private readonly CCLContext _context;

        public EstatusSolicitudController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/EstatusSolicitud
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EstatusSolicitud>>> GetEstatusSolicitud()
        {
            return await _context.EstatusSolicitud.ToListAsync();
        }

        // GET: api/EstatusSolicitud/5
        [HttpGet("{id}")]
        //[AllowAnonymous]
       
        public async Task<ActionResult<EstatusSolicitud>> GetEstatusSolicitud(short id)
        {
            var estatusSolicitud = await _context.EstatusSolicitud.FindAsync(id);

            if (estatusSolicitud == null)
            {
                return NotFound();
            }

            return estatusSolicitud;
        }

        // PUT: api/EstatusSolicitud/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEstatusSolicitud(short id, EstatusSolicitud estatusSolicitud)
        {
            if (id != estatusSolicitud.EstatusSolicitudID)
            {
                return BadRequest();
            }

            _context.Entry(estatusSolicitud).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EstatusSolicitudExists(id))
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

        // POST: api/EstatusSolicitud
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<EstatusSolicitud>> PostEstatusSolicitud(EstatusSolicitud estatusSolicitud)
        {
            _context.EstatusSolicitud.Add(estatusSolicitud);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEstatusSolicitud", new { id = estatusSolicitud.EstatusSolicitudID }, estatusSolicitud);
        }

        // DELETE: api/EstatusSolicitud/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEstatusSolicitud(short id)
        {
            var estatusSolicitud = await _context.EstatusSolicitud.FindAsync(id);
            if (estatusSolicitud == null)
            {
                return NotFound();
            }

            _context.EstatusSolicitud.Remove(estatusSolicitud);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EstatusSolicitudExists(short id)
        {
            return _context.EstatusSolicitud.Any(e => e.EstatusSolicitudID == id);
        }
    }
}
