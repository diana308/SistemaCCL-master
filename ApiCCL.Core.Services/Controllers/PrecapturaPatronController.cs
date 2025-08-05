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
    public class PrecapturaPatronController : ControllerBase
    {
        private readonly CCLContext _context;

        public PrecapturaPatronController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/PrecapturaPatron
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrecapturaPatron>>> GetPrecapturaPatron()
        {
            return await _context.PrecapturaPatron.ToListAsync();
        }

        [HttpGet]
        [Route("ByID/{PatronID}")]
        public async Task<ActionResult<PrecapturaPatrones>> GetPrecapturaPatronID(Guid PatronID)
        {
            try
            {

                var precapturaPatron = from P in _context.PrecapturaPatron

                                       join Repr in _context.Set<PrecapturaRepresentante>() on P.PrecapturaRepresentanteID equals Repr.PrecapturaRepresentanteID into RepresentanteLeft
                                       from Rep in RepresentanteLeft.DefaultIfEmpty()

                                       join Pers in _context.Set<PrecapturaPersona>() on P.PatronID equals Pers.PrecapturaPersonaID into PersLeft
                                       from PerP in PersLeft.DefaultIfEmpty()
                                       join Emp in _context.Set<PrecapturaEmpresa>() on P.PatronID equals Emp.PrecapturaEmpresaID into EmpLeft
                                       from Empr in EmpLeft.DefaultIfEmpty()
                                           //join TIPo in _context.Set<TipoIdentificacion>() on Rep.TipoIdentificacionEnLineaID equals TIPo.TipoIdentificacionID into TIPoLeft
                                           //from TIPe in TIPoLeft.DefaultIfEmpty()
                                       join RA in _context.Set<PrecapturaRepresentanteAcredita>() on P.PrecapturaRepresentanteAcreditaID equals RA.PrecapturaRepresentanteAcreditaID into RALeft
                                       from RepA in RALeft.DefaultIfEmpty()
                                       join Pers in _context.Set<Personalidad>() on RepA.PersonalidadID equals Pers.PersonalidadID into PersoLeft
                                       from Personali in PersoLeft.DefaultIfEmpty()

                                       join ER in _context.Set<Entidad>() on RepA.EntidadID equals ER.EntidadID into ERLeft
                                       from EntR in ERLeft.DefaultIfEmpty()
                                       join MR in _context.Set<Municipio>() on RepA.MunicipioID equals MR.MunicipioID into MRLeft
                                       from MunR in MRLeft.DefaultIfEmpty()
                                       where P.PatronID == PatronID && P.Activo == 1
                                       select new PrecapturaPatrones()
                                       {
                                           PrecapturaRatificacionID = P.PrecapturaRatificacionID,
                                           PatronID = P != null && P.PatronID != Guid.Empty ? P.PatronID : Guid.Empty,
                                           Clave = PerP != null && PerP.CURP != null && PerP.CURP != string.Empty && PerP.CURP != "" ? PerP.CURP : Empr.RFC,
                                           Nombre = PerP != null && PerP.Nombre != null && PerP.Nombre != string.Empty && PerP.Nombre != "" ? PerP.Nombre : Empr.NombreComercial,
                                           PrimerApellido = PerP != null && PerP.PrimerApellido != null && PerP.PrimerApellido != string.Empty && PerP.PrimerApellido != "" ? PerP.PrimerApellido : "",
                                           SegundoApellido = PerP != null && PerP.SegundoApellido != null && PerP.SegundoApellido != string.Empty && PerP.SegundoApellido != "" ? PerP.SegundoApellido : "",
                                           RazonSocial = Empr != null && Empr.RazonSocial != null && Empr.RazonSocial != string.Empty && Empr.RazonSocial != "" ? Empr.RazonSocial : "",
                                           TipoSujeto = new TipoSujeto() { TipoSujetoID = P.TipoPersonaID ?? 0 },
                                           Activo = P.Activo,
                                           UsuarioCaptura = P.UsuarioCaptura != null ? P.UsuarioCaptura : "",
                                           FechaCaptura = P.FechaCaptura,
                                           UsuarioModifico = P.UsuarioModifico != null ? P.UsuarioModifico : "",
                                           FechaModifico = P.FechaModifico,
                                           TipoRepresentante = P.TipoRepresentante > 0 ? P.TipoRepresentante : 0,
                                           TipoPersonaID = P.TipoPersonaID > 0 ? P.TipoPersonaID : 0,
                                           TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = PerP.TipoIdentificacionID ?? 0 },
                                           NumeroIdentificacion = PerP != null && PerP.NumeroIdentificacion != null && PerP.NumeroIdentificacion != string.Empty && PerP.NumeroIdentificacion != "" ? PerP.NumeroIdentificacion : "",

                                           PrecapturaRepresentante = new PrecapturaRepresentantes()
                                           {
                                               PrecapturaRepresentanteID = Rep != null && Rep.PrecapturaRepresentanteID > 0 ? Rep.PrecapturaRepresentanteID : 0,
                                               Nombre = Rep != null && Rep.Nombre != null ? Rep.Nombre : "",
                                               PrimerApellido = Rep != null && Rep.PrimerApellido != null ? Rep.PrimerApellido : "",
                                               SegundoApellido = Rep != null && Rep.SegundoApellido != null ? Rep.SegundoApellido : "",
                                               //TipoIdentificacionEnLinea = new TipoIdentificacionEnLinea() { TipoIdentificacionEnLineaID = P.TipoPersonaID ?? 0, Nombre = TipoId.Nombre },
                                               NumeroIdentificacion = Rep != null && Rep.NumeroIdentificacion != null ? Rep.NumeroIdentificacion : "",
                                               Observacion = Rep.Observacion != null ? Rep.Observacion : "",
                                               Personalidad = new Personalidad() { PersonalidadID = RepA.PersonalidadID ?? 0, Nombre = Personali.Nombre },
                                           },
                                           PrecapturaRepresentanteAcredita = new PrecapturaRepresentanteAcreditas()
                                           {
                                               PrecapturaRepresentanteAcreditaID = RepA != null && RepA.PrecapturaRepresentanteAcreditaID > 0 ? RepA.PrecapturaRepresentanteAcreditaID : 0,
                                               Personalidad = new Personalidad() { PersonalidadID = RepA.PersonalidadID ?? 0, Nombre = Personali.Nombre },
                                               Numero = RepA != null && RepA.Numero != null ? RepA.Numero : "",
                                               FechaCartaPoder = RepA.FechaCartaPoder,
                                               Notario = RepA != null && RepA.Notario != null ? RepA.Notario : "",
                                               NumNotaria = RepA != null && RepA.NumNotaria != null ? RepA.NumNotaria : 0,
                                               Municipio = new Municipio() { MunicipioID = RepA.MunicipioID ?? null, Nombre = MunR.Nombre },
                                               Entidad = new Entidad() { EntidadID = RepA.EntidadID ?? null, Nombre = EntR.Nombre },
                                               Otorgante = RepA != null && RepA.Otorgante != null ? RepA.Otorgante : "",
                                               Puesto = RepA != null && RepA.Puesto != null ? RepA.Puesto : "",
                                               FechaEscritura = RepA.FechaEscritura,
                                           }
                                       };



                PrecapturaPatrones p = new PrecapturaPatrones();
                if (precapturaPatron.Any())
                {
                    var pp = await precapturaPatron.ToListAsync();

                    p.PrecapturaRatificacionID = pp.FirstOrDefault().PrecapturaRatificacionID;
                    p.PatronID = pp.FirstOrDefault().PatronID;
                    p.Clave = pp.FirstOrDefault().Clave;
                    p.Nombre = pp.FirstOrDefault().Nombre;
                    p.PrimerApellido = pp.FirstOrDefault().PrimerApellido;
                    p.SegundoApellido = pp.FirstOrDefault().SegundoApellido;
                    p.RazonSocial = pp.FirstOrDefault().RazonSocial;
                    p.TipoSujeto = pp.FirstOrDefault().TipoSujeto;
                    p.Activo = pp.FirstOrDefault().Activo;
                    p.TipoRepresentante = pp.FirstOrDefault().TipoRepresentante;
                    p.TipoPersonaID = pp.FirstOrDefault().TipoPersonaID;
                    p.TipoIdentificacion = pp.FirstOrDefault().TipoIdentificacion;
                    p.NumeroIdentificacion = pp.FirstOrDefault().NumeroIdentificacion;
                    p.PrecapturaRepresentante = pp.FirstOrDefault().PrecapturaRepresentante;
                    p.PrecapturaRepresentanteAcredita = pp.FirstOrDefault().PrecapturaRepresentanteAcredita;

                }
                return p;
            }
            catch (Exception ex)
            { return null; }
        }


        [HttpPost]
        public async Task<ActionResult<PrecapturaPatron>> PostPrecapturaPatron(PrecapturaPatron precapturaPatron)
        {
            _context.PrecapturaPatron.Add(precapturaPatron);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetPrecapturaPatron", new { id = precapturaPatron.PatronID }, precapturaPatron);
        }
    }
}