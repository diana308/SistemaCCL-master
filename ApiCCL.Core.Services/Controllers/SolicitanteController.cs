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
    public class SolicitanteController : ControllerBase
    {
        private readonly CCLContext _context;

        public SolicitanteController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Solicitante
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Solicitante>>> GetSolicitante()
        {
            return await _context.Solicitante.ToListAsync();
        }

        //[System.Web.Http.HttpGet]
        //[Route("GetSolicitanteCatalogByID/{SolicitudID}")]


        [HttpPut("{id}")]
        public async Task<IActionResult> PutSolicitante(Guid? id, Solicitante solicitante)
        {
            if (id != solicitante.SolicitanteID)
            {
                return BadRequest();
            }

            _context.Entry(solicitante).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SolicitanteExists(id))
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

        // POST: api/Solicitante
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Solicitante>> PostSolicitante(Solicitante solicitante)
        {
            _context.Solicitante.Add(solicitante);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetSolicitante", new { id = solicitante.SolicitanteID }, solicitante);
        }

        //
        [HttpGet]
        [Route("GetSolicitanteBySolicitudID/{SolicitudId}")]
        public async Task<ActionResult<List<Solicitante>>> GetSolicitanteBySolicitudID(Guid? SolicitudId)
        {
            List<Solicitante> listcon = new List<Solicitante>();
            Solicitante con = new Solicitante();
            try
            {
                var contr = from S in _context.Set<Solicitante>()
                            join B in _context.Set<Buzon>() on S.SolicitanteID equals B.PropietarioID into BContraparte
                            from BCon in BContraparte.DefaultIfEmpty()
                            join TS in _context.Set<TipoSujeto>() on S.TipoPersonaID equals TS.TipoSujetoID   
                            join Domi in _context.Set<Domicilio>() on S.DomicilioID equals Domi.DomicilioID into DomiNV
                            from Dom in DomiNV.DefaultIfEmpty()
                            join Mpio in _context.Set<Municipio>() on S.MunicipioID equals Mpio.MunicipioID into MpioNV
                            from MuNV in MpioNV.DefaultIfEmpty()
                            //join Enti in _context.Set<Entidad>() on S.EntidadID equals Enti.EntidadID into EntiNV
                            //from EnNV in EntiNV.DefaultIfEmpty()

                            join P in _context.Set<Persona>() on S.SolicitanteID equals P.PersonaID into PValidado
                            from PVal in PValidado.DefaultIfEmpty()
                            join E in _context.Set<Empresa>() on S.SolicitanteID equals E.EmpresaID into EValidado
                            from EVal in EValidado.DefaultIfEmpty()
                            where S.SolicitudID == SolicitudId
                            select new Solicitante
                            {
                                Buzon = new Buzon()
                                {
                                    BuzonID = BCon != null && BCon.BuzonID != Guid.Empty ? BCon.BuzonID : Guid.Empty,
                                },
                                SolicitanteID = S.SolicitanteID,
                            
                                Domicilio = new Domicilio()
                                {
                                    DomicilioID = S.DomicilioID > 0 ? S.DomicilioID : 0,
                                    Calle = Dom != null && !string.IsNullOrWhiteSpace(Dom.Calle) ? Dom.Calle : "",
                                    NumeroExterior = Dom != null && !string.IsNullOrWhiteSpace(Dom.NumeroExterior) ? Dom.NumeroExterior : "",
                                    NumeroInterior = Dom != null && !string.IsNullOrWhiteSpace(Dom.NumeroInterior) ? Dom.NumeroInterior : "",
                                    Colonia = Dom != null && !string.IsNullOrWhiteSpace(Dom.Colonia) ? Dom.Colonia : "",
                                    CP = Dom != null && !string.IsNullOrWhiteSpace(Dom.CP) ? Dom.CP : "",
                                    Municipio = new Municipio()
                                    {
                                        MunicipioID = Dom != null && !string.IsNullOrWhiteSpace(MuNV.MunicipioID) ? MuNV.MunicipioID : "",
                                        Nombre = Dom != null && !string.IsNullOrWhiteSpace(MuNV.Nombre) ? MuNV.Nombre : "",
                                    },
                                },
                                Persona = new Personas()
                                {
                                    PersonaID = PVal != null && PVal.PersonaID != Guid.Empty ? PVal.PersonaID : Guid.Empty,
                                    CURP = PVal != null && !string.IsNullOrWhiteSpace(PVal.CURP) ? PVal.CURP : "",
                                    Nombre = PVal != null && !string.IsNullOrWhiteSpace(PVal.Nombre) ? PVal.Nombre : "",
                                    PrimerApellido = PVal != null && !string.IsNullOrWhiteSpace(PVal.PrimerApellido) ? PVal.PrimerApellido : "",
                                    SegundoApellido = PVal != null && !string.IsNullOrWhiteSpace(PVal.SegundoApellido) ? PVal.SegundoApellido : "",                             
                              
                                },
                                Empresa = new Empresa()
                                {
                                    EmpresaID = EVal != null && EVal.EmpresaID != Guid.Empty ? EVal.EmpresaID : Guid.Empty,
                                    RFC = EVal != null && !string.IsNullOrWhiteSpace(EVal.RFC) ? EVal.RFC : "",
                                    RazonSocial = EVal != null && !string.IsNullOrWhiteSpace(EVal.RazonSocial) ? EVal.RazonSocial : "",                                  

                                },

                            };

                if (contr.Any())
                {
                    listcon = await contr.ToListAsync();
                }
                if (contr == null)
                {
                    return NotFound();
                }
                return listcon;
            }
            catch (Exception ex)
            {
                return listcon;
            }

        }



        // DELETE: api/Solicitante/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSolicitante(short? id)
        {
            var solicitante = await _context.Solicitante.FindAsync(id);
            if (solicitante == null)
            {
                return NotFound();
            }

            _context.Solicitante.Remove(solicitante);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SolicitanteExists(Guid? id)
        {
            return _context.Solicitante.Any(e => e.SolicitanteID == id);
        }

        

    }
}
