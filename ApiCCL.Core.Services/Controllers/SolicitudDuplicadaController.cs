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
    public class SolicitudDuplicadaController : ControllerBase
    {
        private readonly CCLContext _context;

        public SolicitudDuplicadaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/SolicitudDuplicada
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SolicitudDuplicada>>> GetSolicitudDuplicada()
        {
            return await _context.SolicitudDuplicada.ToListAsync();
        }

        // GET: api/solicitudDuplicada/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SolicitudDuplicada>> GetSolicitudDuplicada(Int64 id)
        {
            var solicitudDuplicada = await _context.SolicitudDuplicada.FindAsync(id);

            if (solicitudDuplicada == null)
            {
                return NotFound();
            }

            return solicitudDuplicada;
        }

        // GET: api/solicitudDuplicada/5
        [HttpGet]
        [Route("GetBySolicitudID/{SolicitudID}")]
        public async Task<ActionResult<SolicitudDuplicada>> GetBySolicitudID(string SolicitudID)
        {
            Guid SolID = new Guid("00000000-0000-0000-0000-000000000000");
            string NumExp = SolicitudID.Replace('_', '/');
            try
            {
                SolID = Guid.Parse(SolicitudID);
            }
            catch { }

            var solicitudDuplicada = from SD in _context.SolicitudDuplicada
                                   join S in _context.Set<Solicitud>() on SD.SolicitudDupID equals S.SolicitudID
                                   where (SD.SolicitudID == SolID || S.NumeroExpediente == NumExp) && SD.Activo == 1
                                   select new SolicitudDuplicada()
                                   {
                                       SolicitudDuplicadaID = SD.SolicitudDuplicadaID,
                                       Activo = SD.Activo,
                                       SolicitudDupID = SD.SolicitudDupID,
                                       SolicitudID = SD.SolicitudID,
                                       FechaCaptura = SD.FechaCaptura,
                                       FechaModifico = SD.FechaModifico,
                                       UsuarioCaptura = SD.UsuarioCaptura,
                                       UsuarioModifico = SD.UsuarioModifico,
                                       Solicitud = new Solicitud() { NumeroExpediente = S.NumeroExpediente }

                                   };

            SolicitudDuplicada sl = new SolicitudDuplicada();
            if (solicitudDuplicada.Any())
            {
                var s = await solicitudDuplicada.ToListAsync();
                sl = solicitudDuplicada.FirstOrDefault();

            }

            return sl;
        }


        // PUT: api/SolicitudEnLinea/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSolicitudEnLinea(Int64 id, SolicitudDuplicada solicitudDuplicada)
        {
            if (id != solicitudDuplicada.SolicitudDuplicadaID)
            {
                return BadRequest();
            }

            _context.Entry(solicitudDuplicada).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SolicitudDuplicadaExists(id))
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
        public async Task<ActionResult<SolicitudDuplicada>> PostSolicitudEnLinea(SolicitudDuplicada solicitudDuplicada)
        {
            _context.SolicitudDuplicada.Add(solicitudDuplicada);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetSolicitudDuplicada", new { id = solicitudDuplicada.SolicitudDuplicadaID }, solicitudDuplicada);
        }

        // DELETE: api/SolicitudDuplicada/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSolicitudDuplicada(Int64 id)
        {
            var solicitudDuplicada = await _context.SolicitudDuplicada.FindAsync(id);
            if (solicitudDuplicada == null)
            {
                return NotFound();
            }

            _context.SolicitudDuplicada.Remove(solicitudDuplicada);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SolicitudDuplicadaExists(Int64 id)
        {
            return _context.SolicitudDuplicada.Any(e => e.SolicitudDuplicadaID == id);
        }
    }
}
