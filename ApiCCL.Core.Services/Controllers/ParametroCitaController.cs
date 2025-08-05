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
using System.Globalization;

namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ParametroCitaController : ControllerBase
    {
        private readonly CCLContext _context;

        public ParametroCitaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Cita
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ParametroCita>>> GetCita()
        {
            return await _context.ParametroCita.ToListAsync();
        }

        // GET: api/Cita/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ParametroCita>> GetCita(Int16? id)
        {
            var parametroCita = await _context.ParametroCita.FindAsync(id);

            if (parametroCita == null)
            {
                return NotFound();
            }

            return parametroCita;
        }

        [HttpGet("GetParametroCitaSede/{Sede}")]
        public async Task<ActionResult<ParametroCita>> GetParametroCitaSede(Int16? Sede)
        {
            ParametroCita parametroCita = new ParametroCita();

            var pc = from P in _context.ParametroCita
                     where P.SedeID == Sede
                     select new ParametroCita()
                     {
                         ParametroCitaID = P.ParametroCitaID,
                         HoraInicio = P.HoraInicio,
                         HoraFin = P.HoraFin,
                         Rango = P.Rango,
                         Activo = P.Activo,
                         UsuarioCaptura = P.UsuarioCaptura,
                         FechaCaptura = P.FechaCaptura,
                         UsuarioModifico = P.UsuarioCaptura,
                         FechaModifico = P.FechaCaptura,
                         SedeID = P.SedeID,
                         DiaDisponible = P.DiaDisponible
                     };

            if (pc.Any())
            {
                var paramC = await pc.ToListAsync();
                parametroCita.ParametroCitaID = paramC.FirstOrDefault().ParametroCitaID;
                parametroCita.HoraInicio = paramC.FirstOrDefault().HoraInicio;
                parametroCita.HoraFin = paramC.FirstOrDefault().HoraFin;
                parametroCita.Rango = paramC.FirstOrDefault().Rango;
                parametroCita.Activo = paramC.FirstOrDefault().Activo;
                parametroCita.UsuarioCaptura = paramC.FirstOrDefault().UsuarioCaptura;
                parametroCita.FechaCaptura = paramC.FirstOrDefault().FechaCaptura;
                parametroCita.UsuarioModifico = paramC.FirstOrDefault().UsuarioModifico;
                parametroCita.FechaModifico = paramC.FirstOrDefault().FechaModifico;
                parametroCita.SedeID = paramC.FirstOrDefault().SedeID;
                parametroCita.DiaDisponible = paramC.FirstOrDefault().DiaDisponible;
            }
            if (parametroCita == null)
            {
                return NotFound();
            }
            return parametroCita;

        }

        // PUT: api/Cita/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutParametroCita(Int16? parametroCitaID, ParametroCita parametroCita)
        {
            if (parametroCitaID != parametroCita.ParametroCitaID)
            {
                return BadRequest();
            }

            _context.Entry(parametroCitaID).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ParametroCitaExists(parametroCitaID))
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

        // POST: api/Cita
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ParametroCita>> PostCita(ParametroCita parametroCita)
        {
            _context.ParametroCita.Add(parametroCita);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetParametroCita", new { parametroCitaID = parametroCita.ParametroCitaID }, parametroCita);
        }

        // DELETE: api/Cita/5
        [HttpDelete("{ParametroCitaID}")]
        public async Task<IActionResult> DeleteCita(Int16? parametroCitaID)
        {
            var parametroCita = await _context.Cita.FindAsync(parametroCitaID);
            if (parametroCita == null)
            {
                return NotFound();
            }

            parametroCita.Activo = Convert.ToInt16(0);
            _context.Entry(parametroCita).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ParametroCitaExists(parametroCitaID))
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

        private bool ParametroCitaExists(Int16? parametroCitaID)
        {
            return _context.ParametroCita.Any(e => e.ParametroCitaID == parametroCitaID);
        }
    }
}
