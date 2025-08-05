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
    public class PrecapturaRepresentanteController : ControllerBase
    {
        private readonly CCLContext _context;

        public PrecapturaRepresentanteController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/PrecapturaRepresentante
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrecapturaRepresentante>>> GetPrecapturaRepresentante()
        {
            //Int64 ResultID = 0; // new Guid();
            //List<PrecapturaRepresentante> items = await _context.PrecapturaRepresentante.FromSqlRaw("EXECUTE [dbo].[uspPrecapturaRepresentante] {0},{1}  ", (Int16)DBAction.SELECT, ResultID).ToListAsync();

            //return items;
            return await _context.PrecapturaRepresentante.ToListAsync();

        }

        // GET: api/PrecapturaRepresentante/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PrecapturaRepresentante>> GetPrecapturaRepresentante(Int64 id)
        {
            var precapturaDomicilio = await _context.PrecapturaRepresentante.FindAsync(id);

            if (precapturaDomicilio == null)
            {
                return NotFound();
            }

            return precapturaDomicilio;
        }

        [HttpGet]
        [Route("ByID/{PrecapturaRepresentanteID}")]
        public async Task<ActionResult<PrecapturaRepresentantes>> GetPrecapturaRepresentanteID(Int64 PrecapturaRepresentanteID)
        {
            try
            {

                var precapturaRepresentante = from R in _context.PrecapturaRepresentante
                                              join Pers in _context.Set<Personalidad>() on R.PersonalidadID equals Pers.PersonalidadID into PersoLeft
                                              from Personali in PersoLeft.DefaultIfEmpty()
                                              join TIenL in _context.Set<TipoIdentificacion>() on R.TipoIdentificacionID equals TIenL.TipoIdentificacionID into TIenLLeft
                                              from TIeLinea in TIenLLeft.DefaultIfEmpty()
                                              where R.PrecapturaRepresentanteID == PrecapturaRepresentanteID && R.Activo == 1
                                              select new PrecapturaRepresentantes()
                                              {
                                                  PrecapturaRepresentanteID = R != null && R.PrecapturaRepresentanteID > 0 ? R.PrecapturaRepresentanteID : 0,
                                                  Nombre = R != null && R.Nombre != null ? R.Nombre : "",
                                                  PrimerApellido = R != null && R.PrimerApellido != null ? R.PrimerApellido : "",
                                                  SegundoApellido = R != null && R.SegundoApellido != null ? R.SegundoApellido : "",
                                                  TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = (short)(R.TipoIdentificacionID > 0 ? R.TipoIdentificacionID : 0), Nombre = TIeLinea.Nombre },
                                                  NumeroIdentificacion = R != null && R.NumeroIdentificacion != null ? R.NumeroIdentificacion : "",
                                                  Observacion = R.Observacion != null ? R.Observacion : "",
                                                  Personalidad = new Personalidad() { PersonalidadID = (short)(R.PersonalidadID > 0 ? R.PersonalidadID : 0), Nombre = Personali.Nombre },                                          
                                              };



                PrecapturaRepresentantes r = new PrecapturaRepresentantes();
                if (precapturaRepresentante.Any())
                {
                    var pr = await precapturaRepresentante.ToListAsync();

                    r.PrecapturaRepresentanteID = pr.FirstOrDefault().PrecapturaRepresentanteID;
                    r.Nombre = pr.FirstOrDefault().Nombre;
                    r.PrimerApellido = pr.FirstOrDefault().PrimerApellido;
                    r.SegundoApellido = pr.FirstOrDefault().SegundoApellido;
                    r.TipoIdentificacion = pr.FirstOrDefault().TipoIdentificacion;
                    r.NumeroIdentificacion = pr.FirstOrDefault().NumeroIdentificacion;
                    r.Observacion = pr.FirstOrDefault().Observacion;
                    r.Personalidad = pr.FirstOrDefault().Personalidad;
                }
                return r;
            }
            catch (Exception ex)
            { return null; }
        }

        // PUT: api/PrecapturaRepresentante/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPrecapturaRepresentante(Int64 id, PrecapturaRepresentante precapturaRepresentante)
        {
            if (id != precapturaRepresentante.PrecapturaRepresentanteID)
            {
                return BadRequest();
            }

            _context.Entry(precapturaRepresentante).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrecapturaRepresentanteExists(id))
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

        // POST: api/PrecapturaRepresentante
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PrecapturaRepresentante>> PostPrecapturaRepresentante(PrecapturaRepresentante precapturaRepresentante)
        {
            _context.PrecapturaRepresentante.Add(precapturaRepresentante);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPrecapturaRepresentante", new { id = precapturaRepresentante.PrecapturaRepresentanteID }, precapturaRepresentante);
        }

        // DELETE: api/PrecapturaRepresentante/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePrecapturaRepresentante(Int64 id)
        {
            var precapturaDomicilio = await _context.PrecapturaRepresentante.FindAsync(id);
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
                if (!PrecapturaRepresentanteExists(id))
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

        private bool PrecapturaRepresentanteExists(Int64 id)
        {
            return _context.PrecapturaRepresentante.Any(e => e.PrecapturaRepresentanteID == id);
        }

    }
}
