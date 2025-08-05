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
    public class PatronController : ControllerBase
    {
        private readonly CCLContext _context;

        public PatronController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Patron
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Patron>>> GetPatron()
        {
            return await _context.Patron.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Patron>> PostPatron(Patron patron)
        {
                _context.Patron.Add(patron);
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetPatron", new { id = patron.PatronID }, patron);
        }

        //[HttpGet("{id}")]
        //public async Task<ActionResult<Patron>> GetDetalleValidado(Guid id)
        //{
        //    var detvalidado = await _context.Patron.FindAsync(id);

        //    if (detvalidado == null)
        //    {
        //        return NotFound();
        //    }

        //    return detvalidado;
        //}

        [HttpGet]
        [Route("GetByRatificacionID/{RatificacionID}")]
        public async Task<ActionResult<Patrones>> GetByRatificacion(Guid RatificacionID)
        {
            try
            {
                var patron = from P in _context.Patron
                             join R in _context.Set<Representante>() on P.RepresentanteID equals R.RepresentanteID into RepresentanteLeft
                             from Rep in RepresentanteLeft.DefaultIfEmpty()
                             join Pers in _context.Set<Persona>() on P.PatronID equals Pers.PersonaID into PersLeft
                             from Perso in PersLeft.DefaultIfEmpty()

                             join TIP in _context.Set<TipoIdentificacion>() on Perso.TipoIdentificacionID equals TIP.TipoIdentificacionID into TIPLeft
                             from TipoIdPerso in TIPLeft.DefaultIfEmpty()

                             join Emp in _context.Set<Empresa>() on P.PatronID equals Emp.EmpresaID into EmpLeft
                             from Empr in EmpLeft.DefaultIfEmpty()
                             join RA in _context.Set<RepresentanteAcredita>() on P.RepresentanteAcreditaID equals RA.RepresentanteAcreditaID into RALeft
                             from RepA in RALeft.DefaultIfEmpty()
                             join TP in _context.Set<TipoSujeto>() on P.TipoPersonaID equals TP.TipoSujetoID into TPLeft
                             from TPer in TPLeft.DefaultIfEmpty()
                             join TI in _context.Set<TipoIdentificacion>() on Rep.TipoIdentificacion.TipoIdentificacionID equals TI.TipoIdentificacionID into TILeft
                             from TipoId in TILeft.DefaultIfEmpty()
                             join Per in _context.Set<Personalidad>() on RepA.PersonalidadID equals Per.PersonalidadID into PerLeft
                             from Personal in PerLeft.DefaultIfEmpty()
                             join M in _context.Set<Municipio>() on RepA.MunicipioID equals M.MunicipioID into MLeft
                             from Mun in MLeft.DefaultIfEmpty()
                             join E in _context.Set<Entidad>() on RepA.EntidadID equals E.EntidadID into ELeft
                             from Ent in ELeft.DefaultIfEmpty()
                             join D in _context.Set<Domicilio>() on P.DomicilioID equals D.DomicilioID into DLeft
                             from Dom in DLeft.DefaultIfEmpty()
                             where P.RatificacionID == RatificacionID && P.Activo == 1
                             select new Patrones()
                             {
                                 RatificacionID = P.RatificacionID,
                                 PatronID = P.PatronID,
                                 Clave = Perso != null && Perso.CURP != null && Perso.CURP != string.Empty && Perso.CURP != "" ? Perso.CURP : Empr.RFC,
                                 Nombre = Perso != null && Perso.Nombre != null && Perso.Nombre != string.Empty && Perso.Nombre != "" ? Perso.Nombre : Empr.NombreComercial,
                                 PrimerApellido = Perso != null && Perso.PrimerApellido != null && Perso.PrimerApellido != string.Empty && Perso.PrimerApellido != "" ? Perso.PrimerApellido : "",
                                 SegundoApellido = Perso != null && Perso.SegundoApellido != null && Perso.SegundoApellido != string.Empty && Perso.SegundoApellido != "" ? Perso.SegundoApellido : "",
                                 RazonSocial = Empr != null && Empr.RazonSocial != null && Empr.RazonSocial != string.Empty && Empr.RazonSocial != "" ? Empr.RazonSocial : "",
                                 TipoSujeto = new TipoSujeto() { TipoSujetoID = P.TipoPersonaID ?? 0, Nombre = TPer.Nombre },
                                 Activo = P.Activo,
                                 UsuarioCaptura = P.UsuarioCaptura != null ? P.UsuarioCaptura : "",
                                 FechaCaptura = P.FechaCaptura,
                                 UsuarioModifico = P.UsuarioModifico != null ? P.UsuarioModifico : "",
                                 FechaModifico = P.FechaModifico,
                                 TipoRepresentante = P.TipoRepresentante > 0 ? P.TipoRepresentante : 0,
                                 TipoPersonaID = P.TipoPersonaID > 0 ? P.TipoPersonaID : 0,
                                 TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = Perso.TipoIdentificacionID ?? 0, Nombre = TipoIdPerso.Nombre },
                                 NumeroIdentificacion = Perso != null && Perso.NumeroIdentificacion != null && Perso.NumeroIdentificacion != string.Empty && Perso.NumeroIdentificacion != "" ? Perso.NumeroIdentificacion : "",

                                 Representante = new Representante()
                                         {
                                             RepresentanteID = Rep != null && Rep.RepresentanteID > 0 ? Rep.RepresentanteID : 0,
                                             Nombre = Rep != null && Rep.Nombre != null ? Rep.Nombre : "",
                                             PrimerApellido = Rep != null && Rep.PrimerApellido != null ? Rep.PrimerApellido : "",
                                             SegundoApellido = Rep != null && Rep.SegundoApellido != null ? Rep.SegundoApellido : "",
                                             TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = P.TipoPersonaID ?? 0, Nombre = TipoId.Nombre },
                                             NumeroIdentificacion = Rep != null && Rep.NumeroIdentificacion != null ? Rep.NumeroIdentificacion : "",
                                             Observacion = Rep.Observacion != null ? Rep.Observacion : "",
                                             Personalidad = new Personalidad() { PersonalidadID = RepA.PersonalidadID ?? 0, Nombre = Personal.Nombre },
                                         },

                                         RepresentanteAcredita = new RepresentanteAcreditas()
                                         {
                                             RepresentanteAcreditaID = RepA != null && RepA.RepresentanteAcreditaID > 0 ? RepA.RepresentanteAcreditaID : 0,
                                             Personalidad = new Personalidad() { PersonalidadID = RepA.PersonalidadID ?? 0, Nombre = Personal.Nombre },
                                             Numero = RepA != null && RepA.Numero != null ? RepA.Numero : "",
                                             FechaCartaPoder = RepA.FechaCartaPoder,
                                             Notario = RepA != null && RepA.Notario != null ? RepA.Notario : "",
                                             NumNotaria = RepA != null && RepA.NumNotaria != null ? RepA.NumNotaria : 0,
                                             Municipio = new Municipio() { MunicipioID = RepA.MunicipioID ?? null, Nombre = Mun.Nombre },
                                             Entidad = new Entidad() { EntidadID = RepA.EntidadID ?? null, Nombre = Ent.Nombre },
                                             Otorgante = RepA != null && RepA.Otorgante != null ? RepA.Otorgante : "",
                                             Puesto = RepA != null && RepA.Puesto != null ? RepA.Puesto : "",
                                             FechaEscritura = RepA.FechaEscritura,
                                          },

                                             Domicilio = new Domicilio()
                                             {
                                                 DomicilioID = Dom.DomicilioID,
                                                 CP = (!string.IsNullOrEmpty(Dom.CP) ? Dom.CP : ""),
                                                 Colonia = (!string.IsNullOrEmpty(Dom.Colonia) ? Dom.Colonia : ""),
                                                 Calle = (!string.IsNullOrEmpty(Dom.Calle) ? Dom.Calle : ""),
                                                 NumeroExterior = (!string.IsNullOrEmpty(Dom.NumeroExterior) ? Dom.NumeroExterior : ""),
                                                 Latitud = (!string.IsNullOrEmpty(Dom.Latitud) ? Dom.Latitud : ""),
                                                 Longitud = (!string.IsNullOrEmpty(Dom.Longitud) ? Dom.Longitud : ""),
                                                 Activo = Dom.Activo
                                             }
                             };
                Patrones p = new Patrones();
                if (patron.Any())
                {
                    var pa = await patron.ToListAsync();
                    p.Clave = pa.FirstOrDefault().Clave;
                    p.Nombre = pa.FirstOrDefault().Nombre;
                    p.PrimerApellido = pa.FirstOrDefault().PrimerApellido;
                    p.SegundoApellido = pa.FirstOrDefault().SegundoApellido;
                    p.RazonSocial = pa.FirstOrDefault().RazonSocial;
                    p.TipoIdentificacion = pa.FirstOrDefault().TipoIdentificacion;
                    p.NumeroIdentificacion = pa.FirstOrDefault().NumeroIdentificacion;
                    p.PatronID = pa.FirstOrDefault().PatronID;
                    p.RatificacionID = pa.FirstOrDefault().RatificacionID;
                    p.TipoPersonaID = pa.FirstOrDefault().TipoPersonaID;
                    p.RamaEmpresaID = pa.FirstOrDefault().RamaEmpresaID;
                    p.GiroEmpresaID = pa.FirstOrDefault().GiroEmpresaID;
                    p.Representante = pa.FirstOrDefault().Representante;
                    p.RepresentanteAcredita = pa.FirstOrDefault().RepresentanteAcredita;
                    p.Pago = pa.FirstOrDefault().Pago;
                    p.TipoRepresentante = pa.FirstOrDefault().TipoRepresentante;
                    p.Domicilio = pa.FirstOrDefault().Domicilio;
                }

                return p;

            }
            catch (Exception ex)
            { return null; }



        }

        //[HttpGet]
        //[Route("{PatronID}")]
        //public async Task<ActionResult<IEnumerable<Patrones>>> GetByPatron(Guid PatronID)
        //{
        //    try
        //    {
        //        var patron = from P in _context.Patron
        //                     join R in _context.Set<Representante>() on P.RepresentanteID equals R.RepresentanteID into RepresentanteLeft
        //                     from Rep in RepresentanteLeft.DefaultIfEmpty()
        //                     join Pers in _context.Set<Persona>() on P.PatronID equals Pers.PersonaID into PersLeft
        //                     from Perso in PersLeft.DefaultIfEmpty()

        //                     join TIP in _context.Set<TipoIdentificacion>() on Perso.TipoIdentificacionID equals TIP.TipoIdentificacionID into TIPLeft
        //                     from TipoIdPerso in TIPLeft.DefaultIfEmpty()

        //                     join Emp in _context.Set<Empresa>() on P.PatronID equals Emp.EmpresaID into EmpLeft
        //                     from Empr in EmpLeft.DefaultIfEmpty()
        //                     join RA in _context.Set<RepresentanteAcredita>() on P.RepresentanteAcreditaID equals RA.RepresentanteAcreditaID into RALeft
        //                     from RepA in RALeft.DefaultIfEmpty()
        //                     join TP in _context.Set<TipoSujeto>() on P.TipoPersonaID equals TP.TipoSujetoID into TPLeft
        //                     from TPer in TPLeft.DefaultIfEmpty()
        //                     join TI in _context.Set<TipoIdentificacion>() on Rep.TipoIdentificacion.TipoIdentificacionID equals TI.TipoIdentificacionID into TILeft
        //                     from TipoId in TILeft.DefaultIfEmpty()
        //                     join Per in _context.Set<Personalidad>() on RepA.PersonalidadID equals Per.PersonalidadID into PerLeft
        //                     from Personal in PerLeft.DefaultIfEmpty()
        //                     join M in _context.Set<Municipio>() on RepA.MunicipioID equals M.MunicipioID into MLeft
        //                     from Mun in MLeft.DefaultIfEmpty()
        //                     join E in _context.Set<Entidad>() on RepA.EntidadID equals E.EntidadID into ELeft
        //                     from Ent in ELeft.DefaultIfEmpty()
        //                     where P.PatronID == PatronID && P.Activo == 1
        //                     select new Patrones()
        //                     {
        //                         RatificacionID = P.RatificacionID,
        //                         PatronID = P.PatronID,
        //                         Clave = Perso != null && Perso.CURP != null && Perso.CURP != string.Empty && Perso.CURP != "" ? Perso.CURP : Empr.RFC,
        //                         Nombre = Perso != null && Perso.Nombre != null && Perso.Nombre != string.Empty && Perso.Nombre != "" ? Perso.Nombre : Empr.NombreComercial,
        //                         PrimerApellido = Perso != null && Perso.PrimerApellido != null && Perso.PrimerApellido != string.Empty && Perso.PrimerApellido != "" ? Perso.PrimerApellido : "",
        //                         SegundoApellido = Perso != null && Perso.SegundoApellido != null && Perso.SegundoApellido != string.Empty && Perso.SegundoApellido != "" ? Perso.SegundoApellido : "",
        //                         RazonSocial = Empr != null && Empr.RazonSocial != null && Empr.RazonSocial != string.Empty && Empr.RazonSocial != "" ? Empr.RazonSocial : "",
        //                         TipoSujeto = new TipoSujeto() { TipoSujetoID = P.TipoPersonaID ?? 0, Nombre = TPer.Nombre },
        //                         Activo = P.Activo,
        //                         UsuarioCaptura = P.UsuarioCaptura != null ? P.UsuarioCaptura : "",
        //                         FechaCaptura = P.FechaCaptura,
        //                         UsuarioModifico = P.UsuarioModifico != null ? P.UsuarioModifico : "",
        //                         FechaModifico = P.FechaModifico,
        //                         TipoRepresentante = P.TipoRepresentante > 0 ? P.TipoRepresentante : 0,
        //                         TipoPersonaID = P.TipoPersonaID > 0 ? P.TipoPersonaID : 0,
        //                         TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = Perso.TipoIdentificacionID ?? 0, Nombre = TipoIdPerso.Nombre },
        //                         NumeroIdentificacion = Perso != null && Perso.NumeroIdentificacion != null && Perso.NumeroIdentificacion != string.Empty && Perso.NumeroIdentificacion != "" ? Perso.NumeroIdentificacion : "",

        //                         Representante = new Representante()
        //                         {
        //                             RepresentanteID = Rep != null && Rep.RepresentanteID > 0 ? Rep.RepresentanteID : 0,
        //                             Nombre = Rep != null && Rep.Nombre != null ? Rep.Nombre : "",
        //                             PrimerApellido = Rep != null && Rep.PrimerApellido != null ? Rep.PrimerApellido : "",
        //                             SegundoApellido = Rep != null && Rep.SegundoApellido != null ? Rep.SegundoApellido : "",
        //                             TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = P.TipoPersonaID ?? 0, Nombre = TipoId.Nombre },
        //                             NumeroIdentificacion = Rep != null && Rep.NumeroIdentificacion != null ? Rep.NumeroIdentificacion : "",
        //                             Observacion = Rep.Observacion != null ? Rep.Observacion : "",
        //                             Personalidad = new Personalidad() { PersonalidadID = RepA.PersonalidadID ?? 0, Nombre = Personal.Nombre },
        //                         },

        //                         RepresentanteAcredita = new RepresentanteAcreditas()
        //                         {
        //                             RepresentanteAcreditaID = RepA != null && RepA.RepresentanteAcreditaID > 0 ? RepA.RepresentanteAcreditaID : 0,
        //                             Personalidad = new Personalidad() { PersonalidadID = RepA.PersonalidadID ?? 0, Nombre = Personal.Nombre },
        //                             Numero = RepA != null && RepA.Numero != null ? RepA.Numero : "",
        //                             FechaCartaPoder = RepA.FechaCartaPoder,
        //                             Notario = RepA != null && RepA.Notario != null ? RepA.Notario : "",
        //                             NumNotaria = RepA != null && RepA.NumNotaria != null ? RepA.NumNotaria : 0,
        //                             Municipio = new Municipio() { MunicipioID = RepA.MunicipioID ?? null, Nombre = Mun.Nombre },
        //                             Entidad = new Entidad() { EntidadID = RepA.EntidadID ?? null, Nombre = Ent.Nombre },
        //                             Otorgante = RepA != null && RepA.Otorgante != null ? RepA.Otorgante : "",
        //                             Puesto = RepA != null && RepA.Puesto != null ? RepA.Puesto : "",
        //                             FechaEscritura = RepA.FechaEscritura,
        //                         }
        //                     };
        //        var LstRat = await patron.ToListAsync();

        //        return LstRat;

        //    }
        //    catch (Exception ex)
        //    { return null; }


        //}

    }
}