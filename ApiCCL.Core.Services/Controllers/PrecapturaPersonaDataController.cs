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
    public class PrecapturaPersonaDataController : ControllerBase
    {
        private readonly CCLContext _context;

        public PrecapturaPersonaDataController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Persona
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrecapturaPersonaData>>> GetPrecapturaPersonaData()
        {
            //Guid ResultID = new Guid();
            //List<Persona> items = await _context.Persona.FromSqlRaw("EXECUTE [dbo].[uspPersona] {0},{1}  ", (Int16)DBAction.SELECT, ResultID ).ToListAsync();

            //return items;
            return await _context.PrecapturaPersonaData.ToListAsync();

        }

        // GET: api/Persona/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PrecapturaPersonaData>> GetPrecapturaPersona(Guid id)
        {
            var precapturaPersona = await _context.PrecapturaPersonaData.FindAsync(id);

            if (precapturaPersona == null)
            {
                return NotFound();
            }

            return precapturaPersona;
        }

        // PUT: api/Persona/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut]
        public async Task<IActionResult> PutPrecapturaPersonaData(PrecapturaPersonaData precapturaPersona)
        {
            _context.PrecapturaPersonaData.Add(precapturaPersona);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPrecapturaPersona", new { PrecapturaPersonaID = precapturaPersona.PrecapturaPersonaID }, precapturaPersona);
            //if (id != precapturaPersona.PrecapturaPersonaID)
            //{
            //    return BadRequest();
            //}

            //_context.Entry(precapturaPersona).State = EntityState.Modified;

            //try
            //{
            //    await _context.SaveChangesAsync();
            //}
            //catch (DbUpdateConcurrencyException)
            //{
            //    if (!PrecapturaPersonaExists(id))
            //    {
            //        return NotFound();
            //    }
            //    else
            //    {
            //        throw;
            //    }
            //}

            //return NoContent();
        }

        // POST: api/Persona
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PrecapturaPersonaData>> PostPrecapturaPersona(PrecapturaPersonaData precapturaPersona)
        {
            //_context.PrecapturaPersona.Add(precapturaPersona);
            //await _context.SaveChangesAsync();

            //return CreatedAtAction("GetPersona", new { id = precapturaPersona.PrecapturaPersonaID }, precapturaPersona);
            _context.PrecapturaPersonaData.Add(precapturaPersona);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPrecapturaPersona", new { PrecapturaPersonaID = precapturaPersona.PrecapturaPersonaID }, precapturaPersona);

        }

        // DELETE: api/Persona/5
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeletePersona(Guid id)
        //{
        //    var persona = await _context.Persona.FindAsync(id);
        //    if (persona == null)
        //    {
        //        return NotFound();
        //    }

        //    _context.Persona.Remove(persona);
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}

        private bool PrecapturaPersonaExists(Guid id)
        {
            return _context.PrecapturaPersonaData.Any(e => e.PrecapturaPersonaID == id);
        }

        [HttpGet]
        [Route("GetPersonaCatalog")]
        public async Task<ActionResult<IEnumerable<PrecapturaPersonaData>>> GetPrecapturaPersonaCatalog()
        {

            Guid ResulID = new Guid();
            List<PrecapturaPersonaData> items = await _context.PrecapturaPersona.FromSqlRaw("EXECUTE [dbo].[uspPersona] {0} , {1}  ", (Int16)DBAction.SELECT, ResulID).ToListAsync();
            //if (items != null && items.Count() > 0)
            //{
            //    item = items.FirstOrDefault(i => i.CUENTAUSUARIO == USUARIO);
            //}
            return items;
        }

        [HttpGet]
        [Route("GetPersonaCatValue")]
        public async Task<ActionResult<IEnumerable<PrecapturaPersonaData>>> GetPrecapturaPersonaCatValue()
        {

            Guid ResulID = new Guid();
            List<PrecapturaPersonaData> items = await _context.PrecapturaPersona.FromSqlRaw("EXECUTE [dbo].[uspPersona] {0} , {1}  ", (Int16)DBAction.SELECT, ResulID).ToListAsync();
            //if (items != null && items.Count() > 0)
            //{
            //    item = items.FirstOrDefault(i => i.CUENTAUSUARIO == USUARIO);
            //}
            return items;
        }

        // GET: api/Persona/SAHA750914HGTNRR09
        //[HttpGet("GetPrecapturaPersonaByCURP/{curp}")]
        //public async Task<ActionResult<Persona>> GetPrecapturaPersonaByCURP(string curp)
        //{
        //    Persona persona = new Persona();
        //    Guid ResulID = new Guid();
        //    List<Persona> personas = await _context.Persona.FromSqlRaw("EXECUTE [dbo].[uspPersona] {0} , {1}, {2},{3},{4},{5},{6}  ", (Int16)DBAction.BUSCAR, ResulID, null, null, null, null, curp).ToListAsync();

        //    if (personas == null || personas.Count == 0)
        //    {
        //        return NotFound();
        //    }

        //    return personas.First<Persona>();
        //}

        //[HttpGet]
        //[Route("GetPersonaByNombre/{Nombre}/{PrimerApellido}/{SegundoApellido}")]
        //public async Task<ActionResult<Persona>> GetPersonaByNombre(string Nombre, string PrimerApellido, string SegundoApellido)
        //{
        //    Persona persona = new Persona();
        //    Guid ResulID = new Guid();
        //    List<Persona> personas = await _context.Persona.FromSqlRaw("EXECUTE [dbo].[uspPersona] {0}, {1}, {2}, {3}, {4}, {5}  ", (Int16)DBAction.BUSCAR, ResulID, null, Nombre, PrimerApellido, SegundoApellido).ToListAsync();

        //    if (personas == null || personas.Count == 0)
        //    {
        //        return NotFound();
        //    }

        //    return personas.First<Persona>();
        //}

        //[HttpGet]
        //[Route("GetPersonaByPersonaID/{PersonaID}")]
        //public async Task<ActionResult<Persona>> GetPersonaByPersonaID(string PersonaID)
        //{
        //    Persona persona = new Persona();
        //    Guid ResulID = new Guid();
        //    List<Persona> personas = await _context.Persona.FromSqlRaw("EXECUTE [dbo].[uspPersona] {0}, {1}, {2}  ", (Int16)DBAction.BUSCAR, ResulID, PersonaID).ToListAsync();

        //    if (personas == null || personas.Count == 0)
        //    {
        //        return NotFound();
        //    }

        //    return personas.First<Persona>();
        //}

    }
}
