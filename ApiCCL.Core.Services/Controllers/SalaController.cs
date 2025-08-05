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
    public class SalaController : ControllerBase
    {
        private readonly CCLContext _context;

        public SalaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Sala
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Sala>>> GetSala()
        {
            return await _context.Sala.ToListAsync();
        }

        // GET: api/Sala/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Sala>> GetSala(short id)
        {
            var sala = await _context.Sala.FindAsync(id);

            if (sala == null)
            {
                return NotFound();
            }

            return sala;
        }

        [HttpGet]
        [Route("GetSalaConciliador/{ConciliadorId}")]
        public async Task<ActionResult<Sala>> GetSalaConciliador(Int16 ConciliadorId)
        {
            Sala s = new Sala();

            var sala = from C in _context.Conciliador
                         join S in _context.Set<Sala>() on C.ConciliadorID equals S.ConciliadorID
                         where C.ConciliadorID == ConciliadorId
                         select new Sala()
                         {
                             SalaID = S.SalaID,
                             Activo = S.Activo,
                             Nombre = S.Nombre,
                             SedeID = S.SedeID,
                             ConciliadorID = S.ConciliadorID,
                             Conciliador  = new Conciliador() { ConciliadorID = C.ConciliadorID, Nombre = C.Nombre, PrimerApellido = C.PrimerApellido, SegundoApellido = C.SegundoApellido, NombreCompleto = C.Nombre + " " + C.PrimerApellido + " " + C.SegundoApellido, Activo = C.Activo }
                         };
            if (sala == null)
            {
                return NotFound();
            }
            else
            {
                var Salas = sala.ToListAsync();
                if (Salas != null)
                {                    
                    foreach (Sala sa in Salas.Result)
                    {
                        s = sa;
                    }
                }

            }

            return s;
        }

        [HttpGet]
        [Route("GetCatalogBySede/{SedeID}")]
        public async Task<ActionResult<IEnumerable<Sala>>> GetCatalogBySede(Int16 SedeID)
        {           

            var salas = from Se in _context.Set<Sede>()
                        join S in _context.Set<Sala>() on Se.SedeID equals S.SedeID
                        join C in _context.Set<Conciliador>() on S.ConciliadorID equals C.ConciliadorID
                        where S.Activo == 1 && S.SedeID == SedeID
                        select new Sala()
                        {
                            SalaID = S.SalaID,
                            Activo = S.Activo,
                            Nombre = S.Nombre,
                            SedeID = S.SedeID,
                            ConciliadorID = S.ConciliadorID,
                            Conciliador = new Conciliador() { ConciliadorID = C.ConciliadorID, Nombre = C.Nombre, PrimerApellido = C.PrimerApellido, SegundoApellido = C.SegundoApellido, NombreCompleto = C.Nombre + " " + C.PrimerApellido + " " + C.SegundoApellido, Activo = C.Activo }
                        };
            if (salas == null)
            {
                return NotFound();
            }

            var lsal = await salas.ToListAsync();
            return lsal;
        }


        [HttpGet]
        [Route("GetCatalogBySedeUltima/{SedeID}")]
        public async Task<ActionResult<IEnumerable<Sala>>> GetCatalogBySedeUltima(Int16 SedeID)
        {
            var salamax = from Sa in _context.Set<Sala>()
                          where Sa.Ultima == true && Sa.SedeID == SedeID
                          select new Sala()
                          {
                              SalaID = Sa.SalaID
                          };
            var lsal = salamax.ToList();
            Int16 SMax = lsal != null && lsal.Count >0 ? lsal[0].SalaID : Int16.Parse("0");

            var salasMenores = from Sa in _context.Set<Sala>()
                         join Se in _context.Set<Sede>() on Sa.SedeID equals Se.SedeID
                         join Conc in _context.Set<Conciliador>() on Sa.ConciliadorID equals Conc.ConciliadorID
                         where Sa.SedeID == SedeID && Sa.Activo == 1 && Sa.SalaID <= SMax                          
                         select new Sala()
                         {
                             SalaID = Sa.SalaID,
                             Nombre = Sa.Nombre,
                             Activo = Sa.Activo,
                             SedeID = Sa.SedeID,
                             Ultima = Sa.Ultima, 
                             UsuarioCaptura = Sa.UsuarioCaptura,
                             FechaCaptura = Sa.FechaCaptura,
                             UsuarioModifico = Sa.UsuarioModifico,
                             FechaModifico = Sa.FechaModifico,
                             ConciliadorID = Sa.ConciliadorID,
                             Conciliador = new Conciliador() { Nombre = Conc.Nombre, PrimerApellido = Conc.PrimerApellido, SegundoApellido = Conc.SegundoApellido },                           
                             Orden = 2
                         };

            var salasMayores = from Sa in _context.Set<Sala>()
                               join Se in _context.Set<Sede>() on Sa.SedeID equals Se.SedeID
                               join Conc in _context.Set<Conciliador>() on Sa.ConciliadorID equals Conc.ConciliadorID
                               where Sa.SedeID == SedeID && Sa.Activo == 1 && Sa.SalaID > SMax
                               select new Sala()
                               {
                                   SalaID = Sa.SalaID,
                                   Nombre = Sa.Nombre,
                                   Activo = Sa.Activo,
                                   SedeID = Sa.SedeID,
                                   Ultima = Sa.Ultima,
                                   UsuarioCaptura = Sa.UsuarioCaptura,
                                   FechaCaptura = Sa.FechaCaptura,
                                   UsuarioModifico = Sa.UsuarioModifico,
                                   FechaModifico = Sa.FechaModifico,
                                   ConciliadorID = Sa.ConciliadorID,
                                   Conciliador = new Conciliador() { Nombre = Conc.Nombre, PrimerApellido = Conc.PrimerApellido, SegundoApellido = Conc.SegundoApellido },
                                   Orden = 1

                               };

            return salasMayores.Union(salasMenores).OrderBy(x => x.Orden).ToList();

            //return await _context.Sala.FromSqlRaw("EXECUTE [dbo].[uspSala] {0},{1},{2},{3},{4}", (Int16)DBAction.BUSCAR_PRIMERA, null, null, SedeID, 1).ToListAsync();

        }

        // PUT: api/Sala/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSala(short id, Sala sala)
        {
            if (id != sala.SalaID)
            {
                return BadRequest();
            }

            _context.Entry(sala).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SalaExists(id))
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

        // POST: api/Sala
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Sala>> PostSala(Sala sala)
        {
            _context.Sala.Add(sala);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetSala", new { id = sala.SalaID }, sala);
        }

        // DELETE: api/Sala/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSala(short id)
        {
            var sala = await _context.Sala.FindAsync(id);
            if (sala == null)
            {
                return NotFound();
            }

            _context.Sala.Remove(sala);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SalaExists(short id)
        {
            return _context.Sala.Any(e => e.SalaID == id);
        }
    }
}
