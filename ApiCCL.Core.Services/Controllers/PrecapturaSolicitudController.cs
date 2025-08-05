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
    public class PrecapturaSolicitudController : ControllerBase
    {
        private readonly CCLContext _context;

        public PrecapturaSolicitudController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/PrecapturaSolicitud
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrecapturaSolicitud>>> GetPrecapturaSolicitud()
        {
            //Int64 ResultID = 0; // new Guid();
            //List<PrecapturaSolicitud> items = await _context.PrecapturaSolicitud.FromSqlRaw("EXECUTE [dbo].[uspPrecapturaSolicitud] {0},{1}  ", (Int16)DBAction.SELECT, ResultID).ToListAsync();

            //return items;
            return await _context.PrecapturaSolicitud.ToListAsync();

        }
        [HttpGet]
        [Route("GetByPrecapturaNumeroExp/{NumeroExp}")]
        public async Task<ActionResult<PrecapturaSolicitud>> GetByPrecapturaNumeroExp(string NumeroExp)
        {
            Guid PreSolicitudID = new Guid("00000000-0000-0000-0000-000000000000");
            NumeroExp = NumeroExp.Replace("_", "/");
            PrecapturaSolicitud PreS = new PrecapturaSolicitud();

            try
            {
                PreSolicitudID = Guid.Parse(NumeroExp);
            }
            catch (Exception ex) { }

            try
            {

                var PreSol = from PS in _context.PrecapturaSolicitud
                             where (PS.NumeroExpediente == NumeroExp || PS.PrecapturaSolicitudID == PreSolicitudID) && PS.Activo == 1
                             select new PrecapturaSolicitud()
                             {
                                 PrecapturaSolicitudID = PS.PrecapturaSolicitudID,
                                 NumeroExpediente = PS.NumeroExpediente,
                                 Activo = PS.Activo,
                                 FechaHoraSolicitud = PS.FechaHoraSolicitud,
                                 ModoConflicto = PS.ModoConflicto,
                                 Ocupacion = PS.Ocupacion,
                                 SedeCompetenciaID = PS.SedeCompetenciaID,
                                 FechaCaptura = PS.FechaCaptura,
                                 //FechaCaptura = PS.FechaCaptura.Value.AddDays (-2),
                                 FechaModifico = PS.FechaModifico,
                                 UsuarioCaptura = PS.UsuarioCaptura,
                                 UsuarioModifico = PS.UsuarioModifico
                             };



                if (PreSol.Any())
                {
                    var lst = await PreSol.ToListAsync();
                    PreS = lst.FirstOrDefault();

                }

                return PreS;
            }
            catch { return PreS; }


        }



        [HttpGet]
        [Route("GetExpSol/{Exp}/{clave}")]
        public async Task<ActionResult<PrecapturaSolicitudes>> GetExpSol(string Exp, string clave)
        {
            // var precapturaSolicitud = await _context.PrecapturaSolicitud.FindAsync(id);
            PrecapturaSolicitudes PSolicitud = new PrecapturaSolicitudes();
            try
            {
                //Exp = "00004/2022/PR/ENL";
                Exp = Exp.Replace("_", "/");
                var cod = from PSol in _context.PrecapturaSolicitud

                              //join PC in _context.Set<PrecapturaContraparte>() on PSol.PrecapturaSolicitudID equals PC.PrecapturaSolicitudID
                          join PS in _context.Set<PrecapturaSolicitante>() on PSol.PrecapturaSolicitudID equals PS.PrecapturaSolicitudID
                          join PP in _context.Set<PrecapturaPersona>() on PS.PrecapturaSolicitanteID equals PP.PrecapturaPersonaID into SolPersona
                          from SPer in SolPersona.DefaultIfEmpty()
                          join PE in _context.Set<PrecapturaEmpresa>() on PS.PrecapturaSolicitanteID equals PE.PrecapturaEmpresaID into SolEmpresa
                          from SEmp in SolEmpresa.DefaultIfEmpty()
                          join TC in _context.Set<TipoConflicto>() on PSol.TipoConflictoID equals TC.TipoConflictoID
                          join SE in _context.Set<Sede>() on PSol.SedeCompetenciaID equals SE.SedeID
                          join D in _context.Set<Domicilio>() on SE.DomicilioID equals D.DomicilioID
                          join M in _context.Set<Municipio>() on D.MunicipioID equals M.MunicipioID
                          join E in _context.Set<Entidad>() on D.EntidadID equals E.EntidadID
                          //join CPo in _context.Set<CP>() on D.CP equals CPo.Codigo

                          where PSol.NumeroExpediente == Exp && (SPer.CURP == clave || SEmp.RFC == clave)
                          select new PrecapturaSolicitudes()
                          {
                              PrecapturaSolicitudID = PSol.PrecapturaSolicitudID,
                              FechaCaptura = PSol.FechaCaptura ?? DateTime.MinValue,
                              FechaConflicto = PSol.FechaConflicto ?? DateTime.MinValue,
                              NumeroExpediente = PSol.NumeroExpediente ?? "",
                              TipoConflicto = new TipoConflicto() { TipoConflictoID = PSol.TipoConflictoID ?? 0, Nombre = TC.Nombre ?? "" },
                              Solicitante = SPer != null ? SPer.Nombre + " " + SPer.PrimerApellido + " " + SPer.SegundoApellido : SEmp != null ? SEmp.NombreComercial + " " + SEmp.RazonSocial : "",
                              SedeCompetencia = new Sede()
                              {
                                  SedeID = PSol.SedeCompetenciaID ?? 0,
                                  Nombre = SE.Nombre,
                                  Abreviatura = SE.Abreviatura,
                                  Domicilio = new Domicilio()
                                  {
                                      DomicilioID = D.DomicilioID ?? 0,
                                      Calle = D.Calle ?? "",
                                      Colonia = D.Colonia ?? "",
                                      CP = D.CP ?? "",
                                      NumeroExterior = D.NumeroExterior ?? "",
                                      Municipio = new Municipio() { MunicipioID = D.MunicipioID ?? "", Nombre = M.Nombre ?? "" },
                                      Entidad = new Entidad() { EntidadID = D.EntidadID ?? "", Nombre = E.Nombre ?? "" },
                                  },
                              },
                          };
                var cont =  from PSol in _context.PrecapturaSolicitud
                            join PC in _context.Set<PrecapturaContraparte>() on PSol.PrecapturaSolicitudID equals PC.PrecapturaSolicitudID
                            join PS in _context.Set<PrecapturaSolicitante>() on PSol.PrecapturaSolicitudID equals PS.PrecapturaSolicitudID
                            join PP in _context.Set<PrecapturaPersona>() on PS.PrecapturaSolicitanteID equals PP.PrecapturaPersonaID into SolPersona
                            from SPer in SolPersona.DefaultIfEmpty()
                            join PE in _context.Set<PrecapturaEmpresa>() on PS.PrecapturaSolicitanteID equals PE.PrecapturaEmpresaID into SolEmpresa
                            from SEmp in SolEmpresa.DefaultIfEmpty()
                            where PSol.NumeroExpediente == Exp && (SPer.CURP == clave || SEmp.RFC == clave)

                            select new PrecapturaContrapartes()
                            {
                                //new PrecapturaContrapartes()
                                //{
                                PrecapturaContraparteID = PC.PrecapturaContraparteID,
                                Nombre = PC.Nombre,
                                PrimerApellido = PC.PrimerApellido,
                                SegundoApellido = PC.SegundoApellido,
                                RazonSocial = PC.RazonSocial,//string.Join("|", g.Select(y => y.Nombre))
                                //}
                            };


                if (cod.Any() && cont.Any())
                {
                    var psol = await cod.ToListAsync();
                    PSolicitud.PrecapturaSolicitudID = psol.FirstOrDefault().PrecapturaSolicitudID;
                    PSolicitud.FechaCaptura = psol.FirstOrDefault().FechaCaptura;
                    PSolicitud.FechaConflicto = psol.FirstOrDefault().FechaConflicto;
                    PSolicitud.NumeroExpediente = psol.FirstOrDefault().NumeroExpediente;
                    PSolicitud.Solicitante = psol.FirstOrDefault().Solicitante;
                    PSolicitud.TipoConflicto = psol.FirstOrDefault().TipoConflicto;
                    PSolicitud.SedeCompetencia = psol.FirstOrDefault().SedeCompetencia;

                    var r = await cont.ToListAsync();
                    PSolicitud.PrecapturaContrapartes = r;

                }
                if (PSolicitud == null)
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {

            }
            return PSolicitud;

        }


        //// GET: api/PrecapturaSolicitud/5
        //[HttpGet("{id}")]
        //public async Task<ActionResult<PrecapturaSolicitud>> GetPrecapturaSolicitud(Guid id)
        //{
        //    var precapturaSolicitud = await _context.PrecapturaSolicitud.FindAsync(id);

        //    if (precapturaSolicitud == null)
        //    {
        //        return NotFound();
        //    }

        //    return precapturaSolicitud;
        //}

        [HttpGet("{PrecapturaSolicitudID}")]
        public async Task<ActionResult<PrecapturaSolicitudes>> GetPrecapturaSolicitud(Guid PrecapturaSolicitudID)
        {
            PrecapturaSolicitudes PSolicitud = new PrecapturaSolicitudes();
            try
            {
                var cod = from PSol in _context.PrecapturaSolicitud

                              //join PC in _context.Set<PrecapturaContraparte>() on PSol.PrecapturaSolicitudID equals PC.PrecapturaSolicitudID
                          join PS in _context.Set<PrecapturaSolicitante>() on PSol.PrecapturaSolicitudID equals PS.PrecapturaSolicitudID
                          join PP in _context.Set<PrecapturaPersona>() on PS.PrecapturaSolicitanteID equals PP.PrecapturaPersonaID into SolPersona
                          from SPer in SolPersona.DefaultIfEmpty()
                          join PE in _context.Set<PrecapturaEmpresa>() on PS.PrecapturaSolicitanteID equals PE.PrecapturaEmpresaID into SolEmpresa
                          from SEmp in SolEmpresa.DefaultIfEmpty()
                          join TC in _context.Set<TipoConflicto>() on PSol.TipoConflictoID equals TC.TipoConflictoID
                          join SE in _context.Set<Sede>() on PSol.SedeCompetenciaID equals SE.SedeID
                          join D in _context.Set<Domicilio>() on SE.DomicilioID equals D.DomicilioID
                          join M in _context.Set<Municipio>() on D.MunicipioID equals M.MunicipioID
                          join E in _context.Set<Entidad>() on D.EntidadID equals E.EntidadID
                          //join CPo in _context.Set<CP>() on D.CP equals CPo.Codigo

                          where PSol.PrecapturaSolicitudID == PrecapturaSolicitudID
                          select new PrecapturaSolicitudes()
                          {
                              PrecapturaSolicitudID = PSol.PrecapturaSolicitudID,
                              FechaCaptura = PSol.FechaCaptura ?? DateTime.MinValue,
                              FechaConflicto = PSol.FechaConflicto ?? DateTime.MinValue,
                              NumeroExpediente = PSol.NumeroExpediente ?? "",
                              TipoConflicto = new TipoConflicto() { TipoConflictoID = PSol.TipoConflictoID ?? 0, Nombre = TC.Nombre ?? "" },
                              Solicitante = SPer != null ? SPer.Nombre + " " + SPer.PrimerApellido + " " + SPer.SegundoApellido : SEmp != null ? SEmp.NombreComercial + " " + SEmp.RazonSocial : "",
                              SedeCompetencia = new Sede()
                              {
                                  SedeID = PSol.SedeCompetenciaID ?? 0,
                                  Nombre = SE.Nombre,
                                  Abreviatura = SE.Abreviatura,
                                  Domicilio = new Domicilio()
                                  {
                                      DomicilioID = D.DomicilioID ?? 0,
                                      Calle = D.Calle ?? "",
                                      Colonia = D.Colonia ?? "",
                                      CP = D.CP ?? "",
                                      NumeroExterior = D.NumeroExterior ?? "",
                                      Municipio = new Municipio() { MunicipioID = D.MunicipioID ?? "", Nombre = M.Nombre ?? "" },
                                      Entidad = new Entidad() { EntidadID = D.EntidadID ?? "", Nombre = E.Nombre ?? "" },
                                  },
                              },
                          };
                var cont =
                            from PSol in _context.PrecapturaSolicitud
                            join PC in _context.Set<PrecapturaContraparte>() on PSol.PrecapturaSolicitudID equals PC.PrecapturaSolicitudID
                            join PS in _context.Set<PrecapturaSolicitante>() on PSol.PrecapturaSolicitudID equals PS.PrecapturaSolicitudID
                            join PP in _context.Set<PrecapturaPersona>() on PS.PrecapturaSolicitanteID equals PP.PrecapturaPersonaID into SolPersona
                            from SPer in SolPersona.DefaultIfEmpty()
                            join PE in _context.Set<PrecapturaEmpresa>() on PS.PrecapturaSolicitanteID equals PE.PrecapturaEmpresaID into SolEmpresa
                            from SEmp in SolEmpresa.DefaultIfEmpty()
                            where PSol.PrecapturaSolicitudID == PrecapturaSolicitudID

                            select new PrecapturaContrapartes()
                            {
                                PrecapturaContraparteID = PC.PrecapturaContraparteID,
                                Nombre = PC.Nombre,
                                PrimerApellido = PC.PrimerApellido,
                                SegundoApellido = PC.SegundoApellido,
                                RazonSocial = PC.RazonSocial,

                            };


                if (cod.Any() && cont.Any())
                {
                    var psol = await cod.ToListAsync();
                    PSolicitud.PrecapturaSolicitudID = psol.FirstOrDefault().PrecapturaSolicitudID;
                    PSolicitud.FechaCaptura = psol.FirstOrDefault().FechaCaptura;
                    PSolicitud.FechaConflicto = psol.FirstOrDefault().FechaConflicto;
                    PSolicitud.NumeroExpediente = psol.FirstOrDefault().NumeroExpediente;
                    PSolicitud.Solicitante = psol.FirstOrDefault().Solicitante;
                    PSolicitud.TipoConflicto = psol.FirstOrDefault().TipoConflicto;
                    PSolicitud.SedeCompetencia = psol.FirstOrDefault().SedeCompetencia;

                    var r = await cont.ToListAsync();
                    PSolicitud.PrecapturaContrapartes = r;

                }
                if (PSolicitud == null)
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {

            }
            return PSolicitud;
        }


        [HttpGet]
        [Route("GetPrecapturaSolicitudXId/{id}")]
        public async Task<ActionResult<Solicitud>> GetPrecapturaSolicitudXId(Guid id)
        {
            // var precapturaSolicitud = await _context.PrecapturaSolicitud.FindAsync(id);
            Solicitud PS = new Solicitud();

            try
            {
                var solicitud = from S in _context.PrecapturaSolicitud
                                join SE in _context.Set<Sede>() on S.SedeCompetenciaID equals SE.SedeID
                                join SOL in _context.Set<PrecapturaSolicitante>() on S.PrecapturaSolicitudID equals SOL.PrecapturaSolicitudID
                                join TS in _context.Set<TipoSujeto>() on SOL.TipoPersonaID equals TS.TipoSujetoID
                                join TC in _context.Set<TipoConflicto>() on S.TipoConflictoID equals TC.TipoConflictoID
                                join EX in _context.Set<Excepcion>() on S.ExcepcionID equals EX.ExcepcionID into ExceSolicitud
                                from ExSol in ExceSolicitud.DefaultIfEmpty()
                                join ES in _context.Set<EstatusSolicitud>() on S.EstatusSolicitudID equals ES.EstatusSolicitudID
                                join P in _context.Set<PrecapturaPersona>() on SOL.PrecapturaSolicitanteID equals P.PrecapturaPersonaID into PSolicitud
                                from PSol in PSolicitud.DefaultIfEmpty()
                                join E in _context.Set<PrecapturaEmpresa>() on SOL.PrecapturaSolicitanteID equals E.PrecapturaEmpresaID into ESolicitud
                                from ESol in ESolicitud.DefaultIfEmpty()
                                join PD in _context.Set<PrecapturaPersonaDomicilio>() on PSol.PrecapturaPersonaID equals PD.PrecapturaPersonaID into PDSolicitud
                                from PDSol in PDSolicitud.DefaultIfEmpty()
                                join D in _context.Set<PrecapturaDomicilio>() on PDSol.PrecapturaDomicilioID equals D.PrecapturaDomicilioID into DomSolicitud
                                from Dom in DomSolicitud.DefaultIfEmpty()
                                join ED in _context.Set<PrecapturaEmpresaDomicilio>() on ESol.PrecapturaEmpresaID equals ED.PrecapturaEmpresaID into EDSolicitud
                                from EDSol in EDSolicitud.DefaultIfEmpty()
                                join DE in _context.Set<PrecapturaDomicilio>() on EDSol.PrecapturaDomicilioID equals DE.PrecapturaDomicilioID into DomESolicitud
                                from DomE in DomESolicitud.DefaultIfEmpty()
                                join EntPer in _context.Set<Entidad>() on Dom.EntidadID equals EntPer.EntidadID into EntPerSolicitud
                                from EntPerS in EntPerSolicitud.DefaultIfEmpty()
                                join EntEmp in _context.Set<Entidad>() on DomE.EntidadID equals EntEmp.EntidadID into EntEmpSolicitud
                                from EntEmpS in EntEmpSolicitud.DefaultIfEmpty()
                                join MunPer in _context.Set<Municipio>() on Dom.MunicipioID equals MunPer.MunicipioID into MunPerSolicitud
                                from MunPerS in MunPerSolicitud.DefaultIfEmpty()
                                join MunEmp in _context.Set<Municipio>() on DomE.MunicipioID equals MunEmp.MunicipioID into MunEmpSolicitud
                                from MunEmpS in MunEmpSolicitud.DefaultIfEmpty()
                                join TVPer in _context.Set<TipoVialidad>() on Dom.TipoVialidadID equals TVPer.TipoVialidadID into TVPerSolicitud
                                from TVPerS in TVPerSolicitud.DefaultIfEmpty()
                                join TVEmp in _context.Set<TipoVialidad>() on DomE.TipoVialidadID equals TVEmp.TipoVialidadID into TVEmpSolicitud
                                from TVEmpS in TVEmpSolicitud.DefaultIfEmpty()

                                    //join PD in _context.Set<PersonaDomicilio>() on P.PersonaID equals PD.PersonaID //SOL.DomicilioID == PD.DomicilioID
                                    //where SOL.DomicilioID == PD.DomicilioID
                                where S.PrecapturaSolicitudID == id
                                select new Solicitud()
                                {
                                    SolicitudID = S.PrecapturaSolicitudID,
                                    FolioSolicitud = S.FolioSolicitud,
                                    NumeroExpediente = S.NumeroExpediente,
                                    FechaConflicto = S.FechaConflicto,
                                    ModoConflicto = S.ModoConflicto,
                                    LugarConflicto = S.LugarConflicto,
                                    TipoConflictoID = S.TipoConflictoID ?? 0,
                                    TipoConflicto = new TipoConflicto() { TipoConflictoID = S.TipoConflictoID ?? 0, Nombre = TC.Nombre },
                                    EsCompetenciaCentro = S.EsCompetenciaCentro,
                                    SePresentaronAmbos = S.SePresentaronAmbos,
                                    SolicitanteEntregaCitatorio = S.SolicitanteEntregaCitatorio,
                                    EsCasoExcepcion = S.EsCasoExcepcion,
                                    MotivoNoCompetencia = S.MotivoNoCompetencia,
                                    ExcepcionID = S.ExcepcionID,
                                    Excepcion = new Excepcion() { ExcepcionID = S.ExcepcionID ?? 0, Nombre = "" },
                                    Ocupacion = S.Ocupacion,
                                    EstatusSolicitudID = S.EstatusSolicitudID,
                                    EstatusSolicitud = new EstatusSolicitud() { EstatusSolicitudID = S.EstatusSolicitudID, Nombre = ES.Nombre },
                                    FechaHoraSolicitud = S.FechaHoraSolicitud,
                                    SedeCompetenciaID = S.SedeCompetenciaID ?? 0,
                                    Activo = S.Activo,
                                    UsuarioCaptura = S.UsuarioCaptura,
                                    FechaCaptura = S.FechaCaptura,
                                    UsuarioModifico = S.UsuarioModifico,
                                    FechaModifico = S.FechaModifico,
                                    SedeCompetencia = new Sede() { SedeID = S.SedeCompetenciaID, Nombre = SE.Nombre },
                                    Solicitantes = new List<Solicitante>() { new Solicitante() { SolicitanteID = SOL.PrecapturaSolicitanteID,
                                                                                                 TipoPersonaID = SOL.TipoPersonaID??0,
                                                                                                 DomicilioID = SOL.PrecapturaDomicilioID??0 ,
                                                                                                 Calle = SOL.Calle ,
                                                                                                 Colonia = SOL.Colonia ,
                                                                                                 CP = SOL.CP,
                                                                                                 NumeroExterior = SOL.NumeroExterior ,
                                                                                                 NumeroInterior = SOL.NumeroInterior ,
                                                                                                 Latitud = SOL.Latitud ,
                                                                                                 Longitud = SOL.Longitud ,
                                                                                                 ReferenciaCalles = SOL.ReferenciaCalles ,
                                                                                                 TipoVialidad = new TipoVialidad (){ TipoVialidadID = SOL != null ? SOL.TipoVialidadID??0 :0 },
                                                                                                 Municipio = new Municipio() { MunicipioID = SOL.MunicipioID  },
                                                                                                 Entidad = new Entidad () { EntidadID = SOL.EntidadID },
                                                                                                 EsEmpleado = SOL.EsEmpleado??0 ,

                                                                         Persona = new Personas() { PersonaID = PSol != null ? PSol.PrecapturaPersonaID : Guid.Parse ("00000000-0000-0000-0000-000000000000"),
                                                                                                    CURP = PSol != null && PSol.CURP != null ? PSol.CURP : "",
                                                                                                    Nombre = PSol != null && PSol.Nombre != null ? PSol.Nombre : "",
                                                                                                    PrimerApellido = PSol != null && PSol.PrimerApellido != null ? PSol.PrimerApellido : "",
                                                                                                    SegundoApellido = PSol != null && PSol.SegundoApellido != null ? PSol.SegundoApellido : "",
                                                                                                    NombreCompleto = (PSol != null && PSol.Nombre != null ? PSol.Nombre + " "  : "") +
                                                                                                                     (PSol != null && PSol.PrimerApellido != null ? PSol.PrimerApellido + " " : "")  +
                                                                                                                     (PSol != null && PSol.SegundoApellido != null ? PSol.SegundoApellido : ""),
                                                                                                    Correo = PSol != null && PSol.Correo != null ? PSol.Correo : "",
                                                                                                    Domicilio = new Domicilio (){ DomicilioID = Dom != null ? Dom.PrecapturaDomicilioID : 0,
                                                                                                                                  Calle = Dom != null ? Dom.Calle : "" ,
                                                                                                                                  CP =  Dom != null ? Dom.CP : "" ,
                                                                                                                                  Colonia = Dom != null ? Dom.Colonia :"",
                                                                                                                                  NumeroExterior = Dom != null ? Dom.NumeroExterior : "",
                                                                                                                                  NumeroInterior = Dom != null ? Dom.NumeroInterior : "",
                                                                                                                                  MunicipioID = Dom != null ? Dom.MunicipioID : "",
                                                                                                                                  ReferenciaCalles = Dom != null ? Dom.ReferenciaCalles : "",
                                                                                                                                  Entidad = new Entidad(){ EntidadID = EntPerS.EntidadID, Nombre = EntPerS.Nombre },
                                                                                                                                  Municipio = new Municipio(){ MunicipioID= MunPerS.MunicipioID, Nombre= MunPerS.Nombre },
                                                                                                                                  TipoVialidad = new TipoVialidad(){TipoVialidadID = TVPerS.TipoVialidadID, Nombre= TVPerS.Nombre }
                                                                                                                                 }

                                                                                                  },
                                                                         Empresa = new Empresa () { EmpresaID = ESol != null ? ESol.PrecapturaEmpresaID : Guid.Parse ("00000000-0000-0000-0000-000000000000"),
                                                                                                    NombreComercial = ESol != null && ESol.NombreComercial != null ? ESol.NombreComercial : "",
                                                                                                    RFC = ESol != null && ESol.RFC != null ? ESol.RFC : "",
                                                                                                    RazonSocial = ESol != null && ESol.RazonSocial != null ? ESol.RazonSocial : "",
                                                                                                    Correo = PSol != null && ESol.Correo != null ? ESol.Correo : "",
                                                                                                    Domicilio = new Domicilio (){ DomicilioID = DomE != null ? DomE.PrecapturaDomicilioID : 0,
                                                                                                                                  Calle = DomE != null ? DomE.Calle : "" ,
                                                                                                                                  CP =  DomE != null ? DomE.CP : "" ,
                                                                                                                                  Colonia = DomE != null ? DomE.Colonia :"",
                                                                                                                                  NumeroExterior = DomE != null ? DomE.NumeroExterior : "",
                                                                                                                                  NumeroInterior = DomE != null ? DomE.NumeroInterior : "",
                                                                                                                                  MunicipioID = DomE != null ? DomE.MunicipioID : "",
                                                                                                                                  TipoVialidad = new TipoVialidad(){ TipoVialidadID = TVEmpS != null ? TVEmpS.TipoVialidadID : 0,
                                                                                                                                                                      Nombre= TVEmpS != null && TVEmpS.Nombre != null ? TVEmpS.Nombre : "" },
                                                                                                                                  ReferenciaCalles = DomE != null ? DomE.ReferenciaCalles : "",
                                                                                                                                  Entidad = new Entidad(){ EntidadID =  EntEmpS != null ? EntEmpS.EntidadID : "",
                                                                                                                                                           Nombre =  EntEmpS != null && EntEmpS.Nombre != null ? EntEmpS.Nombre : "" },
                                                                                                                                  Municipio = new Municipio(){ MunicipioID= MunEmpS != null ? MunEmpS.MunicipioID : "",
                                                                                                                                                               Nombre= MunEmpS != null ? MunEmpS.Nombre : "" }
                                                                                                                                  }
                                                                                                   },
                                                                        }
                                },


                                };

                if (solicitud.Any())
                {

                    var lstS = await solicitud.ToListAsync();
                    PS = lstS.FirstOrDefault();

                }
                if (PS == null)
                {
                    return NotFound();
                }



            }
            catch (Exception ex)
            {

            }


            //DomSoli.CP CPSolicitante,
            //TS.Nombre NombreTipoPersona,


            //TVP.Nombre TipoVialidadPersona,
            //TVE.Nombre TipoVialidadEmpresa,

            //B.Usuario,
            //B.Contrasena,
            //B.PropietarioID,

            return PS;

        }






        // PUT: api/PrecapturaSolicitud/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPrecapturaSolicitud(Guid id, PrecapturaSolicitud precapturaSolicitud)
        {
            if (id != precapturaSolicitud.PrecapturaSolicitudID)
            {
                return BadRequest();
            }

            _context.Entry(precapturaSolicitud).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrecapturaSolicitudExists(id))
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

        // POST: api/PrecapturaSolicitud
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PrecapturaSolicitud>> PostPrecapturaSolicitud(PrecapturaSolicitud precapturaSolicitud)
        {
            string Folio = string.Empty;
            string NumeroExp = string.Empty;
            var sede = await _context.Sede.FindAsync(precapturaSolicitud.SedeCompetenciaID);
            var totalSol = from PS in _context.PrecapturaSolicitud
                           where PS.SedeCompetenciaID == precapturaSolicitud.SedeCompetenciaID 
                           && PS.FechaHoraSolicitud.Value.Year == DateTime.Now.Year
                          select new PrecapturaSolicitud()
                           {
                               PrecapturaSolicitudID = PS.PrecapturaSolicitudID
                           };

            precapturaSolicitud.FolioSolicitud = string.Concat(Enumerable.Repeat("0", (5 - Convert.ToString(totalSol.Count() + 1).Length))) + (totalSol.Count() + 1) + "/" + DateTime.Now.ToString("yyyy") + "/" + sede.Abreviatura;
            precapturaSolicitud.NumeroExpediente = precapturaSolicitud.FolioSolicitud + '/' + "ENL";
            _context.PrecapturaSolicitud.Add(precapturaSolicitud);

            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPrecapturaSolicitud", new { id = precapturaSolicitud.PrecapturaSolicitudID }, precapturaSolicitud);
        }

        private int Count(int numSol)
        {
            throw new NotImplementedException();
        }

        private int Count(IQueryable<PrecapturaSolicitud> numSol)
        {
            throw new NotImplementedException();
        }

        // DELETE: api/PrecapturaSolicitud/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePrecapturaSolicitud(Guid id)
        {
            var precapturaSolicitud = await _context.PrecapturaSolicitud.FindAsync(id);
            if (precapturaSolicitud == null)
            {
                return NotFound();
            }

            precapturaSolicitud.Activo = 0;
            _context.Entry(precapturaSolicitud).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrecapturaSolicitudExists(id))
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

        private bool PrecapturaSolicitudExists(Guid id)
        {
            return _context.PrecapturaSolicitud.Any(e => e.PrecapturaSolicitudID == id);
        }

        private async Task<Personas> GetPersonasXId(Guid id)
        {
            Personas per = new Personas();

            try
            {
                var persona = await _context.PrecapturaPersona.FindAsync(id);


                if (persona == null)
                {
                    return null;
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
                    //per.NacionalidadID = persona.NacionalidadID;
                    per.GrupoVulnerable = new GrupoVulnerable();
                    per.FechaNacimiento = persona.FechaNacimiento;
                    per.Nacionalidad = new Nacionalidad();
                    per.GeneroID = persona.GeneroID;
                    per.Ocupacion = new Ocupacion();
                    per.FechaCaptura = persona.FechaCaptura;
                    per.FechaModifico = persona.FechaModifico;

                }

            }
            catch (Exception ex)
            {
            }

            return per;
        }

    }
}
