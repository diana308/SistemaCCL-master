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
    public class VentanillaController : ControllerBase
    {
        private readonly CCLContext _context;

        public VentanillaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Ventanilla
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ventanilla>>> GetVentanilla()
        {
            //Int64 ResultID = 0; // new Guid();
            //List<Ventanilla> items = await _context.Ventanilla.FromSqlRaw("EXECUTE [dbo].[uspVentanilla] {0},{1}  ", (Int16)DBAction.SELECT, ResultID).ToListAsync();

            //return items;
            return await _context.Ventanilla.ToListAsync();

        }


        // GET: api/Ventanilla/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Ventanilla>> GetVentanilla(Int64 id)
        {
            var precapturaDomicilio = await _context.Ventanilla.FindAsync(id);

            if (precapturaDomicilio == null)
            {
                return NotFound();
            }

            return precapturaDomicilio;
        }

        // PUT: api/Ventanilla/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutVentanilla(Int64 id, Ventanilla ventanilla)
        {
            if (id != ventanilla.VentanillaID)
            {
                return BadRequest();
            }

            _context.Entry(ventanilla).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VentanillaExists(id))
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


        [HttpGet("GetVentanillaSede/{SedeID}")]
        public async Task<ActionResult<IEnumerable<Ventanilla>>> GetVentanillaSede(Int16? SedeID)
        {
            List<Ventanilla> ventanilla = new List<Ventanilla>();

            var ven = from V in _context.Ventanilla
                     where V.SedeID == SedeID
                     select new Ventanilla()
                     {
                         VentanillaID = V.VentanillaID,
                         ApiSecret = V.ApiSecret,
                         ApiKey = V.ApiKey,
                         UsuarioID = V.UsuarioID,
                         SedeID = V.SedeID, 
                         Ultima = V.Ultima, 
                         Correo = V.Correo,
                         Activo = V.Activo,
                         UsuarioCaptura = V.UsuarioCaptura,
                         FechaCaptura = V.FechaCaptura,
                         UsuarioModifico = V.UsuarioCaptura,
                         FechaModifico = V.FechaCaptura,
                         Nombre = V.Nombre,
                     };

            return ven.ToList();

        }

        [HttpGet("GetVentanillaSedeUsuario/{SedeID}/{UsuarioID}")]
        public async Task<ActionResult<Ventanilla>> GetVentanillaSede(Int16? SedeID, Int64? UsuarioID)
        {
            var ven = from V in _context.Ventanilla
                      where V.SedeID == SedeID
                      && V.UsuarioID == UsuarioID
                      select new Ventanilla()
                      {
                          VentanillaID = V.VentanillaID,
                          ApiSecret = V.ApiSecret,
                          ApiKey = V.ApiKey,
                          UsuarioID = V.UsuarioID,
                          SedeID = V.SedeID,
                          Ultima = V.Ultima,
                          Correo = V.Correo,
                          Activo = V.Activo,
                          UsuarioCaptura = V.UsuarioCaptura,
                          FechaCaptura = V.FechaCaptura,
                          UsuarioModifico = V.UsuarioCaptura,
                          FechaModifico = V.FechaCaptura,
                          Nombre = V.Nombre,
                      };      

            Ventanilla ventanilla = new Ventanilla();
            if (ven.Any())
            {
                var v = await ven.ToListAsync();
                ventanilla.VentanillaID = v.FirstOrDefault().VentanillaID;
                ventanilla.UsuarioID = v.FirstOrDefault().UsuarioID;

            }
            if (ventanilla == null)
            {
                return NotFound();
            }

            return ventanilla;


        }

        // POST: api/Ventanilla
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Ventanilla>> PostVentanilla(Ventanilla ventanilla)
        {
            _context.Ventanilla.Add(ventanilla);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetVentanilla", new { id = ventanilla.VentanillaID }, ventanilla);
        }

        //// DELETE: api/Ventanilla/5
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteVentanilla(Guid id)
        //{
        //    var ventanilla = await _context.Ventanilla.FindAsync(id);
        //    if (ventanilla == null)
        //    {
        //        return NotFound();
        //    }

        //    ventanilla.Activo = 0;
        //    _context.Entry(ventanilla).State = EntityState.Modified;

        //    try
        //    {
        //        await _context.SaveChangesAsync();
        //    }
        //    catch (DbUpdateConcurrencyException)
        //    {
        //        if (!VentanillaExists(id))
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

        private bool VentanillaExists(Int64 id)
        {
            return _context.Ventanilla.Any(e => e.VentanillaID == id);
        }

    }
}
