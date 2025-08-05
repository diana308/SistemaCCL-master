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
    public class PrecapturaRepresentanteAcreditaController : ControllerBase
    {
        private readonly CCLContext _context;

        public PrecapturaRepresentanteAcreditaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/PrecapturaRepresentanteAcredita
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrecapturaRepresentanteAcredita>>> GetPrecapturaRepresentanteAcredita()
        {
            return await _context.PrecapturaRepresentanteAcredita.ToListAsync();
        }

        // GET: api/PrecapturaRepresentanteAcredita/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PrecapturaRepresentanteAcredita>> GetPrecapturaRepresentanteAcredita(int id)
        {
            var rol = await _context.PrecapturaRepresentanteAcredita.FindAsync(id);

            if (rol == null)
            {
                return NotFound();
            }

            return rol;
        }

        [HttpGet]
        [Route("ByID/{PrecapturaRepresentanteAcreditaID}")]
        public async Task<ActionResult<PrecapturaRepresentanteAcreditas>> GetPrecapturaRepresentanteAcreditaID(Int64 PrecapturaRepresentanteAcreditaID)
        {
            try
            {

                var precapturaRepresentanteAcredita = from RA in _context.PrecapturaRepresentanteAcredita
                                              join Pers in _context.Set<Personalidad>() on RA.PersonalidadID equals Pers.PersonalidadID into PersoLeft
                                              from Personali in PersoLeft.DefaultIfEmpty()

                                              join ER in _context.Set<Entidad>() on RA.EntidadID equals ER.EntidadID into ERLeft
                                              from EntR in ERLeft.DefaultIfEmpty()
                                              join MR in _context.Set<Municipio>() on RA.MunicipioID equals MR.MunicipioID into MRLeft
                                              from MunR in MRLeft.DefaultIfEmpty()

                                              where RA.PrecapturaRepresentanteAcreditaID == PrecapturaRepresentanteAcreditaID && RA.Activo == 1
                                              select new PrecapturaRepresentanteAcreditas()
                                              {
                                                  PrecapturaRepresentanteAcreditaID = RA != null && RA.PrecapturaRepresentanteAcreditaID > 0 ? RA.PrecapturaRepresentanteAcreditaID : Convert.ToInt64(0),
                                                  Personalidad = new Personalidad() { PersonalidadID = RA.PersonalidadID ?? Convert.ToInt16(0), Nombre = Personali.Nombre },
                                                  Numero = RA != null && RA.Numero != null ? RA.Numero : "",
                                                  FechaCartaPoder = RA.FechaCartaPoder,
                                                  Notario = RA != null && RA.Notario != null ? RA.Notario : "",
                                                  NumNotaria = RA != null && RA.NumNotaria != null ? RA.NumNotaria : Convert.ToInt16(0),
                                                  Municipio = new Municipio() { MunicipioID = RA.MunicipioID ?? null, Nombre = MunR.Nombre },
                                                  Entidad = new Entidad() { EntidadID = RA.EntidadID ?? null, Nombre = EntR.Nombre },
                                                  Otorgante = RA != null && RA.Otorgante != null ? RA.Otorgante : "",
                                                  Puesto = RA != null && RA.Puesto != null ? RA.Puesto : "",
                                                  FechaEscritura = RA.FechaEscritura,
                                              };



                PrecapturaRepresentanteAcreditas ra = new PrecapturaRepresentanteAcreditas();
                if (precapturaRepresentanteAcredita.Any())
                {
                    var pra = await precapturaRepresentanteAcredita.ToListAsync();

                    ra.PrecapturaRepresentanteAcreditaID = pra.FirstOrDefault().PrecapturaRepresentanteAcreditaID;
                    ra.Personalidad = pra.FirstOrDefault().Personalidad;
                    ra.Numero = pra.FirstOrDefault().Numero;
                    ra.FechaCartaPoder = pra.FirstOrDefault().FechaCartaPoder;
                    ra.Notario = pra.FirstOrDefault().Notario;
                    ra.NumNotaria = pra.FirstOrDefault().NumNotaria;
                    ra.Municipio = pra.FirstOrDefault().Municipio;
                    ra.Entidad = pra.FirstOrDefault().Entidad;
                    ra.Otorgante = pra.FirstOrDefault().Otorgante;
                    ra.Puesto = pra.FirstOrDefault().Puesto;
                    ra.FechaEscritura = pra.FirstOrDefault().FechaEscritura;                                        
                }
                return ra;
            }
            catch (Exception ex)
            { return null; }
        }

        [HttpGet("PorRepresentante/{RepresentanteID}")]
        public async Task<ActionResult<IEnumerable<PrecapturaRepresentanteAcredita>>> GetPrecapturaRepresentanteAcredita(Int64 RepresentanteID)
        {
            try
            {
                var precapturaRepresentanteAcredita = from RA in _context.PrecapturaRepresentanteAcredita
                                                      where RA.PrecapturaRepresentanteID == RepresentanteID
                                                      && RA.Activo == 1
                                                      select new PrecapturaRepresentanteAcredita()
                                                      {
                                                          PrecapturaRepresentanteAcreditaID = RA.PrecapturaRepresentanteAcreditaID,
                                                          PrecapturaRepresentanteID = RA.PrecapturaRepresentanteID,
                                                          PersonalidadID = RA.PersonalidadID,
                                                          Numero = RA.Numero,
                                                          FechaCartaPoder = RA.FechaCartaPoder,
                                                          Notario = RA.Notario,
                                                          NumNotaria = RA.NumNotaria,
                                                          MunicipioID = RA.MunicipioID,
                                                          EntidadID = RA.EntidadID,
                                                          Otorgante = RA.Otorgante,
                                                          Puesto = RA.Puesto,
                                                          FechaEscritura = RA.FechaEscritura,
                                                          Activo = RA.Activo,
                                                          UsuarioCaptura = RA.UsuarioCaptura,
                                                          FechaCaptura = RA.FechaCaptura,
                                                          UsuarioModifico = RA.UsuarioCaptura,
                                                          FechaModifico = RA.FechaCaptura
                                                      };
                var repre = await precapturaRepresentanteAcredita.ToListAsync();
                if (repre == null)
                {
                    return NotFound();
                }
                return repre;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        //[HttpPost("Update/{id}")]
        //public async Task<IActionResult> PostPrecapturaRepresentanteAcredita(Int64 id, PrecapturaRepresentanteAcredita precapturaRepresentanteAcredita)
        //{
        //    if (id != precapturaRepresentanteAcredita.PrecapturaRepresentanteAcreditaID)
        //    {
        //        return BadRequest();
        //    }

        //    _context.Entry(precapturaRepresentanteAcredita).State = EntityState.Modified;

        //    try
        //    {
        //        await _context.SaveChangesAsync();
        //    }
        //    catch (DbUpdateConcurrencyException)
        //    {
        //        if (!PrecapturaRepresentanteAcreditaExists(id))
        //        {
        //            return NotFound();
        //        }
        //        else
        //        {
        //            throw;
        //        }
        //    }

        //    return NoContent();
        //}

        // POST: api/PrecapturaRepresentanteAcredita
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PrecapturaRepresentanteAcredita>> PostPrecapturaRepresentanteAcredita(PrecapturaRepresentanteAcredita precapturaRepresentanteAcredita)
        {
            try
            {
                precapturaRepresentanteAcredita.Numero = precapturaRepresentanteAcredita.Numero == "_" ? null : precapturaRepresentanteAcredita.Numero;
                precapturaRepresentanteAcredita.Otorgante = precapturaRepresentanteAcredita.Otorgante == "_" ? null : precapturaRepresentanteAcredita.Otorgante;
                precapturaRepresentanteAcredita.FechaCartaPoder = precapturaRepresentanteAcredita.FechaCartaPoder == DateTime.MinValue ? null : precapturaRepresentanteAcredita.FechaCartaPoder;
                precapturaRepresentanteAcredita.Notario = precapturaRepresentanteAcredita.Notario == "_" ? null : precapturaRepresentanteAcredita.Notario;
                precapturaRepresentanteAcredita.NumNotaria = precapturaRepresentanteAcredita.NumNotaria == 0 ? null : precapturaRepresentanteAcredita.NumNotaria;
                precapturaRepresentanteAcredita.MunicipioID = precapturaRepresentanteAcredita.MunicipioID == "_" ? null : precapturaRepresentanteAcredita.MunicipioID;
                precapturaRepresentanteAcredita.EntidadID = precapturaRepresentanteAcredita.EntidadID == "_" ? null : precapturaRepresentanteAcredita.EntidadID;
                precapturaRepresentanteAcredita.Puesto = precapturaRepresentanteAcredita.Puesto == "_" ? null : precapturaRepresentanteAcredita.Puesto;
                precapturaRepresentanteAcredita.FechaEscritura = precapturaRepresentanteAcredita.FechaEscritura == DateTime.MinValue ? null : precapturaRepresentanteAcredita.FechaEscritura;


                _context.PrecapturaRepresentanteAcredita.Add(precapturaRepresentanteAcredita);
                await _context.SaveChangesAsync();

                return CreatedAtAction("GetPrecapturaRepresentanteAcredita", new { id = precapturaRepresentanteAcredita.PrecapturaRepresentanteAcreditaID }, precapturaRepresentanteAcredita);
            }
            catch(Exception ex)
            {
                return BadRequest(ex);
            }
        }

        //// DELETE: api/PrecapturaRepresentanteAcredita/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePrecapturaRepresentanteAcredita(Int64 id)
        {
            var precapturaRepresentanteAcredita = await _context.PrecapturaRepresentanteAcredita.FindAsync(id);
            if (precapturaRepresentanteAcredita == null)
            {
                return NotFound();
            }

            precapturaRepresentanteAcredita.Activo = 0;
            _context.Entry(precapturaRepresentanteAcredita).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrecapturaRepresentanteAcreditaExists(id))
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



        private bool PrecapturaRepresentanteAcreditaExists(Int64 id)
        {
            return _context.PrecapturaRepresentanteAcredita.Any(e => e.PrecapturaRepresentanteAcreditaID == id);
        }
    }
}
