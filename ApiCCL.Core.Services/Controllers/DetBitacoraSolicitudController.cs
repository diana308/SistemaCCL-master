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
    public class DetBitacoraSolicitudController : ControllerBase
    {
        private readonly CCLContext _context;

        public DetBitacoraSolicitudController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/DetBitacoraSolicitud
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DetBitacoraSolicitud>>> GetDetBitacoraSolicitud()
        {
            var lst = from DS in _context.DetBitacoraSolicitud
                      where DS.Activo == 1
                      select new DetBitacoraSolicitud()
                      {
                          DetBitacoraSolicitudID = DS.DetBitacoraSolicitudID,                          
                          Activo = DS.Activo,
                          BitacoraEncabezadoID  = DS.BitacoraEncabezadoID,
                          SolicitanteClave = DS.SolicitanteClave,
                          SolicitantePApe = DS.SolicitantePApe,
                          SolicitanteSApe = DS.ContraparteSApe,
                          ContraparteClave = DS.ContraparteClave ,
                          ContrapartePApe  = DS.ContrapartePApe ,
                          ContraparteSApe = DS.ContraparteSApe,
                          NumeroExpediente = DS.NumeroExpediente,
                          Editar = DS.Editar,
                          FechaCaptura = DS.FechaCaptura,

                      };

            var lstDB = await lst.ToListAsync();

            if (lstDB == null)
            {
                return NotFound();
            }
            return lstDB;
        }

        // GET: api/DetBitacoraSolicitud/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DetBitacoraSolicitud>> GetDetBitacoraSolicitud(Int64 id)
        {
            var bitacoraen = await _context.DetBitacoraSolicitud.FindAsync(id);

            if (bitacoraen == null)
            {
                return NotFound();
            }

            //asesoria.Excepcion = await _context.Excepcion.FindAsync(aseosria.id);
            return bitacoraen;
        }


        [HttpPost]
        public async Task<ActionResult<DetBitacoraSolicitud>> PostBitacoraEncabezado(DetBitacoraSolicitud detbitacorasol)
        {
            _context.DetBitacoraSolicitud.Add(detbitacorasol);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDetBitacoraSolicitud", new { id = detbitacorasol.DetBitacoraSolicitudID }, detbitacorasol);
        }

    }
}
