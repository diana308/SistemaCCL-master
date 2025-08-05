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
    public class DetBitacoraDigitalizarController : ControllerBase
    {
        private readonly CCLContext _context;

        public DetBitacoraDigitalizarController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/DetBitacoraDigitalizar
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DetBitacoraDigitalizar>>> GetDetBitacoraDigitalizar()
        {
            var lst = from DB in _context.DetBitacoraDigitalizar
                      where DB.Activo == 1
                      select new DetBitacoraDigitalizar()
                      {
                          BitacoraEncabezadoID = DB.BitacoraEncabezadoID ,
                          DetBitacoraDigitalizarID = DB.DetBitacoraDigitalizarID,
                          TipoDocumentoID = DB.TipoDocumentoID,
                          NombreArchivo = DB.NombreArchivo ,
                          Activo = DB.Activo,
                          Descargado = DB.Descargado,
                          NumeroExpediente = DB.NumeroExpediente,                          
                          LePertenece = DB.LePertenece,
                          FechaCaptura = DB.FechaCaptura

                      };
            var lstDB = await lst.ToListAsync();

            if (lstDB == null)
            {
                return NotFound();
            }
            return lstDB;
        }

        // GET: api/DetBitacoraDigitalizar/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DetBitacoraDigitalizar>> GetDetBitacoraDigitalizar(Int64 id)
        {
            var bitacoraen = await _context.DetBitacoraDigitalizar.FindAsync(id);

            if (bitacoraen == null)
            {
                return NotFound();
            }

            //asesoria.Excepcion = await _context.Excepcion.FindAsync(aseosria.id);
            return bitacoraen;
        }


        [HttpPost]
        public async Task<ActionResult<DetBitacoraDigitalizar>> PostDetBitacoraDigitalizar(DetBitacoraDigitalizar detbitacoradig)
        {
            _context.DetBitacoraDigitalizar.Add(detbitacoradig);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDetBitacoraDigitalizar", new { id = detbitacoradig.DetBitacoraDigitalizarID }, detbitacoradig);
        }

    }
}
