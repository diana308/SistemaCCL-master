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
    public class ExcepcionController : ControllerBase
    {
        private readonly CCLContext _context;

        public ExcepcionController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Excepcion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Excepcion>>> GetExcepcion()
        //{
        //    return await _context.Excepcion.ToListAsync();
        //}
        {
            var lst = from E in _context.Excepcion
                      where E.Activo == 1
                      select new Excepcion()
                      {
                           ExcepcionID = E.ExcepcionID,
                          Nombre = E.Nombre,
                          Activo = E.Activo,
                          UsuarioCaptura = E.UsuarioCaptura,
                          FechaCaptura = E.FechaCaptura,
                          UsuarioModifico = E.UsuarioModifico,
                          FechaModifico = E.FechaModifico,
                      };
            var lstE = await lst.ToListAsync();

            if (lstE == null)
            {
                return NotFound();
            }
            return lstE;
        }

        // GET: api/Excepcion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Excepcion>> GetExcepcion(Int16 id)
        {
            var excepcion = await _context.Excepcion.FindAsync(id);

            if (excepcion == null)
            {
                return NotFound();
            }

            return excepcion;
        }

        // PUT: api/Excepcion/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutExcepcion(Int16 id, Excepcion excepcion)
        {
            if (id != excepcion.ExcepcionID)
            {
                return BadRequest();
            }

            _context.Entry(excepcion).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ExcepcionExists(id))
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

        // POST: api/Excepcion
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Excepcion>> PostExcepcion(Excepcion excepcion)
        {
            _context.Excepcion.Add(excepcion);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetExcepcion", new { id = excepcion.ExcepcionID }, excepcion);
        }

        // DELETE: api/Excepcion/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExcepcion(Int16 id)
        {
            var excepcion = await _context.Excepcion.FindAsync(id);
            if (excepcion == null)
            {
                return NotFound();
            }

            _context.Excepcion.Remove(excepcion);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ExcepcionExists(Int16 id)
        {
            return _context.Excepcion.Any(e => e.ExcepcionID == id);
        }
    }
}
