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
    public class PrecapturaPersonaController : ControllerBase
    {
        private readonly CCLContext _context;

        public PrecapturaPersonaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/PrecapturaPersona
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrecapturaPersona>>> GetPrecapturaPersona()
        {
            //Guid ResultID = new Guid();
            //List<PrecapturaPersona> items = await _context.PrecapturaPersona.FromSqlRaw("EXECUTE [dbo].[uspPrecapturaPersona] {0},{1}  ", (Int16)DBAction.SELECT, ResultID).ToListAsync();

            //return items;
            return await _context.PrecapturaPersona.ToListAsync();

        }

        // GET: api/PrecapturaPersona/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PrecapturaPersona>> GetPrecapturaPersona(Guid id)
        {
            var precapturaPersona = await _context.PrecapturaPersona.FindAsync(id);

            if (precapturaPersona == null)
            {
                return NotFound();
            }

            return precapturaPersona;
        }

        [HttpGet]
        [Route("ByID/{PrecapturaPersonaID}")]
        public async Task<ActionResult<PrecapturaPersonas>> GetPrecapturaPersonaByID(Guid PrecapturaPersonaID)
        {
            try
            {

                var precapturaPersonas = from P in _context.PrecapturaPersona
                                         join ES in _context.Set<Escolaridad>() on P.EscolaridadID equals ES.EscolaridadID into ESLeft
                                         from ESC in ESLeft.DefaultIfEmpty()
                                         join N in _context.Set<Nacionalidad>() on P.NacionalidadID equals N.NacionalidadID into NLeft
                                         from NA in NLeft.DefaultIfEmpty()
                                         join GV in _context.Set<GrupoVulnerable>() on P.GrupoVulnerableID equals GV.GrupoVulnerableID into GVLeft
                                         from GrV in GVLeft.DefaultIfEmpty()
                                         join TIPo in _context.Set<TipoIdentificacion>() on P.TipoIdentificacionID equals TIPo.TipoIdentificacionID into TIPoLeft
                                         from TIPe in TIPoLeft.DefaultIfEmpty()
                                         join DomRE in _context.Set<PrecapturaPersonaDomicilio>() on P.PrecapturaPersonaID equals DomRE.PrecapturaPersonaID into DomRELeft
                                         from DomE in DomRELeft.DefaultIfEmpty()
                                         join Domi in _context.Set<PrecapturaDomicilio>() on DomE.PrecapturaDomicilioID equals Domi.PrecapturaDomicilioID into DomiLeft
                                         from Dom in DomiLeft.DefaultIfEmpty()
                                         join Enti in _context.Set<Entidad>() on Dom.EntidadID equals Enti.EntidadID into EntiLeft
                                         from Ent in EntiLeft.DefaultIfEmpty()
                                         join Muni in _context.Set<Municipio>() on Dom.MunicipioID equals Muni.MunicipioID into MuniLeft
                                         from Mun in MuniLeft.DefaultIfEmpty()
                                         join TipoVia in _context.Set<TipoVialidad>() on Dom.TipoVialidadID equals TipoVia.TipoVialidadID into TipoViaLeft
                                         from TipoV in TipoViaLeft.DefaultIfEmpty()


                                         where P.PrecapturaPersonaID == PrecapturaPersonaID && P.Activo == 1
                                         //orderby R.FechaCaptura descending
                                         select new PrecapturaPersonas()
                                         {
                                             PrecapturaPersonaID = P != null && !string.IsNullOrEmpty(P.PrecapturaPersonaID.ToString()) ? P.PrecapturaPersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             CURP = P != null && P.CURP != null && P.CURP != string.Empty && P.CURP != "" ? P.CURP : "",
                                             Nombre = P != null && P.Nombre != null && P.Nombre != string.Empty && P.Nombre != "" ? P.Nombre : "",
                                             PrimerApellido = P != null && P.PrimerApellido != null && P.PrimerApellido != string.Empty && P.PrimerApellido != "" ? P.PrimerApellido : "",
                                             SegundoApellido = P != null && P.SegundoApellido != null && P.SegundoApellido != string.Empty && P.SegundoApellido != "" ? P.SegundoApellido : "",
                                             TelefonoCel = P != null && P.TelefonoCel != null && P.TelefonoCel != string.Empty && P.TelefonoCel != "" ? P.TelefonoCel : "",
                                             Correo = P != null && P.Correo != null && P.Correo != string.Empty && P.Correo != "" ? P.Correo : "",
                                             Genero = new Genero() { GeneroID = P.GeneroID ?? 0},
                                             Escolaridad = new Escolaridad() { EscolaridadID = P.EscolaridadID ?? 0, Nombre = ESC.Nombre },
                                             Nacionalidad = new Nacionalidad() { NacionalidadID = (short?)(P.NacionalidadID ?? 0), Nombre = NA.Nombre },
                                             EstadoCivil = new EstadoCivil() { EstadoCivilID = P.EstadoCivilID ?? 0 },
                                             GrupoVulnerable = new GrupoVulnerable() { GrupoVulnerableID = P.GrupoVulnerableID ?? 0, Nombre = GrV.Nombre },
                                             NombreOcupacion = P != null && P.NombreOcupacion != "" && P.NombreOcupacion != null && P.NombreOcupacion != string.Empty ? P.NombreOcupacion : "",
                                             TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = P.TipoIdentificacionID ?? 0, Nombre = TIPe.Nombre },
                                             NumeroIdentificacion = P != null && P.NumeroIdentificacion != null && P.NumeroIdentificacion != "" && P.NumeroIdentificacion != string.Empty ? P.NumeroIdentificacion : "",
                                             PrecapturaDomicilio = new PrecapturaDomicilios()
                                             {
                                                 PrecapturaDomicilioID = (long)(DomE != null && DomE.PrecapturaDomicilioID > 0 ? (long?)DomE.PrecapturaDomicilioID : Convert.ToInt64(0)),
                                                 Calle = Dom.Calle ?? "",
                                                 CP = Dom.CP ?? "",
                                                 Colonia = Dom.Colonia ?? "",
                                                 NumeroExterior = Dom.NumeroExterior ?? "",
                                                 NumeroInterior = Dom.NumeroInterior ?? "",
                                                 ReferenciaCalles = Dom.ReferenciaCalles ?? "",
                                                 Entidad = new Entidad() { EntidadID = (Ent.EntidadID ?? ""), Nombre = Ent.Nombre },
                                                 Municipio = new Municipio() { MunicipioID = (Mun.MunicipioID ?? ""), Nombre = Mun.Nombre },
                                                 TipoVialidad = new TipoVialidad() { TipoVialidadID = TipoV.TipoVialidadID > 0 ? TipoV.TipoVialidadID : 0, Nombre = TipoV.Nombre },

                                             },

                                             // },

                                         };



                PrecapturaPersonas p = new PrecapturaPersonas();
                if (precapturaPersonas.Any())
                {
                    var per = await precapturaPersonas.ToListAsync();
                    p.PrecapturaPersonaID = per.FirstOrDefault().PrecapturaPersonaID;
                    p.Nombre = per.FirstOrDefault().Nombre;
                    p.PrimerApellido = per.FirstOrDefault().PrimerApellido;
                    p.SegundoApellido = per.FirstOrDefault().SegundoApellido;
                    p.CURP = per.FirstOrDefault().CURP;
                    p.FechaNacimiento = per.FirstOrDefault().FechaNacimiento;
                    p.Correo = per.FirstOrDefault().Correo;
                    p.TelefonoCel = per.FirstOrDefault().TelefonoCel;
                    p.RFC = per.FirstOrDefault().RFC;
                    p.NumeroIdentificacion = per.FirstOrDefault().NumeroIdentificacion;
                    p.TipoIdentificacion = new TipoIdentificacion();
                    p.TipoIdentificacion = per.FirstOrDefault().TipoIdentificacion;
                    p.Genero = per.FirstOrDefault().Genero;
                    p.Nacionalidad = new Nacionalidad();
                    p.Nacionalidad = per.FirstOrDefault().Nacionalidad;
                    p.EstadoCivil = new EstadoCivil();
                    p.EstadoCivil = per.FirstOrDefault().EstadoCivil;
                    //p.NacionalidadS = per.FirstOrDefault().Nacionalidad;
                    p.Escolaridad = new Escolaridad();
                    p.Escolaridad = per.FirstOrDefault().Escolaridad;
                    p.EstadoCivil = new EstadoCivil();
                    p.EstadoCivil = per.FirstOrDefault().EstadoCivil;
                    p.NombreOcupacion = per.FirstOrDefault().NombreOcupacion;
                    p.GrupoVulnerable = new GrupoVulnerable();
                    p.GrupoVulnerable = per.FirstOrDefault().GrupoVulnerable;
                    p.PrecapturaDomicilio = per.FirstOrDefault().PrecapturaDomicilio;                    
                }

                return p;

            }
            catch (Exception ex)
            { return null; }


        }
        // PUT: api/PrecapturaPersona/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
