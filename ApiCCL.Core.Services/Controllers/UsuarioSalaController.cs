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
    public class UsuarioSalaController : ControllerBase
    {
        private readonly CCLContext _context;

        public UsuarioSalaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/UsuarioSala
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioSala>>> GetUsuarioSala()
        {
            return await _context.UsuarioSala.ToListAsync();
        }



        // GET: api/Conciliador/1/1
        [HttpGet]
        [Route("GetUsuarioSalaXUsr/{Usr}/{SalaID}")]
        public async Task<ActionResult<UsuarioSala>> GetUsuarioSalaXUsr(string Usr, Int16 SalaID)
        {

            UsuarioSala USA = new UsuarioSala();

            var usuarioSala = from US in _context.UsuarioSala
                                join S in _context.Set<Sala>() on US.SalaID equals S.SalaID
                                join U in _context.Set<Usuario>() on US.UsuarioID equals U.UsuarioID
                                
                                where U.Usr == Usr && S.SalaID == SalaID && US.Activo == 1
                                select new UsuarioSala()
                                {
                                    UsuarioSalaID = US.UsuarioSalaID,
                                    Usuario = new Usuario() { Usr= (U != null ? U.Usr : ""), UsuarioID = (U != null ? U.UsuarioID : 0) },
                                    SalaID = SalaID,
                                    UsuarioCaptura = US.UsuarioCaptura,
                                    FechaCaptura = US.FechaCaptura,
                                    UsuarioModifico = US.UsuarioModifico,
                                    FechaModifico = US.FechaModifico,
                                    Activo = US.Activo,
                                    
                                    Sala = new Sala()
                                    {
                                        SalaID = (S != null ? S.SalaID : Int16.Parse("0")),
                                        Nombre = (S != null && S.Nombre != null ? S.Nombre : ""),
                                        Activo = (S != null ? S.Activo : 0),
                                        SedeID = (S != null ? S.SedeID : Int16.Parse("0"))
                                    },

                                };


            if (usuarioSala != null)
            {
                var lst = await usuarioSala.ToListAsync() ;
                USA = lst.FirstOrDefault() ;
            }

            return USA;
        }


        // GET: api/UsuarioSala/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioSala>> GetUsuarioSala(short? id)
        {
            var usuarioSala = await _context.UsuarioSala.FindAsync(id);

            if (usuarioSala == null)
            {
                return NotFound();
            }

            return usuarioSala;
        }


        // PUT: api/UsuarioSala/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsuarioSala(short? id, UsuarioSala usuarioSala)
        {
            if (id != usuarioSala.UsuarioSalaID)
            {
                return BadRequest();
            }

            _context.Entry(usuarioSala).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UsuarioSalaExists(id))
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

        // POST: api/UsuarioSala
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<UsuarioSala>> PostUsuarioSala(UsuarioSala usuarioSala)
        {
            _context.UsuarioSala.Add(usuarioSala);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetUsuarioSala", new { id = usuarioSala.UsuarioSalaID }, usuarioSala);
        }

        // DELETE: api/UsuarioSala/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuarioSala(short? id)
        {
            var usuarioSala = await _context.UsuarioSala.FindAsync(id);
            if (usuarioSala == null)
            {
                return NotFound();
            }

            _context.UsuarioSala.Remove(usuarioSala);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UsuarioSalaExists(short? id)
        {
            return _context.UsuarioSala.Any(e => e.UsuarioSalaID == id);
        }
    }
}
