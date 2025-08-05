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
    public class DiaInhabilController : ControllerBase
    {
        private readonly CCLContext _context;

        public DiaInhabilController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Cita
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DiaInhabil>>> GetCita()
        {
            return await _context.DiaInhabil.ToListAsync();
        }

        // GET: api/Cita/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DiaInhabil>> GetCita(Int64? id)
        {
            var diaInhabil = await _context.DiaInhabil.FindAsync(id);

            if (diaInhabil == null)
            {
                return NotFound();
            }

            return diaInhabil;
        }

        [HttpGet("GetDiaInhabilFechaSede/{Sede}/{anio}/{mes}/{dia}")]
        public async Task<ActionResult<DiaInhabil>> GetDiaInhabilFechaSede(Int16? Sede, Int16 anio, Int16 mes, Int16 dia)
        {
            try
            {
                long ticks = new DateTime(anio, mes, dia, 12, 0, 0, new CultureInfo("en-US", false).Calendar).Ticks;
                DateTime fecha = new DateTime(ticks);
                DiaInhabil dI = new DiaInhabil();

                var inabil = from D in _context.DiaInhabil
                             where D.SedeID == Sede
                             && D.Activo == 1
                             && D.Fecha.Value.Day == fecha.Day
                             && D.Fecha.Value.Month == fecha.Month
                             && D.Fecha.Value.Year == fecha.Year
                             select new DiaInhabil()
                             {
                                 SedeID = D.SedeID,
                                 Fecha = D.Fecha,
                                 Observaciones = D.Observaciones,
                                 Activo = D.Activo,
                                 UsuarioCaptura = D.UsuarioCaptura,
                                 FechaCaptura = D.FechaCaptura,
                                 UsuarioModifico = D.UsuarioCaptura,
                                 FechaModifico = D.FechaCaptura
                             };


                if (inabil.Any())
                {
                    var diaInabil = await inabil.ToListAsync();
                    dI.SedeID = diaInabil.FirstOrDefault().SedeID;
                    dI.Fecha = diaInabil.FirstOrDefault().Fecha;
                    dI.Observaciones = diaInabil.FirstOrDefault().Observaciones;
                    dI.Activo = diaInabil.FirstOrDefault().Activo;
                    dI.UsuarioCaptura = diaInabil.FirstOrDefault().UsuarioCaptura;
                    dI.FechaCaptura = diaInabil.FirstOrDefault().FechaCaptura;
                    dI.UsuarioModifico = diaInabil.FirstOrDefault().UsuarioModifico;
                    dI.FechaModifico = diaInabil.FirstOrDefault().FechaModifico;
                }
                if (dI == null)
                {
                    return NotFound();
                }
                return dI;
            }
            catch(Exception ex)
            {
                return null;
            }

        }


        [HttpGet("GetDiaInhabilSede/{Sede}")]
        public async Task<ActionResult<IEnumerable<DiaInhabil>>> GetDiaInhabilSede(Int16? Sede)
        {
            try
            {
                var inabil = from D in _context.DiaInhabil
                             where D.SedeID == Sede
                             && D.Activo == 1
                             select new DiaInhabil()
                             {
                                 SedeID = D.SedeID,
                                 Fecha = D.Fecha,
                                 Observaciones = D.Observaciones,
                                 Activo = D.Activo,
                                 UsuarioCaptura = D.UsuarioCaptura,
                                 FechaCaptura = D.FechaCaptura,
                                 UsuarioModifico = D.UsuarioCaptura,
                                 FechaModifico = D.FechaCaptura
                             };
                var dInhabil = inabil.ToList();
                return dInhabil;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        // PUT: api/Cita/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDiaInhabil(DateTime? fecha, DiaInhabil diaInhabil)
        {
            if (fecha != diaInhabil.Fecha)
            {
                return BadRequest();
            }

            _context.Entry(fecha).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DiaInhabilExists(fecha))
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
        public async Task<ActionResult<DiaInhabil>> PostCita(DiaInhabil diaInhabil)
        {
            _context.DiaInhabil.Add(diaInhabil);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCita", new { fecha = diaInhabil.Fecha }, diaInhabil);
        }

        // DELETE: api/Cita/5
        [HttpDelete("{fecha}")]
        public async Task<IActionResult> DeleteCita(DateTime? fecha)
        {
            var diaInhabil = await _context.Cita.FindAsync(fecha);
            if (diaInhabil == null)
            {
                return NotFound();
            }

            diaInhabil.Activo = 0;
            _context.Entry(diaInhabil).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DiaInhabilExists(fecha))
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

        private bool DiaInhabilExists(DateTime? fecha)
        {
            return _context.DiaInhabil.Any(e => e.Fecha == fecha);
        }
    }
}
