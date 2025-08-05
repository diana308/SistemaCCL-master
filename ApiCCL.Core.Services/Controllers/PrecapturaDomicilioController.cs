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

namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PrecapturaDomicilioController : ControllerBase
    {
        private readonly CCLContext _context;

        public PrecapturaDomicilioController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/PrecapturaDomicilio
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrecapturaDomicilio>>> GetPrecapturaDomicilio()
        {
            //Int64 ResultID = 0; // new Guid();
            //List<PrecapturaDomicilio> items = await _context.PrecapturaDomicilio.FromSqlRaw("EXECUTE [dbo].[uspPrecapturaDomicilio] {0},{1}  ", (Int16)DBAction.SELECT, ResultID).ToListAsync();

            //return items;
            return await _context.PrecapturaDomicilio.ToListAsync();

        }

        // GET: api/PrecapturaDomicilio/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PrecapturaDomicilio>> GetPrecapturaDomicilio(Int64 id)
        {
            var precapturaDomicilio= await _context.PrecapturaDomicilio.FindAsync(id);

            if (precapturaDomicilio == null)
            {
                return NotFound();
            }

            return precapturaDomicilio;
        }

        // GET: api/PrecapturaDomicilio/5
        [HttpGet("ByID/{precapturaDomicilioID}")]
        public async Task<ActionResult<PrecapturaDomicilios>> GetPrecapturaDomicilioByID(Int64 precapturaDomicilioID)
        {
            try
            {
                var precapturaDomicilio = from D in _context.PrecapturaDomicilio
                                        join Enti in _context.Set<Entidad>() on D.EntidadID equals Enti.EntidadID into EntiLeft
                                        from Ent in EntiLeft.DefaultIfEmpty()
                                        join Muni in _context.Set<Municipio>() on D.MunicipioID equals Muni.MunicipioID into MuniLeft
                                        from Mun in MuniLeft.DefaultIfEmpty()
                                        join TipoVia in _context.Set<TipoVialidad>() on D.TipoVialidadID equals TipoVia.TipoVialidadID into TipoViaLeft
                                        from TipoV in TipoViaLeft.DefaultIfEmpty()

                                        where D.PrecapturaDomicilioID == precapturaDomicilioID && D.Activo == 1
                                        //orderby E.FechaCaptura descending
                                        select new PrecapturaDomicilios()
                                        {                 
                                                PrecapturaDomicilioID = D != null && D.PrecapturaDomicilioID > 0 ? D.PrecapturaDomicilioID : 0,
                                                Calle = D.Calle ?? "",
                                                CP = D.CP ?? "",
                                                Colonia = D.Colonia ?? "",
                                                NumeroExterior = D.NumeroExterior ?? "",
                                                NumeroInterior = D.NumeroInterior ?? "",
                                                ReferenciaCalles = D.ReferenciaCalles ?? "",
                                                Entidad = new Entidad() { EntidadID = (Ent.EntidadID ?? ""), Nombre = Ent.Nombre },
                                                Municipio = new Municipio() { MunicipioID = (Mun.MunicipioID ?? ""), Nombre = Mun.Nombre },
                                                TipoVialidad = new TipoVialidad() { TipoVialidadID = TipoV.TipoVialidadID > 0 ? TipoV.TipoVialidadID : 0, Nombre = TipoV.Nombre },
                                            
                                        };

                PrecapturaDomicilios d = new PrecapturaDomicilios();
                if (precapturaDomicilio.Any())
                {
                    var pd = await precapturaDomicilio.ToListAsync();

                    d.PrecapturaDomicilioID = pd.FirstOrDefault().PrecapturaDomicilioID;
                    d.Calle = pd.FirstOrDefault().Calle;
                    d.CP = pd.FirstOrDefault().CP;
                    d.Colonia = pd.FirstOrDefault().Colonia;
                    d.NumeroExterior = pd.FirstOrDefault().NumeroExterior;
                    d.NumeroInterior = pd.FirstOrDefault().NumeroInterior;
                    d.ReferenciaCalles = pd.FirstOrDefault().ReferenciaCalles;
                    d.Entidad = pd.FirstOrDefault().Entidad;
                    d.Municipio = pd.FirstOrDefault().Municipio;
                    d.TipoVialidad = pd.FirstOrDefault().TipoVialidad;
                                               
                }
                return d;
            }
            catch (Exception ex)
            { return null; }

        }

        // PUT: api/PrecapturaDomicilio/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPrecapturaDomicilio(Int64 id, PrecapturaDomicilio precapturaDomicilio)
        {
            if (id != precapturaDomicilio.PrecapturaDomicilioID)
            {
                return BadRequest();
            }

            _context.Entry(precapturaDomicilio).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrecapturaDomicilioExists(id))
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

        // POST: api/PrecapturaDomicilio
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PrecapturaDomicilio>> PostPrecapturaDomicilio(PrecapturaDomicilio precapturaDomicilio)
        {
            _context.PrecapturaDomicilio.Add(precapturaDomicilio);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPrecapturaDomicilio", new { id = precapturaDomicilio.PrecapturaDomicilioID }, precapturaDomicilio);
        }

        // DELETE: api/PrecapturaDomicilio/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePrecapturaDomicilio(Int64 id)
        {
            var precapturaDomicilio = await _context.PrecapturaDomicilio.FindAsync(id);
            if (precapturaDomicilio == null)
            {
                return NotFound();
            }

            precapturaDomicilio.Activo = 0;
            _context.Entry(precapturaDomicilio).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrecapturaDomicilioExists(id))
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

        private bool PrecapturaDomicilioExists(Int64 id)
        {
            return _context.PrecapturaDomicilio.Any(e => e.PrecapturaDomicilioID == id);
        }

    }
}
