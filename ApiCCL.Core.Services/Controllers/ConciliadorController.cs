using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiCCL.Core.Services.Data;
using CCL.Core.BusinessEntities;
using System.Globalization;

namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ConciliadorController : ControllerBase
    {
        private readonly CCLContext _context;

        public ConciliadorController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Conciliador
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Conciliador>>> GetConciliador()
        {
            return await _context.Conciliador.ToListAsync();
        }

        // GET: api/Conciliador/1/1
        [HttpGet]       
        [Route("GetConciliadorSede/{sedeId}/{activo}")]
        public async Task<ActionResult<IEnumerable<Conciliador>>> GetConciliadorSede(Int16 sedeId, Int16 activo)
        {
            //return await _context.Conciliador.FromSqlRaw("EXECUTE [dbo].[uspConciliador] {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", (Int16)DBAction.BUSCAR, null,null,null,null, sedeId,null,null,null,null,activo).ToListAsync();

            List<Conciliador> LstCon = new List<Conciliador>();

            var conciliadores = from C in _context.Conciliador
                         join Sa in _context.Set<Sala>() on C.ConciliadorID equals Sa.ConciliadorID into LeftSa
                         from S in LeftSa.DefaultIfEmpty()
                         join U in _context.Set<Usuario>() on C.UsuarioID equals U.UsuarioID
                         join Sed in _context.Set<Sede>() on C.SedeID equals Sed.SedeID
                         where Sed.SedeID == sedeId && C.Activo == activo
                         select new Conciliador()
                         {
                             ConciliadorID = C.ConciliadorID,
                             Nombre = C.Nombre,
                             PrimerApellido = C.PrimerApellido,
                             SegundoApellido = C.SegundoApellido,
                             NombreCompleto = C.Nombre + ' ' + C.PrimerApellido + ' ' + (C != null ? C.SegundoApellido : ""),
                             UsuarioID = C.UsuarioID,
                             SedeID = C.SedeID,
                             UsuarioCaptura = C.UsuarioCaptura,
                             FechaCaptura = C.FechaCaptura,
                             UsuarioModifico = C.UsuarioModifico,
                             FechaModifico = C.FechaModifico,
                             Activo = C.Activo,
                             Sede = new Sede { Nombre = Sed.Nombre  },                             
                             Sala = new Sala() { SalaID = (S != null ? S.SalaID : Int16.Parse("0")), 
                                                 Nombre = (S != null && S.Nombre != null ? S.Nombre : ""), 
                                                 Activo = (S != null ? S.Activo : 0), 
                                                 SedeID = (S != null ? S.SedeID  : Int16.Parse("0"))},

                         };

           
            if (conciliadores.Any())
            {
                LstCon = await conciliadores.ToListAsync();
            }

            return LstCon;
        }

        // GET: api/Conciliador/1/1
        //Regresa sala y conciliador de sala
        [HttpGet]
        [Route("GetSalaConciliador/{ConciliadorId}")]
        public async Task<ActionResult<Sala>> GetSalaConciliador(Int16 ConciliadorId)
        {
            var cnolab = from C in _context.Conciliador
                         join S in _context.Set<Sala>() on C.ConciliadorID equals S.ConciliadorID
                         where C.ConciliadorID == ConciliadorId
                         select new Conciliador()
                         {
                             ConciliadorID = C.ConciliadorID,
                             Activo = C.Activo,
                             Nombre = C.Nombre,
                             PrimerApellido = C.PrimerApellido, 
                             SegundoApellido = C.SegundoApellido,
                             NombreCompleto = C.Nombre + " " + C.PrimerApellido + " " + C.SegundoApellido,
                             Sala = new Sala() { SalaID = S.SalaID, Nombre= S.Nombre, Activo=S.Activo, SedeID = S.SedeID }
                         };

            Sala sala = new Sala();
            if (cnolab.Any())
            {
                var con = await cnolab.ToListAsync();
                sala = con.FirstOrDefault().Sala;
                sala.Conciliador = new Conciliador();
                sala.Conciliador.ConciliadorID = ConciliadorId;
                sala.ConciliadorID = ConciliadorId;
                
            }
            
            
            return sala;
        }

        /// <summary>
        /// Consulta el conciliador en la fecha enviada en la tabla NoLabora
        /// Consulta que la fecha de no laborar este activa o no de acuerdo al parámetro
        /// </summary>
        /// <param name="ConciliadorId"></param>
        /// <param name="activo"></param>
        /// <param name="anio"></param>
        /// <param name="mes"></param>
        /// <param name="dia"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetConciliadorSalaLabora/{ConciliadorId}/{agenda}/{reagenda}/{activo}/{anio}/{mes}/{dia}")]
        public async Task<ActionResult<Conciliador>> GetConciliadorSalaLabora(Int16 ConciliadorId, Boolean agenda, Boolean reagenda, Int16 activo, Int16 anio, Int16 mes, Int16 dia)
        {
            long ticks = new DateTime(anio, mes, dia, 12, 0, 0, new CultureInfo("en-US", false).Calendar).Ticks;
            DateTime fecha = new DateTime(ticks);

            var cnolab = from C in _context.Conciliador
                         join S in _context.Set<Sala>() on C.ConciliadorID equals S.ConciliadorID
                         join NL in _context.Set<NoLabora>() on C.ConciliadorID equals NL.ConciliadorID
                         where C.ConciliadorID == ConciliadorId  && NL.Activo == activo && NL.Reagenda == reagenda &&
                               NL.Agenda == agenda
                         where NL.Fecha.Value.Year == fecha.Year && NL.Fecha.Value.Month == fecha.Month && NL.Fecha.Value.Day == fecha.Day
                         select new Conciliador()
                         {
                             ConciliadorID = C.ConciliadorID,
                             Nombre = C.Nombre,
                             Activo = C.Activo,
                             PrimerApellido = C.PrimerApellido,
                             SegundoApellido = C.SegundoApellido,
                             NombreCompleto = C.Nombre + ' ' + C.PrimerApellido + ' ' + C.SegundoApellido,
                             Sala = new Sala() { SalaID = S.SalaID, Nombre = S.Nombre, Activo = S.Activo, SedeID = S.SedeID },

                         };

            Conciliador con = new Conciliador();
            if (cnolab.Any())
            {
                var lstcon = await cnolab.ToListAsync();
                con = lstcon.FirstOrDefault();
               
            }


            return con;
        }

        /// <summary>
        /// Conciliadores de la sede , activo, que si laboran en la fecha recibida
        /// </summary>
        /// <param name="sedeId"></param>
        /// <param name="activo"></param>
        /// <param name="fecha"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetConciliadorSedeLabora/{sedeId}/{activo}/{anio}/{mes}/{dia}")]
        public async Task<ActionResult<IEnumerable<Conciliador>>> GetConciliadorSedeLabora(Int16 sedeId, Int16 activo, Int16 anio, Int16 mes, Int16 dia)
        {
            long ticks = new DateTime(anio, mes, dia, 12, 0, 0, new CultureInfo("en-US", false).Calendar).Ticks;
            DateTime fecha = new DateTime(ticks);

            //new DateTime( anio, mes, dia)

            //conciliadores que no laboran en la fecha
            var cnolab = from NL in _context.NoLabora
                            join C in _context.Set<Conciliador>() on NL.ConciliadorID equals C.ConciliadorID
                            join S in _context.Set<Sala>() on C.ConciliadorID equals S.ConciliadorID
                            where NL.Fecha.Value.Year == fecha.Year && NL.Fecha.Value.Month == fecha.Month && NL.Fecha.Value.Day == fecha.Day
                            where NL.Activo == activo && S.Activo.Value == activo && C.SedeID == sedeId && S.SedeID == sedeId
                         select new Conciliador()
                            {                                
                                ConciliadorID = C.ConciliadorID,
                                Nombre = C.Nombre,
                                PrimerApellido = C.PrimerApellido,
                                SegundoApellido = C.SegundoApellido,
                                NombreCompleto = C.Nombre + ' ' + C.PrimerApellido + ' ' + C.SegundoApellido,
                                UsuarioID = C.UsuarioID,
                                SedeID = C.SedeID,
                                UsuarioCaptura = C.UsuarioCaptura,
                                FechaCaptura = C.FechaCaptura,
                                UsuarioModifico = C.UsuarioModifico,
                                FechaModifico = C.FechaModifico,
                                Activo = C.Activo
                            };

            var con = await cnolab.ToListAsync();

            var conciliadores = from C in _context.Set<Conciliador>()
                           join S in _context.Set<Sala>() on C.ConciliadorID equals S.ConciliadorID
                           //join NL in _context.Set<NoLabora>() on C.ConciliadorID equals NL.ConciliadorID
                                //ON Conciliador.ConciliadorID = NL.ConciliadorID  AND DATEDIFF(DAY, NL.Fecha, @Fecha) <> 0
                                orderby C.ConciliadorID descending
                           where C.SedeID == sedeId && S.SedeID == sedeId && S.Activo == 1   // solo salas activas
                                where !con.Contains(C)
                                select new Conciliador()
                           {
                               ConciliadorID = C.ConciliadorID,
                               Nombre = C.Nombre,
                               PrimerApellido = C.PrimerApellido,
                               SegundoApellido = C.SegundoApellido,
                               NombreCompleto  = C.Nombre + ' ' + C.PrimerApellido + ' ' + C.SegundoApellido ,
                               UsuarioID = C.UsuarioID,
                               SedeID = C.SedeID,
                               UsuarioCaptura = C.UsuarioCaptura,
                               FechaCaptura = C.FechaCaptura,
                               UsuarioModifico = C.UsuarioModifico,
                               FechaModifico = C.FechaModifico,
                               Activo = C.Activo                       
                           };
          

            var concil = await conciliadores.ToListAsync();

           // var c = await conciliadores.Except(cnolab).ToListAsync();
            //conciliadores.Except(cnolab).ToListAsync();
            return concil;
        }

        // GET: api/Conciliador/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Conciliador>> GetConciliador(short? id)
        {
            var conciliador = await _context.Conciliador.FindAsync(id);

            if (conciliador == null)
            {
                return NotFound();
            }

            return conciliador;
        }

        [HttpGet]
        [Route("GetConciliadorPorUsu/{nomusuario}")]
        public async Task<ActionResult<Conciliador>> GetConciliadorPorUsu(string nomusuario)
        {           
            var usucon = from C in _context.Conciliador
                         //join S in _context.Set<Sala>() on C.ConciliadorID equals S.ConciliadorID      
                         join U in _context.Set<Usuario>() on C.UsuarioID equals U.UsuarioID 
                         where U.Usr == nomusuario                          
                         select new Conciliador()
                         {
                             ConciliadorID = C.ConciliadorID,
                             Nombre = C.Nombre,
                             Activo = C.Activo,
                             PrimerApellido = C.PrimerApellido,
                             SegundoApellido = C.SegundoApellido,
                             NombreCompleto = C.Nombre + ' ' + C.PrimerApellido + ' ' + C.SegundoApellido,
                             //Sala = new Sala() { SalaID = S.SalaID, Nombre = S.Nombre, Activo = S.Activo, SedeID = S.SedeID },
                             
                         };

            Conciliador con = new Conciliador();
            if (usucon.Any())
            {
                var lstcon = await usucon.ToListAsync();
                con = lstcon.FirstOrDefault();

            }

            return con;
        }

        // PUT: api/Conciliador/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutConciliador(short? id, Conciliador conciliador)
        {
            if (id != conciliador.ConciliadorID)
            {
                return BadRequest();
            }

            _context.Entry(conciliador).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ConciliadorExists(id))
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

        // POST: api/Conciliador
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Conciliador>> PostConciliador(Conciliador conciliador)
        {
            _context.Conciliador.Add(conciliador);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetConciliador", new { id = conciliador.ConciliadorID }, conciliador);
        }

        // DELETE: api/Conciliador/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteConciliador(short? id)
        {
            var conciliador = await _context.Conciliador.FindAsync(id);
            if (conciliador == null)
            {
                return NotFound();
            }

            _context.Conciliador.Remove(conciliador);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ConciliadorExists(short? id)
        {
            return _context.Conciliador.Any(e => e.ConciliadorID == id);
        }


        [HttpGet] //Para obtener lista de usuarios de conciliadores asignados a Audiencia de una Solicitud
        [Route("GetConciladoresAudienciasXSol/{SolicitudId}/{Activo}")]
        public async Task<ActionResult<List<Conciliador>>> GetConciladoresAudienciasXSol(Guid SolicitudId, Int16 Activo)
        {
            var concil = from A in _context.Audiencia
                             join Con in _context.Set<Conciliador>() on A.ConciliadorID equals Con.ConciliadorID 
                             join Usu in _context.Set<Usuario>() on Con.UsuarioID equals Usu.UsuarioID
                             where A.SolicitudID == SolicitudId && A.Activo == Activo
                             select new Conciliador()
                             {
                                ConciliadorID = A.ConciliadorID??0,
                                Nombre = Con.Nombre,
                                PrimerApellido = Con.PrimerApellido,
                                SegundoApellido = Con.SegundoApellido,
                                NombreCompleto = Con.Nombre + " " + 
                                                 (Con != null && Con.PrimerApellido != null ? Con.PrimerApellido + " " : "") + 
                                                 (Con != null && Con.SegundoApellido != null ? Con.SegundoApellido : ""),
                                 Activo = Con.Activo,
                                 UsuarioCaptura = Con.UsuarioCaptura,
                                 UsuarioModifico = Con.UsuarioModifico,
                                 FechaCaptura = Con.FechaCaptura,
                                 FechaModifico = Con.FechaModifico,                                 
                                 Usuario = new Usuario() { UsuarioID = (Con != null ? Con.UsuarioID??0 : Int64.Parse("0")), 
                                                           Usr = (Usu != null ? Usu.Usr : ""), Activo = (Usu != null ? Usu.Activo : 0)}
                             };


            var lstConciliador = concil.ToList();


            return lstConciliador;
        }

    }
}
