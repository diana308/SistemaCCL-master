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
    public class DetalleValidadoController : ControllerBase
    {
        private readonly CCLContext _context;

        public DetalleValidadoController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/DetalleValidado
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DetalleValidado>>> GetDetalleValidado()
        {
            return await _context.DetalleValidado.ToListAsync();
        }

        // GET: api/DetalleValidado/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DetalleValidado>> GetDetalleValidado(long id)
        {
            var detvalidado = await _context.DetalleValidado.FindAsync(id);

            if (detvalidado == null)
            {
                return NotFound();
            }

            return detvalidado;
        }

        [HttpGet]
        [Route("GetDetalleValPorDigID/{digiid}")]
        public async Task<ActionResult<DetalleValidado>> GetDetalleValPorDigID(Int64 digiid)
        {
            List<DetalleValidado> lstDV = new List<DetalleValidado>();
            DetalleValidado Det = new DetalleValidado();

            var lstDET = from DVal in _context.DetalleValidado
                         where DVal.DigitalizacionID == digiid
                         select new DetalleValidado
                          {
                              DetalleValidadoID = DVal.DetalleValidadoID,
                              DigitalizacionID = DVal.DigitalizacionID,
                              Validado = DVal.Validado,
                              Activo = DVal.Activo,
                              UsuarioCaptura = DVal.UsuarioCaptura,
                              UsuarioModifico = DVal.UsuarioModifico,
                              FechaCaptura = DVal.FechaCaptura,
                              FechaModifico = DVal.FechaModifico
                          };

            lstDV = await lstDET.ToListAsync();

            if (lstDV != null && lstDV.Count>0) 
            {
                Det = lstDV[0];
            }

            return Det;
        }


        // PUT: api/DetalleValidado/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        // Task<IActionResult>
        //("{id}")

        [HttpPut("api/DetalleValidado/{id}")]
        public async Task<ActionResult> PutDetalleValidado( long id, DetalleValidado detvalidado)
        {
            if (id != detvalidado.DetalleValidadoID)
            {
                return BadRequest();
            }

            _context.Entry(detvalidado).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                //return CreatedAtAction("GetDetalleValidado", new { id = detvalidado.DetalleValidadoID }, detvalidado);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DetalleValidadoExists(detvalidado.DetalleValidadoID ?? 0))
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

        // POST: api/DetalleValidado
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<DetalleValidado>> PostDetalleValidado(DetalleValidado detallevalidado)
        {
            if (detallevalidado.DetalleValidadoID > 0)
            {
                _context.Entry(detallevalidado).State = EntityState.Modified;

            }
            else
            {
                _context.DetalleValidado.Add(detallevalidado);
            }


            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDetalleValidado", new { id = detallevalidado.DetalleValidadoID }, detallevalidado);
        }

        // DELETE: api/DetalleValidado/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDetalleValidado(long id)
        {
            var detallevalidado = await _context.DetalleValidado.FindAsync(id);
            if (detallevalidado == null)
            {
                return NotFound();
            }

            _context.DetalleValidado.Remove(detallevalidado);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DetalleValidadoExists(long id)
        {
            return _context.DetalleValidado.Any(e => e.DetalleValidadoID == id);
        }

    }
}
