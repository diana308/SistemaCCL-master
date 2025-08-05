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
    public class GrupoVulnerableController : ControllerBase
    {
        private readonly CCLContext _context;

        public GrupoVulnerableController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/GrupoVulnerable
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GrupoVulnerable>>> GetGrupoVulnerable()
        {
            var lst = from GV in _context.GrupoVulnerable
                      where GV.Activo == 1
                      select new GrupoVulnerable()
                      {
                          GrupoVulnerableID = GV.GrupoVulnerableID,
                          Nombre = GV.Nombre,
                          Activo = GV.Activo,
                          UsuarioCaptura = GV.UsuarioCaptura,
                          FechaCaptura = GV.FechaCaptura,
                          UsuarioModifico = GV.UsuarioModifico,
                          FechaModifico = GV.FechaModifico,
                      };
            var lstGV = await lst.ToListAsync();

            if (lstGV == null)
            {
                return NotFound();
            }
            return lstGV;
        }

        // GET: api/GrupoVulnerable/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GrupoVulnerable>> GetGrupoVulnerable(short? id)
        {
            var grupoVulnerable = await _context.GrupoVulnerable.FindAsync(id);

            if (grupoVulnerable == null)
            {
                return NotFound();
            }

            return grupoVulnerable;
        }

        // PUT: api/GrupoVulnerable/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutGrupoVulnerable(short? id, GrupoVulnerable grupoVulnerable)
        {
            if (id != grupoVulnerable.GrupoVulnerableID)
            {
                return BadRequest();
            }

            _context.Entry(grupoVulnerable).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GrupoVulnerableExists(id))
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

        // POST: api/GrupoVulnerable
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<GrupoVulnerable>> PostGrupoVulnerable(GrupoVulnerable grupoVulnerable)
        {
            _context.GrupoVulnerable.Add(grupoVulnerable);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetGrupoVulnerable", new { id = grupoVulnerable.GrupoVulnerableID }, grupoVulnerable);
        }

        // DELETE: api/GrupoVulnerable/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGrupoVulnerable(short? id)
        {
            var grupoVulnerable = await _context.GrupoVulnerable.FindAsync(id);
            if (grupoVulnerable == null)
            {
                return NotFound();
            }

            _context.GrupoVulnerable.Remove(grupoVulnerable);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool GrupoVulnerableExists(short? id)
        {
            return _context.GrupoVulnerable.Any(e => e.GrupoVulnerableID == id);
        }
    }
}
