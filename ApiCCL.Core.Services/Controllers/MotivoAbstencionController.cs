using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiCCL.Core.Services.Data;
using CCL.Core.BusinessEntities;

namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MotivoAbstencionController : ControllerBase
    {
        private readonly CCLContext _context;

        public MotivoAbstencionController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/MotivoAbstencion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MotivoAbstencion>>> GetMotivoAbstencion()
        {
            return await _context.MotivoAbstencion.ToListAsync();
        }

        // GET: api/MotivoAbstencion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MotivoAbstencion>> GetMotivoAbstencion(short id)
        {
            var motivoAbstencion = await _context.MotivoAbstencion.FindAsync(id);

            if (motivoAbstencion == null)
            {
                return NotFound();
            }

            return motivoAbstencion;
        }

        [HttpGet]
        [Route("GetCatMotivoAbstencion/{activo}")]
        public async Task<ActionResult<IEnumerable<MotivoAbstencion>>> GetCatMotivoAbstencion(short activo)
        {
            var lst = from MA in _context.MotivoAbstencion
                      where MA.Activo == 1
                      select new MotivoAbstencion()
                      {
                          MotivoAbstencionID = MA.MotivoAbstencionID,                          
                          Nombre = MA.Nombre,
                          Activo = MA.Activo,
                          UsuarioCaptura = MA.UsuarioCaptura,
                          FechaCaptura = MA.FechaCaptura,
                          UsuarioModifico = MA.UsuarioModifico,
                          FechaModifico = MA.FechaModifico,
                      };
            var lstMA = await lst.ToListAsync();

            if (lstMA == null)
            {
                return NotFound();
            }
            return lstMA;
        }


        // PUT: api/MotivoAbstencion/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMotivoAbstencion(short id, MotivoNoConciliacion motivoAbtencion)
        {
            if (id != motivoAbtencion.MotivoNoConciliacionID)
            {
                return BadRequest();
            }

            _context.Entry(motivoAbtencion).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MotivoAbstencionExists(id))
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

        // POST: api/MotivoAbstencion
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<MotivoAbstencion>> PostMotivoAbstencion(MotivoAbstencion motivoAbstencion)
        {
            _context.MotivoAbstencion.Add(motivoAbstencion);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMotivoAbstencion", new { id = motivoAbstencion.MotivoAbstencionID }, motivoAbstencion);
        }

        // DELETE: api/MotivoAbstencion/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMotivoAbstencion(short id)
        {
            var motivoAbstencion = await _context.MotivoAbstencion.FindAsync(id);
            if (motivoAbstencion == null)
            {
                return NotFound();
            }

            _context.MotivoAbstencion.Remove(motivoAbstencion);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MotivoAbstencionExists(short id)
        {
            return _context.MotivoAbstencion.Any(e => e.MotivoAbstencionID == id);
        }


    }
}
