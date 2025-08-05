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
   // [Authorize]
    public class SedeController : ControllerBase
    {
        private readonly CCLContext _context;

        public SedeController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Sede
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Sede>>> GetSede()
        {
            return await _context.Sede.ToListAsync();
        }

        // GET: api/Sede/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Sede>> GetSede(short id)
        {
            Sede sede = new Sede();
            try
            {
                var s = from S in _context.Sede
                        join D in _context.Set<Domicilio>() on S.DomicilioID equals D.DomicilioID
                        join TV in _context.Set<TipoVialidad>() on D.TipoVialidadID equals TV.TipoVialidadID
                        join CPo in _context.Set<CP>() on D.CP equals CPo.Codigo
                        where S.SedeID == id
                        select new Sede()
                        {
                            SedeID = S.SedeID,
                            Nombre = S.Nombre,
                            Abreviatura = S.Abreviatura,
                            Domicilio = new Domicilio()
                            {
                                DomicilioID = S.DomicilioID,
                                CP = D.CP,
                                Calle = D.Calle,
                                Colonia = D.Colonia,
                                NumeroExterior = D.NumeroExterior,
                                TipoVialidad = new TipoVialidad() { TipoVialidadID = TV.TipoVialidadID },
                            },
                        };

                if (s.Any())
                {
                    var sedelist = await s.ToListAsync();
                    sede.SedeID = sedelist.FirstOrDefault().SedeID;
                    sede.Nombre = sedelist.FirstOrDefault().Nombre;
                    sede.Abreviatura = sedelist.FirstOrDefault().Abreviatura;
                    sede.Domicilio = new Domicilio();
                    sede.Domicilio.DomicilioID = sedelist.FirstOrDefault().Domicilio.DomicilioID;
                    sede.Domicilio.CP = sedelist.FirstOrDefault().Domicilio.CP;
                    sede.Domicilio.Calle = sedelist.FirstOrDefault().Domicilio.Calle;
                    sede.Domicilio.Colonia = sedelist.FirstOrDefault().Domicilio.Colonia;
                    sede.Domicilio.NumeroExterior = sedelist.FirstOrDefault().Domicilio.NumeroExterior;
                    sede.Domicilio.TipoVialidad = new TipoVialidad();
                    sede.Domicilio.TipoVialidad.Nombre = sedelist.FirstOrDefault().Domicilio.TipoVialidad.Nombre;
                    sede.Domicilio.Colonia = sedelist.FirstOrDefault().Domicilio.Colonia;
                }
                if (sede == null)
                {
                    return NotFound();
                }

                return sede;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        // PUT: api/Sede/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSede(short id, Sede sede)
        {
            if (id != sede.SedeID)
            {
                return BadRequest();
            }

            _context.Entry(sede).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SedeExists(id))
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

        // POST: api/Sede
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Sede>> PostSede(Sede sede)
        {
            _context.Sede.Add(sede);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetSede", new { id = sede.SedeID }, sede);
        }

        // DELETE: api/Sede/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSede(short id)
        {
            var sede = await _context.Sede.FindAsync(id);
            if (sede == null)
            {
                return NotFound();
            }

            sede.Activo = Convert.ToInt16(0);
            _context.Entry(sede).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SedeExists(id))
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

        private bool SedeExists(short id)
        {
            return _context.Sede.Any(e => e.SedeID == id);
        }
    }
}
