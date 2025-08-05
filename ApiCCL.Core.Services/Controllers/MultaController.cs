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
using System.Text.RegularExpressions;

namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class MultaController : ControllerBase
    {
        private readonly CCLContext _context;

        public MultaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Digitalizacion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Multa>>> GetMulta()
        {
            return await _context.Multa.ToListAsync();
        }

        // GET: api/Digitalizacion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Multa>> GetMulta(long id)
        {
            var digitalizacion = await _context.Multa.FindAsync(id);

            if (digitalizacion == null)
            {
                return NotFound();
            }

            return digitalizacion;
        }

        // POST: api/Digitalizacion
        [HttpPost]
        public async Task<ActionResult<Multa>> PostDigitalizacion(Multa multa)
        {
            if (multa.MultaID > 0)
            {
                _context.Entry(multa).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetDigitalizacion", new { id = multa.DigitalizacionID }, multa);
            }
            else
            {
                _context.Multa.Add(multa);
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetMulta", new { id = multa.MultaID }, multa);
            }
        }

        private bool MultaExists(long id)
        {
            return _context.Multa.Any(e => e.MultaID == id);
        }
    }
}
