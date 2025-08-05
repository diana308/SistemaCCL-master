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
    public class DetBitacoraAudienciaController : ControllerBase
    {
        private readonly CCLContext _context;

        public DetBitacoraAudienciaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/DetBitacoraAudiencia
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DetBitacoraAudiencia>>> GetDetBitacoraAudiencia()
        {
            var lst = from DB in _context.DetBitacoraAudiencia
                      where DB.Activo == 1
                      select new DetBitacoraAudiencia()
                      {
                          DetBitacoraAudienciaID = DB.DetBitacoraAudienciaID,
                          ConciliadorID = DB.ConciliadorID,                          
                          Activo = DB.Activo,
                          FechaAudiencia = DB.FechaAudiencia,
                          NumeroExpediente = DB.NumeroExpediente,
                          SalaID = DB.SalaID,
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

        // GET: api/DetBitacoraAudiencia/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DetBitacoraAudiencia>> GetDetBitacoraAudiencia(Int64 id)
        {
            var bitacoraen = await _context.DetBitacoraAudiencia.FindAsync(id);

            if (bitacoraen == null)
            {
                return NotFound();
            }

            //asesoria.Excepcion = await _context.Excepcion.FindAsync(aseosria.id);
            return bitacoraen;
        }


        [HttpPost]
        public async Task<ActionResult<DetBitacoraAudiencia>> PostDetBitacoraAudiencia(DetBitacoraAudiencia detbitacoraaud)
        {
            _context.DetBitacoraAudiencia.Add(detbitacoraaud);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDetBitacoraAudiencia", new { id = detbitacoraaud.DetBitacoraAudienciaID }, detbitacoraaud);
        }

    }
}
