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
    public class PrecapturaEmpresaController : ControllerBase
    {
        private readonly CCLContext _context;

        public PrecapturaEmpresaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/PrecapturaEmpresa
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrecapturaEmpresa>>> GetPrecapturaEmpresa()
        {
            //Guid ResultID = new Guid();
            //List<PrecapturaEmpresa> items = await _context.PrecapturaEmpresa.FromSqlRaw("EXECUTE [dbo].[uspPrecapturaEmpresa] {0},{1}  ", (Int16)DBAction.SELECT, ResultID).ToListAsync();

            //return items;
            return await _context.PrecapturaEmpresa.ToListAsync();

        }

        // GET: api/PrecapturaEmpresa/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PrecapturaEmpresa>> GetPrecapturaEmpresa(Guid id)
        {
            var precapturaEmpresa = await _context.PrecapturaEmpresa.FindAsync(id);

            if (precapturaEmpresa == null)
            {
                return NotFound();
            }

            return precapturaEmpresa;
        }

        [HttpGet]
        [Route("ByID/{PrecapturaEmpresaID}")]
        public async Task<ActionResult<PrecapturaEmpresas>> GetPrecapturaEmpresaByID(Guid PrecapturaEmpresaID)
        {
            try
            {           
               
                var precapturaEmpresa = from E in _context.PrecapturaEmpresa
                                        join RamEP in _context.Set<RamaEmpresa>() on E.RamaID equals RamEP.RamaEmpresaID into RamaEPLeft
                                        from REP in RamaEPLeft.DefaultIfEmpty()
                                        join GiEP in _context.Set<GiroEmpresa>() on E.GiroID equals GiEP.GiroEmpresaID into GiEPLeft
                                        from GEP in GiEPLeft.DefaultIfEmpty()
                                        join DomP in _context.Set<PrecapturaEmpresaDomicilio>() on E.PrecapturaEmpresaID equals DomP.PrecapturaEmpresaID into DomPLeft
                                        from DomP in DomPLeft.DefaultIfEmpty()
                                        join Domi in _context.Set<PrecapturaDomicilio>() on DomP.PrecapturaDomicilioID equals Domi.PrecapturaDomicilioID into DomiLeft
                                        from Dom in DomiLeft.DefaultIfEmpty()
                                        join Enti in _context.Set<Entidad>() on Dom.EntidadID equals Enti.EntidadID into EntiLeft
                                        from Ent in EntiLeft.DefaultIfEmpty()
                                        join Muni in _context.Set<Municipio>() on Dom.MunicipioID equals Muni.MunicipioID into MuniLeft
                                        from Mun in MuniLeft.DefaultIfEmpty()
                                        join TipoVia in _context.Set<TipoVialidad>() on Dom.TipoVialidadID equals TipoVia.TipoVialidadID into TipoViaLeft
                                        from TipoV in TipoViaLeft.DefaultIfEmpty()

                                        //join RegimenJur in _context.Set<RegimenJuridico>() on E.RegimenJuridicoID equals RegimenJur.RegimenJuridicoID //into RegimenJLeft
                                        //from Re in RegimenJLeft.DefaultIfEmpty()
                                        where E.PrecapturaEmpresaID == PrecapturaEmpresaID && E.Activo == 1
                                        orderby E.FechaCaptura descending
                                        select new PrecapturaEmpresas()
                                        {

                                            PrecapturaEmpresaID = E != null && !string.IsNullOrEmpty(E.PrecapturaEmpresaID.ToString()) ? E.PrecapturaEmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                            RFC = E != null && E.RFC != null && E.RFC != string.Empty && E.RFC != "" ? E.RFC : "",
                                            NombreComercial = E != null && E.NombreComercial != null && E.NombreComercial != string.Empty && E.NombreComercial != "" ? E.NombreComercial : "",
                                            RazonSocial = E != null && E.RazonSocial != null && E.RazonSocial != string.Empty && E.RazonSocial != "" ? E.RazonSocial : "",
                                            RegimenJuridico = new RegimenJuridico() { RegimenJuridicoID = E.RegimenJuridicoID ?? 0 },
                                            Correo = E != null && E.Correo != null && E.Correo != string.Empty && E.Correo != "" ? E.Correo : "",
                                            RamaEmpresa = new RamaEmpresa() { RamaEmpresaID = E.RamaID ?? 0, Nombre = REP.Nombre },
                                            GiroEmpresa = new GiroEmpresa() { GiroEmpresaID = E.GiroID ?? 0, Nombre = GEP.Nombre },
                                            Telefono = E != null && E.Telefono != null && E.Telefono != string.Empty && E.Telefono != "" ? E.Telefono : "",

                                            PrecapturaDomicilio = new PrecapturaDomicilios()
                                            {
                                                PrecapturaDomicilioID = Dom != null && Dom.PrecapturaDomicilioID > 0 ? Dom.PrecapturaDomicilioID : 0,
                                                Calle = Dom.Calle ?? "",
                                                CP = Dom.CP ?? "",
                                                Colonia = Dom.Colonia ?? "",
                                                NumeroExterior = Dom.NumeroExterior ?? "",
                                                NumeroInterior = Dom.NumeroInterior ?? "",
                                                ReferenciaCalles = Dom.ReferenciaCalles ?? "",
                                                Entidad = new Entidad() { EntidadID = (Ent.EntidadID ?? ""), Nombre = Ent.Nombre },
                                                Municipio = new Municipio() { MunicipioID = (Mun.MunicipioID ?? ""), Nombre = Mun.Nombre },
                                                TipoVialidad = new TipoVialidad() { TipoVialidadID = TipoV.TipoVialidadID > 0 ? TipoV.TipoVialidadID : 0, Nombre = TipoV.Nombre },
                                            }
                                        };

                PrecapturaEmpresas e = new PrecapturaEmpresas();
                if (precapturaEmpresa.Any())
                {
                    var pe= await precapturaEmpresa.ToListAsync();
                    e.PrecapturaEmpresaID = pe.FirstOrDefault().PrecapturaEmpresaID;
                    e.RFC = pe.FirstOrDefault().RFC;
                    e.RazonSocial = pe.FirstOrDefault().RazonSocial;
                    e.NombreComercial = pe.FirstOrDefault().NombreComercial;
                    e.RegimenJuridico = pe.FirstOrDefault().RegimenJuridico;
                    e.PrecapturaDomicilio = pe.FirstOrDefault().PrecapturaDomicilio;
                    e.RamaEmpresa = pe.FirstOrDefault().RamaEmpresa;
                    e.GiroEmpresa = pe.FirstOrDefault().GiroEmpresa;
                    e.Correo = pe.FirstOrDefault().Correo;
                    e.Telefono = pe.FirstOrDefault().Telefono;
                }
                return e;
            }
            catch (Exception ex)
            { return null; }


        }

        // PUT: api/PrecapturaEmpresa/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPrecapturaEmpresa(Guid id, PrecapturaEmpresa precapturaEmpresa)
        {
            if (id != precapturaEmpresa.PrecapturaEmpresaID)
            {
                return BadRequest();
            }

            _context.Entry(precapturaEmpresa).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrecapturaEmpresaExists(id))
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

        // POST: api/PrecapturaEmpresa
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PrecapturaEmpresa>> PostPrecapturaEmpresa(PrecapturaEmpresa precapturaEmpresa)
        {
            _context.PrecapturaEmpresa.Add(precapturaEmpresa);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPrecapturaEmpresa", new { id = precapturaEmpresa.PrecapturaEmpresaID }, precapturaEmpresa);
        }

        // DELETE: api/PrecapturaEmpresa/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePrecapturaEmpresa(Guid id)
        {
            var precapturaEmpresa = await _context.PrecapturaEmpresa.FindAsync(id);
            if (precapturaEmpresa == null)
            {
                return NotFound();
            }

            precapturaEmpresa.Activo = 0;
            _context.Entry(precapturaEmpresa).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrecapturaEmpresaExists(id))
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

        private bool PrecapturaEmpresaExists(Guid id)
        {
            return _context.PrecapturaEmpresa.Any(e => e.PrecapturaEmpresaID == id);
        }

    }
}
