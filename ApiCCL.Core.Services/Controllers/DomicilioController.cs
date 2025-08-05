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
    public class DomicilioController : ControllerBase
    {
        private readonly CCLContext _context;

        public DomicilioController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Domicilio
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Domicilios>>> GetDomicilio()
        {
            //return await _context.Domicilio.ToListAsync();
            Int64 ResultID = 0;
            List<Domicilios> items = await _context.Domicilios.FromSqlRaw("EXECUTE [dbo].[uspDomicilio] {0},{1}  ", (Int16)DBAction.SELECT, ResultID).ToListAsync();
       
            foreach (Domicilios dom in items)
            {               
                try { dom.Entidad = await _context.Entidad.FindAsync(dom.EntidadID) ; } catch { };
                try { dom.Municipio = await _context.Municipio.FindAsync(dom.MunicipioID); } catch { };
                try { dom.Localidad = await _context.Localidad.FindAsync(dom.LocalidadID); } catch { };
            }
            return items;

        }

        // GET: api/Domicilio/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Domicilio>> GetDomicilio(long id)
        {
            var domicilio = await _context.Domicilio.FindAsync(id);

            if (domicilio == null)
            {
                return NotFound();
            }

            return domicilio;
        }


        [HttpGet]
        [Route("GetDomicilioByIDCP/{domicilioID}/{cp}")]
        public async Task<ActionResult<Domicilio>> GetDomicilioByIDCP(Int64 domicilioID, string cp)
        {
            Int64 ResultID = 0;
            Domicilio Dom = new Domicilio();
            List<Domicilio> items = await _context.Domicilio.FromSqlRaw("EXECUTE [dbo].[uspDomicilio] {0},{1},{2},{3},{4},{5},{6},{7},{8} ", (Int16)DBAction.BUSCAR, ResultID, domicilioID,
                                  null,null,null,null,null,cp).ToListAsync();
            
            if (items != null && items.Count > 0)
            {

                foreach (Domicilio d in items)
                {               
                    try { d.Entidad = await _context.Entidad.FindAsync(d.EntidadID); } catch { };
                    try { d.Municipio = await _context.Municipio.FindAsync(d.MunicipioID); } catch { };
                    try { d.Localidad = await _context.Localidad.FindAsync(d.LocalidadID); } catch { };
                    try { d.CPVal = await _context.CP.FindAsync(d.CP); } catch { };
                }

                Dom = items.ElementAt(0);
            }
            
            return Dom;
        }


        // PUT: api/Domicilio/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDomicilio(long id, Domicilio domicilio)
        {
            if (id != domicilio.DomicilioID)
            {
                return BadRequest();
            }

            _context.Entry(domicilio).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DomicilioExists(id))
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

        // POST: api/Domicilio
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Domicilio>> PostDomicilio(Domicilio domicilio)
        {
            _context.Domicilio.Add(domicilio);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDomicilio", new { id = domicilio.DomicilioID }, domicilio);
        }

        // DELETE: api/Domicilio/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDomicilio(long id)
        {
            var domicilio = await _context.Domicilio.FindAsync(id);
            if (domicilio == null)
            {
                return NotFound();
            }

            _context.Domicilio.Remove(domicilio);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DomicilioExists(long id)
        {
            return _context.Domicilio.Any(e => e.DomicilioID == id);
        }
    }
}
