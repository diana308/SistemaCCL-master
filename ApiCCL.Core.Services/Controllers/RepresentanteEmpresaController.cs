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
    public class RepresentanteEmpresaController : ControllerBase
    {
        private readonly CCLContext _context;

        public RepresentanteEmpresaController(CCLContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RepresentanteEmpresa>>> GetRepresentanteEmpresa()
        {
            return await _context.RepresentanteEmpresa.ToListAsync();
        }

        // GET: api/RamaEmpresa/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RepresentanteEmpresa>> GetRepresentanteEmpresa(Guid id)
        {
            var re = await _context.RepresentanteEmpresa.FindAsync(id);

            if (re == null)
            {
                return NotFound();
            }
            return re;
        }
        // POST: api/PrecapturaRepresentante
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<RepresentanteEmpresa>> PostRepresentanteEmpresa(RepresentanteEmpresa representanteEmpresa)
        {

            _context.RepresentanteEmpresa.Add(representanteEmpresa);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRepresentanteEmpresa", new { id = representanteEmpresa.RepresentanteID }, representanteEmpresa);
        }
    }
}
