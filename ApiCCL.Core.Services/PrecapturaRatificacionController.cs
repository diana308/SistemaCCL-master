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
    public class PrecapturaRatificacionController : ControllerBase
    {
        private readonly CCLContext _context;

        public PrecapturaRatificacionController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Ratificacion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrecapturaRatificacion>>> GetPrecapturaRatificacion()
        {
            return await _context.PrecapturaRatificacion.ToListAsync();
        }


        [HttpPost]
        public async Task<ActionResult<PrecapturaRatificacion>> PostPrecapturaRatificacion(PrecapturaRatificacion precapturaRatificacion)
        {
            if (precapturaRatificacion.PrecapturaRatificacionID != Guid.Empty)
            {
                _context.Entry(precapturaRatificacion).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetPrecapturaRatificacion", new { id = precapturaRatificacion.PrecapturaRatificacionID }, precapturaRatificacion);
            }
            else
            {

                string Folio = string.Empty;
                string NumeroExp = string.Empty;
                var sede = await _context.Sede.FindAsync(precapturaRatificacion.SedeCompetenciaID);
                var totalSol = from R in _context.PrecapturaRatificacion
                               where R.SedeCompetenciaID == precapturaRatificacion.SedeCompetenciaID
                               && R.FechaCaptura.Value.Year == DateTime.Now.Year
                               select new PrecapturaRatificacion()
                               {
                                   PrecapturaRatificacionID = R.PrecapturaRatificacionID
                               };

                precapturaRatificacion.FolioRatificacion = string.Concat(Enumerable.Repeat("0", (5 - Convert.ToString(totalSol.Count() + 1).Length))) + (totalSol.Count() + 1) + "/" + DateTime.Now.ToString("yyyy") + "/" + sede.Abreviatura;
                precapturaRatificacion.NumeroExpediente = precapturaRatificacion.FolioRatificacion + '/' + "ENL";
                _context.PrecapturaRatificacion.Add(precapturaRatificacion);

                await _context.SaveChangesAsync();
                return CreatedAtAction("GetPrecapturaRatificacion", new { id = precapturaRatificacion.PrecapturaRatificacionID }, precapturaRatificacion);
            }
        }


        [HttpGet]
        [Route("{PrecapturaRatificacionID}")]
        public async Task<ActionResult<PrecapturaRatificaciones>> GetPrecapturaRatificacion(Guid PrecapturaRatificacionID)
        {
            try
            {

                var precapturaRatificaciones = from R in _context.PrecapturaRatificacion
                                               join RE in _context.Set<RamaEmpresa>() on R.RamaEmpresaID equals RE.RamaEmpresaID into RamaEmpresaLeft
                                               from REL in RamaEmpresaLeft.DefaultIfEmpty()
                                               join GE in _context.Set<GiroEmpresa>() on R.GiroEmpresaID equals GE.GiroEmpresaID into GiroEmpresaLeft
                                               from GEL in GiroEmpresaLeft.DefaultIfEmpty()
                                               join TP in _context.Set<TipoSujeto>() on R.TipoPersonaPatron equals TP.TipoSujetoID into TPLeft
                                               from TPerP in TPLeft.DefaultIfEmpty()

                                                   //empleado persona
                                               join PE in _context.Set<PrecapturaPersona>() on R.EmpleadoID equals PE.PrecapturaPersonaID into PerEmpLeft
                                               from PerE in PerEmpLeft.DefaultIfEmpty()
                                               join ES in _context.Set<Escolaridad>() on PerE.EscolaridadID equals ES.EscolaridadID into ESLeft
                                               from ESC in ESLeft.DefaultIfEmpty()
                                               join N in _context.Set<Nacionalidad>() on PerE.NacionalidadID equals N.NacionalidadID into NLeft
                                               from NA in NLeft.DefaultIfEmpty()
                                               join GV in _context.Set<GrupoVulnerable>() on PerE.GrupoVulnerableID equals GV.GrupoVulnerableID into GVLeft
                                               from GrV in GVLeft.DefaultIfEmpty()
                                               join TIPo in _context.Set<TipoIdentificacion>() on PerE.TipoIdentificacionID equals TIPo.TipoIdentificacionID into TIPoLeft
                                               from TIPe in TIPoLeft.DefaultIfEmpty()
                                               join DomRE in _context.Set<PrecapturaPersonaDomicilio>() on PerE.PrecapturaPersonaID equals DomRE.PrecapturaPersonaID into DomRELeft
                                               from DomE in DomRELeft.DefaultIfEmpty()
                                               join Domi in _context.Set<PrecapturaDomicilio>() on DomE.PrecapturaDomicilioID equals Domi.PrecapturaDomicilioID into DomiLeft
                                               from Dom in DomiLeft.DefaultIfEmpty()
                                               join Enti in _context.Set<Entidad>() on Dom.EntidadID equals Enti.EntidadID into EntiLeft
                                               from Ent in EntiLeft.DefaultIfEmpty()
                                               join Muni in _context.Set<Municipio>() on Dom.MunicipioID equals Muni.MunicipioID into MuniLeft
                                               from Mun in MuniLeft.DefaultIfEmpty()
                                               join TipoVia in _context.Set<TipoVialidad>() on Dom.TipoVialidadID equals TipoVia.TipoVialidadID into TipoViaLeft
                                               from TipoV in TipoViaLeft.DefaultIfEmpty()

                                                   //patrón
                                               join Patr in _context.Set<PrecapturaPatron>() on R.PatronID equals Patr.PatronID into PatrLeft
                                               from P in PatrLeft.DefaultIfEmpty()
                                               join Repr in _context.Set<PrecapturaRepresentante>() on P.PrecapturaRepresentanteID equals Repr.PrecapturaRepresentanteID into RepresentanteLeft
                                               from Rep in RepresentanteLeft.DefaultIfEmpty()
                                                   //join TIPo in _context.Set<TipoIdentificacion>() on PerE.TipoIdentificacionID equals TIPo.TipoIdentificacionID into TIPoLeft
                                                   //from TIPe in TIPoLeft.DefaultIfEmpty()
                                               join RA in _context.Set<PrecapturaRepresentanteAcredita>() on P.PrecapturaRepresentanteAcreditaID equals RA.PrecapturaRepresentanteAcreditaID into RALeft
                                               from RepA in RALeft.DefaultIfEmpty()
                                               join Pers in _context.Set<Personalidad>() on RepA.PersonalidadID equals Pers.PersonalidadID into PersoLeft
                                               from Personali in PersoLeft.DefaultIfEmpty()

                                               join ER in _context.Set<Entidad>() on RepA.EntidadID equals ER.EntidadID into ERLeft
                                               from EntR in ERLeft.DefaultIfEmpty()
                                               join MR in _context.Set<Municipio>() on RepA.MunicipioID equals MR.MunicipioID into MRLeft
                                               from MunR in MRLeft.DefaultIfEmpty()

                                                   //patrón persona
                                               join Pers in _context.Set<PrecapturaPersona>() on P.PatronID equals Pers.PrecapturaPersonaID into PersLeft
                                               from PerP in PersLeft.DefaultIfEmpty()
                                               join ESP in _context.Set<Escolaridad>() on PerP.EscolaridadID equals ESP.EscolaridadID into ESPLeft
                                               from ESCP in ESPLeft.DefaultIfEmpty()
                                               join NP in _context.Set<Nacionalidad>() on PerP.NacionalidadID equals NP.NacionalidadID into NLPLeft
                                               from NAP in NLPLeft.DefaultIfEmpty()
                                               join GVP in _context.Set<GrupoVulnerable>() on PerP.GrupoVulnerableID equals GVP.GrupoVulnerableID into GVPLeft
                                               from GrVP in GVPLeft.DefaultIfEmpty()
                                               join TIPoP in _context.Set<TipoIdentificacion>() on PerP.TipoIdentificacionID equals TIPoP.TipoIdentificacionID into TIPoPLeft
                                               from TIPeP in TIPoPLeft.DefaultIfEmpty()
                                               join DomPRP in _context.Set<PrecapturaPersonaDomicilio>() on PerP.PrecapturaPersonaID equals DomPRP.PrecapturaPersonaID into DomPRPLeft
                                               from DomPREP in DomPRPLeft.DefaultIfEmpty()
                                               join DomPP in _context.Set<PrecapturaDomicilio>() on DomPREP.PrecapturaDomicilioID equals DomPP.PrecapturaDomicilioID into DomPPLeft
                                               from DomPerP in DomPPLeft.DefaultIfEmpty()
                                               join EntiP in _context.Set<Entidad>() on DomPerP.EntidadID equals EntiP.EntidadID into EntiPLeft
                                               from EntP in EntiPLeft.DefaultIfEmpty()
                                               join MuniP in _context.Set<Municipio>() on DomPerP.MunicipioID equals MuniP.MunicipioID into MuniPLeft
                                               from MunP in MuniPLeft.DefaultIfEmpty()
                                               join TipoViaP in _context.Set<TipoVialidad>() on DomPerP.TipoVialidadID equals TipoViaP.TipoVialidadID into TipoViaPLeft
                                               from TipoVP in TipoViaPLeft.DefaultIfEmpty()


                                                   //patrón empresa
                                               join Emp in _context.Set<PrecapturaEmpresa>() on P.PatronID equals Emp.PrecapturaEmpresaID into EmpLeft
                                               from Empr in EmpLeft.DefaultIfEmpty()
                                               join RegJ in _context.Set<RamaEmpresa>() on R.RamaEmpresaID equals RegJ.RamaEmpresaID into RegJELeft
                                               from RJ in RegJELeft.DefaultIfEmpty()
                                               join RamEP in _context.Set<RamaEmpresa>() on R.RamaEmpresaID equals RamEP.RamaEmpresaID into RamaEPLeft
                                               from REP in RamaEPLeft.DefaultIfEmpty()
                                               join GiEP in _context.Set<GiroEmpresa>() on R.GiroEmpresaID equals GiEP.GiroEmpresaID into GiEPLeft
                                               from GEP in GiEPLeft.DefaultIfEmpty()

                                                   //join DomPRPE in _context.Set<PrecapturaPersonaDomicilio>() on Empr.PrecapturaEmpresaID equals DomPRPE.PrecapturaPersonaID into DomPRPELeft
                                                   //from DomPRPE in DomPRPELeft.DefaultIfEmpty()
                                                   //join DomPPE in _context.Set<PrecapturaDomicilio>() on DomPRPE.PrecapturaDomicilioID equals DomPPE.PrecapturaDomicilioID into DomPPELeft
                                                   //from DomPerPE in DomPPLeft.DefaultIfEmpty()
                                                   //join EntiE in _context.Set<Entidad>() on DomPerPE.EntidadID equals EntiE.EntidadID into EntiELeft
                                                   //from EntE in EntiPLeft.DefaultIfEmpty()
                                                   //join MuniE in _context.Set<Municipio>() on DomPerPE.MunicipioID equals MuniE.MunicipioID into MuniELeft
                                                   //from MunE in MuniPLeft.DefaultIfEmpty()
                                                   //join TipoViaE in _context.Set<TipoVialidad>() on DomPerPE.TipoVialidadID equals TipoViaE.TipoVialidadID into TipoViaELeft
                                                   //from TipoVE in TipoViaELeft.DefaultIfEmpty()


                                                   //join Per in _context.Set<Personalidad>() on Rep.PersonalidadID equals Per.PersonalidadID into PerLeft
                                                   //from Personal in PerLeft.DefaultIfEmpty()


                                                   //join TI in _context.Set<TipoIdentificacionEnLinea>() on Rep.TipoIdentificacionEnLineaID equals TI.TipoIdentificacionEnLineaID into TILeft
                                                   //from TipoId in TILeft.DefaultIfEmpty()

                                               join U in _context.Set<Usuario>() on R.UsuarioCaptura equals U.Usr into UsuarioLeft
                                               from Usu in UsuarioLeft.DefaultIfEmpty()


                                               where R.PrecapturaRatificacionID == PrecapturaRatificacionID && R.Activo == 1
                                               orderby R.FechaCaptura descending
                                               select new PrecapturaRatificaciones()
                                               {
                                                   PrecapturaRatificacionID = R != null && R.PrecapturaRatificacionID != Guid.Empty ? R.PrecapturaRatificacionID : Guid.Empty,
                                                   FolioRatificacion = R != null && R.FolioRatificacion != null && R.FolioRatificacion != string.Empty && R.FolioRatificacion != "" ? R.FolioRatificacion : "",
                                                   NumeroExpediente = R != null && R.NumeroExpediente != null && R.NumeroExpediente != string.Empty && R.NumeroExpediente != "" ? R.NumeroExpediente : "",
                                                   EmpleadoID = R != null && R.EmpleadoID != Guid.Empty ? R.EmpleadoID : Guid.Empty,
                                                   PatronID = R != null && R.PatronID != Guid.Empty ? R.PatronID : Guid.Empty,
                                                   SedeCompetenciaID = R.SedeCompetenciaID != null ? R.SedeCompetenciaID : 0,
                                                   Activo = R.Activo,
                                                   UsuarioCaptura = Usu != null && Usu.Nombre != null && Usu.Nombre != string.Empty && Usu.Nombre != "" ? Usu.Nombre + " " + Usu.PrimerApellido + " " + Usu.SegundoApellido : "",
                                                   FechaCaptura = R.FechaCaptura,
                                                   UsuarioModifico = R.UsuarioModifico != null ? R.UsuarioModifico : "",
                                                   FechaModifico = R.FechaModifico,
                                                   TipoPersonaEmpleado = R.TipoPersonaEmpleado,
                                                   TipoPersonaPatron = R.TipoPersonaPatron,
                                                   Procuraduria = R.Procuraduria,
                                                   RepresentanteEmpleadoID = R.RepresentanteEmpleadoID != null && R.RepresentanteEmpleadoID > 0 ? R.RepresentanteEmpleadoID : 0,
                                                   GiroObservaciones = R != null && R.GiroObservaciones != null ? R.GiroObservaciones : "",

                                                   RamaEmpresa = new RamaEmpresa() { RamaEmpresaID = R.RamaEmpresaID ?? 0, Nombre = REL.Nombre },
                                                   GiroEmpresa = new GiroEmpresa()
                                                   {
                                                       GiroEmpresaID = Convert.ToInt32(R.GiroEmpresaID),
                                                       Nombre = GEL.Nombre
                                                   },

                                                   PersonaEmpleado = new PrecapturaPersonas()//PersonaEmpleado
                                                   {
                                                       PrecapturaPersonaID = PerE != null && !string.IsNullOrEmpty(PerE.PrecapturaPersonaID.ToString()) ? PerE.PrecapturaPersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                                       CURP = PerE != null && PerE.CURP != null && PerE.CURP != string.Empty && PerE.CURP != "" ? PerE.CURP : "",
                                                       Nombre = PerE != null && PerE.Nombre != null && PerE.Nombre != string.Empty && PerE.Nombre != "" ? PerE.Nombre : "",
                                                       PrimerApellido = PerE != null && PerE.PrimerApellido != null && PerE.PrimerApellido != string.Empty && PerE.PrimerApellido != "" ? PerE.PrimerApellido : "",
                                                       SegundoApellido = PerE != null && PerE.SegundoApellido != null && PerE.SegundoApellido != string.Empty && PerE.SegundoApellido != "" ? PerE.SegundoApellido : "",
                                                       TelefonoCel = PerE != null && PerE.TelefonoCel != null && PerE.TelefonoCel != string.Empty && PerE.TelefonoCel != "" ? PerE.TelefonoCel : "",
                                                       Correo = PerE != null && PerE.Correo != null && PerE.Correo != string.Empty && PerE.Correo != "" ? PerE.Correo : "",
                                                       Genero = new Genero() { GeneroID = PerE.GeneroID ?? 0 },
                                                       Escolaridad = new Escolaridad() { EscolaridadID = PerE.EscolaridadID ?? 0, Nombre = ESC.Nombre },
                                                       Nacionalidad = new Nacionalidad() { NacionalidadID = (short?)(PerE.NacionalidadID ?? 0), Nombre = NA.Nombre },
                                                       EstadoCivilID = PerE != null && PerE.EstadoCivilID > 0 ? PerE.EstadoCivilID : 0,
                                                       GrupoVulnerable = new GrupoVulnerable() { GrupoVulnerableID = PerE.GrupoVulnerableID ?? 0, Nombre = GrV.Nombre },
                                                       NombreOcupacion = PerE != null && PerE.NombreOcupacion != "" && PerE.NombreOcupacion != null && PerE.NombreOcupacion != string.Empty ? PerE.NombreOcupacion : "",
                                                       TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = PerE.TipoIdentificacionID ?? 0, Nombre = TIPe.Nombre },
                                                       NumeroIdentificacion = PerE != null && PerE.NumeroIdentificacion != null && PerE.NumeroIdentificacion != "" && PerE.NumeroIdentificacion != string.Empty ? PerE.NumeroIdentificacion : "",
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

                                                   },

                                                   PrecapturaPatron = new PrecapturaPatrones()
                                                   {
                                                       PrecapturaRatificacionID = R.PrecapturaRatificacionID,
                                                       PatronID = P != null && P.PatronID != Guid.Empty ? P.PatronID : Guid.Empty,
                                                       Clave = PerP != null && PerP.CURP != null && PerP.CURP != string.Empty && PerP.CURP != "" ? PerP.CURP : Empr.RFC,
                                                       Nombre = PerP != null && PerP.Nombre != null && PerP.Nombre != string.Empty && PerP.Nombre != "" ? PerP.Nombre : Empr.NombreComercial,
                                                       PrimerApellido = PerP != null && PerP.PrimerApellido != null && PerP.PrimerApellido != string.Empty && PerP.PrimerApellido != "" ? PerP.PrimerApellido : "",
                                                       SegundoApellido = PerP != null && PerP.SegundoApellido != null && PerP.SegundoApellido != string.Empty && PerP.SegundoApellido != "" ? PerP.SegundoApellido : "",
                                                       RazonSocial = Empr != null && Empr.RazonSocial != null && Empr.RazonSocial != string.Empty && Empr.RazonSocial != "" ? Empr.RazonSocial : "",
                                                       TipoSujeto = new TipoSujeto() { TipoSujetoID = P.TipoPersonaID ?? 0, Nombre = TIPe.Nombre },
                                                       Activo = P.Activo,
                                                       UsuarioCaptura = P.UsuarioCaptura != null ? P.UsuarioCaptura : "",
                                                       FechaCaptura = P.FechaCaptura,
                                                       UsuarioModifico = P.UsuarioModifico != null ? P.UsuarioModifico : "",
                                                       FechaModifico = P.FechaModifico,
                                                       TipoRepresentante = P.TipoRepresentante > 0 ? P.TipoRepresentante : 0,
                                                       TipoPersonaID = P.TipoPersonaID > 0 ? P.TipoPersonaID : 0,
                                                       TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = PerP.TipoIdentificacionID ?? 0, Nombre = TIPe.Nombre },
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
                                                   },
                                                   PersonaPatron = new PrecapturaPersonas()
                                                   {
                                                       PrecapturaPersonaID = PerP != null && !string.IsNullOrEmpty(PerP.PrecapturaPersonaID.ToString()) ? PerP.PrecapturaPersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                                       CURP = PerP != null && PerP.CURP != null && PerP.CURP != string.Empty && PerP.CURP != "" ? PerP.CURP : "",
                                                       Nombre = PerP != null && PerP.Nombre != null && PerP.Nombre != string.Empty && PerP.Nombre != "" ? PerP.Nombre : "",
                                                       PrimerApellido = PerP != null && PerP.PrimerApellido != null && PerP.PrimerApellido != string.Empty && PerP.PrimerApellido != "" ? PerP.PrimerApellido : "",
                                                       SegundoApellido = PerP != null && PerP.SegundoApellido != null && PerP.SegundoApellido != string.Empty && PerP.SegundoApellido != "" ? PerP.SegundoApellido : "",
                                                       TelefonoCel = PerP != null && PerP.TelefonoCel != null && PerP.TelefonoCel != string.Empty && PerP.TelefonoCel != "" ? PerP.TelefonoCel : "",
                                                       Correo = PerP != null && PerP.Correo != null && PerP.Correo != string.Empty && PerP.Correo != "" ? PerP.Correo : "",
                                                       GeneroID = PerP != null && PerP.GeneroID > 0 ? PerP.GeneroID : 0, //new Genero() { GeneroID = PerP.GeneroID ?? 0, Nombre = Genero.Nombre },
                                                       Escolaridad = new Escolaridad() { EscolaridadID = PerP.EscolaridadID ?? 0, Nombre = ESC.Nombre },
                                                       Nacionalidad = new Nacionalidad() { NacionalidadID = (short?)(PerP.NacionalidadID ?? 0), Nombre = NA.Nombre },
                                                       EstadoCivilID = PerP != null && PerP.EstadoCivilID > 0 ? PerP.EstadoCivilID : 0,
                                                       GrupoVulnerable = new GrupoVulnerable() { GrupoVulnerableID = PerP.GrupoVulnerableID ?? 0, Nombre = GrV.Nombre },
                                                       NombreOcupacion = PerP != null && PerP.NombreOcupacion != "" && PerP.NombreOcupacion != null && PerP.NombreOcupacion != string.Empty ? PerP.NombreOcupacion : "",
                                                       TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = PerP.TipoIdentificacionID ?? 0, Nombre = TIPe.Nombre },
                                                       NumeroIdentificacion = PerP != null && PerP.NumeroIdentificacion != null && PerP.NumeroIdentificacion != "" && PerP.NumeroIdentificacion != string.Empty ? PerP.NumeroIdentificacion : "",

                                                       PrecapturaDomicilio = new PrecapturaDomicilios()
                                                       {
                                                           Calle = DomPerP.Calle ?? "",
                                                           CP = DomPerP.CP ?? "",
                                                           Colonia = DomPerP.Colonia ?? "",
                                                           NumeroExterior = DomPerP.NumeroExterior ?? "",
                                                           NumeroInterior = DomPerP.NumeroInterior ?? "",
                                                           ReferenciaCalles = DomPerP.ReferenciaCalles ?? "",
                                                           Entidad = new Entidad() { EntidadID = (EntP.EntidadID ?? ""), Nombre = EntP.Nombre },
                                                           Municipio = new Municipio() { MunicipioID = (MunP.MunicipioID ?? ""), Nombre = MunP.Nombre },
                                                           TipoVialidad = new TipoVialidad() { TipoVialidadID = TipoVP.TipoVialidadID > 0 ? TipoVP.TipoVialidadID : 0, Nombre = TipoVP.Nombre },

                                                       },

                                                   },

                                                   EmpresaPatron = new PrecapturaEmpresas()
                                                   {
                                                       PrecapturaEmpresaID = Empr != null && !string.IsNullOrEmpty(Empr.PrecapturaEmpresaID.ToString()) ? Empr.PrecapturaEmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                                       RFC = Empr != null && Empr.RFC != null && Empr.RFC != string.Empty && Empr.RFC != "" ? Empr.RFC : "",
                                                       NombreComercial = Empr != null && Empr.NombreComercial != null && Empr.NombreComercial != string.Empty && Empr.NombreComercial != "" ? Empr.NombreComercial : "",
                                                       RazonSocial = Empr != null && Empr.RazonSocial != null && Empr.RazonSocial != string.Empty && Empr.RazonSocial != "" ? Empr.RazonSocial : "",
                                                       RegimenJuridico = new RegimenJuridico() { RegimenJuridicoID = Empr.RegimenJuridicoID ?? 0, Nombre = RJ.Nombre },
                                                       Correo = Empr != null && Empr.Correo != null && Empr.Correo != string.Empty && Empr.Correo != "" ? Empr.Correo : "",
                                                       RamaEmpresa = new RamaEmpresa() { RamaEmpresaID = Empr.RamaID ?? 0, Nombre = REL.Nombre },
                                                       GiroEmpresa = new GiroEmpresa() { GiroEmpresaID = Empr.GiroID ?? 0, Nombre = GEL.Nombre },
                                                       Telefono = Empr != null && Empr.Telefono != null && Empr.Telefono != string.Empty && Empr.Telefono != "" ? Empr.Telefono : "",


                                                   }
                                               };



                PrecapturaRatificaciones r = new PrecapturaRatificaciones();
                if (precapturaRatificaciones.Any())
                {
                    var rat = await precapturaRatificaciones.ToListAsync();
                    r.PrecapturaRatificacionID = rat.FirstOrDefault().PrecapturaRatificacionID;
                    r.FolioRatificacion = rat.FirstOrDefault().FolioRatificacion;
                    r.NumeroExpediente = rat.FirstOrDefault().NumeroExpediente;
                    r.NumeroExpediente = rat.FirstOrDefault().NumeroExpediente;
                    r.EmpleadoID = rat.FirstOrDefault().EmpleadoID;
                    r.PatronID = rat.FirstOrDefault().PatronID;
                    r.Monto = rat.FirstOrDefault().Monto;
                    r.TipoPagoID = rat.FirstOrDefault().TipoPagoID;
                    r.Cheque = rat.FirstOrDefault().Cheque;
                    r.Cuenta = rat.FirstOrDefault().Cuenta;
                    r.Banco = rat.FirstOrDefault().Banco;
                    r.SedeCompetenciaID = rat.FirstOrDefault().SedeCompetenciaID;
                    r.Activo = rat.FirstOrDefault().Activo;
                    r.UsuarioCaptura = rat.FirstOrDefault().UsuarioCaptura;
                    r.FechaCaptura = rat.FirstOrDefault().FechaCaptura;
                    r.UsuarioModifico = rat.FirstOrDefault().UsuarioModifico;
                    r.FechaModifico = rat.FirstOrDefault().FechaModifico;
                    r.TipoPersonaEmpleado = rat.FirstOrDefault().TipoPersonaEmpleado;
                    r.TipoPersonaPatron = rat.FirstOrDefault().TipoPersonaPatron;
                    r.Procuraduria = rat.FirstOrDefault().Procuraduria;
                    r.RepresentanteEmpleadoID = rat.FirstOrDefault().RepresentanteEmpleadoID;
                    r.TipoRepresentantePatronID = rat.FirstOrDefault().TipoRepresentantePatronID;

                    r.RamaEmpresa = new RamaEmpresa();
                    r.RamaEmpresa = rat.FirstOrDefault().RamaEmpresa;
                    r.GiroEmpresa = new GiroEmpresa();
                    r.GiroEmpresa = rat.FirstOrDefault().GiroEmpresa;

                    r.PersonaEmpleado = new PrecapturaPersonas();
                    r.PersonaEmpleado = rat.FirstOrDefault().PersonaEmpleado;


                    r.PrecapturaPatron = new PrecapturaPatrones();
                    r.PrecapturaPatron = rat.FirstOrDefault().PrecapturaPatron;

                    r.PersonaPatron = new PrecapturaPersonas();
                    r.PersonaPatron = rat.FirstOrDefault().PersonaPatron;

                    r.EmpresaPatron = new PrecapturaEmpresas();
                    r.EmpresaPatron = rat.FirstOrDefault().EmpresaPatron;

                }

                return r;

            }
            catch (Exception ex)
            { return null; }


        }

        [HttpGet]
        [Route("GetByPrecapturaNumeroExp/{NumeroExpediente}")]
        public async Task<ActionResult<PrecapturaRatificaciones>> GetPrecapturaRatificacion(string NumeroExpediente)
        {
            try
            {
                Guid PreRatificacionID = new Guid("00000000-0000-0000-0000-000000000000");
                NumeroExpediente = NumeroExpediente.Replace("_", "/");

                var precapturaRatificaciones = from R in _context.PrecapturaRatificacion
                                               join RE in _context.Set<RamaEmpresa>() on R.RamaEmpresaID equals RE.RamaEmpresaID into RamaEmpresaLeft
                                               from REL in RamaEmpresaLeft.DefaultIfEmpty()
                                               join GE in _context.Set<GiroEmpresa>() on R.GiroEmpresaID equals GE.GiroEmpresaID into GiroEmpresaLeft
                                               from GEL in GiroEmpresaLeft.DefaultIfEmpty()
                                               join TP in _context.Set<TipoSujeto>() on R.TipoPersonaPatron equals TP.TipoSujetoID into TPLeft
                                               from TPerP in TPLeft.DefaultIfEmpty()

                                                   //empleado persona
                                               join PE in _context.Set<PrecapturaPersona>() on R.EmpleadoID equals PE.PrecapturaPersonaID into PerEmpLeft
                                               from PerE in PerEmpLeft.DefaultIfEmpty()
                                               join ES in _context.Set<Escolaridad>() on PerE.EscolaridadID equals ES.EscolaridadID into ESLeft
                                               from ESC in ESLeft.DefaultIfEmpty()
                                               join N in _context.Set<Nacionalidad>() on PerE.NacionalidadID equals N.NacionalidadID into NLeft
                                               from NA in NLeft.DefaultIfEmpty()
                                               join GV in _context.Set<GrupoVulnerable>() on PerE.GrupoVulnerableID equals GV.GrupoVulnerableID into GVLeft
                                               from GrV in GVLeft.DefaultIfEmpty()
                                               join TIPo in _context.Set<TipoIdentificacion>() on PerE.TipoIdentificacionID equals TIPo.TipoIdentificacionID into TIPoLeft
                                               from TIPe in TIPoLeft.DefaultIfEmpty()
                                               join DomRE in _context.Set<PrecapturaPersonaDomicilio>() on PerE.PrecapturaPersonaID equals DomRE.PrecapturaPersonaID into DomRELeft
                                               from DomE in DomRELeft.DefaultIfEmpty()
                                               join Domi in _context.Set<PrecapturaDomicilio>() on DomE.PrecapturaDomicilioID equals Domi.PrecapturaDomicilioID into DomiLeft
                                               from Dom in DomiLeft.DefaultIfEmpty()
                                               join Enti in _context.Set<Entidad>() on Dom.EntidadID equals Enti.EntidadID into EntiLeft
                                               from Ent in EntiLeft.DefaultIfEmpty()
                                               join Muni in _context.Set<Municipio>() on Dom.MunicipioID equals Muni.MunicipioID into MuniLeft
                                               from Mun in MuniLeft.DefaultIfEmpty()
                                               join TipoVia in _context.Set<TipoVialidad>() on Dom.TipoVialidadID equals TipoVia.TipoVialidadID into TipoViaLeft
                                               from TipoV in TipoViaLeft.DefaultIfEmpty()

                                                   //patrón
                                               join Patr in _context.Set<PrecapturaPatron>() on R.PatronID equals Patr.PatronID into PatrLeft
                                               from P in PatrLeft.DefaultIfEmpty()
                                               join Repr in _context.Set<PrecapturaRepresentante>() on P.PrecapturaRepresentanteID equals Repr.PrecapturaRepresentanteID into RepresentanteLeft
                                               from Rep in RepresentanteLeft.DefaultIfEmpty()
                                                   //join TIPo in _context.Set<TipoIdentificacion>() on PerE.TipoIdentificacionID equals TIPo.TipoIdentificacionID into TIPoLeft
                                                   //from TIPe in TIPoLeft.DefaultIfEmpty()
                                               join RA in _context.Set<PrecapturaRepresentanteAcredita>() on P.PrecapturaRepresentanteAcreditaID equals RA.PrecapturaRepresentanteAcreditaID into RALeft
                                               from RepA in RALeft.DefaultIfEmpty()
                                               join Pers in _context.Set<Personalidad>() on RepA.PersonalidadID equals Pers.PersonalidadID into PersoLeft
                                               from Personali in PersoLeft.DefaultIfEmpty()

                                               join ER in _context.Set<Entidad>() on RepA.EntidadID equals ER.EntidadID into ERLeft
                                               from EntR in ERLeft.DefaultIfEmpty()
                                               join MR in _context.Set<Municipio>() on RepA.MunicipioID equals MR.MunicipioID into MRLeft
                                               from MunR in MRLeft.DefaultIfEmpty()

                                                   //patrón persona
                                               join Pers in _context.Set<PrecapturaPersona>() on P.PatronID equals Pers.PrecapturaPersonaID into PersLeft
                                               from PerP in PersLeft.DefaultIfEmpty()
                                               join ESP in _context.Set<Escolaridad>() on PerP.EscolaridadID equals ESP.EscolaridadID into ESPLeft
                                               from ESCP in ESPLeft.DefaultIfEmpty()
                                               join NP in _context.Set<Nacionalidad>() on PerP.NacionalidadID equals NP.NacionalidadID into NLPLeft
                                               from NAP in NLPLeft.DefaultIfEmpty()
                                               join GVP in _context.Set<GrupoVulnerable>() on PerP.GrupoVulnerableID equals GVP.GrupoVulnerableID into GVPLeft
                                               from GrVP in GVPLeft.DefaultIfEmpty()
                                               join TIPoP in _context.Set<TipoIdentificacion>() on PerP.TipoIdentificacionID equals TIPoP.TipoIdentificacionID into TIPoPLeft
                                               from TIPeP in TIPoPLeft.DefaultIfEmpty()
                                               join DomPRP in _context.Set<PrecapturaPersonaDomicilio>() on PerP.PrecapturaPersonaID equals DomPRP.PrecapturaPersonaID into DomPRPLeft
                                               from DomPREP in DomPRPLeft.DefaultIfEmpty()
                                               join DomPP in _context.Set<PrecapturaDomicilio>() on DomPREP.PrecapturaDomicilioID equals DomPP.PrecapturaDomicilioID into DomPPLeft
                                               from DomPerP in DomPPLeft.DefaultIfEmpty()
                                               join EntiP in _context.Set<Entidad>() on DomPerP.EntidadID equals EntiP.EntidadID into EntiPLeft
                                               from EntP in EntiPLeft.DefaultIfEmpty()
                                               join MuniP in _context.Set<Municipio>() on DomPerP.MunicipioID equals MuniP.MunicipioID into MuniPLeft
                                               from MunP in MuniPLeft.DefaultIfEmpty()
                                               join TipoViaP in _context.Set<TipoVialidad>() on DomPerP.TipoVialidadID equals TipoViaP.TipoVialidadID into TipoViaPLeft
                                               from TipoVP in TipoViaPLeft.DefaultIfEmpty()


                                                   //patrón empresa
                                               join Emp in _context.Set<PrecapturaEmpresa>() on P.PatronID equals Emp.PrecapturaEmpresaID into EmpLeft
                                               from Empr in EmpLeft.DefaultIfEmpty()
                                               join RegJ in _context.Set<RamaEmpresa>() on R.RamaEmpresaID equals RegJ.RamaEmpresaID into RegJELeft
                                               from RJ in RegJELeft.DefaultIfEmpty()
                                               join RamEP in _context.Set<RamaEmpresa>() on R.RamaEmpresaID equals RamEP.RamaEmpresaID into RamaEPLeft
                                               from REP in RamaEPLeft.DefaultIfEmpty()
                                               join GiEP in _context.Set<GiroEmpresa>() on R.GiroEmpresaID equals GiEP.GiroEmpresaID into GiEPLeft
                                               from GEP in GiEPLeft.DefaultIfEmpty()

                                                   //join DomPRPE in _context.Set<PrecapturaPersonaDomicilio>() on Empr.PrecapturaEmpresaID equals DomPRPE.PrecapturaPersonaID into DomPRPELeft
                                                   //from DomPRPE in DomPRPELeft.DefaultIfEmpty()
                                                   //join DomPPE in _context.Set<PrecapturaDomicilio>() on DomPRPE.PrecapturaDomicilioID equals DomPPE.PrecapturaDomicilioID into DomPPELeft
                                                   //from DomPerPE in DomPPLeft.DefaultIfEmpty()
                                                   //join EntiE in _context.Set<Entidad>() on DomPerPE.EntidadID equals EntiE.EntidadID into EntiELeft
                                                   //from EntE in EntiPLeft.DefaultIfEmpty()
                                                   //join MuniE in _context.Set<Municipio>() on DomPerPE.MunicipioID equals MuniE.MunicipioID into MuniELeft
                                                   //from MunE in MuniPLeft.DefaultIfEmpty()
                                                   //join TipoViaE in _context.Set<TipoVialidad>() on DomPerPE.TipoVialidadID equals TipoViaE.TipoVialidadID into TipoViaELeft
                                                   //from TipoVE in TipoViaELeft.DefaultIfEmpty()


                                                   //join Per in _context.Set<Personalidad>() on Rep.PersonalidadID equals Per.PersonalidadID into PerLeft
                                                   //from Personal in PerLeft.DefaultIfEmpty()


                                                   //join TI in _context.Set<TipoIdentificacionEnLinea>() on Rep.TipoIdentificacionEnLineaID equals TI.TipoIdentificacionEnLineaID into TILeft
                                                   //from TipoId in TILeft.DefaultIfEmpty()

                                               join U in _context.Set<Usuario>() on R.UsuarioCaptura equals U.Usr into UsuarioLeft
                                               from Usu in UsuarioLeft.DefaultIfEmpty()


                                               where R.NumeroExpediente == NumeroExpediente && R.Activo == 1
                                               orderby R.FechaCaptura descending
                                               select new PrecapturaRatificaciones()
                                               {
                                                   PrecapturaRatificacionID = R != null && R.PrecapturaRatificacionID != Guid.Empty ? R.PrecapturaRatificacionID : Guid.Empty,
                                                   FolioRatificacion = R != null && R.FolioRatificacion != null && R.FolioRatificacion != string.Empty && R.FolioRatificacion != "" ? R.FolioRatificacion : "",
                                                   NumeroExpediente = R != null && R.NumeroExpediente != null && R.NumeroExpediente != string.Empty && R.NumeroExpediente != "" ? R.NumeroExpediente : "",
                                                   EmpleadoID = R != null && R.EmpleadoID != Guid.Empty ? R.EmpleadoID : Guid.Empty,
                                                   SedeCompetenciaID = R.SedeCompetenciaID != null ? R.SedeCompetenciaID : 0,
                                                   Activo = R.Activo,
                                                   UsuarioCaptura = Usu != null && Usu.Nombre != null && Usu.Nombre != string.Empty && Usu.Nombre != "" ? Usu.Nombre + " " + Usu.PrimerApellido + " " + Usu.SegundoApellido : "",
                                                   FechaCaptura = R.FechaCaptura,
                                                   UsuarioModifico = R.UsuarioModifico != null ? R.UsuarioModifico : "",
                                                   FechaModifico = R.FechaModifico,
                                                   TipoPersonaEmpleado = R.TipoPersonaEmpleado,
                                                   TipoPersonaPatron = R.TipoPersonaPatron,
                                                   Procuraduria = R.Procuraduria,
                                                   RepresentanteEmpleadoID = R.RepresentanteEmpleadoID != null && R.RepresentanteEmpleadoID > 0 ? R.RepresentanteEmpleadoID : 0,
                                                   GiroObservaciones = R != null && R.GiroObservaciones != null ? R.GiroObservaciones : "",

                                                   RamaEmpresa = new RamaEmpresa() { RamaEmpresaID = R.RamaEmpresaID ?? 0, Nombre = REL.Nombre },
                                                   GiroEmpresa = new GiroEmpresa()
                                                   {
                                                       GiroEmpresaID = Convert.ToInt32(R.GiroEmpresaID),
                                                       Nombre = GEL.Nombre
                                                   },

                                                   PersonaEmpleado = new PrecapturaPersonas()//PersonaEmpleado
                                                   {
                                                       PrecapturaPersonaID = PerE != null && !string.IsNullOrEmpty(PerE.PrecapturaPersonaID.ToString()) ? PerE.PrecapturaPersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                                       CURP = PerE != null && PerE.CURP != null && PerE.CURP != string.Empty && PerE.CURP != "" ? PerE.CURP : "",
                                                       Nombre = PerE != null && PerE.Nombre != null && PerE.Nombre != string.Empty && PerE.Nombre != "" ? PerE.Nombre : "",
                                                       PrimerApellido = PerE != null && PerE.PrimerApellido != null && PerE.PrimerApellido != string.Empty && PerE.PrimerApellido != "" ? PerE.PrimerApellido : "",
                                                       SegundoApellido = PerE != null && PerE.SegundoApellido != null && PerE.SegundoApellido != string.Empty && PerE.SegundoApellido != "" ? PerE.SegundoApellido : "",
                                                       TelefonoCel = PerE != null && PerE.TelefonoCel != null && PerE.TelefonoCel != string.Empty && PerE.TelefonoCel != "" ? PerE.TelefonoCel : "",
                                                       Correo = PerE != null && PerE.Correo != null && PerE.Correo != string.Empty && PerE.Correo != "" ? PerE.Correo : "",
                                                       GeneroID = PerE != null && PerE.GeneroID > 0 ? PerE.GeneroID : 0, //new Genero() { GeneroID = PerE.GeneroID ?? 0, Nombre = Genero.Nombre },
                                                       Escolaridad = new Escolaridad() { EscolaridadID = PerE.EscolaridadID ?? 0, Nombre = ESC.Nombre },
                                                       Nacionalidad = new Nacionalidad() { NacionalidadID = (short?)(PerE.NacionalidadID ?? 0), Nombre = NA.Nombre },
                                                       EstadoCivilID = PerE != null && PerE.EstadoCivilID > 0 ? PerE.EstadoCivilID : 0,
                                                       GrupoVulnerable = new GrupoVulnerable() { GrupoVulnerableID = PerE.GrupoVulnerableID ?? 0, Nombre = GrV.Nombre },
                                                       NombreOcupacion = PerE != null && PerE.NombreOcupacion != "" && PerE.NombreOcupacion != null && PerE.NombreOcupacion != string.Empty ? PerE.NombreOcupacion : "",
                                                       TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = PerE.TipoIdentificacionID ?? 0, Nombre = TIPe.Nombre },
                                                       NumeroIdentificacion = PerE != null && PerE.NumeroIdentificacion != null && PerE.NumeroIdentificacion != "" && PerE.NumeroIdentificacion != string.Empty ? PerE.NumeroIdentificacion : "",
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

                                                   },

                                                   PrecapturaPatron = new PrecapturaPatrones()
                                                   {
                                                       PrecapturaRatificacionID = R.PrecapturaRatificacionID,
                                                       PatronID = P != null && P.PatronID != Guid.Empty ? P.PatronID : Guid.Empty,
                                                       Clave = PerP != null && PerP.CURP != null && PerP.CURP != string.Empty && PerP.CURP != "" ? PerP.CURP : Empr.RFC,
                                                       Nombre = PerP != null && PerP.Nombre != null && PerP.Nombre != string.Empty && PerP.Nombre != "" ? PerP.Nombre : Empr.NombreComercial,
                                                       PrimerApellido = PerP != null && PerP.PrimerApellido != null && PerP.PrimerApellido != string.Empty && PerP.PrimerApellido != "" ? PerP.PrimerApellido : "",
                                                       SegundoApellido = PerP != null && PerP.SegundoApellido != null && PerP.SegundoApellido != string.Empty && PerP.SegundoApellido != "" ? PerP.SegundoApellido : "",
                                                       RazonSocial = Empr != null && Empr.RazonSocial != null && Empr.RazonSocial != string.Empty && Empr.RazonSocial != "" ? Empr.RazonSocial : "",
                                                       TipoSujeto = new TipoSujeto() { TipoSujetoID = P.TipoPersonaID ?? 0, Nombre = TIPe.Nombre },
                                                       Activo = P.Activo,
                                                       UsuarioCaptura = P.UsuarioCaptura != null ? P.UsuarioCaptura : "",
                                                       FechaCaptura = P.FechaCaptura,
                                                       UsuarioModifico = P.UsuarioModifico != null ? P.UsuarioModifico : "",
                                                       FechaModifico = P.FechaModifico,
                                                       TipoRepresentante = P.TipoRepresentante > 0 ? P.TipoRepresentante : 0,
                                                       TipoPersonaID = P.TipoPersonaID > 0 ? P.TipoPersonaID : 0,
                                                       TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = PerP.TipoIdentificacionID ?? 0, Nombre = TIPe.Nombre },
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
                                                   },
                                                   PersonaPatron = new PrecapturaPersonas()
                                                   {
                                                       PrecapturaPersonaID = PerP != null && !string.IsNullOrEmpty(PerP.PrecapturaPersonaID.ToString()) ? PerP.PrecapturaPersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                                       CURP = PerP != null && PerP.CURP != null && PerP.CURP != string.Empty && PerP.CURP != "" ? PerP.CURP : "",
                                                       Nombre = PerP != null && PerP.Nombre != null && PerP.Nombre != string.Empty && PerP.Nombre != "" ? PerP.Nombre : "",
                                                       PrimerApellido = PerP != null && PerP.PrimerApellido != null && PerP.PrimerApellido != string.Empty && PerP.PrimerApellido != "" ? PerP.PrimerApellido : "",
                                                       SegundoApellido = PerP != null && PerP.SegundoApellido != null && PerP.SegundoApellido != string.Empty && PerP.SegundoApellido != "" ? PerP.SegundoApellido : "",
                                                       TelefonoCel = PerP != null && PerP.TelefonoCel != null && PerP.TelefonoCel != string.Empty && PerP.TelefonoCel != "" ? PerP.TelefonoCel : "",
                                                       Correo = PerP != null && PerP.Correo != null && PerP.Correo != string.Empty && PerP.Correo != "" ? PerP.Correo : "",
                                                       GeneroID = PerP != null && PerP.GeneroID > 0 ? PerP.GeneroID : 0, //new Genero() { GeneroID = PerP.GeneroID ?? 0, Nombre = Genero.Nombre },
                                                       Escolaridad = new Escolaridad() { EscolaridadID = PerP.EscolaridadID ?? 0, Nombre = ESC.Nombre },
                                                       Nacionalidad = new Nacionalidad() { NacionalidadID = (short?)(PerP.NacionalidadID ?? 0), Nombre = NA.Nombre },
                                                       EstadoCivilID = PerP != null && PerP.EstadoCivilID > 0 ? PerP.EstadoCivilID : 0,
                                                       GrupoVulnerable = new GrupoVulnerable() { GrupoVulnerableID = PerP.GrupoVulnerableID ?? 0, Nombre = GrV.Nombre },
                                                       NombreOcupacion = PerP != null && PerP.NombreOcupacion != "" && PerP.NombreOcupacion != null && PerP.NombreOcupacion != string.Empty ? PerP.NombreOcupacion : "",
                                                       TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = PerP.TipoIdentificacionID ?? 0, Nombre = TIPe.Nombre },
                                                       NumeroIdentificacion = PerP != null && PerP.NumeroIdentificacion != null && PerP.NumeroIdentificacion != "" && PerP.NumeroIdentificacion != string.Empty ? PerP.NumeroIdentificacion : "",

                                                       PrecapturaDomicilio = new PrecapturaDomicilios()
                                                       {
                                                           Calle = DomPerP.Calle ?? "",
                                                           CP = DomPerP.CP ?? "",
                                                           Colonia = DomPerP.Colonia ?? "",
                                                           NumeroExterior = DomPerP.NumeroExterior ?? "",
                                                           NumeroInterior = DomPerP.NumeroInterior ?? "",
                                                           ReferenciaCalles = DomPerP.ReferenciaCalles ?? "",
                                                           Entidad = new Entidad() { EntidadID = (EntP.EntidadID ?? ""), Nombre = EntP.Nombre },
                                                           Municipio = new Municipio() { MunicipioID = (MunP.MunicipioID ?? ""), Nombre = MunP.Nombre },
                                                           TipoVialidad = new TipoVialidad() { TipoVialidadID = TipoVP.TipoVialidadID > 0 ? TipoVP.TipoVialidadID : 0, Nombre = TipoVP.Nombre },

                                                       },

                                                   },

                                                   EmpresaPatron = new PrecapturaEmpresas()
                                                   {
                                                       PrecapturaEmpresaID = Empr != null && !string.IsNullOrEmpty(Empr.PrecapturaEmpresaID.ToString()) ? Empr.PrecapturaEmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                                       RFC = Empr != null && Empr.RFC != null && Empr.RFC != string.Empty && Empr.RFC != "" ? Empr.RFC : "",
                                                       NombreComercial = Empr != null && Empr.NombreComercial != null && Empr.NombreComercial != string.Empty && Empr.NombreComercial != "" ? Empr.NombreComercial : "",
                                                       RazonSocial = Empr != null && Empr.RazonSocial != null && Empr.RazonSocial != string.Empty && Empr.RazonSocial != "" ? Empr.RazonSocial : "",
                                                       RegimenJuridico = new RegimenJuridico() { RegimenJuridicoID = Empr.RegimenJuridicoID ?? 0, Nombre = RJ.Nombre },
                                                       Correo = Empr != null && Empr.Correo != null && Empr.Correo != string.Empty && Empr.Correo != "" ? Empr.Correo : "",
                                                       RamaEmpresa = new RamaEmpresa() { RamaEmpresaID = Empr.RamaID ?? 0, Nombre = REL.Nombre },
                                                       GiroEmpresa = new GiroEmpresa() { GiroEmpresaID = Empr.GiroID ?? 0, Nombre = GEL.Nombre },
                                                       Telefono = Empr != null && Empr.Telefono != null && Empr.Telefono != string.Empty && Empr.Telefono != "" ? Empr.Telefono : "",


                                                   }
                                               };



                PrecapturaRatificaciones r = new PrecapturaRatificaciones();
                if (precapturaRatificaciones.Any())
                {
                    var rat = await precapturaRatificaciones.ToListAsync();
                    r.PrecapturaRatificacionID = rat.FirstOrDefault().PrecapturaRatificacionID;
                    r.FolioRatificacion = rat.FirstOrDefault().FolioRatificacion;
                    r.NumeroExpediente = rat.FirstOrDefault().NumeroExpediente;
                    r.NumeroExpediente = rat.FirstOrDefault().NumeroExpediente;
                    r.EmpleadoID = rat.FirstOrDefault().EmpleadoID;
                    r.PatronID = rat.FirstOrDefault().PatronID;
                    r.Monto = rat.FirstOrDefault().Monto;
                    r.TipoPagoID = rat.FirstOrDefault().TipoPagoID;
                    r.Cheque = rat.FirstOrDefault().Cheque;
                    r.Cuenta = rat.FirstOrDefault().Cuenta;
                    r.Banco = rat.FirstOrDefault().Banco;
                    r.SedeCompetenciaID = rat.FirstOrDefault().SedeCompetenciaID;
                    r.Activo = rat.FirstOrDefault().Activo;
                    r.UsuarioCaptura = rat.FirstOrDefault().UsuarioCaptura;
                    r.FechaCaptura = rat.FirstOrDefault().FechaCaptura;
                    r.UsuarioModifico = rat.FirstOrDefault().UsuarioModifico;
                    r.FechaModifico = rat.FirstOrDefault().FechaModifico;
                    r.TipoPersonaEmpleado = rat.FirstOrDefault().TipoPersonaEmpleado;
                    r.TipoPersonaPatron = rat.FirstOrDefault().TipoPersonaPatron;
                    r.Procuraduria = rat.FirstOrDefault().Procuraduria;
                    r.RepresentanteEmpleadoID = rat.FirstOrDefault().RepresentanteEmpleadoID;
                    r.TipoRepresentantePatronID = rat.FirstOrDefault().TipoRepresentantePatronID;

                    r.RamaEmpresa = new RamaEmpresa();
                    r.RamaEmpresa = rat.FirstOrDefault().RamaEmpresa;
                    r.GiroEmpresa = new GiroEmpresa();
                    r.GiroEmpresa = rat.FirstOrDefault().GiroEmpresa;

                    r.PersonaEmpleado = new PrecapturaPersonas();
                    r.PersonaEmpleado = rat.FirstOrDefault().PersonaEmpleado;


                    r.PrecapturaPatron = new PrecapturaPatrones();
                    r.PrecapturaPatron = rat.FirstOrDefault().PrecapturaPatron;

                    r.PersonaPatron = new PrecapturaPersonas();
                    r.PersonaPatron = rat.FirstOrDefault().PersonaPatron;

                    r.EmpresaPatron = new PrecapturaEmpresas();
                    r.EmpresaPatron = rat.FirstOrDefault().EmpresaPatron;

                }

                return r;

            }
            catch (Exception ex)
            { return null; }


        }


        [HttpGet]
        [Route("GetExpRat/{Exp}/{clave}")]
        public async Task<ActionResult<PrecapturaRatificaciones>> GetPrecapturaRatificacion(string Exp, string clave)
        {
            PrecapturaRatificaciones PRatificacion = new PrecapturaRatificaciones();
            try
            {
                //Exp = "00002/2024/PR/ENL";
                //clave = "SAD8611121N7";
                Exp = Exp.Replace("_", "/");
                var precapturaRatificaciones = from R in _context.PrecapturaRatificacion
                                                   //join RE in _context.Set<RamaEmpresa>() on R.RamaEmpresaID equals RE.RamaEmpresaID into RamaEmpresaLeft
                                                   //from REL in RamaEmpresaLeft.DefaultIfEmpty()
                                                   //join GE in _context.Set<GiroEmpresa>() on R.GiroEmpresaID equals GE.GiroEmpresaID into GiroEmpresaLeft
                                                   //from GEL in GiroEmpresaLeft.DefaultIfEmpty()
                                                   //join TP in _context.Set<TipoSujeto>() on R.TipoPersonaPatron equals TP.TipoSujetoID into TPLeft
                                                   //from TPerP in TPLeft.DefaultIfEmpty()

                                                   //empleado persona
                                               join PE in _context.Set<PrecapturaPersona>() on R.EmpleadoID equals PE.PrecapturaPersonaID into PerEmpLeft
                                               from PerE in PerEmpLeft.DefaultIfEmpty()
                                                   //join ES in _context.Set<Escolaridad>() on PerE.EscolaridadID equals ES.EscolaridadID into ESLeft
                                                   //from ESC in ESLeft.DefaultIfEmpty()
                                                   //join N in _context.Set<Nacionalidad>() on PerE.NacionalidadID equals N.NacionalidadID into NLeft
                                                   //from NA in NLeft.DefaultIfEmpty()
                                                   //join GV in _context.Set<GrupoVulnerable>() on PerE.GrupoVulnerableID equals GV.GrupoVulnerableID into GVLeft
                                                   //from GrV in GVLeft.DefaultIfEmpty()
                                                   //join TIPo in _context.Set<TipoIdentificacion>() on PerE.TipoIdentificacionID equals TIPo.TipoIdentificacionID into TIPoLeft
                                                   //from TIPe in TIPoLeft.DefaultIfEmpty()
                                                   //join DomRE in _context.Set<PrecapturaPersonaDomicilio>() on PerE.PrecapturaPersonaID equals DomRE.PrecapturaPersonaID into DomRELeft
                                                   //from DomE in DomRELeft.DefaultIfEmpty()
                                                   //join Domi in _context.Set<PrecapturaDomicilio>() on DomE.PrecapturaDomicilioID equals Domi.PrecapturaDomicilioID into DomiLeft
                                                   //from Dom in DomiLeft.DefaultIfEmpty()
                                                   //join Enti in _context.Set<Entidad>() on Dom.EntidadID equals Enti.EntidadID into EntiLeft
                                                   //from Ent in EntiLeft.DefaultIfEmpty()
                                                   //join Muni in _context.Set<Municipio>() on Dom.MunicipioID equals Muni.MunicipioID into MuniLeft
                                                   //from Mun in MuniLeft.DefaultIfEmpty()
                                                   //join TipoVia in _context.Set<TipoVialidad>() on Dom.TipoVialidadID equals TipoVia.TipoVialidadID into TipoViaLeft
                                                   //from TipoV in TipoViaLeft.DefaultIfEmpty()

                                                   //patrón
                                               join Patr in _context.Set<PrecapturaPatron>() on R.PatronID equals Patr.PatronID into PatrLeft
                                               from P in PatrLeft.DefaultIfEmpty()
                                                   //join Repr in _context.Set<PrecapturaRepresentante>() on P.PrecapturaRepresentanteID equals Repr.PrecapturaRepresentanteID into RepresentanteLeft
                                                   //from Rep in RepresentanteLeft.DefaultIfEmpty()
                                                   //    //join TIPo in _context.Set<TipoIdentificacion>() on PerE.TipoIdentificacionID equals TIPo.TipoIdentificacionID into TIPoLeft
                                                   //    //from TIPe in TIPoLeft.DefaultIfEmpty()
                                                   //join RA in _context.Set<PrecapturaRepresentanteAcredita>() on P.PrecapturaRepresentanteAcreditaID equals RA.PrecapturaRepresentanteAcreditaID into RALeft
                                                   //from RepA in RALeft.DefaultIfEmpty()
                                                   //join Pers in _context.Set<Personalidad>() on RepA.PersonalidadID equals Pers.PersonalidadID into PersoLeft
                                                   //from Personali in PersoLeft.DefaultIfEmpty()

                                                   //join ER in _context.Set<Entidad>() on RepA.EntidadID equals ER.EntidadID into ERLeft
                                                   //from EntR in ERLeft.DefaultIfEmpty()
                                                   //join MR in _context.Set<Municipio>() on RepA.MunicipioID equals MR.MunicipioID into MRLeft
                                                   //from MunR in MRLeft.DefaultIfEmpty()

                                                   //patrón persona
                                               join Pers in _context.Set<PrecapturaPersona>() on P.PatronID equals Pers.PrecapturaPersonaID into PersLeft
                                               from PerP in PersLeft.DefaultIfEmpty()
                                                   //join ESP in _context.Set<Escolaridad>() on PerP.EscolaridadID equals ESP.EscolaridadID into ESPLeft
                                                   //from ESCP in ESPLeft.DefaultIfEmpty()
                                                   //join NP in _context.Set<Nacionalidad>() on PerP.NacionalidadID equals NP.NacionalidadID into NLPLeft
                                                   //from NAP in NLPLeft.DefaultIfEmpty()
                                                   //join GVP in _context.Set<GrupoVulnerable>() on PerP.GrupoVulnerableID equals GVP.GrupoVulnerableID into GVPLeft
                                                   //from GrVP in GVPLeft.DefaultIfEmpty()
                                                   //join TIPoP in _context.Set<TipoIdentificacion>() on PerP.TipoIdentificacionID equals TIPoP.TipoIdentificacionID into TIPoPLeft
                                                   //from TIPeP in TIPoPLeft.DefaultIfEmpty()
                                                   //join DomPRP in _context.Set<PrecapturaPersonaDomicilio>() on PerP.PrecapturaPersonaID equals DomPRP.PrecapturaPersonaID into DomPRPLeft
                                                   //from DomPREP in DomPRPLeft.DefaultIfEmpty()
                                                   //join DomPP in _context.Set<PrecapturaDomicilio>() on DomPREP.PrecapturaDomicilioID equals DomPP.PrecapturaDomicilioID into DomPPLeft
                                                   //from DomPerP in DomPPLeft.DefaultIfEmpty()
                                                   //join EntiP in _context.Set<Entidad>() on DomPerP.EntidadID equals EntiP.EntidadID into EntiPLeft
                                                   //from EntP in EntiPLeft.DefaultIfEmpty()
                                                   //join MuniP in _context.Set<Municipio>() on DomPerP.MunicipioID equals MuniP.MunicipioID into MuniPLeft
                                                   //from MunP in MuniPLeft.DefaultIfEmpty()
                                                   //join TipoViaP in _context.Set<TipoVialidad>() on DomPerP.TipoVialidadID equals TipoViaP.TipoVialidadID into TipoViaPLeft
                                                   //from TipoVP in TipoViaPLeft.DefaultIfEmpty()


                                                   //patrón empresa
                                               join Emp in _context.Set<PrecapturaEmpresa>() on P.PatronID equals Emp.PrecapturaEmpresaID into EmpLeft
                                               from Empr in EmpLeft.DefaultIfEmpty()
                                                   //join RegJ in _context.Set<RamaEmpresa>() on R.RamaEmpresaID equals RegJ.RamaEmpresaID into RegJELeft
                                                   //from RJ in RegJELeft.DefaultIfEmpty()
                                                   //join RamEP in _context.Set<RamaEmpresa>() on R.RamaEmpresaID equals RamEP.RamaEmpresaID into RamaEPLeft
                                                   //from REP in RamaEPLeft.DefaultIfEmpty()
                                                   //join GiEP in _context.Set<GiroEmpresa>() on R.GiroEmpresaID equals GiEP.GiroEmpresaID into GiEPLeft
                                                   //from GEP in GiEPLeft.DefaultIfEmpty()

                                                   //join DomPRPE in _context.Set<PrecapturaPersonaDomicilio>() on Empr.PrecapturaEmpresaID equals DomPRPE.PrecapturaPersonaID into DomPRPELeft
                                                   //from DomPRPE in DomPRPELeft.DefaultIfEmpty()
                                                   //join DomPPE in _context.Set<PrecapturaDomicilio>() on DomPRPE.PrecapturaDomicilioID equals DomPPE.PrecapturaDomicilioID into DomPPELeft
                                                   //from DomPerPE in DomPPLeft.DefaultIfEmpty()
                                                   //join EntiE in _context.Set<Entidad>() on DomPerPE.EntidadID equals EntiE.EntidadID into EntiELeft
                                                   //from EntE in EntiPLeft.DefaultIfEmpty()
                                                   //join MuniE in _context.Set<Municipio>() on DomPerPE.MunicipioID equals MuniE.MunicipioID into MuniELeft
                                                   //from MunE in MuniPLeft.DefaultIfEmpty()
                                                   //join TipoViaE in _context.Set<TipoVialidad>() on DomPerPE.TipoVialidadID equals TipoViaE.TipoVialidadID into TipoViaELeft
                                                   //from TipoVE in TipoViaELeft.DefaultIfEmpty()


                                                   //join Per in _context.Set<Personalidad>() on Rep.PersonalidadID equals Per.PersonalidadID into PerLeft
                                                   //from Personal in PerLeft.DefaultIfEmpty()


                                                   //join TI in _context.Set<TipoIdentificacionEnLinea>() on Rep.TipoIdentificacionEnLineaID equals TI.TipoIdentificacionEnLineaID into TILeft
                                                   //from TipoId in TILeft.DefaultIfEmpty()

                                                   //join U in _context.Set<Usuario>() on R.UsuarioCaptura equals U.Usr into UsuarioLeft
                                                   //from Usu in UsuarioLeft.DefaultIfEmpty()


                                               where R.NumeroExpediente == Exp && (PerP.CURP == clave || Empr.RFC == clave) && R.Activo == 1
                                               orderby R.FechaCaptura descending
                                               select new PrecapturaRatificaciones()
                                               {
                                                   PrecapturaRatificacionID = R != null && R.PrecapturaRatificacionID != Guid.Empty ? R.PrecapturaRatificacionID : Guid.Empty,
                                                   FolioRatificacion = R != null && R.FolioRatificacion != null && R.FolioRatificacion != string.Empty && R.FolioRatificacion != "" ? R.FolioRatificacion : "",
                                                   NumeroExpediente = R != null && R.NumeroExpediente != null && R.NumeroExpediente != string.Empty && R.NumeroExpediente != "" ? R.NumeroExpediente : "",
                                                   EmpleadoID = R != null && R.EmpleadoID != Guid.Empty ? R.EmpleadoID : Guid.Empty,
                                                   SedeCompetenciaID = R.SedeCompetenciaID != null ? R.SedeCompetenciaID : 0,
                                                   Activo = R.Activo,
                                                   //UsuarioCaptura = Usu != null && Usu.Nombre != null && Usu.Nombre != string.Empty && Usu.Nombre != "" ? Usu.Nombre + " " + Usu.PrimerApellido + " " + Usu.SegundoApellido : "",
                                                   FechaCaptura = R.FechaCaptura,
                                                   UsuarioModifico = R.UsuarioModifico != null ? R.UsuarioModifico : "",
                                                   FechaModifico = R.FechaModifico,
                                                   TipoPersonaEmpleado = R.TipoPersonaEmpleado,
                                                   TipoPersonaPatron = R.TipoPersonaPatron,
                                                   Procuraduria = R.Procuraduria,
                                                   RepresentanteEmpleadoID = R.RepresentanteEmpleadoID != null && R.RepresentanteEmpleadoID > 0 ? R.RepresentanteEmpleadoID : 0,
                                                   GiroObservaciones = R != null && R.GiroObservaciones != null ? R.GiroObservaciones : "",

                                                   //RamaEmpresa = new RamaEmpresa() { RamaEmpresaID = R.RamaEmpresaID ?? 0, Nombre = REL.Nombre },
                                                   //GiroEmpresa = new GiroEmpresa()
                                                   //{
                                                   //    GiroEmpresaID = Convert.ToInt32(R.GiroEmpresaID),
                                                   //    Nombre = GEL.Nombre
                                                   //},

                                                   PersonaEmpleado = new PrecapturaPersonas()//PersonaEmpleado
                                                   {
                                                       NombreCompleto = PerE != null ? PerE.Nombre + " " + PerE.PrimerApellido + " " + PerE.SegundoApellido : ""
                                                       //    PrecapturaPersonaID = PerE != null && !string.IsNullOrEmpty(PerE.PrecapturaPersonaID.ToString()) ? PerE.PrecapturaPersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                                       //    CURP = PerE != null && PerE.CURP != null && PerE.CURP != string.Empty && PerE.CURP != "" ? PerE.CURP : "",
                                                       //    Nombre = PerE != null && PerE.Nombre != null && PerE.Nombre != string.Empty && PerE.Nombre != "" ? PerE.Nombre : "",
                                                       //    PrimerApellido = PerE != null && PerE.PrimerApellido != null && PerE.PrimerApellido != string.Empty && PerE.PrimerApellido != "" ? PerE.PrimerApellido : "",
                                                       //    SegundoApellido = PerE != null && PerE.SegundoApellido != null && PerE.SegundoApellido != string.Empty && PerE.SegundoApellido != "" ? PerE.SegundoApellido : "",
                                                       //    TelefonoCel = PerE != null && PerE.TelefonoCel != null && PerE.TelefonoCel != string.Empty && PerE.TelefonoCel != "" ? PerE.TelefonoCel : "",
                                                       //    Correo = PerE != null && PerE.Correo != null && PerE.Correo != string.Empty && PerE.Correo != "" ? PerE.Correo : "",
                                                       //    GeneroID = PerE != null && PerE.GeneroID > 0 ? PerE.GeneroID : 0, //new Genero() { GeneroID = PerE.GeneroID ?? 0, Nombre = Genero.Nombre },
                                                       //    Escolaridad = new Escolaridad() { EscolaridadID = PerE.EscolaridadID ?? 0, Nombre = ESC.Nombre },
                                                       //    Nacionalidad = new Nacionalidad() { NacionalidadID = (short?)(PerE.NacionalidadID ?? 0), Nombre = NA.Nombre },
                                                       //    EstadoCivilID = PerE != null && PerE.EstadoCivilID > 0 ? PerE.EstadoCivilID : 0,
                                                       //    GrupoVulnerable = new GrupoVulnerable() { GrupoVulnerableID = PerE.GrupoVulnerableID ?? 0, Nombre = GrV.Nombre },
                                                       //    NombreOcupacion = PerE != null && PerE.NombreOcupacion != "" && PerE.NombreOcupacion != null && PerE.NombreOcupacion != string.Empty ? PerE.NombreOcupacion : "",
                                                       //    TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = PerE.TipoIdentificacionID ?? 0, Nombre = TIPe.Nombre },
                                                       //    NumeroIdentificacion = PerE != null && PerE.NumeroIdentificacion != null && PerE.NumeroIdentificacion != "" && PerE.NumeroIdentificacion != string.Empty ? PerE.NumeroIdentificacion : "",
                                                       //    PrecapturaDomicilio = new PrecapturaDomicilios()
                                                       //    {
                                                       //        PrecapturaDomicilioID = (long)(DomE != null && DomE.PrecapturaDomicilioID > 0 ? (long?)DomE.PrecapturaDomicilioID : Convert.ToInt64(0)),
                                                       //        Calle = Dom.Calle ?? "",
                                                       //        CP = Dom.CP ?? "",
                                                       //        Colonia = Dom.Colonia ?? "",
                                                       //        NumeroExterior = Dom.NumeroExterior ?? "",
                                                       //        NumeroInterior = Dom.NumeroInterior ?? "",
                                                       //        ReferenciaCalles = Dom.ReferenciaCalles ?? "",
                                                       //        Entidad = new Entidad() { EntidadID = (Ent.EntidadID ?? ""), Nombre = Ent.Nombre },
                                                       //        Municipio = new Municipio() { MunicipioID = (Mun.MunicipioID ?? ""), Nombre = Mun.Nombre },
                                                       //        TipoVialidad = new TipoVialidad() { TipoVialidadID = TipoV.TipoVialidadID > 0 ? TipoV.TipoVialidadID : 0, Nombre = TipoV.Nombre },

                                                       //    },

                                                   },

                                                   //PrecapturaPatron = new PrecapturaPatrones()
                                                   //{
                                                   //    PrecapturaRatificacionID = R.PrecapturaRatificacionID,
                                                   //    PatronID = P != null && P.PatronID != Guid.Empty ? P.PatronID : Guid.Empty,
                                                   //    Clave = PerP != null && PerP.CURP != null && PerP.CURP != string.Empty && PerP.CURP != "" ? PerP.CURP : Empr.RFC,
                                                   //    Nombre = PerP != null && PerP.Nombre != null && PerP.Nombre != string.Empty && PerP.Nombre != "" ? PerP.Nombre : Empr.NombreComercial,
                                                   //    PrimerApellido = PerP != null && PerP.PrimerApellido != null && PerP.PrimerApellido != string.Empty && PerP.PrimerApellido != "" ? PerP.PrimerApellido : "",
                                                   //    SegundoApellido = PerP != null && PerP.SegundoApellido != null && PerP.SegundoApellido != string.Empty && PerP.SegundoApellido != "" ? PerP.SegundoApellido : "",
                                                   //    RazonSocial = Empr != null && Empr.RazonSocial != null && Empr.RazonSocial != string.Empty && Empr.RazonSocial != "" ? Empr.RazonSocial : "",
                                                   //    TipoSujeto = new TipoSujeto() { TipoSujetoID = P.TipoPersonaID ?? 0, Nombre = TIPe.Nombre },
                                                   //    Activo = P.Activo,
                                                   //    UsuarioCaptura = P.UsuarioCaptura != null ? P.UsuarioCaptura : "",
                                                   //    FechaCaptura = P.FechaCaptura,
                                                   //    UsuarioModifico = P.UsuarioModifico != null ? P.UsuarioModifico : "",
                                                   //    FechaModifico = P.FechaModifico,
                                                   //    TipoRepresentante = P.TipoRepresentante > 0 ? P.TipoRepresentante : 0,
                                                   //    TipoPersonaID = P.TipoPersonaID > 0 ? P.TipoPersonaID : 0,
                                                   //    TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = PerP.TipoIdentificacionID ?? 0, Nombre = TIPe.Nombre },
                                                   //    NumeroIdentificacion = PerP != null && PerP.NumeroIdentificacion != null && PerP.NumeroIdentificacion != string.Empty && PerP.NumeroIdentificacion != "" ? PerP.NumeroIdentificacion : "",

                                                   //    PrecapturaRepresentante = new PrecapturaRepresentantes()
                                                   //    {
                                                   //        PrecapturaRepresentanteID = Rep != null && Rep.PrecapturaRepresentanteID > 0 ? Rep.PrecapturaRepresentanteID : 0,
                                                   //        Nombre = Rep != null && Rep.Nombre != null ? Rep.Nombre : "",
                                                   //        PrimerApellido = Rep != null && Rep.PrimerApellido != null ? Rep.PrimerApellido : "",
                                                   //        SegundoApellido = Rep != null && Rep.SegundoApellido != null ? Rep.SegundoApellido : "",
                                                   //        //TipoIdentificacionEnLinea = new TipoIdentificacionEnLinea() { TipoIdentificacionEnLineaID = P.TipoPersonaID ?? 0, Nombre = TipoId.Nombre },
                                                   //        NumeroIdentificacion = Rep != null && Rep.NumeroIdentificacion != null ? Rep.NumeroIdentificacion : "",
                                                   //        Observacion = Rep.Observacion != null ? Rep.Observacion : "",
                                                   //        Personalidad = new Personalidad() { PersonalidadID = RepA.PersonalidadID ?? 0, Nombre = Personali.Nombre },
                                                   //    },

                                                   //    PrecapturaRepresentanteAcredita = new PrecapturaRepresentanteAcreditas()
                                                   //    {
                                                   //        PrecapturaRepresentanteAcreditaID = RepA != null && RepA.PrecapturaRepresentanteAcreditaID > 0 ? RepA.PrecapturaRepresentanteAcreditaID : 0,
                                                   //        Personalidad = new Personalidad() { PersonalidadID = RepA.PersonalidadID ?? 0, Nombre = Personali.Nombre },
                                                   //        Numero = RepA != null && RepA.Numero != null ? RepA.Numero : "",
                                                   //        FechaCartaPoder = RepA.FechaCartaPoder,
                                                   //        Notario = RepA != null && RepA.Notario != null ? RepA.Notario : "",
                                                   //        NumNotaria = RepA != null && RepA.NumNotaria != null ? RepA.NumNotaria : 0,
                                                   //        Municipio = new Municipio() { MunicipioID = RepA.MunicipioID ?? null, Nombre = MunR.Nombre },
                                                   //        Entidad = new Entidad() { EntidadID = RepA.EntidadID ?? null, Nombre = EntR.Nombre },
                                                   //        Otorgante = RepA != null && RepA.Otorgante != null ? RepA.Otorgante : "",
                                                   //        Puesto = RepA != null && RepA.Puesto != null ? RepA.Puesto : "",
                                                   //        FechaEscritura = RepA.FechaEscritura,
                                                   //    }
                                                   //},
                                                   PersonaPatron = new PrecapturaPersonas()
                                                   {
                                                       NombreCompleto = PerP != null ? PerP.Nombre + " " + PerP.PrimerApellido + " " + PerP.SegundoApellido : ""
                                                       //    PrecapturaPersonaID = PerP != null && !string.IsNullOrEmpty(PerP.PrecapturaPersonaID.ToString()) ? PerP.PrecapturaPersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                                       //    CURP = PerP != null && PerP.CURP != null && PerP.CURP != string.Empty && PerP.CURP != "" ? PerP.CURP : "",
                                                       //    Nombre = PerP != null && PerP.Nombre != null && PerP.Nombre != string.Empty && PerP.Nombre != "" ? PerP.Nombre : "",
                                                       //    PrimerApellido = PerP != null && PerP.PrimerApellido != null && PerP.PrimerApellido != string.Empty && PerP.PrimerApellido != "" ? PerP.PrimerApellido : "",
                                                       //    SegundoApellido = PerP != null && PerP.SegundoApellido != null && PerP.SegundoApellido != string.Empty && PerP.SegundoApellido != "" ? PerP.SegundoApellido : "",
                                                       //    TelefonoCel = PerP != null && PerP.TelefonoCel != null && PerP.TelefonoCel != string.Empty && PerP.TelefonoCel != "" ? PerP.TelefonoCel : "",
                                                       //    Correo = PerP != null && PerP.Correo != null && PerP.Correo != string.Empty && PerP.Correo != "" ? PerP.Correo : "",
                                                       //    GeneroID = PerP != null && PerP.GeneroID > 0 ? PerP.GeneroID : 0, //new Genero() { GeneroID = PerP.GeneroID ?? 0, Nombre = Genero.Nombre },
                                                       //    Escolaridad = new Escolaridad() { EscolaridadID = PerP.EscolaridadID ?? 0, Nombre = ESC.Nombre },
                                                       //    Nacionalidad = new Nacionalidad() { NacionalidadID = (short?)(PerP.NacionalidadID ?? 0), Nombre = NA.Nombre },
                                                       //    EstadoCivilID = PerP != null && PerP.EstadoCivilID > 0 ? PerP.EstadoCivilID : 0,
                                                       //    GrupoVulnerable = new GrupoVulnerable() { GrupoVulnerableID = PerP.GrupoVulnerableID ?? 0, Nombre = GrV.Nombre },
                                                       //    NombreOcupacion = PerP != null && PerP.NombreOcupacion != "" && PerP.NombreOcupacion != null && PerP.NombreOcupacion != string.Empty ? PerP.NombreOcupacion : "",
                                                       //    TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = PerP.TipoIdentificacionID ?? 0, Nombre = TIPe.Nombre },
                                                       //    NumeroIdentificacion = PerP != null && PerP.NumeroIdentificacion != null && PerP.NumeroIdentificacion != "" && PerP.NumeroIdentificacion != string.Empty ? PerP.NumeroIdentificacion : "",

                                                       //    PrecapturaDomicilio = new PrecapturaDomicilios()
                                                       //    {
                                                       //        Calle = DomPerP.Calle ?? "",
                                                       //        CP = DomPerP.CP ?? "",
                                                       //        Colonia = DomPerP.Colonia ?? "",
                                                       //        NumeroExterior = DomPerP.NumeroExterior ?? "",
                                                       //        NumeroInterior = DomPerP.NumeroInterior ?? "",
                                                       //        ReferenciaCalles = DomPerP.ReferenciaCalles ?? "",
                                                       //        Entidad = new Entidad() { EntidadID = (EntP.EntidadID ?? ""), Nombre = EntP.Nombre },
                                                       //        Municipio = new Municipio() { MunicipioID = (MunP.MunicipioID ?? ""), Nombre = MunP.Nombre },
                                                       //        TipoVialidad = new TipoVialidad() { TipoVialidadID = TipoVP.TipoVialidadID > 0 ? TipoVP.TipoVialidadID : 0, Nombre = TipoVP.Nombre },

                                                       //    },

                                                   },

                                                   EmpresaPatron = new PrecapturaEmpresas()
                                                   {
                                                       RazonSocial = Empr != null && Empr.RazonSocial != null && Empr.RazonSocial != string.Empty && Empr.RazonSocial != "" ? Empr.RazonSocial : "",

                                                       //    PrecapturaEmpresaID = Empr != null && !string.IsNullOrEmpty(Empr.PrecapturaEmpresaID.ToString()) ? Empr.PrecapturaEmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                                       //    RFC = Empr != null && Empr.RFC != null && Empr.RFC != string.Empty && Empr.RFC != "" ? Empr.RFC : "",
                                                       //    NombreComercial = Empr != null && Empr.NombreComercial != null && Empr.NombreComercial != string.Empty && Empr.NombreComercial != "" ? Empr.NombreComercial : "",
                                                       //    RazonSocial = Empr != null && Empr.RazonSocial != null && Empr.RazonSocial != string.Empty && Empr.RazonSocial != "" ? Empr.RazonSocial : "",
                                                       //    RegimenJuridico = new RegimenJuridico() { RegimenJuridicoID = Empr.RegimenJuridicoID ?? 0, Nombre = RJ.Nombre },
                                                       //    Correo = Empr != null && Empr.Correo != null && Empr.Correo != string.Empty && Empr.Correo != "" ? Empr.Correo : "",
                                                       //    RamaEmpresa = new RamaEmpresa() { RamaEmpresaID = Empr.RamaID ?? 0, Nombre = REL.Nombre },
                                                       //    GiroEmpresa = new GiroEmpresa() { GiroEmpresaID = Empr.GiroID ?? 0, Nombre = GEL.Nombre },
                                                       //    Telefono = Empr != null && Empr.Telefono != null && Empr.Telefono != string.Empty && Empr.Telefono != "" ? Empr.Telefono : "",


                                                   }
                                               };



                PrecapturaRatificaciones r = new PrecapturaRatificaciones();
                if (precapturaRatificaciones.Any())
                {
                    var rat = await precapturaRatificaciones.ToListAsync();
                    r.PrecapturaRatificacionID = rat.FirstOrDefault().PrecapturaRatificacionID;
                    r.FolioRatificacion = rat.FirstOrDefault().FolioRatificacion;
                    r.NumeroExpediente = rat.FirstOrDefault().NumeroExpediente;
                    r.NumeroExpediente = rat.FirstOrDefault().NumeroExpediente;
                    r.EmpleadoID = rat.FirstOrDefault().EmpleadoID;
                    r.PatronID = rat.FirstOrDefault().PatronID;
                    r.Monto = rat.FirstOrDefault().Monto;
                    r.TipoPagoID = rat.FirstOrDefault().TipoPagoID;
                    r.Cheque = rat.FirstOrDefault().Cheque;
                    r.Cuenta = rat.FirstOrDefault().Cuenta;
                    r.Banco = rat.FirstOrDefault().Banco;
                    r.SedeCompetenciaID = rat.FirstOrDefault().SedeCompetenciaID;
                    r.Activo = rat.FirstOrDefault().Activo;
                    //r.UsuarioCaptura = rat.FirstOrDefault().UsuarioCaptura;
                    r.FechaCaptura = rat.FirstOrDefault().FechaCaptura;
                    // r.UsuarioModifico = rat.FirstOrDefault().UsuarioModifico;
                    r.FechaModifico = rat.FirstOrDefault().FechaModifico;
                    r.TipoPersonaEmpleado = rat.FirstOrDefault().TipoPersonaEmpleado;
                    r.TipoPersonaPatron = rat.FirstOrDefault().TipoPersonaPatron;
                    r.Procuraduria = rat.FirstOrDefault().Procuraduria;
                    //r.RepresentanteEmpleadoID = rat.FirstOrDefault().RepresentanteEmpleadoID;
                    //r.TipoRepresentantePatronID = rat.FirstOrDefault().TipoRepresentantePatronID;

                    //r.RamaEmpresa = new RamaEmpresa();
                    //r.RamaEmpresa = rat.FirstOrDefault().RamaEmpresa;
                    //r.GiroEmpresa = new GiroEmpresa();
                    //r.GiroEmpresa = rat.FirstOrDefault().GiroEmpresa;

                    r.PersonaEmpleado = new PrecapturaPersonas();
                    r.PersonaEmpleado = rat.FirstOrDefault().PersonaEmpleado;


                    //r.PrecapturaPatron = new PrecapturaPatrones();
                    //r.PrecapturaPatron = rat.FirstOrDefault().PrecapturaPatron;

                    r.PersonaPatron = new PrecapturaPersonas();
                    r.PersonaPatron = rat.FirstOrDefault().PersonaPatron;

                    r.EmpresaPatron = new PrecapturaEmpresas();
                    r.EmpresaPatron = rat.FirstOrDefault().EmpresaPatron;

                }

                return r;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
