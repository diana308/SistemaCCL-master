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
    public class BitacoraRatificacionController : ControllerBase
    {
        private readonly CCLContext _context;

        public BitacoraRatificacionController(CCLContext context)
        {
            _context = context;
        }

        // POST: api/BitacoraAudiencia
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<BitacoraRatificacion>> PostBitacoraRatificacion(BitacoraRatificacion bitacoraRatificacion)
        {
            _context.BitacoraRatificacion.Add(bitacoraRatificacion);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBitacoraRatificacion", new { id = bitacoraRatificacion.BitacoraRatificacionID }, bitacoraRatificacion);
        }

        // GET: api/BitacoraRatificacion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BitacoraRatificacion>> GetBitacoraRatificacion(int id)
        {
            var bitacoraRatificacion = await _context.BitacoraRatificacion.FindAsync(id);

            if (bitacoraRatificacion == null)
            {
                return NotFound();
            }

            return bitacoraRatificacion;
        }

    }
}
