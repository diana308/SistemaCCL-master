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
    //[Authorize]
    public class TipoDocumentoController : ControllerBase
    {
        private readonly CCLContext _context;

        public TipoDocumentoController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/TipoDocumento
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoDocumento>>> GetTipoDocumento()
        {
            return await _context.TipoDocumento.ToListAsync();
        }

        // GET: api/TipoDocumento/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoDocumento>> GetTipoDocumento(short? id)
        {
            var tipoDocumento = await _context.TipoDocumento.FindAsync(id);

            if (tipoDocumento == null)
            {
                return NotFound();
            }

            return tipoDocumento;
        }

        [HttpGet]
        [Route("GetTipoDocumentoCat")]
        public async Task<ActionResult<IEnumerable<TipoDocumento>>> GetTipoDocumentoCat()
        {
            var tipoDocs = from TD in _context.TipoDocumento                         
                         where TD.Activo == 1
                         select new TipoDocumento ()
                         {
                             TipoDocumentoID = TD.TipoDocumentoID,
                             Activo = TD.Activo,
                             Nombre = TD.Nombre,
                             Grande = TD.Grande,
                             TamanioMax = TD.TamanioMax,
                             Abreviatura = TD.Abreviatura,
                             Observacion = TD.Observacion,
                             GeneradoSistema = TD.GeneradoSistema,
                             SCL = TD.SCL,
                             CompartirPJ = TD.CompartirPJ,
                             Validar  = TD.Validar,
                             INC = TD.INC,                             
                         };

            //List<TipoDocumento> lstTD = new List<TipoDocumento>();
            var lstTD = await tipoDocs.ToListAsync();
            
            return lstTD;
        }


        [HttpGet]
        [Route("GetTipoDocumentoByINC/{inc}/{activo}")]
        public async Task<ActionResult<IEnumerable<TipoDocumento>>> GetTipoDocumentoByINC(bool inc, Int16 activo)
        {
            var tipoDocs = from TD in _context.TipoDocumento
                           where TD.Activo == activo && TD.INC == inc
                           select new TipoDocumento()
                           {
                               TipoDocumentoID = TD.TipoDocumentoID,
                               Activo = TD.Activo,
                               Nombre = TD.Nombre,
                               Grande = TD.Grande,
                               TamanioMax = TD.TamanioMax,
                               Abreviatura = TD.Abreviatura,
                               Observacion = TD.Observacion,
                               GeneradoSistema = TD.GeneradoSistema,
                               SCL = TD.SCL,
                               CompartirPJ = TD.CompartirPJ,
                               Validar = TD.Validar,
                               INC = TD.INC,
                           };

          
            if (tipoDocs.Any())
            {
                var lstDoc = await tipoDocs.ToListAsync();
                return lstDoc;
            }
            else
            {
                return null;
            }            
        }

        // PUT: api/TipoDocumento/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoDocumento(short? id, TipoDocumento tipoDocumento)
        {
            if (id != tipoDocumento.TipoDocumentoID)
            {
                return BadRequest();
            }

            _context.Entry(tipoDocumento).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoDocumentoExists(id))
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

        // POST: api/TipoDocumento
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TipoDocumento>> PostTipoDocumento(TipoDocumento tipoDocumento)
        {
            _context.TipoDocumento.Add(tipoDocumento);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTipoDocumento", new { id = tipoDocumento.TipoDocumentoID }, tipoDocumento);
        }

        // DELETE: api/TipoDocumento/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTipoDocumento(short? id)
        {
            var tipoDocumento = await _context.TipoDocumento.FindAsync(id);
            if (tipoDocumento == null)
            {
                return NotFound();
            }

            _context.TipoDocumento.Remove(tipoDocumento);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TipoDocumentoExists(short? id)
        {
            return _context.TipoDocumento.Any(e => e.TipoDocumentoID == id);
        }
    }
}
