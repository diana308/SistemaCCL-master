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
    public class PersonaController : ControllerBase
    {
        private readonly CCLContext _context;

        public PersonaController(CCLContext context)
        { 
            _context = context;
        }

        // GET: api/Persona
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Personas>>> GetPersona()
        {
            Guid ResultID = new Guid();
            //List<Personas> items = await _context.Personas.FromSqlRaw("EXECUTE [dbo].[uspPersona] {0},{1}  ", (Int16)DBAction.SELECT, ResultID ).ToListAsync();
            var pers = (from P in _context.Persona
                         join PD in _context.Set<PersonaDomicilio>() on P.PersonaID equals PD.PersonaID
                         join D in _context.Set<Domicilio>() on PD.DomicilioID equals D.DomicilioID 
                         where P.Activo == 1 && PD.Activo != 0 && D.Activo == 1
                         select new Personas()
                         {
                             PersonaID = P.PersonaID,                            
                             CURP = P.CURP,
                             Nombre = P.Nombre,
                             PrimerApellido = P.PrimerApellido,
                             SegundoApellido = !string.IsNullOrEmpty(P.SegundoApellido) ? P.SegundoApellido : "",
                             NombreCompleto = P.Nombre + " " + P.PrimerApellido + " " + (!string.IsNullOrEmpty(P.SegundoApellido) ? P.SegundoApellido : ""),
                             Activo = P.Activo,
                             Domicilio = new Domicilio() { DomicilioID = D.DomicilioID, 
                                                           CP = (!string.IsNullOrEmpty( D.CP) ? D.CP : "") , 
                                                           Colonia = (!string.IsNullOrEmpty(D.Colonia) ? D.Colonia : ""), 
                                                           Calle = (!string.IsNullOrEmpty( D.Calle) ? D.Calle : ""),
                                                           NumeroExterior = (!string.IsNullOrEmpty(D.NumeroExterior) ? D.NumeroExterior : ""), 
                                                           Latitud = (!string.IsNullOrEmpty(D.Latitud) ? D.Latitud : ""), 
                                                           Longitud= (!string.IsNullOrEmpty(D.Longitud) ? D.Longitud : ""), 
                                                           Activo = D.Activo}
                         }).Take(1000);



            //foreach (Personas p in items)
            //{
            //    try { p.Domicilio = await cargarDomicilio(p.DomicilioID);  } catch{ }; //await cargarDomicilio(p.DomicilioID);
            //    p.Escolaridad = await cargarEscolaridad(p.EscolaridadID);
            //    try { p.EstadoCivil = await _context.EstadoCivil.FindAsync(p.EstadoCivilID); } catch { };
            //    try { p.TipoIdentificacion = await _context.TipoIdentificacion.FindAsync(p.TipoIdentificacionID); } catch { };
            //    try { p.Nacionalidad = await _context.Nacionalidad.FindAsync(p.NacionalidadID); } catch { };

            //}
            var lstP = await pers.ToListAsync();
            return lstP;
            //return await _context.Persona.ToListAsync();
            
        }

        protected async Task<Domicilio> cargarDomicilio(Int64? DomID)
        {
            Int64 ResDom = 0;
            Domicilio dom = new Domicilio();
            try
            {
                //if (p.DomicilioID == 21594)  // le faltaban los datos latitud y longitud
                var domicilio = await _context.Domicilio.FromSqlRaw("EXECUTE [dbo].[uspDomicilio] {0},{1},{2}  ", (Int16)DBAction.BUSCAR, ResDom, DomID).ToListAsync();
                dom = (domicilio != null && domicilio.Count > 0 ? domicilio.ElementAt(0) : new Domicilio());
            }
            catch (Exception ex)
            { }
            return dom;
        }

        protected async Task<Escolaridad> cargarEscolaridad(Int16? EscID)
        {
            Int16 ResDom = 0; 
            Escolaridad esc = new Escolaridad();
            try
            {                
                var escolaridad = await _context.Escolaridad.FromSqlRaw("EXECUTE [dbo].[uspEscolaridad] {0},{1}  ", (Int16)DBAction.BUSCAR,  EscID).ToListAsync();
                esc = (escolaridad != null && escolaridad.Count > 0 ? escolaridad.ElementAt(0) : new Escolaridad());
            }
            catch (Exception ex)
            { }
            return esc;
        }

        // GET: api/Persona/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Persona>> GetPersona(Guid id)
        {
            var persona = await _context.Persona.FindAsync(id);

            if (persona == null)
            {
                return NotFound();
            }

            return persona;
        }

        // GET: api/Persona/5
        [HttpGet()]
        [Route("GetPersonasXId/{id}")]
        public async Task<ActionResult<Personas>> GetPersonasXId(Guid id)
        {
            var persona = await _context.Persona.FindAsync(id);
            Personas per = new Personas();

            if (persona == null)
            {
                return NotFound();
            }
            else
            {
                per.CURP = persona.CURP;
                per.Nombre = persona.Nombre;
                per.PrimerApellido = persona.PrimerApellido;
                per.SegundoApellido = persona.SegundoApellido;
                per.Activo = persona.Activo;
                per.NombreCompleto = persona.Nombre + " " + persona.PrimerApellido + " " + persona.SegundoApellido;
                per.UsuarioCaptura = persona.UsuarioCaptura;
                per.UsuarioModifico = persona.UsuarioModifico;
                per.NacionalidadID = persona.NacionalidadID;
                per.GrupoVulnerable = new GrupoVulnerable();
                per.FechaNacimiento = persona.FechaNacimiento;
                per.Nacionalidad = new Nacionalidad();
                per.GeneroID = persona.GeneroID;
                per.Ocupacion = new Ocupacion();
                per.FechaCaptura  = persona.FechaCaptura;
                per.FechaModifico = persona.FechaModifico;

            }

            return per;
        }

        // PUT: api/Persona/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPersona(Guid id, Persona persona)
        {
            if (id != persona.PersonaID)
            {
                return BadRequest();
            }

            _context.Entry(persona).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PersonaExists(id))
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

        // POST: api/Persona
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Persona>> PostPersona(Persona persona)
        {
            _context.Persona.Add(persona);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPersona", new { id = persona.PersonaID }, persona);

            //Guid ResultID = new Guid();
            //var result = await _context.Persona.FromSqlRaw ("EXECUTE [dbo].[uspPersona] {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17}," +
            //    " {18},{19},{20},{21},{22},{23},{24},{25},{26}", 
            //            (Int16)DBAction.INSERT,
            //            ResultID, null,
            //            persona.Nombre, persona.PrimerApellido, persona.SegundoApellido, persona.CURP,
            //            persona.FechaNacimiento, persona.NumeroIdentificacion,
            //            persona.TipoIdentificacionID,
            //            persona.GeneroID,
            //            persona.EscolaridadID,
            //            persona.NacionalidadID , //--12
            //            persona.NombreNacionalidad != null ? persona.NombreNacionalidad : string.Empty,
            //            persona.OcupacionID ,
            //            persona.NombreOcupacion != null ? persona.NombreOcupacion : "",
            //            persona.EstadoCivilID ,
            //            persona.GrupoVulnerableID ,
            //            persona.Correo, persona.TelefonoCel, persona.UsuarioID, persona.EsRepProcurador,
            //            persona.UsuarioCaptura, persona.FechaCaptura, persona.UsuarioModifico, persona.FechaModifico, persona.Activo

            //             ).ToListAsync();

            //try
            //{
            //    Guid PerID = Guid.Parse(result.ToString());
            //}
            //catch (Exception ex) { };

        }

        // DELETE: api/Persona/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePersona(Guid id)
        {
            var persona = await _context.Persona.FindAsync(id);
            if (persona == null)
            {
                return NotFound();
            }

            persona.Activo = 0;
            _context.Entry(persona).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PersonaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();


            //var persona = await _context.Persona.FindAsync(id);
            //if (persona == null)
            //{
            //    return NotFound();
            //}

            //_context.Persona.Remove(persona);
            //await _context.SaveChangesAsync();

            //return NoContent();
        }

        private bool PersonaExists(Guid id)
        {
            return _context.Persona.Any(e => e.PersonaID == id);
        }

        [HttpGet]
        [Route("GetPersonaCatalog")]
        public async Task<ActionResult<IEnumerable<Persona>>> GetPersonaCatalog()
        {
            
            Guid ResulID = new Guid();
            List<Persona> items = await _context.Persona.FromSqlRaw("EXECUTE [dbo].[uspPersona] {0} , {1}  ", (Int16)DBAction.SELECT, ResulID).ToListAsync();
            //if (items != null && items.Count() > 0)
            //{
            //    item = items.FirstOrDefault(i => i.CUENTAUSUARIO == USUARIO);
            //}
            return  items;
        }

        [HttpGet]
        [Route("GetPersonaCatValue")]
        public async Task<ActionResult<IEnumerable<Persona>>> GetPersonaCatValue()
        {

            Guid ResulID = new Guid();
            List<Persona> items = await _context.Persona.FromSqlRaw("EXECUTE [dbo].[uspPersona] {0} , {1}  ", (Int16)DBAction.SELECT, ResulID).ToListAsync();
            //if (items != null && items.Count() > 0)
            //{
            //    item = items.FirstOrDefault(i => i.CUENTAUSUARIO == USUARIO);
            //}
            return items;
        }

        // GET: api/Persona/SAHA750914HGTNRR09
        [HttpGet("GetPersonaByCURP/{curp}")]
        public async Task<ActionResult<Personas>> GetPersonaByCURP(string curp)
        {
            Personas persona = new Personas();
            Guid ResulID = new Guid();

            try
            {
                List<Personas> personas = await _context.Personas.FromSqlRaw("EXECUTE [dbo].[uspPersona] {0} , {1}, {2},{3},{4},{5},{6}  ", 
                                                                        (Int16)DBAction.BUSCAR, ResulID, null, null, null, null, (curp != "_" ? curp : null)).ToListAsync();

                if (personas == null || personas.Count == 0)
                {
                    return NotFound();
                }

                persona = personas.First<Personas>();
                try { persona.Domicilio = await cargarDomicilio(persona.DomicilioID); } catch { }; //await cargarDomicilio(p.DomicilioID);
                persona.Escolaridad = await cargarEscolaridad(persona.EscolaridadID);
                try { persona.EstadoCivil = await _context.EstadoCivil.FindAsync(persona.EstadoCivilID); } catch { };
                try { persona.TipoIdentificacion = await _context.TipoIdentificacion.FindAsync(persona.TipoIdentificacionID); } catch { };
                try { persona.Nacionalidad = await _context.Nacionalidad.FindAsync(persona.NacionalidadID); } catch { };

            }
            catch (Exception ex) { }

            return persona;
        }

        [HttpGet("GetListPersonaByCURP/{curp}")]
        public async Task<ActionResult<List<Personas>>> GetListPersonaByCURP(string curp)
        {
            List<Personas> personas = new List<Personas>();
            Guid ResulID = new Guid();

            try
            {
                personas = await _context.Personas.FromSqlRaw("EXECUTE [dbo].[uspPersona] {0} , {1}, {2}, {3},{4},{5},{6}  ",
                                                                        (Int16)DBAction.BUSCAR, ResulID, null, null, null, null, (curp != "_" ? curp : null)).ToListAsync();

                if (personas == null || personas.Count == 0)
                {
                    return NotFound();
                }

                foreach (Personas p in personas)
                {
                    try { p.Domicilio = await cargarDomicilio(p.DomicilioID); } catch { }; //await cargarDomicilio(p.DomicilioID);
                    p.Escolaridad = await cargarEscolaridad(p.EscolaridadID);
                    try { p.EstadoCivil = await _context.EstadoCivil.FindAsync(p.EstadoCivilID); } catch { };
                    try { p.TipoIdentificacion = await _context.TipoIdentificacion.FindAsync(p.TipoIdentificacionID); } catch { };
                    try { p.Nacionalidad = await _context.Nacionalidad.FindAsync(p.NacionalidadID); } catch { };
                }
               

            }
            catch (Exception ex) { }

            return personas;
        }

        //spP.Prepare(tipo, (Nombre != "_" ? Nombre : null), 
        //                          (PrimerApellido != "_" ?  PrimerApellido  : null), 
        //                          (SegundoApellido != "_" ? SegundoApellido: null) );  // listar personas

        [HttpGet("GetPersonaByNombre/{Nombre}/{PrimerApellido}/{SegundoApellido}")]
        public async Task<ActionResult<IEnumerable<Personas>>> GetPersonaByNombre(string Nombre, string PrimerApellido, string SegundoApellido)
        {
            List<Personas> lstP = new List<Personas>();
            try
            {
                var pers = (from P in _context.Persona
                            join PD in _context.Set<PersonaDomicilio>() on P.PersonaID equals PD.PersonaID
                            join D in _context.Set<Domicilio>() on PD.DomicilioID equals D.DomicilioID
                            where P.Activo == 1 && PD.Activo != 0 && D.Activo == 1
                            where P.Nombre.Contains(Nombre.Replace("_", "")) && P.PrimerApellido.Contains(PrimerApellido.Replace("_", "")) &&
                                  P.SegundoApellido.Contains(SegundoApellido.Replace("_", ""))
                            select new Personas()
                            {
                                PersonaID = P.PersonaID,
                                CURP = P.CURP,
                                Nombre = P.Nombre,
                                PrimerApellido = P.PrimerApellido,
                                SegundoApellido = !string.IsNullOrEmpty(P.SegundoApellido) ? P.SegundoApellido : "",
                                NombreCompleto = P.Nombre + " " + P.PrimerApellido + " " + (!string.IsNullOrEmpty(P.SegundoApellido) ? P.SegundoApellido : ""),
                                Activo = P.Activo,
                                Domicilio = new Domicilio()
                                {
                                    DomicilioID = D.DomicilioID,
                                    CP = (!string.IsNullOrEmpty(D.CP) ? D.CP : ""),
                                    Colonia = (!string.IsNullOrEmpty(D.Colonia) ? D.Colonia : ""),
                                    Calle = (!string.IsNullOrEmpty(D.Calle) ? D.Calle : ""),
                                    NumeroExterior = (!string.IsNullOrEmpty(D.NumeroExterior) ? D.NumeroExterior : ""),
                                    Latitud = (!string.IsNullOrEmpty(D.Latitud) ? D.Latitud : ""),
                                    Longitud = (!string.IsNullOrEmpty(D.Longitud) ? D.Longitud : ""),
                                    Activo = D.Activo
                                }
                            }).Take(1000);


                lstP = await pers.ToListAsync();
                
            }
            catch (Exception) {  }
            //List<Personas> items = await _context.Personas.FromSqlRaw("EXECUTE [dbo].[uspPersona] {0},{1}  ", (Int16)DBAction.SELECT, ResultID ).ToListAsync();
            return lstP;


        }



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

        [HttpGet]
        [Route("GetPersonaByPersonaID/{PersonaID}")]
        public async Task<ActionResult<Persona>> GetPersonaByPersonaID(string PersonaID)
        {
            Persona persona = new Persona();
            Guid ResulID = new Guid();
            List<Persona> personas = await _context.Persona.FromSqlRaw("EXECUTE [dbo].[uspPersona] {0}, {1}, {2}  ", (Int16)DBAction.BUSCAR, ResulID, PersonaID).ToListAsync();

            if (personas == null || personas.Count == 0)
            {
                return NotFound();
            }

            return personas.First<Persona>();
        }

    }
}