public async Task<IActionResult> PutPrecapturaPersona(Guid id, PrecapturaPersona precapturaPersona)
{
    if (id != precapturaPersona.PrecapturaPersonaID)
    {
        return BadRequest();
    }

    _context.Entry(precapturaPersona).State = EntityState.Modified;

    try
    {
        await _context.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException)
    {
        if (!PrecapturaPersonaExists(id))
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

// POST: api/PrecapturaPersona
// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
[HttpPost]
public async Task<ActionResult<PrecapturaPersona>> PostPrecapturaPersona(PrecapturaPersona precapturaPersona)
{
    _context.PrecapturaPersona.Add(precapturaPersona);
    await _context.SaveChangesAsync();

    return CreatedAtAction("GetPrecapturaPersona", new { id = precapturaPersona.PrecapturaPersonaID }, precapturaPersona);
}

// DELETE: api/PrecapturaPersona/5
[HttpDelete("{id}")]
public async Task<IActionResult> DeletePrecapturaPersona(Guid id)
{
    var precapturaPersona = await _context.PrecapturaPersona.FindAsync(id);
    if (precapturaPersona == null)
    {
        return NotFound();
    }

    precapturaPersona.Activo = 0;
    _context.Entry(precapturaPersona).State = EntityState.Modified;

    try
    {
        await _context.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException)
    {
        if (!PrecapturaPersonaExists(id))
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

private bool PrecapturaPersonaExists(Guid id)
{
    return _context.PrecapturaPersona.Any(e => e.PrecapturaPersonaID == id);
}

    }
}
