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
    public class EquipoController : ControllerBase
    {
        private readonly CCLContext _context;

        public EquipoController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Equipo
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Equipo>>> GetEquipo()
        {
            return await _context.Equipo.ToListAsync();
        }

        // GET: api/Equipo/
        [HttpGet("{id}")]
        public async Task<ActionResult<Equipo>> GetEquipo(long? id)
        {
            var equipo = await _context.Equipo.FindAsync(id);

            if (equipo == null)
            {
                return NotFound();
            }
            return equipo;
        }

        [HttpGet]
        [Route("ByNombre/{Nombre}")]
        public async Task<ActionResult<Equipo>> GetByNombre(string Nombre)
        {
            try
            {
                var eq = from E in _context.Equipo
                         where E.Nombre == Nombre 
                         && E.Activo == 1
                                  select new Equipo()
                                  {
                                      EquipoID = E.EquipoID,
                                      Nombre = E.Nombre,
                                      IP = E.IP,
                                      UsuarioID = E.UsuarioID,
                                      SedeID = E.SedeID,    
                                  };


                if (eq == null)
                {
                    return null;
                }
                else
                {
                    Equipo e = new Equipo();
                    if (eq.Any())
                    {
                        var equip = await eq.ToListAsync();

                        e.EquipoID = eq.FirstOrDefault().EquipoID;
                        e.Nombre = eq.FirstOrDefault().Nombre;
                        e.IP = eq.FirstOrDefault().IP;
                        e.UsuarioID = eq.FirstOrDefault().UsuarioID;
                        e.SedeID = eq.FirstOrDefault().SedeID;     
                    }
                    return e;
                }

            }
            catch (Exception ex)
            {
                return null;
            }

        }

        [HttpGet("GetEquipoSede/{SedeID}")]
        public async Task<ActionResult<IEnumerable<Equipo>>> GetEquipoSede(Int16? SedeID)
        {
            List<Equipo> lstEquipo = new List<Equipo>();

            var lstEq = from E in _context.Equipo
                        where E.SedeID == SedeID && E.Activo == 1
                        join Usu in _context.Set<Usuario>() on E.UsuarioID equals Usu.UsuarioID into UsuLeft
                        from U in UsuLeft.DefaultIfEmpty()
                        join Se in _context.Set<Sede>() on E.SedeID equals Se.SedeID into SeLeft
                        from S in SeLeft.DefaultIfEmpty()
                        select new Equipo
                        {
                            EquipoID = E.EquipoID,
                            Nombre = E.Nombre,
                            IP = E.IP,
                            UsuarioID = E.UsuarioID,
                            SedeID = E.SedeID,
                        };
            lstEquipo = await lstEq.ToListAsync();
            return lstEquipo;
        }

        // POST: api/Equipo
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Equipo>> PostEquipo(Equipo equipo)
        {
            if (equipo.EquipoID > 0)
            {
                _context.Entry(equipo).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetEquipo", new { id = equipo.EquipoID }, equipo);
            }
            else
            {
                _context.Equipo.Add(equipo);
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetEquipo", new { id = equipo.EquipoID }, equipo);
            }
        }

        // DELETE: api/Equipo/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEquipo(long? id)
        {
            var equipo = await _context.Equipo.FindAsync(id);
            if (equipo == null)
            {
                return NotFound();
            }
            else
            {
                equipo.Activo = 0;
                _context.Entry(equipo).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetEquipo", new { id = equipo.EquipoID }, equipo);
            }
        }

        private bool EquipoExists(long? id)
        {
            return _context.Equipo.Any(e => e.EquipoID == id);
        }
    }
}
