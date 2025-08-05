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
    public class SolicitudEnLineaController : ControllerBase
    {
        private readonly CCLContext _context;

        public SolicitudEnLineaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/SolicitudEnLinea
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SolicitudEnLinea>>> GetSolicitudEnLinea()
        {
            return await _context.SolicitudEnLinea.ToListAsync();
        }

        // GET: api/SolicitudEnLinea/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SolicitudEnLinea>> GetSolicitudEnLinea(Int64 id)
        {
            var solicitudEnLinea = await _context.SolicitudEnLinea.FindAsync(id);

            if (solicitudEnLinea == null)
            {
                return NotFound();
            }

            return solicitudEnLinea;
        }

        // GET: api/SolicitudEnLinea/5
        [HttpGet]
        [Route("GetByPrecapturaSolID/{PrecapturaSolicitudID}")]
        public async Task<ActionResult<SolicitudEnLinea>> GetByPrecapturaSolID(string PrecapturaSolicitudID)
        {
            Guid PreSolicitudID = new Guid("00000000-0000-0000-0000-000000000000");
            string NumExp = PrecapturaSolicitudID.Replace('_', '/');
            try
            {
                PreSolicitudID = Guid.Parse(PrecapturaSolicitudID);
            }
            catch { }

            var solicitudEnLinea = from SL in _context.SolicitudEnLinea
                                   join S in _context.Set<Solicitud>() on SL.SolicitudID equals S.SolicitudID
                                   where (SL.PrecapturaSolicitudID == PreSolicitudID || S.NumeroExpediente == NumExp) && SL.Activo == 1
                                   select new SolicitudEnLinea()
                                   {
                                       PrecapturaSolicitudID = SL.PrecapturaSolicitudID,
                                       Activo = SL.Activo,
                                       SolicitudEnLineaID = SL.SolicitudEnLineaID,
                                       SolicitudID = SL.SolicitudID,
                                       FechaCaptura = SL.FechaCaptura,
                                       FechaModifico = SL.FechaModifico,
                                       UsuarioCaptura = SL.UsuarioCaptura,
                                       UsuarioModifico = SL.UsuarioModifico,
                                       Solicitud = new Solicitud() { NumeroExpediente = S.NumeroExpediente }

                                   };

            SolicitudEnLinea sl = new SolicitudEnLinea();
            if (solicitudEnLinea.Any())
            {
                var s = await solicitudEnLinea.ToListAsync();
                sl = solicitudEnLinea.FirstOrDefault();

            }

            return sl;
        }


        // PUT: api/SolicitudEnLinea/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSolicitudEnLinea(Int64 id, SolicitudEnLinea solicitudEnLinea)
        {
            if (id != solicitudEnLinea.SolicitudEnLineaID)
            {
                return BadRequest();
            }

            _context.Entry(solicitudEnLinea).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SolicitudEnLineaExists(id))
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

        // POST: api/SolicitudEnLinea
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<SolicitudEnLinea>> PostSolicitudEnLinea(SolicitudEnLinea solicitudEnLinea)
        {
            _context.SolicitudEnLinea.Add(solicitudEnLinea);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetSolicitudEnLinea", new { id = solicitudEnLinea.SolicitudEnLineaID }, solicitudEnLinea);
        }

        // DELETE: api/SolicitudEnLinea/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSolicitudEnLinea(Int64 id)
        {
            var solicitudEnLinea = await _context.SolicitudEnLinea.FindAsync(id);
            if (solicitudEnLinea == null)
            {
                return NotFound();
            }

            _context.SolicitudEnLinea.Remove(solicitudEnLinea);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SolicitudEnLineaExists(Int64 id)
        {
            return _context.SolicitudEnLinea.Any(e => e.SolicitudEnLineaID == id);
        }
    }
}
