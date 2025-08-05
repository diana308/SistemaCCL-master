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
    public class MunicipioController : ControllerBase
    {
        private readonly CCLContext _context;

        public MunicipioController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Municipio
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Municipio>>> GetMunicipio()
        {
            

            var muni = from M in _context.Municipio                      
                       select new Municipio()
                       {
                           MunicipioID = M.MunicipioID,
                           Activo = M.Activo,
                           Nombre = M.Nombre,
                           EntidadID = M.EntidadID,
                           UsuarioCaptura = M.UsuarioCaptura,
                           UsuarioModifico = M.UsuarioModifico,
                           FechaCaptura = M.FechaCaptura,
                           FechaModifico = M.FechaModifico,

                       };
            var Mpios = await muni.ToListAsync();

            if (muni == null)
            {
                return NotFound();
            }

            return Mpios;

        }

        

        
        [HttpGet("{id}")]
        
        public async Task<ActionResult<Municipio>> GetMunicipio (string id)
        {
            var municipio = await _context.Municipio.FindAsync(id);

            if (municipio == null)
            {
                return NotFound();
            }

            return municipio;
        }

        // GET: api/Municipio/5
        //GetMunicipioByEntidadCatVal(string EntidadID)
        [HttpGet]
        [Route("GetMunicipioByEntidad/{EntidadId}")]
        public async Task<ActionResult<IEnumerable<Municipio>>> GetMunicipioByEntidad(string EntidadId)
        {
            try
            {
                var muni = from M in _context.Municipio
                           where M.EntidadID == EntidadId
                           select new Municipio()
                           {
                               MunicipioID = M.MunicipioID,
                               Activo = M.Activo,
                               Nombre = M.Nombre,
                               EntidadID = M.EntidadID,
                               UsuarioCaptura = M.UsuarioCaptura,
                               UsuarioModifico = M.UsuarioModifico,
                               FechaCaptura = M.FechaCaptura,
                               FechaModifico = M.FechaModifico,

                           };
                var Mpios = await muni.ToListAsync();

                if (muni == null)
                {
                    return NotFound();
                }

                return Mpios;
            }
            catch(Exception ex) { return null; }
            
        }

        // PUT: api/Municipio/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMunicipio(string id, Municipio municipio)
        {
            if (id != municipio.MunicipioID)
            {
                return BadRequest();
            }

            _context.Entry(municipio).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MunicipioExists(id))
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

        // POST: api/Municipio
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Municipio>> PostMunicipio(Municipio municipio)
        {
            _context.Municipio.Add(municipio);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (MunicipioExists(municipio.MunicipioID))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetMunicipio", new { id = municipio.MunicipioID }, municipio);
        }

        // DELETE: api/Municipio/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMunicipio(string id)
        {
            var municipio = await _context.Municipio.FindAsync(id);
            if (municipio == null)
            {
                return NotFound();
            }

            _context.Municipio.Remove(municipio);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MunicipioExists(string id)
        {
            return _context.Municipio.Any(e => e.MunicipioID == id);
        }
    }
}
