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
    public class PrecapturaRepresentanteEmpresaController : ControllerBase
    {
        private readonly CCLContext _context;

        public PrecapturaRepresentanteEmpresaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/PrecapturaRepresentanteEmpresa
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrecapturaRepresentanteEmpresa>>> GetPrecapturaRepresentanteEmpresa()
        {
            //Int64 ResultID = 0; // new Guid();
            //List<PrecapturaRepresentanteEmpresa> items = await _context.PrecapturaRepresentanteEmpresa.FromSqlRaw("EXECUTE [dbo].[uspPrecapturaRepresentanteEmpresa] {0},{1}  ", (Int16)DBAction.SELECT, ResultID).ToListAsync();

            //return items;
            return await _context.PrecapturaRepresentanteEmpresa.ToListAsync();

        }

        // GET: api/PrecapturaRepresentanteEmpresa/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PrecapturaRepresentanteEmpresa>> GetPrecapturaRepresentanteEmpresa(Guid id)
        {
            var precapturaDomicilio = await _context.PrecapturaRepresentanteEmpresa.FindAsync(id);

            if (precapturaDomicilio == null)
            {
                return NotFound();
            }

            return precapturaDomicilio;
        }

        // PUT: api/PrecapturaRepresentanteEmpresa/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPrecapturaRepresentanteEmpresa(Guid id, PrecapturaRepresentanteEmpresa precapturaRepresentanteEmpresa)
        {
            if (id != precapturaRepresentanteEmpresa.PrecapturaEmpresaID)
            {
                return BadRequest();
            }

            _context.Entry(precapturaRepresentanteEmpresa).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrecapturaRepresentanteEmpresaExists(id))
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

        // POST: api/PrecapturaRepresentanteEmpresa
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PrecapturaRepresentanteEmpresa>> PostPrecapturaRepresentanteEmpresa(PrecapturaRepresentanteEmpresa precapturaRepresentanteEmpresa)
        {
            _context.PrecapturaRepresentanteEmpresa.Add(precapturaRepresentanteEmpresa);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPrecapturaRepresentanteEmpresa", new { id = precapturaRepresentanteEmpresa.PrecapturaEmpresaID }, precapturaRepresentanteEmpresa);
        }

        //// DELETE: api/PrecapturaRepresentanteEmpresa/5
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeletePrecapturaRepresentanteEmpresa(Guid id)
        //{
        //    var precapturaRepresentanteEmpresa = await _context.PrecapturaRepresentanteEmpresa.FindAsync(id);
        //    if (precapturaRepresentanteEmpresa == null)
        //    {
        //        return NotFound();
        //    }

        //    precapturaRepresentanteEmpresa.Activo = 0;
        //    _context.Entry(precapturaRepresentanteEmpresa).State = EntityState.Modified;

        //    try
        //    {
        //        await _context.SaveChangesAsync();
        //    }
        //    catch (DbUpdateConcurrencyException)
        //    {
        //        if (!PrecapturaRepresentanteEmpresaExists(id))
        //        {
        //            return NotFound();
        //        }
        //        else
        //        {
        //            throw;
        //        }
        //    }

        //    return NoContent();
        //}

        private bool PrecapturaRepresentanteEmpresaExists(Guid id)
        {
            return _context.PrecapturaRepresentanteEmpresa.Any(e => e.PrecapturaEmpresaID == id);
        }

    }
}
