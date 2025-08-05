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
    public class BitacoraPJController : ControllerBase
    {
        private readonly CCLContext _context;

        public BitacoraPJController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/BitacoraPJ
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BitacoraPJ>>> GetBitacoraPJ()
        {
            return await _context.BitacoraPJ.ToListAsync();
        }

        // GET: api/BitacoraPJ/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BitacoraPJ>> GetBitacoraPJ(long id)
        {
            var bitacoraPJ = await _context.BitacoraPJ.FindAsync(id);

            if (bitacoraPJ == null)
            {
                return NotFound();
            }

            return bitacoraPJ;
        }

        [HttpGet]
        [Route("GetBitacoraPJPorFecha/{FechaInicio}/{FechaFin}/{SedeId}/{NumeroExpediente}")]
        public async Task<ActionResult<List<BitacoraPJ>>> GetBitacoraPJPorFecha(DateTime FechaInicio, DateTime FechaFin, Int16 SedeId, string NumeroExpediente)
        {
            try
            {
                //DateTime dtInicio = new DateTime(AnioInicio, MesInicio, DiaInicio);
                //DateTime dtFinal = new DateTime(AnioFin, MesFin, DiaFin);

                if (SedeId > 0)
                {
                    if (NumeroExpediente == "_")
                    {
                        var bitacoraPJ = from BPJ in _context.Set<BitacoraPJ>()
                                         join SE in _context.Set<Sede>() on BPJ.SedeID equals SE.SedeID
                                         where BPJ.Fecha.Value.Date >= FechaInicio.Date && BPJ.Fecha.Value.Date <= FechaFin.Date && BPJ.SedeID == SedeId
                                         orderby BPJ.BitacoraPJID descending
                                         select new BitacoraPJ()
                                         {
                                             BitacoraPJID = BPJ.BitacoraPJID,
                                             Fecha = BPJ.Fecha,
                                             NumeroExpediente = BPJ.NumeroExpediente,
                                             Anio = BPJ.Anio,
                                             Servicio = BPJ.Servicio,
                                             SedeID = BPJ.SedeID,
                                             Usuario = BPJ.Usuario,
                                             Observaciones = BPJ.Observaciones,
                                             Sede = new Sede() { SedeID = BPJ.SedeID, Nombre = SE.Nombre, Activo = SE.Activo, UsuarioCaptura = SE.UsuarioCaptura, UsuarioModifico = SE.UsuarioModifico }
                                         };
                        if (bitacoraPJ == null)
                        {
                            return NotFound();
                        }
                        else
                        {
                            var lstBJ = await bitacoraPJ.ToListAsync();
                            return lstBJ;
                        }
                    }
                    else
                    {
                        NumeroExpediente = NumeroExpediente.Replace("_", "/");
                        var bitacoraPJ = from BPJ in _context.Set<BitacoraPJ>()
                                         join SE in _context.Set<Sede>() on BPJ.SedeID equals SE.SedeID
                                         where BPJ.SedeID == SedeId
                                           && BPJ.NumeroExpediente.Contains(NumeroExpediente)
                                         orderby BPJ.BitacoraPJID descending
                                         select new BitacoraPJ()
                                         {
                                             BitacoraPJID = BPJ.BitacoraPJID,
                                             Fecha = BPJ.Fecha,
                                             NumeroExpediente = BPJ.NumeroExpediente,
                                             Anio = BPJ.Anio,
                                             Servicio = BPJ.Servicio,
                                             SedeID = BPJ.SedeID,
                                             Usuario = BPJ.Usuario,
                                             Observaciones = BPJ.Observaciones,
                                             Sede = new Sede() { SedeID = BPJ.SedeID, Nombre = SE.Nombre, Activo = SE.Activo, UsuarioCaptura = SE.UsuarioCaptura, UsuarioModifico = SE.UsuarioModifico }
                                         };
                        if (bitacoraPJ == null)
                        {
                            return NotFound();
                        }
                        else
                        {
                            var lstBJ = await bitacoraPJ.ToListAsync();
                            return lstBJ;
                        }
                    }
                }
                else 
                {   //CONSULTAR TODAS LAS SEDES
                    var bitacoraPJ = from BPJ in _context.Set<BitacoraPJ>()
                                     join SE in _context.Set<Sede>() on BPJ.SedeID equals SE.SedeID
                                     where BPJ.Fecha.Value.Date >= FechaInicio.Date && BPJ.Fecha.Value.Date <= FechaFin.Date
                                     orderby BPJ.BitacoraPJID ascending
                                     select new BitacoraPJ()
                                     {
                                         BitacoraPJID = BPJ.BitacoraPJID,
                                         Fecha = BPJ.Fecha,
                                         NumeroExpediente = BPJ.NumeroExpediente,
                                         Anio = BPJ.Anio,
                                         Servicio = BPJ.Servicio,
                                         SedeID = BPJ.SedeID,
                                         Usuario = BPJ.Usuario,
                                         Observaciones = BPJ.Observaciones,
                                         Sede = new Sede() { SedeID = BPJ.SedeID, Nombre = SE.Nombre, Activo = SE.Activo, UsuarioCaptura = SE.UsuarioCaptura, UsuarioModifico = SE.UsuarioModifico }
                                     };
                    if (bitacoraPJ == null)
                    {
                        return NotFound();
                    }
                    else
                    {
                        var lstBJ = await bitacoraPJ.ToListAsync();
                        return lstBJ;
                    }
                }

                

            }
            catch (Exception ex)
            {
                return NotFound();
            }

        }


        // PUT: api/BitacoraPJ/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBitacoraPJ(long id, BitacoraPJ bitacoraPJ)
        {
            if (id != bitacoraPJ.BitacoraPJID)
            {
                return BadRequest();
            }

            _context.Entry(bitacoraPJ).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BitacoraPJExists(id))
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

        // POST: api/BitacoraPJ
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<BitacoraPJ>> PostBitacoraPJ(BitacoraPJ bitacoraPJ)
        {
            _context.BitacoraPJ.Add(bitacoraPJ);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBitacoraPJ", new { id = bitacoraPJ.BitacoraPJID }, bitacoraPJ);
        }

        // DELETE: api/BitacoraPJ/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBitacoraPJ(long id)
        {
            var bitacoraPJ = await _context.BitacoraPJ.FindAsync(id);
            if (bitacoraPJ == null)
            {
                return NotFound();
            }

            _context.BitacoraPJ.Remove(bitacoraPJ);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BitacoraPJExists(long id)
        {
            return _context.BitacoraPJ.Any(e => e.BitacoraPJID == id);
        }
    }
}
