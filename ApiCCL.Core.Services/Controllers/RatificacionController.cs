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
    public class RatificacionController : ControllerBase
    {
        private readonly CCLContext _context;

        public RatificacionController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Ratificacion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ratificacion>>> GetRatificacion()
        {
            return await _context.Ratificacion.ToListAsync();
        }

        [HttpGet]
        [Route("{RatificacionID}")]
        public async Task<ActionResult<Ratificaciones>> GetRatificacion(string RatificacionID)
        {
            try
            {

                var ratificaciones = from R in _context.Ratificacion
                                     join RE in _context.Set<RamaEmpresa>() on R.RamaEmpresaID equals RE.RamaEmpresaID into RamaEmpresaLeft
                                     from REL in RamaEmpresaLeft.DefaultIfEmpty()
                                     join GE in _context.Set<GiroEmpresa>() on R.GiroEmpresaID equals GE.GiroEmpresaID into GiroEmpresaLeft
                                     from GEL in GiroEmpresaLeft.DefaultIfEmpty()
                                     join C in _context.Set<Conciliador>() on R.ConciliadorID equals C.ConciliadorID into ConciliadorLeft
                                     from CL in ConciliadorLeft.DefaultIfEmpty()
                                     join PE in _context.Set<Persona>() on R.EmpleadoID equals PE.PersonaID into PerEmpLeft
                                     from PerE in PerEmpLeft.DefaultIfEmpty()
                                     join Repre in _context.Set<Representante>() on R.RepresentanteEmpleadoID equals Repre.RepresentanteID into RepreLeft
                                     from Represen in RepreLeft.DefaultIfEmpty()
                                     join Per in _context.Set<Personalidad>() on Represen.PersonalidadID equals Per.PersonalidadID into PerLeft
                                     from Personal in PerLeft.DefaultIfEmpty()
                                     join TI in _context.Set<TipoIdentificacion>() on Represen.TipoIdentificacion.TipoIdentificacionID equals TI.TipoIdentificacionID into TILeft
                                     from TipoId in TILeft.DefaultIfEmpty()

                                     join U in _context.Set<Usuario>() on R.UsuarioCaptura equals U.Usr into UsuarioLeft
                                     from Usu in UsuarioLeft.DefaultIfEmpty()

                                     join ES in _context.Set<Escolaridad>() on PerE.EscolaridadID equals ES.EscolaridadID into ESLeft
                                     from ESC in ESLeft.DefaultIfEmpty()
                                     join N in _context.Set<Nacionalidad>() on PerE.NacionalidadID equals N.NacionalidadID into NLeft
                                     from NA in NLeft.DefaultIfEmpty()
                                     join GV in _context.Set<GrupoVulnerable>() on PerE.GrupoVulnerableID equals GV.GrupoVulnerableID into GVLeft
                                     from GrV in GVLeft.DefaultIfEmpty()
                                     join TIP in _context.Set<TipoIdentificacion>() on PerE.TipoIdentificacionID equals TIP.TipoIdentificacionID into TIPLeft
                                     from TIPe in TIPLeft.DefaultIfEmpty()
                                     where R.RatificacionID == Guid.Parse(RatificacionID)
                                     orderby R.FechaCaptura descending
                                     select new Ratificaciones()
                                     {
                                         RatificacionID = R != null && R.RatificacionID != Guid.Empty ? R.RatificacionID : Guid.Empty,
                                         FolioRatificacion = R != null && R.FolioRatificacion != null && R.FolioRatificacion != string.Empty && R.FolioRatificacion != "" ? R.FolioRatificacion : "",
                                         NumeroExpediente = R != null && R.NumeroExpediente != null && R.NumeroExpediente != string.Empty && R.NumeroExpediente != "" ? R.NumeroExpediente : "",
                                         EmpleadoID = R != null && R.EmpleadoID != Guid.Empty ? R.EmpleadoID : Guid.Empty,
                                         PatronID = R != null && R.PatronID != Guid.Empty ? R.PatronID : Guid.Empty,
                                         FechaPago = R != null && R.FechaPago != null ? R.FechaPago : DateTime.MinValue,
                                         Monto = R != null && R.Monto > 0 ? R.Monto : 0,
                                         TipoPagoID = R != null && R.TipoPagoID > 0 ? R.TipoPagoID : 0,
                                         Cheque = R != null && R.Cheque != null && R.Cheque != string.Empty && R.Cheque != "" ? R.Cheque : "",
                                         Cuenta = R != null && R.Cuenta != null && R.Cuenta != string.Empty && R.Cuenta != "" ? R.Cuenta : "",
                                         Banco = R != null && R.Banco != null && R.Banco != string.Empty && R.Banco != "" ? R.Banco : "",
                                         SedeCompetenciaID = R != null && R.SedeCompetenciaID > 0 ? R.SedeCompetenciaID : 0,
                                         Activo = R != null && R.Activo > 0 ? R.Activo : 0,
                                         UsuarioCaptura = R.UsuarioCaptura, //Usu != null && Usu.Nombre != null && Usu.Nombre != string.Empty && Usu.Nombre != "" ? Usu.Nombre + " " + Usu.PrimerApellido + " " + Usu.SegundoApellido : "",
                                         FechaCaptura = R.FechaCaptura,
                                         UsuarioModifico = R.UsuarioModifico != null ? R.UsuarioModifico : "",
                                         FechaModifico = R.FechaModifico,
                                         TipoPersonaEmpleado = R.TipoPersonaEmpleado,
                                         TipoPersonaPatron = R.TipoPersonaPatron,
                                         Procuraduria = R.Procuraduria,
                                         RamaEmpresaID = R != null && R.RamaEmpresaID > 0 ? R.RamaEmpresaID : 0,
                                         GiroEmpresaID = R != null && R.GiroEmpresaID > 0 ? R.GiroEmpresaID : 0,
                                         ConciliadorID = R != null && R.ConciliadorID > 0 ? R.ConciliadorID : 0,
                                         RepresentanteEmpleadoID = R.RepresentanteEmpleadoID != null && R.RepresentanteEmpleadoID > 0 ? R.RepresentanteEmpleadoID : 0,
                                         GiroObservaciones = R != null && R.GiroObservaciones != null ? R.GiroObservaciones : "",
                                         Pagado = R.Pagado,
                                         EmpleadoDomicilioID = R != null && R.EmpleadoDomicilioID > 0 ? R.EmpleadoDomicilioID : 0,
                                         PatronDomicilioID = R != null && R.PatronDomicilioID > 0 ? R.PatronDomicilioID : 0,



                                         RamaEmpresa = new RamaEmpresa() { RamaEmpresaID = R.RamaEmpresaID ?? 0, Nombre = REL.Nombre },
                                         GiroEmpresa = new GiroEmpresa()
                                         {
                                             GiroEmpresaID = Convert.ToInt32(R.GiroEmpresaID),
                                             Nombre = GEL.Nombre
                                         },
                                         Conciliador = new Conciliador() 
                                         { 
                                             ConciliadorID = R.ConciliadorID ?? 0,
                                             Nombre = CL.Nombre, 
                                             PrimerApellido = CL.PrimerApellido, 
                                             SegundoApellido = CL.SegundoApellido, 
                                             NombreCompleto = CL.Nombre + " " + CL.PrimerApellido + " " + CL.SegundoApellido 
                                         },

                                         PersonaEmpleado = new Persona()
                                         {
                                             PersonaID = PerE != null && !string.IsNullOrEmpty(PerE.PersonaID.ToString()) ? PerE.PersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             CURP = PerE != null && PerE.CURP != null && PerE.CURP != string.Empty && PerE.CURP != "" ? PerE.CURP : "",
                                             Nombre = PerE != null && PerE.Nombre != null && PerE.Nombre != string.Empty && PerE.Nombre != "" ? PerE.Nombre : "",
                                             PrimerApellido = PerE != null && PerE.PrimerApellido != null && PerE.PrimerApellido != string.Empty && PerE.PrimerApellido != "" ? PerE.PrimerApellido : "",
                                             SegundoApellido = PerE != null && PerE.SegundoApellido != null && PerE.SegundoApellido != string.Empty && PerE.SegundoApellido != "" ? PerE.SegundoApellido : "",
                                             TelefonoCel = PerE != null && PerE.TelefonoCel != null && PerE.TelefonoCel != string.Empty && PerE.TelefonoCel != "" ? PerE.TelefonoCel : "",
                                             Correo = PerE != null && PerE.Correo != null && PerE.Correo != string.Empty && PerE.Correo != "" ? PerE.Correo : "",
                                             GeneroID = PerE != null && PerE.GeneroID > 0 ? PerE.GeneroID : 0, //new Genero() { GeneroID = PerE.GeneroID ?? 0, Nombre = Genero.Nombre },
                                             Escolaridad = new Escolaridad() { EscolaridadID = PerE.EscolaridadID ?? 0, Nombre = ESC.Nombre },
                                             Nacionalidad = new Nacionalidad() { NacionalidadID = PerE.NacionalidadID ?? 0, Nombre = NA.Nombre },
                                             EstadoCivilID = PerE != null && PerE.EstadoCivilID > 0 ? PerE.EstadoCivilID : 0,
                                             GrupoVulnerable = new GrupoVulnerable() { GrupoVulnerableID = PerE.GrupoVulnerableID ?? 0, Nombre = GrV.Nombre },
                                             NombreOcupacion = PerE != null && PerE.NombreOcupacion != "" && PerE.NombreOcupacion != null && PerE.NombreOcupacion != string.Empty ? PerE.NombreOcupacion : "",
                                             TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = PerE.TipoIdentificacionID ?? 0, Nombre = TIPe.Nombre },
                                             NumeroIdentificacion = PerE != null && PerE.NumeroIdentificacion != null && PerE.NumeroIdentificacion != "" && PerE.NumeroIdentificacion != string.Empty ? PerE.NumeroIdentificacion : "",
                                             Representante = new Representante()
                                             {
                                                 RepresentanteID = Represen != null && Represen.RepresentanteID > 0 ? (Int64)Represen.RepresentanteID : 0,
                                                 Nombre = Represen != null && Represen.Nombre != null && Represen.Nombre != string.Empty && Represen.Nombre != "" ? Represen.Nombre : "",
                                                 PrimerApellido = Represen != null && Represen.PrimerApellido != null && Represen.PrimerApellido != string.Empty && Represen.PrimerApellido != "" ? Represen.PrimerApellido : "",
                                                 SegundoApellido = Represen != null && Represen.SegundoApellido != null && Represen.SegundoApellido != string.Empty && Represen.SegundoApellido != "" ? Represen.SegundoApellido : "",
                                                 TipoIdentificacion = new TipoIdentificacion() { TipoIdentificacionID = Represen.TipoIdentificacion.TipoIdentificacionID ?? 0, Nombre = TipoId.Nombre },
                                                 NumeroIdentificacion = Represen != null && Represen.NumeroIdentificacion != null && Represen.NumeroIdentificacion != string.Empty && Represen.NumeroIdentificacion != "" ? Represen.NumeroIdentificacion : "",
                                                 Observacion = Represen != null && Represen.Observacion != null && Represen.Observacion != string.Empty && Represen.Observacion != "" ? Represen.Observacion : "",
                                                 Personalidad = new Personalidad()
                                                 {
                                                     PersonalidadID = Represen.PersonalidadID > 0 ? Represen.PersonalidadID : Convert.ToInt16(0),
                                                     Nombre = Personal.Nombre != null && Personal.Nombre != string.Empty && Personal.Nombre != "" ? Personal.Nombre : ""
                                                 },
                                             },

                                         }
                                     };



                Ratificaciones r = new Ratificaciones();
                if (ratificaciones.Any())
                {
                    var rat = await ratificaciones.ToListAsync();
                    r.RatificacionID = rat.FirstOrDefault().RatificacionID;
                    r.FolioRatificacion = rat.FirstOrDefault().FolioRatificacion;
                    r.NumeroExpediente = rat.FirstOrDefault().NumeroExpediente;
                    r.EmpleadoID = rat.FirstOrDefault().EmpleadoID;
                    r.PatronID = rat.FirstOrDefault().PatronID;
                    r.FechaPago = rat.FirstOrDefault().FechaPago;          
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
                    r.RamaEmpresaID = rat.FirstOrDefault().RamaEmpresaID;
                    r.GiroEmpresaID = rat.FirstOrDefault().GiroEmpresaID;
                    r.ConciliadorID = rat.FirstOrDefault().ConciliadorID;
                    r.RepresentanteEmpleadoID = rat.FirstOrDefault().RepresentanteEmpleadoID;
                    r.TipoRepresentantePatronID = rat.FirstOrDefault().TipoRepresentantePatronID;
                    r.GiroObservaciones = rat.FirstOrDefault().GiroObservaciones;
                    r.Pagado = rat.FirstOrDefault().Pagado;
                    r.EmpleadoDomicilioID = rat.FirstOrDefault().EmpleadoDomicilioID;
                    r.PatronDomicilioID = rat.FirstOrDefault().PatronDomicilioID;

                    r.RamaEmpresa = new RamaEmpresa();
                    r.RamaEmpresa = rat.FirstOrDefault().RamaEmpresa;
                    r.GiroEmpresa = new GiroEmpresa();
                    r.GiroEmpresa = rat.FirstOrDefault().GiroEmpresa;
                    r.Conciliador = new Conciliador();
                    r.Conciliador = rat.FirstOrDefault().Conciliador;
                    r.PersonaEmpleado = new Persona();
                    r.PersonaEmpleado = rat.FirstOrDefault().PersonaEmpleado;
                }

                return r;

            }
            catch (Exception ex)
            { return null; }


        }
        /// <summary>
        /// ////////////////
        /// </summary>
        /// <param name="SedeID"></param>
        /// <returns></returns>

        [HttpGet]
        [Route("GetRatificacionBySede/{SedeID}")]
        public async Task<ActionResult<IEnumerable<Ratificaciones>>> GetRatificacionBySede(string SedeID)
        {
            try
            {
                var ratificaciones = from R in _context.Ratificacion
                                     join T in _context.Set<TipoPago>() on R.TipoPagoID equals T.TipoPagoID into TipoPagoLeft
                                     from Tip in TipoPagoLeft.DefaultIfEmpty()
                                     join PP in _context.Set<Persona>() on R.PatronID equals PP.PersonaID into PerPatLeft
                                     from PerP in PerPatLeft.DefaultIfEmpty()
                                     join PE in _context.Set<Persona>() on R.EmpleadoID equals PE.PersonaID into PerEmpLeft
                                     from PerE in PerEmpLeft.DefaultIfEmpty()
                                     join EP in _context.Set<Empresa>() on R.PatronID equals EP.EmpresaID into EmpPatLeft
                                     from EmpP in EmpPatLeft.DefaultIfEmpty()
                                     join EE in _context.Set<Empresa>() on R.EmpleadoID equals EE.EmpresaID into EmpEmpLeft
                                     from EmpE in EmpEmpLeft.DefaultIfEmpty()

                                     join U in _context.Set<Usuario>() on R.UsuarioCaptura equals U.Usr into UsuarioLeft
                                     from Usu in UsuarioLeft.DefaultIfEmpty()


                                     where R.SedeCompetenciaID == Int16.Parse(SedeID) && R.Activo == 1
                                     orderby R.FechaCaptura descending
                                     select new Ratificaciones()
                                     {
                                         RatificacionID = R.RatificacionID,
                                         FolioRatificacion = R.FolioRatificacion,
                                         NumeroExpediente = R.NumeroExpediente,
                                         EmpleadoID = R.EmpleadoID,
                                         PatronID = R.PatronID,
                                         FechaPago = R.FechaPago != null ? R.FechaPago : DateTime.MinValue,
                                         Monto = R.Monto != null ? R.Monto : Decimal.Parse("0.0"),
                                         TipoPagoID = R.TipoPagoID,
                                         Cheque = R.Cheque != null ? R.Cheque : "",
                                         Cuenta = R.Cuenta != null ? R.Cuenta : "",
                                         Banco = R.Banco != null ? R.Banco : "",
                                         SedeCompetenciaID = R.SedeCompetenciaID != null ? R.SedeCompetenciaID : 0,
                                         Especifique = R.Especifique != null ? R.Especifique : "",
                                         Objeto = R.Objeto != null ? R.Objeto : "",
                                         Activo = R.Activo,
                                         UsuarioCaptura = R.UsuarioCaptura != null ? R.UsuarioCaptura : "",
                                         FechaCaptura = R.FechaCaptura,
                                         UsuarioModifico = R.UsuarioModifico != null ? R.UsuarioModifico : "",
                                         FechaModifico = R.FechaModifico,
                                         TipoPersonaEmpleado = R.TipoPersonaEmpleado,
                                         TipoPersonaPatron = R.TipoPersonaPatron,
                                         Procuraduria = R.Procuraduria,

                                         TipoPago = new TipoPago() { TipoPagoID = R.TipoPagoID ?? 0, Nombre = Tip.Nombre },
                                         PersonaPatron = new Persona()
                                         {
                                             PersonaID = PerP != null && !string.IsNullOrEmpty(PerP.PersonaID.ToString()) ? PerP.PersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             CURP = PerP != null && PerP.CURP != null ? PerP.CURP : "",
                                             Nombre = PerP != null && PerP.Nombre != null ? PerP.Nombre : "",
                                             PrimerApellido = PerP != null && PerP.PrimerApellido != null ? PerP.PrimerApellido : "",
                                             SegundoApellido = PerP != null && PerP.SegundoApellido != null ? PerP.SegundoApellido : "",
                                             NombreCompleto = (PerP != null && PerP.Nombre != null ? PerP.Nombre + " " : "") + (PerP != null && PerP.PrimerApellido != null ? PerP.PrimerApellido + " " : "") + (PerP != null && PerP.SegundoApellido != null ? PerP.SegundoApellido : ""),
                                             RFC = PerP.RFC != null ? PerP.RFC : ""
                                         },

                                         PersonaEmpleado = new Persona()
                                         {
                                             PersonaID = PerE != null && !string.IsNullOrEmpty(PerE.PersonaID.ToString()) ? PerE.PersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             Nombre = PerE != null && PerE.Nombre != null ? PerE.Nombre : "",
                                             PrimerApellido = PerE != null && PerE.PrimerApellido != null ? PerE.PrimerApellido : "",
                                             SegundoApellido = PerE != null && PerE.SegundoApellido != null ? PerE.SegundoApellido : ""
                                         },

                                         EmpresaPatron = new Empresa()
                                         {
                                             EmpresaID = EmpP != null && !string.IsNullOrEmpty(EmpP.EmpresaID.ToString()) ? EmpP.EmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             NombreComercial = EmpP != null && EmpP.NombreComercial != null ? EmpP.NombreComercial : "",
                                             RazonSocial = EmpP != null && EmpP.RazonSocial != null ? EmpP.RazonSocial : "",
                                             RFC = EmpP != null && EmpP.RFC != null ? EmpP.RFC : ""
                                         },
                                         EmpresaEmpleado = new Empresa()
                                         {
                                             EmpresaID = EmpE != null && !string.IsNullOrEmpty(EmpE.EmpresaID.ToString()) ? EmpE.EmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             NombreComercial = EmpE != null && EmpE.NombreComercial != null ? EmpE.NombreComercial : "",
                                             RazonSocial = EmpE != null && EmpE.RazonSocial != null ? EmpE.RazonSocial : "",
                                             RFC = EmpE != null && EmpE.RFC != null ? EmpE.RFC : ""
                                         },


                                     };



                var LstRat = await ratificaciones.ToListAsync();

                return LstRat;

            }
            catch (Exception ex)
            { return null; }


        }

        [HttpGet]
        [Route("GetRatificacionByExpediente/{SedeID}/{NumExpediente}")]
        public async Task<ActionResult<IEnumerable<Ratificaciones>>> GetRatificacionByExpediente(string SedeID, string NumExpediente)
        {
            try
            {
                NumExpediente = NumExpediente.Replace("_", "/");

                var ratificaciones = from R in _context.Ratificacion
                                     join T in _context.Set<TipoPago>() on R.TipoPagoID equals T.TipoPagoID into TipoPagoLeft
                                     from Tip in TipoPagoLeft.DefaultIfEmpty()
                                     join PP in _context.Set<Persona>() on R.PatronID equals PP.PersonaID into PerPatLeft
                                     from PerP in PerPatLeft.DefaultIfEmpty()
                                     join PE in _context.Set<Persona>() on R.EmpleadoID equals PE.PersonaID into PerEmpLeft
                                     from PerE in PerEmpLeft.DefaultIfEmpty()
                                     join EP in _context.Set<Empresa>() on R.PatronID equals EP.EmpresaID into EmpPatLeft
                                     from EmpP in EmpPatLeft.DefaultIfEmpty()
                                     join EE in _context.Set<Empresa>() on R.EmpleadoID equals EE.EmpresaID into EmpEmpLeft
                                     from EmpE in EmpEmpLeft.DefaultIfEmpty()

                                     join U in _context.Set<Usuario>() on R.UsuarioCaptura equals U.Usr into UsuarioLeft
                                     from Usu in UsuarioLeft.DefaultIfEmpty()


                                     where R.SedeCompetenciaID == Int16.Parse(SedeID) && R.Activo == 1 && R.NumeroExpediente.Contains(NumExpediente)
                                     orderby R.FechaCaptura descending
                                     select new Ratificaciones()
                                     {
                                         RatificacionID = R.RatificacionID,
                                         FolioRatificacion = R.FolioRatificacion,
                                         NumeroExpediente = R.NumeroExpediente,
                                         EmpleadoID = R.EmpleadoID,
                                         PatronID = R.PatronID,
                                         FechaPago = R.FechaPago != null ? R.FechaPago : DateTime.MinValue,
                                         Monto = R.Monto != null ? R.Monto : Decimal.Parse("0.0"),
                                         TipoPagoID = R.TipoPagoID,
                                         Cheque = R.Cheque != null ? R.Cheque : "",
                                         Cuenta = R.Cuenta != null ? R.Cuenta : "",
                                         Banco = R.Banco != null ? R.Banco : "",
                                         SedeCompetenciaID = R.SedeCompetenciaID != null ? R.SedeCompetenciaID : 0,
                                         Especifique = R.Especifique != null ? R.Especifique : "",
                                         Objeto = R.Objeto != null ? R.Objeto : "",
                                         Activo = R.Activo,
                                         UsuarioCaptura = R.UsuarioCaptura != null ? R.UsuarioCaptura : "",
                                         FechaCaptura = R.FechaCaptura,
                                         UsuarioModifico = R.UsuarioModifico != null ? R.UsuarioModifico : "",
                                         FechaModifico = R.FechaModifico,
                                         TipoPersonaEmpleado = R.TipoPersonaEmpleado,
                                         TipoPersonaPatron = R.TipoPersonaPatron,
                                         Procuraduria = R.Procuraduria,

                                         TipoPago = new TipoPago() { TipoPagoID = R.TipoPagoID ?? 0, Nombre = Tip.Nombre },
                                         PersonaPatron = new Persona()
                                         {
                                             PersonaID = PerP != null && !string.IsNullOrEmpty(PerP.PersonaID.ToString()) ? PerP.PersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             CURP = PerP != null && PerP.CURP != null ? PerP.CURP : "",
                                             Nombre = PerP != null && PerP.Nombre != null ? PerP.Nombre : "",
                                             PrimerApellido = PerP != null && PerP.PrimerApellido != null ? PerP.PrimerApellido : "",
                                             SegundoApellido = PerP != null && PerP.SegundoApellido != null ? PerP.SegundoApellido : "",
                                             NombreCompleto = (PerP != null && PerP.Nombre != null ? PerP.Nombre + " " : "") + (PerP != null && PerP.PrimerApellido != null ? PerP.PrimerApellido + " " : "") + (PerP != null && PerP.SegundoApellido != null ? PerP.SegundoApellido : ""),
                                             RFC = PerP.RFC != null ? PerP.RFC : ""
                                         },

                                         PersonaEmpleado = new Persona()
                                         {
                                             PersonaID = PerE != null && !string.IsNullOrEmpty(PerE.PersonaID.ToString()) ? PerE.PersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             Nombre = PerE != null && PerE.Nombre != null ? PerE.Nombre : "",
                                             PrimerApellido = PerE != null && PerE.PrimerApellido != null ? PerE.PrimerApellido : "",
                                             SegundoApellido = PerE != null && PerE.SegundoApellido != null ? PerE.SegundoApellido : ""
                                         },

                                         EmpresaPatron = new Empresa()
                                         {
                                             EmpresaID = EmpP != null && !string.IsNullOrEmpty(EmpP.EmpresaID.ToString()) ? EmpP.EmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             NombreComercial = EmpP != null && EmpP.NombreComercial != null ? EmpP.NombreComercial : "",
                                             RazonSocial = EmpP != null && EmpP.RazonSocial != null ? EmpP.RazonSocial : "",
                                             RFC = EmpP != null && EmpP.RFC != null ? EmpP.RFC : ""
                                         },
                                         EmpresaEmpleado = new Empresa()
                                         {
                                             EmpresaID = EmpE != null && !string.IsNullOrEmpty(EmpE.EmpresaID.ToString()) ? EmpE.EmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             NombreComercial = EmpE != null && EmpE.NombreComercial != null ? EmpE.NombreComercial : "",
                                             RazonSocial = EmpE != null && EmpE.RazonSocial != null ? EmpE.RazonSocial : "",
                                             RFC = EmpE != null && EmpE.RFC != null ? EmpE.RFC : ""
                                         },


                                     };



                var LstRat = await ratificaciones.ToListAsync();

                return LstRat;

            }
            catch (Exception ex)
            { return null; }


        }


        [HttpGet]
        [Route("GetCatalogBySedeMesAnio/{SedeID}/{Mes}/{Anio}")]
        public async Task<ActionResult<IEnumerable<Ratificaciones>>> GetCatalogBySedeMesAnio(string SedeID, Int16 Mes, Int16 Anio)
        {
            try
            {
                var ratificaciones = from R in _context.Ratificacion
                                     join T in _context.Set<TipoPago>() on R.TipoPagoID equals T.TipoPagoID into TipoPagoLeft
                                     from Tip in TipoPagoLeft.DefaultIfEmpty()
                                     join PP in _context.Set<Persona>() on R.PatronID equals PP.PersonaID into PerPatLeft
                                     from PerP in PerPatLeft.DefaultIfEmpty()
                                     join PE in _context.Set<Persona>() on R.EmpleadoID equals PE.PersonaID into PerEmpLeft
                                     from PerE in PerEmpLeft.DefaultIfEmpty()
                                     join EP in _context.Set<Empresa>() on R.PatronID equals EP.EmpresaID into EmpPatLeft
                                     from EmpP in EmpPatLeft.DefaultIfEmpty()
                                     join EE in _context.Set<Empresa>() on R.EmpleadoID equals EE.EmpresaID into EmpEmpLeft
                                     from EmpE in EmpEmpLeft.DefaultIfEmpty()

                                     join U in _context.Set<Usuario>() on R.UsuarioCaptura equals U.Usr into UsuarioLeft
                                     from Usu in UsuarioLeft.DefaultIfEmpty()


                                     where R.SedeCompetenciaID == Int16.Parse(SedeID) && R.Activo == 1 &&
                                           R.FechaCaptura.Value.Month == Mes &&
                                           R.FechaCaptura.Value.Year == Anio //&& SOLI.DomicilioID == PD.DomicilioID
                                     orderby R.FechaCaptura descending
                                     select new Ratificaciones()
                                     {
                                         RatificacionID = R.RatificacionID,
                                         FolioRatificacion = R.FolioRatificacion,
                                         NumeroExpediente = R.NumeroExpediente,
                                         EmpleadoID = R.EmpleadoID,
                                         PatronID = R.PatronID,
                                         FechaPago = R.FechaPago != null ? R.FechaPago : DateTime.MinValue,
                                         Monto = R.Monto != null ? R.Monto : Decimal.Parse("0.0"),
                                         TipoPagoID = R.TipoPagoID,
                                         Cheque = R.Cheque != null ? R.Cheque : "",
                                         Cuenta = R.Cuenta != null ? R.Cuenta : "",
                                         Banco = R.Banco != null ? R.Banco : "",
                                         SedeCompetenciaID = R.SedeCompetenciaID != null ? R.SedeCompetenciaID : 0,
                                         Especifique = R.Especifique != null ? R.Especifique : "",
                                         Objeto = R.Objeto != null ? R.Objeto : "",
                                         Activo = R.Activo,
                                         UsuarioCaptura = R.UsuarioCaptura != null ? R.UsuarioCaptura : "",
                                         FechaCaptura = R.FechaCaptura,
                                         UsuarioModifico = R.UsuarioModifico != null ? R.UsuarioModifico : "",
                                         FechaModifico = R.FechaModifico,
                                         TipoPersonaEmpleado = R.TipoPersonaEmpleado,
                                         TipoPersonaPatron = R.TipoPersonaPatron,
                                         Procuraduria = R.Procuraduria,

                                         TipoPago = new TipoPago() { TipoPagoID = R.TipoPagoID ?? 0, Nombre = Tip.Nombre },

                                         PersonaPatron = new Persona()
                                         {
                                             PersonaID = PerP != null && !string.IsNullOrEmpty(PerP.PersonaID.ToString()) ? PerP.PersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             CURP = PerP != null && PerP.CURP != null ? PerP.CURP : "",
                                             Nombre = PerP != null && PerP.Nombre != null ? PerP.Nombre : "",
                                             PrimerApellido = PerP != null && PerP.PrimerApellido != null ? PerP.PrimerApellido : "",
                                             SegundoApellido = PerP != null && PerP.SegundoApellido != null ? PerP.SegundoApellido : "",
                                             NombreCompleto = (PerP != null && PerP.Nombre != null ? PerP.Nombre + " " : "") + (PerP != null && PerP.PrimerApellido != null ? PerP.PrimerApellido + " " : "") + (PerP != null && PerP.SegundoApellido != null ? PerP.SegundoApellido : ""),
                                             RFC = PerP.RFC != null ? PerP.RFC : ""
                                         },

                                         PersonaEmpleado = new Persona()
                                         {
                                             PersonaID = PerE != null && !string.IsNullOrEmpty(PerE.PersonaID.ToString()) ? PerE.PersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             Nombre = PerE != null && PerE.Nombre != null ? PerE.Nombre : "",
                                             PrimerApellido = PerE != null && PerE.PrimerApellido != null ? PerE.PrimerApellido : "",
                                             SegundoApellido = PerE != null && PerE.SegundoApellido != null ? PerE.SegundoApellido : ""
                                         },

                                         EmpresaPatron = new Empresa()
                                         {
                                             EmpresaID = EmpP != null && !string.IsNullOrEmpty(EmpP.EmpresaID.ToString()) ? EmpP.EmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             NombreComercial = EmpP != null && EmpP.NombreComercial != null ? EmpP.NombreComercial : "",
                                             RazonSocial = EmpP != null && EmpP.RazonSocial != null ? EmpP.RazonSocial : "",
                                             RFC = EmpP != null && EmpP.RFC != null ? EmpP.RFC : ""
                                         },
                                         EmpresaEmpleado = new Empresa()
                                         {
                                             EmpresaID = EmpE != null && !string.IsNullOrEmpty(EmpE.EmpresaID.ToString()) ? EmpE.EmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             NombreComercial = EmpE != null && EmpE.NombreComercial != null ? EmpE.NombreComercial : "",
                                             RazonSocial = EmpE != null && EmpE.RazonSocial != null ? EmpE.RazonSocial : "",
                                             RFC = EmpE != null && EmpE.RFC != null ? EmpE.RFC : ""
                                         },


                                     };



                var LstRat = await ratificaciones.ToListAsync();

                return LstRat;

            }
            catch (Exception ex)
            { return null; }


        }
        [HttpGet]
        [Route("GetRatificacionByEmpleadoNombreSede/{Clave}/{Nombre}/{PrimerApellido}/{SegundoApellido}/{SedeID}")]
        public async Task<ActionResult<IEnumerable<Ratificaciones>>> GetRatificacionByEmpleadoNombreSede(string Clave, string Nombre, string PrimerApellido, string SegundoApellido, string SedeID)
        {

            try
            {

                var ratificaciones = from R in _context.Ratificacion
                                     join T in _context.Set<TipoPago>() on R.TipoPagoID equals T.TipoPagoID into TipoPagoLeft
                                     from Tip in TipoPagoLeft.DefaultIfEmpty()
                                     join PP in _context.Set<Persona>() on R.PatronID equals PP.PersonaID into PerPatLeft
                                     from PerP in PerPatLeft.DefaultIfEmpty()
                                     join PE in _context.Set<Persona>() on R.EmpleadoID equals PE.PersonaID into PerEmpLeft
                                     from PerE in PerEmpLeft.DefaultIfEmpty()
                                     join EP in _context.Set<Empresa>() on R.PatronID equals EP.EmpresaID into EmpPatLeft
                                     from EmpP in EmpPatLeft.DefaultIfEmpty()
                                     join EE in _context.Set<Empresa>() on R.EmpleadoID equals EE.EmpresaID into EmpEmpLeft
                                     from EmpE in EmpEmpLeft.DefaultIfEmpty()

                                     join U in _context.Set<Usuario>() on R.UsuarioCaptura equals U.Usr into UsuarioLeft
                                     from Usu in UsuarioLeft.DefaultIfEmpty()


                                     where R.SedeCompetenciaID == Int16.Parse(SedeID) && R.Activo == 1 && PerE.CURP.Contains(Clave.Trim().Replace("_", "")) &&
                                         (PerE.Nombre.Contains(Nombre.Trim().Replace("_", ""))) && PerE.PrimerApellido.Contains(PrimerApellido.Trim().Replace("_", "")) &&
                                         PerE.SegundoApellido.Contains(SegundoApellido.Trim().Replace("_", ""))
                                     orderby R.FechaCaptura descending
                                     select new Ratificaciones()
                                     {
                                         RatificacionID = R.RatificacionID,
                                         FolioRatificacion = R.FolioRatificacion,
                                         NumeroExpediente = R.NumeroExpediente,
                                         EmpleadoID = R.EmpleadoID,
                                         PatronID = R.PatronID,
                                         FechaPago = R.FechaPago != null ? R.FechaPago : DateTime.MinValue,
                                         Monto = R.Monto != null ? R.Monto : Decimal.Parse("0.0"),
                                         TipoPagoID = R.TipoPagoID,
                                         Cheque = R.Cheque != null ? R.Cheque : "",
                                         Cuenta = R.Cuenta != null ? R.Cuenta : "",
                                         Banco = R.Banco != null ? R.Banco : "",
                                         SedeCompetenciaID = R.SedeCompetenciaID != null ? R.SedeCompetenciaID : 0,
                                         Especifique = R.Especifique != null ? R.Especifique : "",
                                         Objeto = R.Objeto != null ? R.Objeto : "",
                                         Activo = R.Activo,
                                         UsuarioCaptura = R.UsuarioCaptura != null ? R.UsuarioCaptura : "",
                                         FechaCaptura = R.FechaCaptura,
                                         UsuarioModifico = R.UsuarioModifico != null ? R.UsuarioModifico : "",
                                         FechaModifico = R.FechaModifico,
                                         TipoPersonaEmpleado = R.TipoPersonaEmpleado,
                                         TipoPersonaPatron = R.TipoPersonaPatron,
                                         Procuraduria = R.Procuraduria,

                                         TipoPago = new TipoPago() { TipoPagoID = R.TipoPagoID ?? 0, Nombre = Tip.Nombre },
                                         PersonaPatron = new Persona()
                                         {
                                             PersonaID = PerP != null && !string.IsNullOrEmpty(PerP.PersonaID.ToString()) ? PerP.PersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             CURP = PerP != null && PerP.CURP != null ? PerP.CURP : "",
                                             Nombre = PerP != null && PerP.Nombre != null ? PerP.Nombre : "",
                                             PrimerApellido = PerP != null && PerP.PrimerApellido != null ? PerP.PrimerApellido : "",
                                             SegundoApellido = PerP != null && PerP.SegundoApellido != null ? PerP.SegundoApellido : "",
                                             NombreCompleto = (PerP != null && PerP.Nombre != null ? PerP.Nombre + " " : "") + (PerP != null && PerP.PrimerApellido != null ? PerP.PrimerApellido + " " : "") + (PerP != null && PerP.SegundoApellido != null ? PerP.SegundoApellido : ""),
                                             RFC = PerP.RFC != null ? PerP.RFC : ""
                                         },

                                         PersonaEmpleado = new Persona()
                                         {
                                             PersonaID = PerE != null && !string.IsNullOrEmpty(PerE.PersonaID.ToString()) ? PerE.PersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             Nombre = PerE != null && PerE.Nombre != null ? PerE.Nombre : "",
                                             PrimerApellido = PerE != null && PerE.PrimerApellido != null ? PerE.PrimerApellido : "",
                                             SegundoApellido = PerE != null && PerE.SegundoApellido != null ? PerE.SegundoApellido : ""
                                         },

                                         EmpresaPatron = new Empresa()
                                         {
                                             EmpresaID = EmpP != null && !string.IsNullOrEmpty(EmpP.EmpresaID.ToString()) ? EmpP.EmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             NombreComercial = EmpP != null && EmpP.NombreComercial != null ? EmpP.NombreComercial : "",
                                             RazonSocial = EmpP != null && EmpP.RazonSocial != null ? EmpP.RazonSocial : "",
                                             RFC = EmpP != null && EmpP.RFC != null ? EmpP.RFC : ""
                                         },
                                         EmpresaEmpleado = new Empresa()
                                         {
                                             EmpresaID = EmpE != null && !string.IsNullOrEmpty(EmpE.EmpresaID.ToString()) ? EmpE.EmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             NombreComercial = EmpE != null && EmpE.NombreComercial != null ? EmpE.NombreComercial : "",
                                             RazonSocial = EmpE != null && EmpE.RazonSocial != null ? EmpE.RazonSocial : "",
                                             RFC = EmpE != null && EmpE.RFC != null ? EmpE.RFC : ""
                                         },


                                     };



                var LstRat = await ratificaciones.ToListAsync();

                return LstRat;

            }
            catch (Exception ex)
            { return null; }


        }


        [HttpGet]
        [Route("GetRatificacionByPatronNombreSede/{Clave}/{Nombre}/{PrimerApellido}/{SegundoApellido}/{SedeID}")]
        public async Task<ActionResult<IEnumerable<Ratificaciones>>> GetRatificacionByPatronNombreSede(string Clave, string Nombre, string PrimerApellido, string SegundoApellido, string SedeID)
        {

            try
            {

                var ratificaciones = from R in _context.Ratificacion
                                     join T in _context.Set<TipoPago>() on R.TipoPagoID equals T.TipoPagoID into TipoPagoLeft
                                     from Tip in TipoPagoLeft.DefaultIfEmpty()
                                     join PP in _context.Set<Persona>() on R.PatronID equals PP.PersonaID into PerPatLeft
                                     from PerP in PerPatLeft.DefaultIfEmpty()
                                     join PE in _context.Set<Persona>() on R.EmpleadoID equals PE.PersonaID into PerEmpLeft
                                     from PerE in PerEmpLeft.DefaultIfEmpty()
                                     join EP in _context.Set<Empresa>() on R.PatronID equals EP.EmpresaID into EmpPatLeft
                                     from EmpP in EmpPatLeft.DefaultIfEmpty()
                                     join EE in _context.Set<Empresa>() on R.EmpleadoID equals EE.EmpresaID into EmpEmpLeft
                                     from EmpE in EmpEmpLeft.DefaultIfEmpty()

                                     join U in _context.Set<Usuario>() on R.UsuarioCaptura equals U.Usr into UsuarioLeft
                                     from Usu in UsuarioLeft.DefaultIfEmpty()


                                     where R.SedeCompetenciaID == Int16.Parse(SedeID) && R.Activo == 1 &&
                                            (PerP.CURP.Contains(Clave.Trim().Replace("_", "")) || EmpP.RFC.Contains(Clave.Trim().Replace("_", ""))) &&
                                            (PerP.Nombre.Contains(Nombre.Trim().Replace("_", "")) || EmpP.NombreComercial.Contains(Nombre.Trim().Replace("_", ""))) &&
                                            (PerP.PrimerApellido.Contains(PrimerApellido.Trim().Replace("_", "")) || EmpP.RazonSocial.Contains(Nombre.Trim().Replace("_", ""))) &&
                                            PerP.SegundoApellido.Contains(SegundoApellido.Trim().Replace("_", ""))
                                     orderby R.FechaCaptura descending
                                     select new Ratificaciones()
                                     {
                                         RatificacionID = R.RatificacionID,
                                         FolioRatificacion = R.FolioRatificacion,
                                         NumeroExpediente = R.NumeroExpediente,
                                         EmpleadoID = R.EmpleadoID,
                                         PatronID = R.PatronID,
                                         FechaPago = R.FechaPago != null ? R.FechaPago : DateTime.MinValue,
                                         Monto = R.Monto != null ? R.Monto : Decimal.Parse("0.0"),
                                         TipoPagoID = R.TipoPagoID,
                                         Cheque = R.Cheque != null ? R.Cheque : "",
                                         Cuenta = R.Cuenta != null ? R.Cuenta : "",
                                         Banco = R.Banco != null ? R.Banco : "",
                                         SedeCompetenciaID = R.SedeCompetenciaID != null ? R.SedeCompetenciaID : 0,
                                         Especifique = R.Especifique != null ? R.Especifique : "",
                                         Objeto = R.Objeto != null ? R.Objeto : "",
                                         Activo = R.Activo,
                                         UsuarioCaptura = R.UsuarioCaptura != null ? R.UsuarioCaptura : "",
                                         FechaCaptura = R.FechaCaptura,
                                         UsuarioModifico = R.UsuarioModifico != null ? R.UsuarioModifico : "",
                                         FechaModifico = R.FechaModifico,
                                         TipoPersonaEmpleado = R.TipoPersonaEmpleado,
                                         TipoPersonaPatron = R.TipoPersonaPatron,
                                         Procuraduria = R.Procuraduria,

                                         TipoPago = new TipoPago() { TipoPagoID = R.TipoPagoID ?? 0, Nombre = Tip.Nombre },
                                         PersonaPatron = new Persona()
                                         {
                                             PersonaID = PerP != null && !string.IsNullOrEmpty(PerP.PersonaID.ToString()) ? PerP.PersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             CURP = PerP != null && PerP.CURP != null ? PerP.CURP : "",
                                             Nombre = PerP != null && PerP.Nombre != null ? PerP.Nombre : "",
                                             PrimerApellido = PerP != null && PerP.PrimerApellido != null ? PerP.PrimerApellido : "",
                                             SegundoApellido = PerP != null && PerP.SegundoApellido != null ? PerP.SegundoApellido : "",
                                             NombreCompleto = (PerP != null && PerP.Nombre != null ? PerP.Nombre + " " : "") + (PerP != null && PerP.PrimerApellido != null ? PerP.PrimerApellido + " " : "") + (PerP != null && PerP.SegundoApellido != null ? PerP.SegundoApellido : ""),
                                             RFC = PerP.RFC != null ? PerP.RFC : ""
                                         },

                                         PersonaEmpleado = new Persona()
                                         {
                                             PersonaID = PerE != null && !string.IsNullOrEmpty(PerE.PersonaID.ToString()) ? PerE.PersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             Nombre = PerE != null && PerE.Nombre != null ? PerE.Nombre : "",
                                             PrimerApellido = PerE != null && PerE.PrimerApellido != null ? PerE.PrimerApellido : "",
                                             SegundoApellido = PerE != null && PerE.SegundoApellido != null ? PerE.SegundoApellido : ""
                                         },

                                         EmpresaPatron = new Empresa()
                                         {
                                             EmpresaID = EmpP != null && !string.IsNullOrEmpty(EmpP.EmpresaID.ToString()) ? EmpP.EmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             NombreComercial = EmpP != null && EmpP.NombreComercial != null ? EmpP.NombreComercial : "",
                                             RazonSocial = EmpP != null && EmpP.RazonSocial != null ? EmpP.RazonSocial : "",
                                             RFC = EmpP != null && EmpP.RFC != null ? EmpP.RFC : ""
                                         },
                                         EmpresaEmpleado = new Empresa()
                                         {
                                             EmpresaID = EmpE != null && !string.IsNullOrEmpty(EmpE.EmpresaID.ToString()) ? EmpE.EmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                             NombreComercial = EmpE != null && EmpE.NombreComercial != null ? EmpE.NombreComercial : "",
                                             RazonSocial = EmpE != null && EmpE.RazonSocial != null ? EmpE.RazonSocial : "",
                                             RFC = EmpE != null && EmpE.RFC != null ? EmpE.RFC : ""
                                         },


                                     };



                var LstRat = await ratificaciones.ToListAsync();

                return LstRat;

            }
            catch (Exception ex)
            { return null; }


        }
        [HttpPost]
        public async Task<ActionResult<Ratificacion>> PostRatificacion(Ratificacion ratificacion)
        {
            if (ratificacion.RatificacionID != Guid.Empty)
            {
                _context.Entry(ratificacion).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetRatificacion", new { id = ratificacion.RatificacionID }, ratificacion);
            }
            else
            {

                string Folio = string.Empty;
                string NumeroExp = string.Empty;
                var sede = await _context.Sede.FindAsync(ratificacion.SedeCompetenciaID);
                var totalSol = from R in _context.Ratificacion
                               where R.SedeCompetenciaID == ratificacion.SedeCompetenciaID
                               && R.FechaCaptura.Value.Year == DateTime.Now.Year
                               select new Ratificacion()
                               {
                                   RatificacionID = R.RatificacionID
                               };

                ratificacion.FolioRatificacion = string.Concat(Enumerable.Repeat("0", (5 - Convert.ToString(totalSol.Count() + 1).Length))) + (totalSol.Count() + 1) + "/" + DateTime.Now.ToString("yyyy") + "/" + sede.Abreviatura;
                ratificacion.NumeroExpediente = ratificacion.FolioRatificacion + '/' + "RCV";
                _context.Ratificacion.Add(ratificacion);

                await _context.SaveChangesAsync();
                return CreatedAtAction("GetRatificacion", new { id = ratificacion.RatificacionID }, ratificacion);
            }
        }

    }
}
