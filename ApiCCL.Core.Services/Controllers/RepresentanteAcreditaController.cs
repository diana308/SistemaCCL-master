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
    public class RepresentanteAcreditaController : ControllerBase
    {
        private readonly CCLContext _context;

        public RepresentanteAcreditaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/RepresentanteAcredita
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RepresentanteAcredita>>> GetRepresentanteAcredita()
        {
            return await _context.RepresentanteAcredita.ToListAsync();
        }

        // GET: api/RepresentanteAcredita/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RepresentanteAcredita>> GetRepresentanteAcredita(int id)
        {
            var rol = await _context.RepresentanteAcredita.FindAsync(id);

            if (rol == null)
            {
                return NotFound();
            }

            return rol;
        }

        [HttpGet("PorRepresentante/{RepresentanteID}")]
        public async Task<ActionResult<IEnumerable<RepresentanteAcredita>>> GetRepresentanteAcredita(Int64 RepresentanteID)
        {
            try
            {
                var representanteAcredita = from RA in _context.RepresentanteAcredita
                             where RA.RepresentanteID == RepresentanteID
                             && RA.Activo == 1
                             select new RepresentanteAcredita()
                             {
                                 RepresentanteAcreditaID = RA.RepresentanteAcreditaID,
                                 RepresentanteID = RA.RepresentanteID,
                                 PersonalidadID = RA.PersonalidadID,
                                 Numero = RA.Numero,
                                 FechaCartaPoder = RA.FechaCartaPoder,
                                 Notario = RA.Notario,
                                 NumNotaria = RA.NumNotaria,
                                 MunicipioID = RA.MunicipioID,
                                 EntidadID =  RA.EntidadID,
                                 Otorgante =  RA.Otorgante,
                                 Puesto = RA.Puesto,
                                 FechaEscritura = RA.FechaEscritura,
                                 Activo =  RA.Activo,
                                 UsuarioCaptura = RA.UsuarioCaptura,
                                 FechaCaptura = RA.FechaCaptura,
                                 UsuarioModifico = RA.UsuarioCaptura,
                                 FechaModifico = RA.FechaCaptura
                             };
                var repre = await representanteAcredita.ToListAsync();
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
        //public async Task<IActionResult> PostRepresentanteAcredita(Int64 id, RepresentanteAcredita representanteAcredita)
        //{
        //    if (id != representanteAcredita.RepresentanteAcreditaID)
        //    {
        //        return BadRequest();
        //    }

        //    _context.Entry(representanteAcredita).State = EntityState.Modified;

        //    try
        //    {
        //        await _context.SaveChangesAsync();
        //    }
        //    catch (DbUpdateConcurrencyException)
        //    {
        //        if (!RepresentanteAcreditaExists(id))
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

        // POST: api/RepresentanteAcredita
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<RepresentanteAcredita>> PostRepresentanteAcredita(RepresentanteAcredita representanteAcredita)
        {
            representanteAcredita.Numero = representanteAcredita.Numero == "_" ? null : representanteAcredita.Numero;
            representanteAcredita.Otorgante = representanteAcredita.Otorgante == "_" ? null : representanteAcredita.Otorgante;
            representanteAcredita.FechaCartaPoder = representanteAcredita.FechaCartaPoder == DateTime.MinValue ? null : representanteAcredita.FechaCartaPoder;
            representanteAcredita.Notario = representanteAcredita.Notario == "_" ? null : representanteAcredita.Notario;
            representanteAcredita.NumNotaria = representanteAcredita.NumNotaria == 0 ? null : representanteAcredita.NumNotaria;
            representanteAcredita.MunicipioID = representanteAcredita.MunicipioID == "_" ? null : representanteAcredita.MunicipioID;
            representanteAcredita.EntidadID = representanteAcredita.EntidadID == "_" ? null : representanteAcredita.EntidadID;
            representanteAcredita.Puesto = representanteAcredita.Puesto == "_" ? null : representanteAcredita.Puesto;
            representanteAcredita.FechaEscritura = representanteAcredita.FechaEscritura == DateTime.MinValue ? null : representanteAcredita.FechaEscritura;
            
            _context.RepresentanteAcredita.Add(representanteAcredita);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRepresentanteAcredita", new { id = representanteAcredita.RepresentanteAcreditaID }, representanteAcredita);

        }

        //// DELETE: api/RepresentanteAcredita/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRepresentanteAcredita(Int64 id)
        {
            var representanteAcredita = await _context.RepresentanteAcredita.FindAsync(id);
            if (representanteAcredita == null)
            {
                return NotFound();
            }

            representanteAcredita.Activo = 0;
            _context.Entry(representanteAcredita).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RepresentanteAcreditaExists(id))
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
   


        private bool RepresentanteAcreditaExists(Int64 id)
        {
            return _context.RepresentanteAcredita.Any(e => e.RepresentanteAcreditaID == id);
        }
    }
}
