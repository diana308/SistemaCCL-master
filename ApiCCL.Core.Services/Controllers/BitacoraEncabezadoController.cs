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
    public class BitacoraEncabezadoController : ControllerBase
    {
        private readonly CCLContext _context;

        public BitacoraEncabezadoController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/BitacoraEncabezado
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BitacoraEncabezado>>> GetBitacoraEncabezado()
        {
            var lst = from BE in _context.BitacoraEncabezado 
                      where BE.Activo == 1
                      select new BitacoraEncabezado()
                      {
                          BitacoraEncabezadoID = BE.BitacoraEncabezadoID,
                          Fecha = BE.Fecha,
                          SedeID = BE.SedeID,
                          Usuario = BE.Usuario,
                          TipoAccesoID = BE.TipoAccesoID,
                          Activo = BE.Activo,
                          UsuarioCaptura = BE.UsuarioCaptura,
                          FechaCaptura = BE.FechaCaptura
                          
                      };
            var lstTP = await lst.ToListAsync();

            if (lstTP == null)
            {
                return NotFound();
            }
            return lstTP;
        }

        // GET: api/BitacoraEncabezado/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BitacoraEncabezado>> GetBitacoraEncabezado(Int64 id)
        {
            var bitacoraen = await _context.BitacoraEncabezado.FindAsync(id);

            if (bitacoraen == null)
            {
                return NotFound();
            }

            //asesoria.Excepcion = await _context.Excepcion.FindAsync(aseosria.id);
            return bitacoraen;
        }


        [HttpPost]
        public async Task<ActionResult<BitacoraEncabezado>> PostBitacoraEncabezado(BitacoraEncabezado bitacoraenc)
        {
            _context.BitacoraEncabezado.Add(bitacoraenc);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBitacoraEncabezado", new { id = bitacoraenc.BitacoraEncabezadoID }, bitacoraenc);
        }


    }
}
