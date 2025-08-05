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
    public class SolicitudController : ControllerBase
    {
        private readonly CCLContext _context;

        public SolicitudController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Solicitud
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetSolicitud()
        {
            return await _context.Solicitud.ToListAsync();
        }

        [HttpGet]
        [Route("GetSolicitudBySolicitanteNombreSede2/{Clave}/{Nombre}/{PrimerApellido}/{SegundoApellido}/{SedeID}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetSolicitudBySolicitanteNombreSede2(string Clave, string Nombre, string PrimerApellido, string SegundoApellido, string SedeID)
        {
            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            Guid resultID = new Guid();

            return await _context.Solicitud.FromSqlRaw("EXECUTE [dbo].[uspSolicitud] {0},{1},{2}," +
                "{3},{4},{5},{6},{7},{8},{9},{10}," +
                "{11},{12},{13},{14},{15},{16},{17},{18}," +
                "{19},{20},{21},{22},{23},{24},{25},{26},{27}," +
                "{28},{29}",
                tipo, resultID, null,
                (Clave == "_" ? null : Clave), null, null, null, null, null, null, null,
                null, null, null, null, null, null, null, null,
                null, Int16.Parse(SedeID), null, null, 1, null, null, null,
                (Nombre == "_" ? null : Nombre),
                (PrimerApellido == "_" ? null : PrimerApellido),
                (SegundoApellido == "_" ? null : SegundoApellido)
                ).ToListAsync();

        }

        [HttpGet]
        [Route("GetSolicitudBySolicitanteNombreSede/{Clave}/{Nombre}/{PrimerApellido}/{SegundoApellido}/{SedeID}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetSolicitudBySolicitanteNombreSede(string Clave, string Nombre, string PrimerApellido, string SegundoApellido, string SedeID)
        {


            var solicitudes = from S in _context.Solicitud
                              join SE in _context.Set<Sede>() on S.SedeCompetenciaID equals SE.SedeID
                              join SOLI in _context.Set<Solicitante>() on S.SolicitudID equals SOLI.SolicitudID
                              join TS in _context.Set<TipoSujeto>() on SOLI.TipoPersonaID equals TS.TipoSujetoID

                              join TC in _context.Set<TipoConflicto>() on S.TipoConflictoID equals TC.TipoConflictoID
                              join ES in _context.Set<EstatusSolicitud>() on S.EstatusSolicitudID equals ES.EstatusSolicitudID
                              //join EX in _context.Set<Excepcion>() on S.ExcepcionID equals EX.ExcepcionID 

                              join P in _context.Set<Persona>() on SOLI.SolicitanteID equals P.PersonaID into PersonaLeft
                              from Per in PersonaLeft.DefaultIfEmpty()
                              join PDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals PDomicilio.DomicilioID into PDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                              from PDom in PDomicilioLeft.DefaultIfEmpty()

                              join PD in _context.Set<PersonaDomicilio>() on new { Per.PersonaID, PDom.DomicilioID } equals new { PD.PersonaID, PD.DomicilioID } into PerDom
                              from PerD in PerDom.DefaultIfEmpty()

                              join TVialidad in _context.Set<TipoVialidad>() on PDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadLeft
                              from PTV in TVialidadLeft.DefaultIfEmpty()

                              join E in _context.Set<Empresa>() on SOLI.SolicitanteID equals E.EmpresaID into EmpresaLeft
                              from Emp in EmpresaLeft.DefaultIfEmpty()
                              join EDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals EDomicilio.DomicilioID into EDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                              from EDom in EDomicilioLeft.DefaultIfEmpty()

                              join ED in _context.Set<EmpresaDomicilio>() on new { Emp.EmpresaID, EDom.DomicilioID } equals new { ED.EmpresaID, ED.DomicilioID } into EmpDom
                              from EmpD in EmpDom.DefaultIfEmpty()


                              join TVialidad in _context.Set<TipoVialidad>() on EDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadEmpLeft
                              from ETV in TVialidadEmpLeft.DefaultIfEmpty()

                              join A in (from Aud in _context.Set<Audiencia>()
                                         where (Aud.SedeID == Int16.Parse(SedeID) || Aud.SedeID == null) &&
                                               Aud.EstatusAudienciaID != (Int16)DBEstatusAudiencia.CANCELADA && Aud.Activo == 1
                                         group Aud by Aud.SolicitudID into g
                                         select new Audiencia() { SolicitudID = g.Key, FechaAudManual = g.Max(x => x.FechaAudManual) })

                                    on S.SolicitudID equals A.SolicitudID into AudLeft
                              from Aud in AudLeft.DefaultIfEmpty()

                              where S.SedeCompetenciaID == Int16.Parse(SedeID)  //&& SOLI.DomicilioID == PD.DomicilioID
                              where (Per.CURP.Contains(Clave.Trim().Replace("_", "")) && Per.Nombre.Trim().Contains(Nombre.Trim().Replace("_", "")) && Per.PrimerApellido.Trim().Contains(PrimerApellido.Trim().Replace("_", "")) &&
                                       Per.SegundoApellido.Trim().Contains(SegundoApellido.Trim().Replace("_", ""))) ||
                                       (Emp.RFC.Contains(Clave.Trim().Replace("_", "")) && Emp.NombreComercial.Trim().Contains(Nombre.Trim().Replace("_", "")) && Emp.RazonSocial.Contains(PrimerApellido.Trim().Replace("_", "")))
                              //where Per.PersonaID == PerD.PersonaID && SOLI.DomicilioID == PerD.DomicilioID
                              orderby S.NumeroExpediente descending
                              select new Solicitud()
                              {
                                  SolicitudID = S.SolicitudID,
                                  NumeroExpediente = S.NumeroExpediente,
                                  NumeroIncompetencia = S.NumeroIncompetencia,
                                  FolioSolicitud = S.FolioSolicitud,
                                  FechaConflicto = S.FechaConflicto,
                                  ModoConflicto = S.ModoConflicto,
                                  LugarConflicto = S.LugarConflicto,
                                  FechaHoraSolicitud = S.FechaHoraSolicitud,
                                  Ocupacion = (!string.IsNullOrEmpty(S.Ocupacion) ? S.Ocupacion : ""),
                                  EsCompetenciaCentro = S.EsCompetenciaCentro,
                                  SePresentaronAmbos = S.SePresentaronAmbos,

                                  SolicitanteEntregaCitatorio = S.SolicitanteEntregaCitatorio,
                                  EsCasoExcepcion = S.EsCasoExcepcion,
                                  MotivoNoCompetencia = S.MotivoNoCompetencia,

                                  Activo = S.Activo,
                                  EstaActivo = S.Activo != null && S.Activo == 1 ? true : false,
                                  FechaCaptura = S.FechaCaptura,
                                  FechaModifico = S.FechaModifico,
                                  UsuarioCaptura = S.UsuarioCaptura,
                                  UsuarioModifico = S.UsuarioModifico,
                                  Pagado = S.Pagado,
                                  EstatusSolicitud = new EstatusSolicitud { EstatusSolicitudID = S.EstatusSolicitudID, Nombre = ES.Nombre },

                                  TipoConflicto = new TipoConflicto() { TipoConflictoID = Convert.ToInt16(S.TipoConflictoID), Nombre = TC.Nombre },
                                  Excepcion = new Excepcion { ExcepcionID = (Int16)S.ExcepcionID },

                                  SedeOrigenID = S.SedeOrigenID,
                                  SedeOrigen = new Sede() { SedeID = S.SedeOrigenID },
                                  SedeCompetencia = new Sede() { SedeID = S.SedeCompetenciaID, Nombre = SE.Nombre, Activo = SE.Activo },

                                  //--< Solicitud >
                                  Solicitantes = new List<Solicitante>()
                                    {
                                        new Solicitante()
                                        {
                                            SolicitanteID = Guid.Parse(SOLI != null ? SOLI.SolicitanteID.ToString(): "00000000-0000-0000-0000-000000000000"),
                                            Persona = new Personas()
                                            {
                                                PersonaID = Per != null ? Per.PersonaID : Guid.Parse ("00000000-0000-0000-0000-000000000000"),
                                                CURP = Per != null ? Per.CURP : "",
                                                Nombre = Per != null ? Per.Nombre : "",
                                                PrimerApellido = Per != null ? Per.PrimerApellido : "",
                                                SegundoApellido= Per != null ? Per.SegundoApellido : "",
                                                                        Domicilio = new Domicilio ()
                                                                        {
                                                                            DomicilioID = (PDom != null ? PDom.DomicilioID : 0),
                                                                            CP = (PDom != null ? PDom.CP : ""),
                                                                            Colonia = (PDom != null ? PDom.Colonia : ""),
                                                                            CPVal = new CP(){ CodPos= PDom.CP, Asenta= PDom.Colonia },
                                                                            TipoVialidad = new TipoVialidad (){
                                                                                                                    TipoVialidadID = ( PTV !=null ? PTV.TipoVialidadID : 0),
                                                                                                                    Nombre = (PTV != null && !String.IsNullOrEmpty(PTV.Nombre) ? PTV.Nombre : "")}
                                                                        }
                                            },
                                            Empresa = new Empresa()
                                            {
                                                EmpresaID = Emp != null ? Emp.EmpresaID : Guid.Parse ("00000000-0000-0000-0000-000000000000"),
                                                RFC = Emp != null ? Emp.RFC : "",
                                                NombreComercial = Emp != null ? Emp.NombreComercial : "",
                                                RazonSocial = Emp != null ? Emp.RazonSocial : "",

                                                                        Domicilio = new Domicilio ()
                                                                        {
                                                                            DomicilioID = (EDom != null ? EDom.DomicilioID : 0),
                                                                            CP = (EDom != null ? EDom.CP : ""),
                                                                            Colonia = (EDom != null ? EDom.Colonia : ""),
                                                                            CPVal = new CP(){ CodPos= EDom.CP, Asenta= EDom.Colonia },
                                                                            TipoVialidad = new TipoVialidad (){
                                                                                                                    TipoVialidadID = ( ETV !=null ? ETV.TipoVialidadID : 0),
                                                                                                                    Nombre = (ETV != null && !String.IsNullOrEmpty(ETV.Nombre) ? ETV.Nombre : "")}
                                                                        }
                                            },
                                            TipoPersonaID = SOLI.TipoPersonaID,
                                            Domicilio = new Domicilio (){DomicilioID = SOLI.DomicilioID, CP = SOLI.CP,Calle = SOLI.Calle, Colonia = SOLI.Colonia,
                                                                        NumeroExterior = SOLI.NumeroExterior, TipoVialidad = new TipoVialidad (){ TipoVialidadID = SOLI.TipoPersonaID },
                                                                        CPVal = new CP(){ CodPos=SOLI.CP, Asenta = SOLI.Colonia },
                                            },
                                            Calle = SOLI.Calle,
                                            Colonia = SOLI.Colonia,
                                            NumeroExterior = SOLI.NumeroExterior,
                                            TipoVialidad = new TipoVialidad (){},


                                        },
                                    },

                                  DiasTramite = Aud.FechaAudManual.Value.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString(),
                                  DiasTramiteAlDia = DateTime.Now.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString(),

                                  //                      try
                                  //{
                                  //    S.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                                  //    S.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");

                                  //}
                                  //catch { }

                              };



            //Domicilio DomSoli WITH(NOLOCK) ON Soli.DomicilioID = DomSoli.DomicilioID  LEFT JOIN                        
            //LEFT JOIN            Buzon B WITH(NOLOCK) ON P.CURP = B.Usuario   LEFT JOIN   --OR E.RFC = B.Usuario
            //(SELECT MAX(FechaAudManual) FechaAudManual, SolicitudID FROM Audiencia A WITH(NOLOCK) WHERE A.EstatusAudienciaID <> 6 AND Activo = 1 GROUP BY SolicitudID) AudFecha ON Sol.SolicitudID = AudFecha.SolicitudID

            var LstSol = await solicitudes.ToListAsync();

            return LstSol;

        }

        [HttpGet]
        [Route("GetSolicitudBySolicitanteNombreSedeSinAud/{Clave}/{Nombre}/{PrimerApellido}/{SegundoApellido}/{SedeID}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetSolicitudBySolicitanteNombreSedeSinAud(string Clave, string Nombre, string PrimerApellido, string SegundoApellido, string SedeID)
        {


            var solicitudes = from S in _context.Solicitud
                              join SE in _context.Set<Sede>() on S.SedeCompetenciaID equals SE.SedeID
                              join SOLI in _context.Set<Solicitante>() on S.SolicitudID equals SOLI.SolicitudID
                              join TS in _context.Set<TipoSujeto>() on SOLI.TipoPersonaID equals TS.TipoSujetoID

                              join TC in _context.Set<TipoConflicto>() on S.TipoConflictoID equals TC.TipoConflictoID
                              join ES in _context.Set<EstatusSolicitud>() on S.EstatusSolicitudID equals ES.EstatusSolicitudID
                              //join EX in _context.Set<Excepcion>() on S.ExcepcionID equals EX.ExcepcionID 

                              join P in _context.Set<Persona>() on SOLI.SolicitanteID equals P.PersonaID into PersonaLeft
                              from Per in PersonaLeft.DefaultIfEmpty()
                              join PDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals PDomicilio.DomicilioID into PDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                              from PDom in PDomicilioLeft.DefaultIfEmpty()

                              join PD in _context.Set<PersonaDomicilio>() on new { Per.PersonaID, PDom.DomicilioID } equals new { PD.PersonaID, PD.DomicilioID } into PerDom
                              from PerD in PerDom.DefaultIfEmpty()

                              join TVialidad in _context.Set<TipoVialidad>() on PDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadLeft
                              from PTV in TVialidadLeft.DefaultIfEmpty()

                              join E in _context.Set<Empresa>() on SOLI.SolicitanteID equals E.EmpresaID into EmpresaLeft
                              from Emp in EmpresaLeft.DefaultIfEmpty()
                              join EDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals EDomicilio.DomicilioID into EDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                              from EDom in EDomicilioLeft.DefaultIfEmpty()

                              join ED in _context.Set<EmpresaDomicilio>() on new { Emp.EmpresaID, EDom.DomicilioID } equals new { ED.EmpresaID, ED.DomicilioID } into EmpDom
                              from EmpD in EmpDom.DefaultIfEmpty()


                              join TVialidad in _context.Set<TipoVialidad>() on EDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadEmpLeft
                              from ETV in TVialidadEmpLeft.DefaultIfEmpty()

                              where S.EstatusSolicitudID == 1 && S.SedeCompetenciaID == Int16.Parse(SedeID)  //&& SOLI.DomicilioID == PD.DomicilioID
                              where (Per.CURP.Contains(Clave.Trim().Replace("_", "")) && Per.Nombre.Trim().Contains(Nombre.Trim().Replace("_", "")) && Per.PrimerApellido.Trim().Contains(PrimerApellido.Trim().Replace("_", "")) &&
                                       Per.SegundoApellido.Trim().Contains(SegundoApellido.Trim().Replace("_", ""))) ||
                                       (Emp.RFC.Contains(Clave.Trim().Replace("_", "")) && Emp.NombreComercial.Trim().Contains(Nombre.Trim().Replace("_", "")) && Emp.RazonSocial.Contains(PrimerApellido.Trim().Replace("_", "")))
                              //where Per.PersonaID == PerD.PersonaID && SOLI.DomicilioID == PerD.DomicilioID
                              orderby S.NumeroExpediente descending
                              select new Solicitud()
                              {
                                  SolicitudID = S.SolicitudID,
                                  NumeroExpediente = S.NumeroExpediente,
                                  NumeroIncompetencia = S.NumeroIncompetencia,
                                  FolioSolicitud = S.FolioSolicitud,
                                  FechaConflicto = S.FechaConflicto,
                                  ModoConflicto = S.ModoConflicto,
                                  LugarConflicto = S.LugarConflicto,
                                  FechaHoraSolicitud = S.FechaHoraSolicitud,
                                  Ocupacion = (!string.IsNullOrEmpty(S.Ocupacion) ? S.Ocupacion : ""),
                                  EsCompetenciaCentro = S.EsCompetenciaCentro,
                                  SePresentaronAmbos = S.SePresentaronAmbos,

                                  SolicitanteEntregaCitatorio = S.SolicitanteEntregaCitatorio,
                                  EsCasoExcepcion = S.EsCasoExcepcion,
                                  MotivoNoCompetencia = S.MotivoNoCompetencia,

                                  Activo = S.Activo,
                                  EstaActivo = S.Activo != null && S.Activo == 1 ? true : false,
                                  FechaCaptura = S.FechaCaptura,
                                  FechaModifico = S.FechaModifico,
                                  UsuarioCaptura = S.UsuarioCaptura,
                                  UsuarioModifico = S.UsuarioModifico,

                                  EstatusSolicitud = new EstatusSolicitud { EstatusSolicitudID = S.EstatusSolicitudID, Nombre = ES.Nombre },

                                  TipoConflicto = new TipoConflicto() { TipoConflictoID = Convert.ToInt16(S.TipoConflictoID), Nombre = TC.Nombre },
                                  Excepcion = new Excepcion { ExcepcionID = (Int16)S.ExcepcionID },

                                  SedeOrigenID = S.SedeOrigenID,
                                  SedeOrigen = new Sede() { SedeID = S.SedeOrigenID },
                                  SedeCompetencia = new Sede() { SedeID = S.SedeCompetenciaID, Nombre = SE.Nombre, Activo = SE.Activo },

                                  //--< Solicitud >
                                  Solicitantes = new List<Solicitante>()
                                    {
                                        new Solicitante()
                                        {
                                            SolicitanteID = Guid.Parse(SOLI != null ? SOLI.SolicitanteID.ToString(): "00000000-0000-0000-0000-000000000000"),
                                            Persona = new Personas()
                                            {
                                                PersonaID = Per != null ? Per.PersonaID : Guid.Parse ("00000000-0000-0000-0000-000000000000"),
                                                CURP = Per != null ? Per.CURP : "",
                                                Nombre = Per != null ? Per.Nombre : "",
                                                PrimerApellido = Per != null ? Per.PrimerApellido : "",
                                                SegundoApellido= Per != null ? Per.SegundoApellido : "",
                                                                        Domicilio = new Domicilio ()
                                                                        {
                                                                            DomicilioID = (PDom != null ? PDom.DomicilioID : 0),
                                                                            CP = (PDom != null ? PDom.CP : ""),
                                                                            Colonia = (PDom != null ? PDom.Colonia : ""),
                                                                            CPVal = new CP(){ CodPos= PDom.CP, Asenta= PDom.Colonia },
                                                                            TipoVialidad = new TipoVialidad (){
                                                                                                                    TipoVialidadID = ( PTV !=null ? PTV.TipoVialidadID : 0),
                                                                                                                    Nombre = (PTV != null && !String.IsNullOrEmpty(PTV.Nombre) ? PTV.Nombre : "")}
                                                                        }
                                            },
                                            Empresa = new Empresa()
                                            {
                                                EmpresaID = Emp != null ? Emp.EmpresaID : Guid.Parse ("00000000-0000-0000-0000-000000000000"),
                                                RFC = Emp != null ? Emp.RFC : "",
                                                NombreComercial = Emp != null ? Emp.NombreComercial : "",
                                                RazonSocial = Emp != null ? Emp.RazonSocial : "",

                                                                        Domicilio = new Domicilio ()
                                                                        {
                                                                            DomicilioID = (EDom != null ? EDom.DomicilioID : 0),
                                                                            CP = (EDom != null ? EDom.CP : ""),
                                                                            Colonia = (EDom != null ? EDom.Colonia : ""),
                                                                            CPVal = new CP(){ CodPos= EDom.CP, Asenta= EDom.Colonia },
                                                                            TipoVialidad = new TipoVialidad (){
                                                                                                                    TipoVialidadID = ( ETV !=null ? ETV.TipoVialidadID : 0),
                                                                                                                    Nombre = (ETV != null && !String.IsNullOrEmpty(ETV.Nombre) ? ETV.Nombre : "")}
                                                                        }
                                            },
                                            TipoPersonaID = SOLI.TipoPersonaID,
                                            Domicilio = new Domicilio (){DomicilioID = SOLI.DomicilioID, CP = SOLI.CP,Calle = SOLI.Calle, Colonia = SOLI.Colonia,
                                                                        NumeroExterior = SOLI.NumeroExterior, TipoVialidad = new TipoVialidad (){ TipoVialidadID = SOLI.TipoPersonaID },
                                                                        CPVal = new CP(){ CodPos=SOLI.CP, Asenta = SOLI.Colonia },
                                            },
                                            Calle = SOLI.Calle,
                                            Colonia = SOLI.Colonia,
                                            NumeroExterior = SOLI.NumeroExterior,
                                            TipoVialidad = new TipoVialidad (){},


                                        },
                                    },

                                  DiasTramite = "0",
                                  DiasTramiteAlDia = DateTime.Now.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString(),

                                  //                      try
                                  //{
                                  //    S.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                                  //    S.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");

                                  //}
                                  //catch { }

                              };



            //Domicilio DomSoli WITH(NOLOCK) ON Soli.DomicilioID = DomSoli.DomicilioID  LEFT JOIN                        
            //LEFT JOIN            Buzon B WITH(NOLOCK) ON P.CURP = B.Usuario   LEFT JOIN   --OR E.RFC = B.Usuario
            //(SELECT MAX(FechaAudManual) FechaAudManual, SolicitudID FROM Audiencia A WITH(NOLOCK) WHERE A.EstatusAudienciaID <> 6 AND Activo = 1 GROUP BY SolicitudID) AudFecha ON Sol.SolicitudID = AudFecha.SolicitudID

            var LstSol = await solicitudes.ToListAsync();

            return LstSol;

        }


        [HttpGet]
        [Route("GetSolicitudByContraparteNombreSede/{Clave}/{Nombre}/{PrimerApellido}/{SegundoApellido}/{SedeID}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetSolicitudByContraparteNombreSede(string Clave, string Nombre, string PrimerApellido, string SegundoApellido, string SedeID)
        {


            var solicitudes = from S in _context.Solicitud
                              join SE in _context.Set<Sede>() on S.SedeCompetenciaID equals SE.SedeID
                              join SOLI in _context.Set<Solicitante>() on S.SolicitudID equals SOLI.SolicitudID
                              join TS in _context.Set<TipoSujeto>() on SOLI.TipoPersonaID equals TS.TipoSujetoID
                              join TC in _context.Set<TipoConflicto>() on S.TipoConflictoID equals TC.TipoConflictoID
                              join ES in _context.Set<EstatusSolicitud>() on S.EstatusSolicitudID equals ES.EstatusSolicitudID
                              //join EX in _context.Set<Excepcion>() on S.ExcepcionID equals EX.ExcepcionID 

                              join P in _context.Set<Persona>() on SOLI.SolicitanteID equals P.PersonaID into PersonaLeft
                              from Per in PersonaLeft.DefaultIfEmpty()
                              join PDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals PDomicilio.DomicilioID into PDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                              from PDom in PDomicilioLeft.DefaultIfEmpty()

                              join PD in _context.Set<PersonaDomicilio>() on new { Per.PersonaID, PDom.DomicilioID } equals new { PD.PersonaID, PD.DomicilioID } into PerDom
                              from PerD in PerDom.DefaultIfEmpty()

                              join TVialidad in _context.Set<TipoVialidad>() on PDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadLeft
                              from PTV in TVialidadLeft.DefaultIfEmpty()

                              join E in _context.Set<Empresa>() on SOLI.SolicitanteID equals E.EmpresaID into EmpresaLeft
                              from Emp in EmpresaLeft.DefaultIfEmpty()
                              join EDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals EDomicilio.DomicilioID into EDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                              from EDom in EDomicilioLeft.DefaultIfEmpty()

                              join ED in _context.Set<EmpresaDomicilio>() on new { Emp.EmpresaID, EDom.DomicilioID } equals new { ED.EmpresaID, ED.DomicilioID } into EmpDom
                              from EmpD in EmpDom.DefaultIfEmpty()


                              join TVialidad in _context.Set<TipoVialidad>() on EDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadEmpLeft
                              from ETV in TVialidadEmpLeft.DefaultIfEmpty()

                              join A in (from Aud in _context.Set<Audiencia>()
                                         where Aud.SedeID == Int16.Parse(SedeID) &&
                                               Aud.EstatusAudienciaID != (Int16)DBEstatusAudiencia.CANCELADA && Aud.Activo == 1
                                         group Aud by Aud.SolicitudID into g
                                         select new Audiencia() { SolicitudID = g.Key, FechaAudManual = g.Max(x => x.FechaAudManual) })

                                   on S.SolicitudID equals A.SolicitudID into AudLeft
                              from Aud in AudLeft.DefaultIfEmpty()
                              join Con in (from Sol in _context.Solicitud
                                           join Contra in _context.Set<Contraparte>() on Sol.SolicitudID equals Contra.SolicitudID
                                           where Sol.SedeCompetenciaID == Int16.Parse(SedeID) && Contra.Activo == 1 && Contra.Clave.Contains(Clave.Trim().Replace("_", "")) &&
                                                Contra.Nombre.Contains(Nombre.Trim().Replace("_", "")) && Contra.PrimerApellido.Contains(PrimerApellido.Trim().Replace("_", "")) &&
                                                Contra.SegundoApellido.Contains(SegundoApellido.Trim().Replace("_", ""))
                                           group Contra by Contra.SolicitudID into g
                                           select new Contraparte() { SolicitudID = g.Key })

                                   on S.SolicitudID equals Con.SolicitudID
                              //into ConLeft
                              //from ConSol in ConLeft.DefaultIfEmpty()


                              where S.SedeCompetenciaID == Int16.Parse(SedeID)  //&& SOLI.DomicilioID == PD.DomicilioID
                                                                                //where P.CURP.Contains(Clave.Replace("_", "")) && P.Nombre.Contains(Nombre.Replace("_", "")) && P.PrimerApellido.Contains(PrimerApellido.Replace("_", "")) && P.SegundoApellido.Contains(SegundoApellido.Replace("_", ""))
                                                                                // where P.PersonaID == PerD.PersonaID && SOLI.DomicilioID == PerD.DomicilioID
                              orderby S.NumeroExpediente descending
                              select new Solicitud()
                              {
                                  SolicitudID = S.SolicitudID,
                                  NumeroExpediente = S.NumeroExpediente,
                                  NumeroIncompetencia = S.NumeroIncompetencia,
                                  FolioSolicitud = S.FolioSolicitud,
                                  FechaConflicto = S.FechaConflicto,
                                  ModoConflicto = S.ModoConflicto,
                                  LugarConflicto = S.LugarConflicto,
                                  FechaHoraSolicitud = S.FechaHoraSolicitud,
                                  Ocupacion = (!string.IsNullOrEmpty(S.Ocupacion) ? S.Ocupacion : ""),
                                  EsCompetenciaCentro = S.EsCompetenciaCentro,
                                  SePresentaronAmbos = S.SePresentaronAmbos,

                                  SolicitanteEntregaCitatorio = S.SolicitanteEntregaCitatorio,
                                  EsCasoExcepcion = S.EsCasoExcepcion,
                                  MotivoNoCompetencia = S.MotivoNoCompetencia,

                                  Activo = S.Activo,
                                  EstaActivo = S.Activo != null && S.Activo == 1 ? true : false,
                                  FechaCaptura = S.FechaCaptura,
                                  FechaModifico = S.FechaModifico,
                                  UsuarioCaptura = S.UsuarioCaptura,
                                  UsuarioModifico = S.UsuarioModifico,
                                  Pagado = S.Pagado,
                                  EstatusSolicitud = new EstatusSolicitud { EstatusSolicitudID = S.EstatusSolicitudID, Nombre = ES.Nombre },

                                  TipoConflicto = new TipoConflicto() { TipoConflictoID = Convert.ToInt16(S.TipoConflictoID), Nombre = TC.Nombre },
                                  Excepcion = new Excepcion { ExcepcionID = (Int16)S.ExcepcionID },

                                  SedeOrigenID = S.SedeOrigenID,
                                  SedeOrigen = new Sede() { SedeID = S.SedeOrigenID },
                                  SedeCompetencia = new Sede() { SedeID = S.SedeCompetenciaID, Nombre = SE.Nombre, Activo = SE.Activo },

                                  //--< Solicitud >
                                  Solicitantes = new List<Solicitante>()
                                    {
                                        new Solicitante()
                                        {
                                            SolicitanteID = Guid.Parse(SOLI != null ? SOLI.SolicitanteID.ToString(): "00000000-0000-0000-0000-000000000000"),
                                            Persona = new Personas()
                                            {
                                                PersonaID = Per != null ? Per.PersonaID : Guid.Parse ("00000000-0000-0000-0000-000000000000"),
                                                CURP = Per != null ? Per.CURP : "",
                                                Nombre = Per != null ? Per.Nombre : "",
                                                PrimerApellido = Per != null ? Per.PrimerApellido : "",
                                                SegundoApellido= Per != null ? Per.SegundoApellido : "",
                                                                        Domicilio = new Domicilio ()
                                                                        {
                                                                            DomicilioID = (PDom != null ? PDom.DomicilioID : 0),
                                                                            CP = (PDom != null ? PDom.CP : ""),
                                                                            Colonia = (PDom != null ? PDom.Colonia : ""),
                                                                            CPVal = new CP(){ CodPos= PDom.CP, Asenta= PDom.Colonia },
                                                                            TipoVialidad = new TipoVialidad (){
                                                                                                                    TipoVialidadID = ( PTV !=null ? PTV.TipoVialidadID : 0),
                                                                                                                    Nombre = (PTV != null && !String.IsNullOrEmpty(PTV.Nombre) ? PTV.Nombre : "")}
                                                                        }
                                            },
                                            Empresa = new Empresa()
                                            {
                                                EmpresaID = Emp != null ? Emp.EmpresaID : Guid.Parse ("00000000-0000-0000-0000-000000000000"),
                                                RFC = Emp != null ? Emp.RFC : "",
                                                NombreComercial = Emp != null ? Emp.NombreComercial : "",
                                                RazonSocial = Emp != null ? Emp.RazonSocial : "",

                                                                        Domicilio = new Domicilio ()
                                                                        {
                                                                            DomicilioID = (EDom != null ? EDom.DomicilioID : 0),
                                                                            CP = (EDom != null ? EDom.CP : ""),
                                                                            Colonia = (EDom != null ? EDom.Colonia : ""),
                                                                            CPVal = new CP(){ CodPos= EDom.CP, Asenta= EDom.Colonia },
                                                                            TipoVialidad = new TipoVialidad (){
                                                                                                                    TipoVialidadID = ( ETV !=null ? ETV.TipoVialidadID : 0),
                                                                                                                    Nombre = (ETV != null && !String.IsNullOrEmpty(ETV.Nombre) ? ETV.Nombre : "")}
                                                                        }
                                            },
                                            TipoPersonaID = SOLI.TipoPersonaID,
                                            Domicilio = new Domicilio (){DomicilioID = SOLI.DomicilioID, CP = SOLI.CP,Calle = SOLI.Calle, Colonia = SOLI.Colonia,
                                                                        NumeroExterior = SOLI.NumeroExterior, TipoVialidad = new TipoVialidad (){ TipoVialidadID = SOLI.TipoPersonaID },
                                                                        CPVal = new CP(){ CodPos=SOLI.CP, Asenta = SOLI.Colonia },
                                            },
                                            Calle = SOLI.Calle,
                                            Colonia = SOLI.Colonia,
                                            NumeroExterior = SOLI.NumeroExterior,
                                            TipoVialidad = new TipoVialidad (){},


                                        },
                                    },

                                  DiasTramite = Aud.FechaAudManual.Value.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString(),
                                  DiasTramiteAlDia = DateTime.Now.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString(),

                                  //                      try
                                  //{
                                  //    S.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                                  //    S.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");

                                  //}
                                  //catch { }





                              };  //).Take(10)


            //Domicilio DomSoli WITH(NOLOCK) ON Soli.DomicilioID = DomSoli.DomicilioID  LEFT JOIN                        
            //LEFT JOIN            Buzon B WITH(NOLOCK) ON P.CURP = B.Usuario   LEFT JOIN   --OR E.RFC = B.Usuario
            //(SELECT MAX(FechaAudManual) FechaAudManual, SolicitudID FROM Audiencia A WITH(NOLOCK) WHERE A.EstatusAudienciaID <> 6 AND Activo = 1 GROUP BY SolicitudID) AudFecha ON Sol.SolicitudID = AudFecha.SolicitudID

            var LstSol = await solicitudes.ToListAsync();

            return LstSol;

        }


        [HttpGet]
        [Route("GetSolicitudByContraparteNombreSedeSinAud/{Clave}/{Nombre}/{PrimerApellido}/{SegundoApellido}/{SedeID}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetSolicitudByContraparteNombreSedeSinAud(string Clave, string Nombre, string PrimerApellido, string SegundoApellido, string SedeID)
        {


            var solicitudes = from S in _context.Solicitud
                              join SE in _context.Set<Sede>() on S.SedeCompetenciaID equals SE.SedeID
                              join SOLI in _context.Set<Solicitante>() on S.SolicitudID equals SOLI.SolicitudID
                              join TS in _context.Set<TipoSujeto>() on SOLI.TipoPersonaID equals TS.TipoSujetoID
                              join TC in _context.Set<TipoConflicto>() on S.TipoConflictoID equals TC.TipoConflictoID
                              join ES in _context.Set<EstatusSolicitud>() on S.EstatusSolicitudID equals ES.EstatusSolicitudID
                              //join EX in _context.Set<Excepcion>() on S.ExcepcionID equals EX.ExcepcionID 

                              join P in _context.Set<Persona>() on SOLI.SolicitanteID equals P.PersonaID into PersonaLeft
                              from Per in PersonaLeft.DefaultIfEmpty()
                              join PDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals PDomicilio.DomicilioID into PDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                              from PDom in PDomicilioLeft.DefaultIfEmpty()

                              join PD in _context.Set<PersonaDomicilio>() on new { Per.PersonaID, PDom.DomicilioID } equals new { PD.PersonaID, PD.DomicilioID } into PerDom
                              from PerD in PerDom.DefaultIfEmpty()

                              join TVialidad in _context.Set<TipoVialidad>() on PDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadLeft
                              from PTV in TVialidadLeft.DefaultIfEmpty()

                              join E in _context.Set<Empresa>() on SOLI.SolicitanteID equals E.EmpresaID into EmpresaLeft
                              from Emp in EmpresaLeft.DefaultIfEmpty()
                              join EDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals EDomicilio.DomicilioID into EDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                              from EDom in EDomicilioLeft.DefaultIfEmpty()

                              join ED in _context.Set<EmpresaDomicilio>() on new { Emp.EmpresaID, EDom.DomicilioID } equals new { ED.EmpresaID, ED.DomicilioID } into EmpDom
                              from EmpD in EmpDom.DefaultIfEmpty()


                              join TVialidad in _context.Set<TipoVialidad>() on EDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadEmpLeft
                              from ETV in TVialidadEmpLeft.DefaultIfEmpty()


                              join Con in (from Sol in _context.Solicitud
                                           join Contra in _context.Set<Contraparte>() on Sol.SolicitudID equals Contra.SolicitudID
                                           where Sol.SedeCompetenciaID == Int16.Parse(SedeID) && Contra.Activo == 1 && Contra.Clave.Contains(Clave.Trim().Replace("_", "")) &&
                                                Contra.Nombre.Contains(Nombre.Trim().Replace("_", "")) && Contra.PrimerApellido.Contains(PrimerApellido.Trim().Replace("_", "")) &&
                                                Contra.SegundoApellido.Contains(SegundoApellido.Trim().Replace("_", ""))
                                           group Contra by Contra.SolicitudID into g
                                           select new Contraparte() { SolicitudID = g.Key })

                                   on S.SolicitudID equals Con.SolicitudID
                              //into ConLeft
                              //from ConSol in ConLeft.DefaultIfEmpty()


                              where S.EstatusSolicitudID == 1 && S.SedeCompetenciaID == Int16.Parse(SedeID)  //&& SOLI.DomicilioID == PD.DomicilioID

                              orderby S.NumeroExpediente descending
                              select new Solicitud()
                              {
                                  SolicitudID = S.SolicitudID,
                                  NumeroExpediente = S.NumeroExpediente,
                                  NumeroIncompetencia = S.NumeroIncompetencia,
                                  FolioSolicitud = S.FolioSolicitud,
                                  FechaConflicto = S.FechaConflicto,
                                  ModoConflicto = S.ModoConflicto,
                                  LugarConflicto = S.LugarConflicto,
                                  FechaHoraSolicitud = S.FechaHoraSolicitud,
                                  Ocupacion = (!string.IsNullOrEmpty(S.Ocupacion) ? S.Ocupacion : ""),
                                  EsCompetenciaCentro = S.EsCompetenciaCentro,
                                  SePresentaronAmbos = S.SePresentaronAmbos,

                                  SolicitanteEntregaCitatorio = S.SolicitanteEntregaCitatorio,
                                  EsCasoExcepcion = S.EsCasoExcepcion,
                                  MotivoNoCompetencia = S.MotivoNoCompetencia,

                                  Activo = S.Activo,
                                  EstaActivo = S.Activo != null && S.Activo == 1 ? true : false,
                                  FechaCaptura = S.FechaCaptura,
                                  FechaModifico = S.FechaModifico,
                                  UsuarioCaptura = S.UsuarioCaptura,
                                  UsuarioModifico = S.UsuarioModifico,

                                  EstatusSolicitud = new EstatusSolicitud { EstatusSolicitudID = S.EstatusSolicitudID, Nombre = ES.Nombre },

                                  TipoConflicto = new TipoConflicto() { TipoConflictoID = Convert.ToInt16(S.TipoConflictoID), Nombre = TC.Nombre },
                                  Excepcion = new Excepcion { ExcepcionID = (Int16)S.ExcepcionID },

                                  SedeOrigenID = S.SedeOrigenID,
                                  SedeOrigen = new Sede() { SedeID = S.SedeOrigenID },
                                  SedeCompetencia = new Sede() { SedeID = S.SedeCompetenciaID, Nombre = SE.Nombre, Activo = SE.Activo },

                                  //--< Solicitud >
                                  Solicitantes = new List<Solicitante>()
                                    {
                                        new Solicitante()
                                        {
                                            SolicitanteID = Guid.Parse(SOLI != null ? SOLI.SolicitanteID.ToString(): "00000000-0000-0000-0000-000000000000"),
                                            Persona = new Personas()
                                            {
                                                PersonaID = Per != null ? Per.PersonaID : Guid.Parse ("00000000-0000-0000-0000-000000000000"),
                                                CURP = Per != null ? Per.CURP : "",
                                                Nombre = Per != null ? Per.Nombre : "",
                                                PrimerApellido = Per != null ? Per.PrimerApellido : "",
                                                SegundoApellido= Per != null ? Per.SegundoApellido : "",
                                                                        Domicilio = new Domicilio ()
                                                                        {
                                                                            DomicilioID = (PDom != null ? PDom.DomicilioID : 0),
                                                                            CP = (PDom != null ? PDom.CP : ""),
                                                                            Colonia = (PDom != null ? PDom.Colonia : ""),
                                                                            CPVal = new CP(){ CodPos= PDom.CP, Asenta= PDom.Colonia },
                                                                            TipoVialidad = new TipoVialidad (){
                                                                                                                    TipoVialidadID = ( PTV !=null ? PTV.TipoVialidadID : 0),
                                                                                                                    Nombre = (PTV != null && !String.IsNullOrEmpty(PTV.Nombre) ? PTV.Nombre : "")}
                                                                        }
                                            },
                                            Empresa = new Empresa()
                                            {
                                                EmpresaID = Emp != null ? Emp.EmpresaID : Guid.Parse ("00000000-0000-0000-0000-000000000000"),
                                                RFC = Emp != null ? Emp.RFC : "",
                                                NombreComercial = Emp != null ? Emp.NombreComercial : "",
                                                RazonSocial = Emp != null ? Emp.RazonSocial : "",

                                                                        Domicilio = new Domicilio ()
                                                                        {
                                                                            DomicilioID = (EDom != null ? EDom.DomicilioID : 0),
                                                                            CP = (EDom != null ? EDom.CP : ""),
                                                                            Colonia = (EDom != null ? EDom.Colonia : ""),
                                                                            CPVal = new CP(){ CodPos= EDom.CP, Asenta= EDom.Colonia },
                                                                            TipoVialidad = new TipoVialidad (){
                                                                                                                    TipoVialidadID = ( ETV !=null ? ETV.TipoVialidadID : 0),
                                                                                                                    Nombre = (ETV != null && !String.IsNullOrEmpty(ETV.Nombre) ? ETV.Nombre : "")}
                                                                        }
                                            },
                                            TipoPersonaID = SOLI.TipoPersonaID,
                                            Domicilio = new Domicilio (){DomicilioID = SOLI.DomicilioID, CP = SOLI.CP,Calle = SOLI.Calle, Colonia = SOLI.Colonia,
                                                                        NumeroExterior = SOLI.NumeroExterior, TipoVialidad = new TipoVialidad (){ TipoVialidadID = SOLI.TipoPersonaID },
                                                                        CPVal = new CP(){ CodPos=SOLI.CP, Asenta = SOLI.Colonia },
                                            },
                                            Calle = SOLI.Calle,
                                            Colonia = SOLI.Colonia,
                                            NumeroExterior = SOLI.NumeroExterior,
                                            TipoVialidad = new TipoVialidad (){},


                                        },
                                    },

                                  DiasTramite = "0",
                                  DiasTramiteAlDia = DateTime.Now.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString(),

                                  //                      try
                                  //{
                                  //    S.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                                  //    S.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");

                                  //}
                                  //catch { }





                              };  //).Take(10)


            //Domicilio DomSoli WITH(NOLOCK) ON Soli.DomicilioID = DomSoli.DomicilioID  LEFT JOIN                        
            //LEFT JOIN            Buzon B WITH(NOLOCK) ON P.CURP = B.Usuario   LEFT JOIN   --OR E.RFC = B.Usuario
            //(SELECT MAX(FechaAudManual) FechaAudManual, SolicitudID FROM Audiencia A WITH(NOLOCK) WHERE A.EstatusAudienciaID <> 6 AND Activo = 1 GROUP BY SolicitudID) AudFecha ON Sol.SolicitudID = AudFecha.SolicitudID

            var LstSol = await solicitudes.ToListAsync();

            return LstSol;

        }



        [HttpGet]
        [Route("GetCatalogBySede/{SedeID}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetCatalogBySede(string SedeID)
        {
            var solicitudes = from S in _context.Solicitud
                              join SE in _context.Set<Sede>() on S.SedeCompetenciaID equals SE.SedeID
                              join SOLI in _context.Set<Solicitante>() on S.SolicitudID equals SOLI.SolicitudID
                              join TS in _context.Set<TipoSujeto>() on SOLI.TipoPersonaID equals TS.TipoSujetoID
                              join P in _context.Set<Persona>() on SOLI.SolicitanteID equals P.PersonaID
                              join TC in _context.Set<TipoConflicto>() on S.TipoConflictoID equals TC.TipoConflictoID
                              join ES in _context.Set<EstatusSolicitud>() on S.EstatusSolicitudID equals ES.EstatusSolicitudID
                              //join EX in _context.Set<Excepcion>() on S.ExcepcionID equals EX.ExcepcionID 
                              join PD in _context.Set<PersonaDomicilio>() on P.PersonaID equals PD.PersonaID into PerDom
                              from PerD in PerDom.DefaultIfEmpty()
                              join PDomicilio in _context.Set<Domicilio>() on PerD.DomicilioID equals PDomicilio.DomicilioID into PDomicilioLeft
                              from PDom in PDomicilioLeft.DefaultIfEmpty()
                              join TVialidad in _context.Set<TipoVialidad>() on PDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadLeft
                              from PTV in TVialidadLeft.DefaultIfEmpty()
                              join A in (from Aud in _context.Set<Audiencia>()
                                         where Aud.SedeID == Int16.Parse(SedeID) &&
                                               Aud.EstatusAudienciaID != (Int16)DBEstatusAudiencia.CANCELADA && Aud.Activo == 1
                                         group Aud by Aud.SolicitudID into g
                                         select new Audiencia() { SolicitudID = g.Key, FechaAudManual = g.Max(x => x.FechaAudManual) })

                                   on S.SolicitudID equals A.SolicitudID

                              //join Aud in _context.Set<Audiencia>() on S.SolicitudID equals Aud.SolicitudID into AudLeft
                              //from Audi in AudLeft.DefaultIfEmpty()
                              //.GroupBy(audi => audi.SolicitudID) on S.SolicitudID equals Aud.Key into AudLeft
                              //   (SELECT MAX(FechaAudManual) FechaAudManual, SolicitudID FROM Audiencia A WITH(NOLOCK) WHERE A.EstatusAudienciaID <> 6 AND Activo = 1 GROUP BY SolicitudID) AudFecha ON Sol.SolicitudID = AudFecha.SolicitudID
                              //group Audi by Audi.SolicitudID into AudienciaGroup

                              where S.SedeCompetenciaID == Int16.Parse(SedeID)  //&& SOLI.DomicilioID == PD.DomicilioID
                              where P.PersonaID == PerD.PersonaID && SOLI.DomicilioID == PerD.DomicilioID
                              orderby S.NumeroExpediente descending
                              select new Solicitud()
                              {
                                  SolicitudID = S.SolicitudID,
                                  NumeroExpediente = S.NumeroExpediente,
                                  NumeroIncompetencia = S.NumeroIncompetencia,
                                  FolioSolicitud = S.FolioSolicitud,
                                  FechaConflicto = S.FechaConflicto,
                                  ModoConflicto = S.ModoConflicto,
                                  LugarConflicto = S.LugarConflicto,
                                  FechaHoraSolicitud = S.FechaHoraSolicitud,
                                  Ocupacion = (!string.IsNullOrEmpty(S.Ocupacion) ? S.Ocupacion : ""),
                                  EsCompetenciaCentro = S.EsCompetenciaCentro,
                                  SePresentaronAmbos = S.SePresentaronAmbos,

                                  SolicitanteEntregaCitatorio = S.SolicitanteEntregaCitatorio,
                                  EsCasoExcepcion = S.EsCasoExcepcion,
                                  MotivoNoCompetencia = S.MotivoNoCompetencia,

                                  Activo = S.Activo,
                                  EstaActivo = S.Activo != null && S.Activo == 1 ? true : false,
                                  FechaCaptura = S.FechaCaptura,
                                  FechaModifico = S.FechaModifico,
                                  UsuarioCaptura = S.UsuarioCaptura,
                                  UsuarioModifico = S.UsuarioModifico,

                                  EstatusSolicitud = new EstatusSolicitud { EstatusSolicitudID = S.EstatusSolicitudID, Nombre = ES.Nombre },

                                  TipoConflicto = new TipoConflicto() { TipoConflictoID = Convert.ToInt16(S.TipoConflictoID), Nombre = TC.Nombre },
                                  Excepcion = new Excepcion { ExcepcionID = (Int16)S.ExcepcionID },

                                  SedeOrigenID = S.SedeOrigenID,
                                  SedeOrigen = new Sede() { SedeID = S.SedeOrigenID },
                                  SedeCompetencia = new Sede() { SedeID = S.SedeCompetenciaID, Nombre = SE.Nombre, Activo = SE.Activo },

                                  //--< Solicitud >
                                  Solicitantes = new List<Solicitante>()
                                    {
                                        new Solicitante()
                                        {
                                            SolicitanteID = Guid.Parse(SOLI != null ? SOLI.SolicitanteID.ToString(): "00000000-0000-0000-0000-000000000000"),
                                            Persona = new Personas()
                                            {
                                                PersonaID =P.PersonaID, CURP = P.CURP, Nombre = P.Nombre, PrimerApellido = P.PrimerApellido,
                                                                        SegundoApellido= P.SegundoApellido,
                                                                        Domicilio = new Domicilio ()
                                                                        {
                                                                            DomicilioID = PDom.DomicilioID, CP = PDom.CP, Colonia = PDom.Colonia,
                                                                                CPVal = new CP(){ CodPos= PDom.CP, Asenta= PDom.Colonia },
                                                                                TipoVialidad = new TipoVialidad (){
                                                                                                                    TipoVialidadID = PTV !=null ? PTV.TipoVialidadID : 0,
                                                                                                                    Nombre = PTV != null && !String.IsNullOrEmpty(PTV.Nombre) ? PTV.Nombre : ""}
                                                                        }
                                            },
                                            TipoPersonaID = SOLI.TipoPersonaID,
                                            Domicilio = new Domicilio (){DomicilioID = SOLI.DomicilioID, CP = SOLI.CP,Calle = SOLI.Calle, Colonia = SOLI.Colonia,
                                                                        NumeroExterior = SOLI.NumeroExterior, TipoVialidad = new TipoVialidad (){ TipoVialidadID = SOLI.TipoPersonaID },
                                                                        CPVal = new CP(){ CodPos=SOLI.CP, Asenta = SOLI.Colonia },
                                            },
                                            Calle = SOLI.Calle,
                                            Colonia = SOLI.Colonia,
                                            NumeroExterior = SOLI.NumeroExterior,
                                            TipoVialidad = new TipoVialidad (){},


                                        },
                                    },

                                  DiasTramite = A.FechaAudManual.Value.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString(),
                                  DiasTramiteAlDia = DateTime.Now.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString(),

                                  //                      try
                                  //{
                                  //    S.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                                  //    S.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");

                                  //}
                                  //catch { }





                              };


            //Domicilio DomSoli WITH(NOLOCK) ON Soli.DomicilioID = DomSoli.DomicilioID  LEFT JOIN                        
            //LEFT JOIN            Buzon B WITH(NOLOCK) ON P.CURP = B.Usuario   LEFT JOIN   --OR E.RFC = B.Usuario
            //(SELECT MAX(FechaAudManual) FechaAudManual, SolicitudID FROM Audiencia A WITH(NOLOCK) WHERE A.EstatusAudienciaID <> 6 AND Activo = 1 GROUP BY SolicitudID) AudFecha ON Sol.SolicitudID = AudFecha.SolicitudID

            var LstSol = await solicitudes.ToListAsync();

            ////Sala sala = new Sala();
            ////if (solicitudes.Any())
            ////{
            ////    var LstSol = await solicitudes.ToListAsync();

            ////}


            return LstSol;
        }


        //[HttpGet]
        //[Route("GetCatalogAudi/{SedeID}/{Mes}/{Anio}")]
        //public async Task<ActionResult<IEnumerable<Solicitud>>> GetCatalogAudi(string SedeID, Int16 Mes, Int16 Anio)
        //{

        //    var query2 = from S in _context.Set<Solicitud>()
        //                 from A in _context.Set<Audiencia>().Select(A => S.Url + "=>" + A.Title).DefaultIfEmpty()
        //                 select new { S, A };

        //    var LstSol = await query2.ToListAsync();

        //    return LstSol;
        //}

        [HttpGet]
        [Route("GetCatalogBySedeMesAnioResueltos/{SedeID}/{Mes}/{Anio}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetCatalogBySedeMesAnioResueltos(string SedeID, Int16 Mes, Int16 Anio)
        {
            var solicitudes = from S in _context.Solicitud
                              join SE in _context.Set<Sede>() on S.SedeCompetenciaID equals SE.SedeID
                              join SOLI in _context.Set<Solicitante>() on S.SolicitudID equals SOLI.SolicitudID
                              join TS in _context.Set<TipoSujeto>() on SOLI.TipoPersonaID equals TS.TipoSujetoID

                              join TC in _context.Set<TipoConflicto>() on S.TipoConflictoID equals TC.TipoConflictoID
                              join ES in _context.Set<EstatusSolicitud>() on S.EstatusSolicitudID equals ES.EstatusSolicitudID


                              join P in _context.Set<Persona>() on SOLI.SolicitanteID equals P.PersonaID into PersonaLeft
                              from Per in PersonaLeft.DefaultIfEmpty()
                              join PDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals PDomicilio.DomicilioID into PDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                              from PDom in PDomicilioLeft.DefaultIfEmpty()

                              join PD in _context.Set<PersonaDomicilio>() on new { Per.PersonaID, PDom.DomicilioID } equals new { PD.PersonaID, PD.DomicilioID } into PerDom
                              from PerD in PerDom.DefaultIfEmpty()

                              join TVialidad in _context.Set<TipoVialidad>() on PDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadLeft
                              from PTV in TVialidadLeft.DefaultIfEmpty()

                              join E in _context.Set<Empresa>() on SOLI.SolicitanteID equals E.EmpresaID into EmpresaLeft
                              from Emp in EmpresaLeft.DefaultIfEmpty()
                              join EDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals EDomicilio.DomicilioID into EDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                              from EDom in EDomicilioLeft.DefaultIfEmpty()

                              join ED in _context.Set<EmpresaDomicilio>() on new { Emp.EmpresaID, EDom.DomicilioID } equals new { ED.EmpresaID, ED.DomicilioID } into EmpDom
                              from EmpD in EmpDom.DefaultIfEmpty()


                              join TVialidad in _context.Set<TipoVialidad>() on EDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadEmpLeft
                              from ETV in TVialidadEmpLeft.DefaultIfEmpty()

                              join A in (from Aud in _context.Set<Audiencia>()
                                         where Aud.SedeID == Int16.Parse(SedeID) && Aud.EstatusAudienciaID != (Int16)DBEstatusAudiencia.CANCELADA && Aud.Activo == 1
                                         group Aud by Aud.SolicitudID into g
                                         select new Audiencia() { SolicitudID = g.Key, FechaAudManual = g.Max(x => x.FechaAudManual) })

                                   on S.SolicitudID equals A.SolicitudID
                              //join A in (from Aud in _context.Set<Audiencia>()
                              //           where (Aud.SedeID == Int16.Parse(SedeID) || Aud.SedeID == null)
                              //           group Aud by Aud.SolicitudID into g
                              //           select new Audiencia() { SolicitudID = g.Key, FechaAudManual = g.Max(x => x.FechaAudManual) })

                              //      on S.SolicitudID equals A.SolicitudID into AudLeft
                              //from Aud in AudLeft.DefaultIfEmpty()

                              where S.SedeCompetenciaID == Int16.Parse(SedeID) && S.FechaHoraSolicitud.Value.Month == Mes &&
                                    S.FechaHoraSolicitud.Value.Year == Anio &&
                                    (S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.CONVENIO ||
                                      S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.NO_CONCILIACION ||
                                      S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.ARCHIVADA) //&& SOLI.DomicilioID == PD.DomicilioID
                              orderby S.NumeroExpediente descending
                              select new Solicitud()
                              {
                                  SolicitudID = S.SolicitudID,
                                  NumeroExpediente = S.NumeroExpediente,
                                  NumeroIncompetencia = S.NumeroIncompetencia,
                                  FolioSolicitud = S.FolioSolicitud,
                                  FechaConflicto = S.FechaConflicto,
                                  ModoConflicto = S.ModoConflicto,
                                  LugarConflicto = S.LugarConflicto,
                                  FechaHoraSolicitud = S.FechaHoraSolicitud,
                                  Ocupacion = (!string.IsNullOrEmpty(S.Ocupacion) ? S.Ocupacion : ""),
                                  EsCompetenciaCentro = S.EsCompetenciaCentro,
                                  SePresentaronAmbos = S.SePresentaronAmbos,

                                  SolicitanteEntregaCitatorio = S.SolicitanteEntregaCitatorio,
                                  EsCasoExcepcion = S.EsCasoExcepcion,
                                  MotivoNoCompetencia = S.MotivoNoCompetencia,

                                  Activo = S.Activo,
                                  EstaActivo = S.Activo != null && S.Activo == 1 ? true : false,
                                  FechaCaptura = S.FechaCaptura,
                                  FechaModifico = S.FechaModifico,
                                  UsuarioCaptura = S.UsuarioCaptura,
                                  UsuarioModifico = S.UsuarioModifico,
                                  Pagado = S.Pagado,

                                  EstatusSolicitud = new EstatusSolicitud { EstatusSolicitudID = S.EstatusSolicitudID, Nombre = ES.Nombre },

                                  TipoConflicto = new TipoConflicto() { TipoConflictoID = Convert.ToInt16(S.TipoConflictoID), Nombre = TC.Nombre },
                                  Excepcion = new Excepcion { ExcepcionID = (Int16)S.ExcepcionID },

                                  SedeOrigenID = S.SedeOrigenID,
                                  SedeOrigen = new Sede() { SedeID = S.SedeOrigenID },
                                  SedeCompetencia = new Sede() { SedeID = S.SedeCompetenciaID, Nombre = SE.Nombre, Activo = SE.Activo },

                                  //--< Solicitud >
                                  Solicitantes = new List<Solicitante>()
                                    {
                                        new Solicitante()
                                        {
                                            SolicitanteID = Guid.Parse(SOLI != null ? SOLI.SolicitanteID.ToString(): "00000000-0000-0000-0000-000000000000"),
                                            Persona = new Personas()
                                            {
                                                PersonaID = Per != null ? Per.PersonaID : Guid.Parse ("00000000-0000-0000-0000-000000000000"),
                                                CURP = Per != null ? Per.CURP : "",
                                                Nombre = Per != null ? Per.Nombre : "",
                                                PrimerApellido = Per != null ? Per.PrimerApellido : "",
                                                SegundoApellido= Per != null ? Per.SegundoApellido : "",
                                                                        Domicilio = new Domicilio ()
                                                                        {
                                                                            DomicilioID = (PDom != null ? PDom.DomicilioID : 0),
                                                                            CP = (PDom != null ? PDom.CP : ""),
                                                                            Colonia = (PDom != null ? PDom.Colonia : ""),
                                                                            CPVal = new CP(){ CodPos= PDom.CP, Asenta= PDom.Colonia },
                                                                            TipoVialidad = new TipoVialidad (){
                                                                                                                    TipoVialidadID = ( PTV !=null ? PTV.TipoVialidadID : 0),
                                                                                                                    Nombre = (PTV != null && !String.IsNullOrEmpty(PTV.Nombre) ? PTV.Nombre : "")}
                                                                        }
                                            },
                                            Empresa = new Empresa()
                                            {
                                                EmpresaID = Emp != null ? Emp.EmpresaID : Guid.Parse ("00000000-0000-0000-0000-000000000000"),
                                                RFC = Emp != null ? Emp.RFC : "",
                                                NombreComercial = Emp != null ? Emp.NombreComercial : "",
                                                RazonSocial = Emp != null ? Emp.RazonSocial : "",

                                                                        Domicilio = new Domicilio ()
                                                                        {
                                                                            DomicilioID = (EDom != null ? EDom.DomicilioID : 0),
                                                                            CP = (EDom != null ? EDom.CP : ""),
                                                                            Colonia = (EDom != null ? EDom.Colonia : ""),
                                                                            CPVal = new CP(){ CodPos= EDom.CP, Asenta= EDom.Colonia },
                                                                            TipoVialidad = new TipoVialidad (){
                                                                                                                    TipoVialidadID = ( ETV !=null ? ETV.TipoVialidadID : 0),
                                                                                                                    Nombre = (ETV != null && !String.IsNullOrEmpty(ETV.Nombre) ? ETV.Nombre : "")}
                                                                        }
                                            },
                                            TipoPersonaID = SOLI.TipoPersonaID,
                                            Domicilio = new Domicilio (){DomicilioID = SOLI.DomicilioID, CP = SOLI.CP,Calle = SOLI.Calle, Colonia = SOLI.Colonia,
                                                                        NumeroExterior = SOLI.NumeroExterior, TipoVialidad = new TipoVialidad (){ TipoVialidadID = SOLI.TipoPersonaID },
                                                                        CPVal = new CP(){ CodPos=SOLI.CP, Asenta = SOLI.Colonia },
                                            },
                                            Calle = SOLI.Calle,
                                            Colonia = SOLI.Colonia,
                                            NumeroExterior = SOLI.NumeroExterior,
                                            TipoVialidad = new TipoVialidad (){},


                                        },
                                    },

                                  Audiencia = new Audiencia() { },
                                  DiasTramite = (A != null && A.FechaAudManual != null ? A.FechaAudManual.Value.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString() : "0"),
                                  DiasTramiteAlDia = DateTime.Now.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString(),



                              };


            var LstSol = await solicitudes.ToListAsync();

            //List<Solicitud> LstSol2 = new List<Solicitud>();
            //var LstSol2 = await solicitudes2.ToListAsync();

            //var LstConcat =  LstSol.Concat(LstSol2);



            return LstSol;
        }



        [HttpGet]
        [Route("GetCatalogBySedeMesAnio/{SedeID}/{Mes}/{Anio}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetCatalogBySedeMesAnio(string SedeID, Int16 Mes, Int16 Anio)
        {
            var solicitudes = from S in _context.Solicitud
                              join SE in _context.Set<Sede>() on S.SedeCompetenciaID equals SE.SedeID
                              join SOLI in _context.Set<Solicitante>() on S.SolicitudID equals SOLI.SolicitudID
                              join TS in _context.Set<TipoSujeto>() on SOLI.TipoPersonaID equals TS.TipoSujetoID

                              join TC in _context.Set<TipoConflicto>() on S.TipoConflictoID equals TC.TipoConflictoID
                              join ES in _context.Set<EstatusSolicitud>() on S.EstatusSolicitudID equals ES.EstatusSolicitudID


                              join P in _context.Set<Persona>() on SOLI.SolicitanteID equals P.PersonaID into PersonaLeft
                              from Per in PersonaLeft.DefaultIfEmpty()
                              join PDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals PDomicilio.DomicilioID into PDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                              from PDom in PDomicilioLeft.DefaultIfEmpty()

                              join PD in _context.Set<PersonaDomicilio>() on new { Per.PersonaID, PDom.DomicilioID } equals new { PD.PersonaID, PD.DomicilioID } into PerDom
                              from PerD in PerDom.DefaultIfEmpty()

                              join TVialidad in _context.Set<TipoVialidad>() on PDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadLeft
                              from PTV in TVialidadLeft.DefaultIfEmpty()

                              join E in _context.Set<Empresa>() on SOLI.SolicitanteID equals E.EmpresaID into EmpresaLeft
                              from Emp in EmpresaLeft.DefaultIfEmpty()
                              join EDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals EDomicilio.DomicilioID into EDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                              from EDom in EDomicilioLeft.DefaultIfEmpty()

                              join ED in _context.Set<EmpresaDomicilio>() on new { Emp.EmpresaID, EDom.DomicilioID } equals new { ED.EmpresaID, ED.DomicilioID } into EmpDom
                              from EmpD in EmpDom.DefaultIfEmpty()


                              join TVialidad in _context.Set<TipoVialidad>() on EDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadEmpLeft
                              from ETV in TVialidadEmpLeft.DefaultIfEmpty()

                              join A in (from Aud in _context.Set<Audiencia>()
                                         where Aud.SedeID == Int16.Parse(SedeID) &&
                                               Aud.EstatusAudienciaID != (Int16)DBEstatusAudiencia.CANCELADA && Aud.Activo == 1
                                         group Aud by Aud.SolicitudID into g
                                         select new Audiencia() { SolicitudID = g.Key, FechaAudManual = g.Max(x => x.FechaAudManual) })

                                   on S.SolicitudID equals A.SolicitudID
                              //join A in (from Aud in _context.Set<Audiencia>()
                              //           where (Aud.SedeID == Int16.Parse(SedeID) || Aud.SedeID == null)
                              //           group Aud by Aud.SolicitudID into g
                              //           select new Audiencia() { SolicitudID = g.Key, FechaAudManual = g.Max(x => x.FechaAudManual) })

                              //      on S.SolicitudID equals A.SolicitudID into AudLeft
                              //from Aud in AudLeft.DefaultIfEmpty()

                              where S.SedeCompetenciaID == Int16.Parse(SedeID) && S.FechaHoraSolicitud.Value.Month == Mes &&
                                    S.FechaHoraSolicitud.Value.Year == Anio //&& SOLI.DomicilioID == PD.DomicilioID
                              orderby S.NumeroExpediente descending
                              select new Solicitud()
                              {
                                  SolicitudID = S.SolicitudID,
                                  NumeroExpediente = S.NumeroExpediente,
                                  NumeroIncompetencia = (S.NumeroIncompetencia != null ? S.NumeroIncompetencia : ""),
                                  FolioSolicitud = S.FolioSolicitud,
                                  FechaConflicto = S.FechaConflicto,
                                  ModoConflicto = S.ModoConflicto,
                                  LugarConflicto = S.LugarConflicto,
                                  FechaHoraSolicitud = S.FechaHoraSolicitud,
                                  Ocupacion = (!string.IsNullOrEmpty(S.Ocupacion) ? S.Ocupacion : ""),
                                  EsCompetenciaCentro = S.EsCompetenciaCentro,
                                  SePresentaronAmbos = S.SePresentaronAmbos,

                                  SolicitanteEntregaCitatorio = S.SolicitanteEntregaCitatorio,
                                  EsCasoExcepcion = S.EsCasoExcepcion,
                                  MotivoNoCompetencia = S.MotivoNoCompetencia,

                                  Activo = S.Activo,
                                  EstaActivo = S.Activo != null && S.Activo == 1 ? true : false,
                                  FechaCaptura = S.FechaCaptura,
                                  FechaModifico = S.FechaModifico,
                                  UsuarioCaptura = S.UsuarioCaptura,
                                  UsuarioModifico = S.UsuarioModifico,
                                  Pagado = S.Pagado,
                                  EstatusSolicitud = new EstatusSolicitud { EstatusSolicitudID = S.EstatusSolicitudID, Nombre = ES.Nombre },

                                  TipoConflicto = new TipoConflicto() { TipoConflictoID = Convert.ToInt16(S.TipoConflictoID), Nombre = TC.Nombre },
                                  Excepcion = new Excepcion { ExcepcionID = (Int16)S.ExcepcionID },

                                  SedeOrigenID = S.SedeOrigenID,
                                  SedeOrigen = new Sede() { SedeID = S.SedeOrigenID },
                                  SedeCompetencia = new Sede() { SedeID = S.SedeCompetenciaID, Nombre = SE.Nombre, Activo = SE.Activo },

                                  //--< Solicitud >
                                  Solicitantes = new List<Solicitante>()
                                    {
                                        new Solicitante()
                                        {
                                            SolicitanteID = Guid.Parse(SOLI != null ? SOLI.SolicitanteID.ToString(): "00000000-0000-0000-0000-000000000000"),
                                            Persona = new Personas()
                                            {
                                                PersonaID = Per != null ? Per.PersonaID : Guid.Parse ("00000000-0000-0000-0000-000000000000"),
                                                CURP = Per != null ? Per.CURP : "",
                                                Nombre = Per != null ? Per.Nombre : "",
                                                PrimerApellido = Per != null ? Per.PrimerApellido : "",
                                                SegundoApellido= Per != null ? Per.SegundoApellido : "",
                                                                        Domicilio = new Domicilio ()
                                                                        {
                                                                            DomicilioID = (PDom != null ? PDom.DomicilioID : 0),
                                                                            CP = (PDom != null ? PDom.CP : ""),
                                                                            Colonia = (PDom != null ? PDom.Colonia : ""),
                                                                            CPVal = new CP(){ CodPos= PDom.CP, Asenta= PDom.Colonia },
                                                                            TipoVialidad = new TipoVialidad (){
                                                                                                                    TipoVialidadID = ( PTV !=null ? PTV.TipoVialidadID : 0),
                                                                                                                    Nombre = (PTV != null && !String.IsNullOrEmpty(PTV.Nombre) ? PTV.Nombre : "")}
                                                                        }
                                            },
                                            Empresa = new Empresa()
                                            {
                                                EmpresaID = Emp != null ? Emp.EmpresaID : Guid.Parse ("00000000-0000-0000-0000-000000000000"),
                                                RFC = Emp != null ? Emp.RFC : "",
                                                NombreComercial = Emp != null ? Emp.NombreComercial : "",
                                                RazonSocial = Emp != null ? Emp.RazonSocial : "",

                                                                        Domicilio = new Domicilio ()
                                                                        {
                                                                            DomicilioID = (EDom != null ? EDom.DomicilioID : 0),
                                                                            CP = (EDom != null ? EDom.CP : ""),
                                                                            Colonia = (EDom != null ? EDom.Colonia : ""),
                                                                            CPVal = new CP(){ CodPos= EDom.CP, Asenta= EDom.Colonia },
                                                                            TipoVialidad = new TipoVialidad (){
                                                                                                                    TipoVialidadID = ( ETV !=null ? ETV.TipoVialidadID : 0),
                                                                                                                    Nombre = (ETV != null && !String.IsNullOrEmpty(ETV.Nombre) ? ETV.Nombre : "")}
                                                                        }
                                            },
                                            TipoPersonaID = SOLI.TipoPersonaID,
                                            Domicilio = new Domicilio (){DomicilioID = SOLI.DomicilioID, CP = SOLI.CP,Calle = SOLI.Calle, Colonia = SOLI.Colonia,
                                                                        NumeroExterior = SOLI.NumeroExterior, TipoVialidad = new TipoVialidad (){ TipoVialidadID = SOLI.TipoPersonaID },
                                                                        CPVal = new CP(){ CodPos=SOLI.CP, Asenta = SOLI.Colonia },
                                            },
                                            Calle = SOLI.Calle,
                                            Colonia = SOLI.Colonia,
                                            NumeroExterior = SOLI.NumeroExterior,
                                            TipoVialidad = new TipoVialidad (){},


                                        },
                                    },

                                  DiasTramite = (A != null && A.FechaAudManual != null ? A.FechaAudManual.Value.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString() : "0"),
                                  DiasTramiteAlDia = DateTime.Now.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString(),



                              };


            var LstSol = await solicitudes.ToListAsync();

            //List<Solicitud> LstSol2 = new List<Solicitud>();
            //var LstSol2 = await solicitudes2.ToListAsync();

            //var LstConcat =  LstSol.Concat(LstSol2);



            return LstSol;
        }

        [HttpGet]
        [Route("GetCatalogBySedeMesAnioSinAud/{SedeID}/{Mes}/{Anio}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetCatalogBySedeMesAnioSinAud(string SedeID, Int16 Mes, Int16 Anio)
        {
            var solicitudes = from S in _context.Solicitud
                              join SE in _context.Set<Sede>() on S.SedeCompetenciaID equals SE.SedeID
                              join SOLI in _context.Set<Solicitante>() on S.SolicitudID equals SOLI.SolicitudID
                              join TS in _context.Set<TipoSujeto>() on SOLI.TipoPersonaID equals TS.TipoSujetoID

                              join TC in _context.Set<TipoConflicto>() on S.TipoConflictoID equals TC.TipoConflictoID
                              join ES in _context.Set<EstatusSolicitud>() on S.EstatusSolicitudID equals ES.EstatusSolicitudID


                              join P in _context.Set<Persona>() on SOLI.SolicitanteID equals P.PersonaID into PersonaLeft
                              from Per in PersonaLeft.DefaultIfEmpty()
                              join PDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals PDomicilio.DomicilioID into PDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                              from PDom in PDomicilioLeft.DefaultIfEmpty()

                              join PD in _context.Set<PersonaDomicilio>() on new { Per.PersonaID, PDom.DomicilioID } equals new { PD.PersonaID, PD.DomicilioID } into PerDom
                              from PerD in PerDom.DefaultIfEmpty()

                              join TVialidad in _context.Set<TipoVialidad>() on PDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadLeft
                              from PTV in TVialidadLeft.DefaultIfEmpty()

                              join E in _context.Set<Empresa>() on SOLI.SolicitanteID equals E.EmpresaID into EmpresaLeft
                              from Emp in EmpresaLeft.DefaultIfEmpty()
                              join EDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals EDomicilio.DomicilioID into EDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                              from EDom in EDomicilioLeft.DefaultIfEmpty()

                              join ED in _context.Set<EmpresaDomicilio>() on new { Emp.EmpresaID, EDom.DomicilioID } equals new { ED.EmpresaID, ED.DomicilioID } into EmpDom
                              from EmpD in EmpDom.DefaultIfEmpty()


                              join TVialidad in _context.Set<TipoVialidad>() on EDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadEmpLeft
                              from ETV in TVialidadEmpLeft.DefaultIfEmpty()


                              where (S.EstatusSolicitudID == 1 || S.EstatusSolicitudID == 110) && S.SedeCompetenciaID == Int16.Parse(SedeID) && S.FechaHoraSolicitud.Value.Month == Mes &&
                                    S.FechaHoraSolicitud.Value.Year == Anio  //&& SOLI.DomicilioID == PD.DomicilioID
                              orderby S.NumeroExpediente descending
                              select new Solicitud()
                              {
                                  SolicitudID = S.SolicitudID,
                                  NumeroExpediente = S.NumeroExpediente,
                                  NumeroIncompetencia = (S.NumeroIncompetencia != null ? S.NumeroIncompetencia : ""),
                                  FolioSolicitud = S.FolioSolicitud,
                                  FechaConflicto = S.FechaConflicto,
                                  ModoConflicto = S.ModoConflicto,
                                  LugarConflicto = S.LugarConflicto,
                                  FechaHoraSolicitud = S.FechaHoraSolicitud,
                                  Ocupacion = (!string.IsNullOrEmpty(S.Ocupacion) ? S.Ocupacion : ""),
                                  EsCompetenciaCentro = S.EsCompetenciaCentro,
                                  SePresentaronAmbos = S.SePresentaronAmbos,

                                  SolicitanteEntregaCitatorio = S.SolicitanteEntregaCitatorio,
                                  EsCasoExcepcion = S.EsCasoExcepcion,
                                  MotivoNoCompetencia = S.MotivoNoCompetencia,

                                  Activo = S.Activo,
                                  EstaActivo = S.Activo != null && S.Activo == 1 ? true : false,
                                  FechaCaptura = S.FechaCaptura,
                                  FechaModifico = S.FechaModifico,
                                  UsuarioCaptura = S.UsuarioCaptura,
                                  UsuarioModifico = S.UsuarioModifico,
                                  Pagado = S.Pagado,
                                  EstatusSolicitud = new EstatusSolicitud { EstatusSolicitudID = S.EstatusSolicitudID, Nombre = ES.Nombre },

                                  TipoConflicto = new TipoConflicto() { TipoConflictoID = Convert.ToInt16(S.TipoConflictoID), Nombre = TC.Nombre },
                                  Excepcion = new Excepcion { ExcepcionID = (Int16)S.ExcepcionID },

                                  SedeOrigenID = S.SedeOrigenID,
                                  SedeOrigen = new Sede() { SedeID = S.SedeOrigenID },
                                  SedeCompetencia = new Sede() { SedeID = S.SedeCompetenciaID, Nombre = SE.Nombre, Activo = SE.Activo },

                                  //--< Solicitud >
                                  Solicitantes = new List<Solicitante>()
                                  {
                                      new Solicitante()
                                      {
                                          SolicitanteID = Guid.Parse(SOLI != null ? SOLI.SolicitanteID.ToString() : "00000000-0000-0000-0000-000000000000"),
                                          Persona = new Personas()
                                          {
                                              PersonaID = Per != null ? Per.PersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                              CURP = Per != null ? Per.CURP : "",
                                              Nombre = Per != null ? Per.Nombre : "",
                                              PrimerApellido = Per != null ? Per.PrimerApellido : "",
                                              SegundoApellido = Per != null ? Per.SegundoApellido : "",
                                              Domicilio = new Domicilio()
                                              {
                                                  DomicilioID = (PDom != null ? PDom.DomicilioID : 0),
                                                  CP = (PDom != null ? PDom.CP : ""),
                                                  Colonia = (PDom != null ? PDom.Colonia : ""),
                                                  CPVal = new CP() { CodPos = PDom.CP, Asenta = PDom.Colonia },
                                                  TipoVialidad = new TipoVialidad() {
                                                      TipoVialidadID = (PTV != null ? PTV.TipoVialidadID : 0),
                                                      Nombre = (PTV != null && !String.IsNullOrEmpty(PTV.Nombre) ? PTV.Nombre : "") }
                                              }
                                          },
                                          Empresa = new Empresa()
                                          {
                                              EmpresaID = Emp != null ? Emp.EmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                              RFC = Emp != null ? Emp.RFC : "",
                                              NombreComercial = Emp != null ? Emp.NombreComercial : "",
                                              RazonSocial = Emp != null ? Emp.RazonSocial : "",

                                              Domicilio = new Domicilio()
                                              {
                                                  DomicilioID = (EDom != null ? EDom.DomicilioID : 0),
                                                  CP = (EDom != null ? EDom.CP : ""),
                                                  Colonia = (EDom != null ? EDom.Colonia : ""),
                                                  CPVal = new CP() { CodPos = EDom.CP, Asenta = EDom.Colonia },
                                                  TipoVialidad = new TipoVialidad() {
                                                      TipoVialidadID = (ETV != null ? ETV.TipoVialidadID : 0),
                                                      Nombre = (ETV != null && !String.IsNullOrEmpty(ETV.Nombre) ? ETV.Nombre : "") }
                                              }
                                          },
                                          TipoPersonaID = SOLI.TipoPersonaID,
                                          Domicilio = new Domicilio() { DomicilioID = SOLI.DomicilioID, CP = SOLI.CP, Calle = SOLI.Calle, Colonia = SOLI.Colonia,
                                              NumeroExterior = SOLI.NumeroExterior, TipoVialidad = new TipoVialidad() { TipoVialidadID = SOLI.TipoPersonaID },
                                              CPVal = new CP() { CodPos = SOLI.CP, Asenta = SOLI.Colonia },
                                          },
                                          Calle = SOLI.Calle,
                                          Colonia = SOLI.Colonia,
                                          NumeroExterior = SOLI.NumeroExterior,
                                          TipoVialidad = new TipoVialidad() { },


                                      },
                                  },

                                  DiasTramite = "0",
                                  DiasTramiteAlDia = DateTime.Now.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString(),



                              };


            var LstSol = await solicitudes.ToListAsync();

            //List<Solicitud> LstSol2 = new List<Solicitud>();
            //var LstSol2 = await solicitudes2.ToListAsync();

            //var LstConcat =  LstSol.Concat(LstSol2);



            return LstSol;
        }


        [HttpGet]
        [Route("GetCatalogByExpediente/{SedeID}/{NumExpediente}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetCatalogByExpediente(string SedeID, string NumExpediente)
        {
            try
            {
                NumExpediente = NumExpediente.Replace("_", "/");
                var solicitudes = from S in _context.Solicitud
                                  join SolVal in _context.Set<SolicitudValidada>().Where(sv => sv.Activo == 1) on S.SolicitudID equals SolVal.SolicitudID into SolValLeft
                                  from SV in SolValLeft.DefaultIfEmpty()
                                                                
                                  join SE in _context.Set<Sede>() on S.SedeCompetenciaID equals SE.SedeID
                                  join SOLI in _context.Set<Solicitante>() on S.SolicitudID equals SOLI.SolicitudID
                                  join TS in _context.Set<TipoSujeto>() on SOLI.TipoPersonaID equals TS.TipoSujetoID

                                  join TC in _context.Set<TipoConflicto>() on S.TipoConflictoID equals TC.TipoConflictoID
                                  join ES in _context.Set<EstatusSolicitud>() on S.EstatusSolicitudID equals ES.EstatusSolicitudID
                                  //join EX in _context.Set<Excepcion>() on S.ExcepcionID equals EX.ExcepcionID 

                                  join P in _context.Set<Persona>() on SOLI.SolicitanteID equals P.PersonaID into PersonaLeft
                                  from Per in PersonaLeft.DefaultIfEmpty()
                                  join PDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals PDomicilio.DomicilioID into PDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                                  from PDom in PDomicilioLeft.DefaultIfEmpty()

                                  join PD in _context.Set<PersonaDomicilio>() on new { Per.PersonaID, PDom.DomicilioID } equals new { PD.PersonaID, PD.DomicilioID } into PerDom
                                  from PerD in PerDom.DefaultIfEmpty()

                                  join TVialidad in _context.Set<TipoVialidad>() on PDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadLeft
                                  from PTV in TVialidadLeft.DefaultIfEmpty()

                                  join E in _context.Set<Empresa>() on SOLI.SolicitanteID equals E.EmpresaID into EmpresaLeft
                                  from Emp in EmpresaLeft.DefaultIfEmpty()
                                  join EDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals EDomicilio.DomicilioID into EDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                                  from EDom in EDomicilioLeft.DefaultIfEmpty()

                                  join ED in _context.Set<EmpresaDomicilio>() on new { Emp.EmpresaID, EDom.DomicilioID } equals new { ED.EmpresaID, ED.DomicilioID } into EmpDom
                                  from EmpD in EmpDom.DefaultIfEmpty()


                                  join TVialidad in _context.Set<TipoVialidad>() on EDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadEmpLeft
                                  from ETV in TVialidadEmpLeft.DefaultIfEmpty()

                                  join A in (from Aud in _context.Set<Audiencia>()
                                             where (Aud.SedeID == Int16.Parse(SedeID)) &&
                                               Aud.EstatusAudienciaID != (Int16)DBEstatusAudiencia.CANCELADA && Aud.Activo == 1
                                             group Aud by Aud.SolicitudID into g
                                             select new Audiencia() { SolicitudID = g.Key, FechaAudManual = g.Max(x => x.FechaAudManual) })


                                      on S.SolicitudID equals A.SolicitudID into AudSol
                                  from AudS in AudSol.DefaultIfEmpty()


                                  where S.SedeCompetenciaID == Int16.Parse(SedeID) && (S.NumeroExpediente.Contains(NumExpediente) || S.NumeroIncompetencia.Contains(NumExpediente))
                                  orderby S.NumeroExpediente descending
                                  select new Solicitud()
                                  {
                                      SolicitudID = S.SolicitudID,
                                      NumeroExpediente = S.NumeroExpediente,
                                      NumeroIncompetencia = S.NumeroIncompetencia,
                                      FolioSolicitud = S.FolioSolicitud,
                                      FechaConflicto = S.FechaConflicto,
                                      ModoConflicto = S.ModoConflicto,
                                      LugarConflicto = S.LugarConflicto,
                                      FechaHoraSolicitud = S.FechaHoraSolicitud,
                                      Ocupacion = (!string.IsNullOrEmpty(S.Ocupacion) ? S.Ocupacion : ""),
                                      EsCompetenciaCentro = S.EsCompetenciaCentro,
                                      SePresentaronAmbos = S.SePresentaronAmbos,

                                      SolicitanteEntregaCitatorio = S.SolicitanteEntregaCitatorio,
                                      EsCasoExcepcion = S.EsCasoExcepcion,
                                      MotivoNoCompetencia = S.MotivoNoCompetencia,

                                      Activo = S.Activo,
                                      EstaActivo = S.Activo != null && S.Activo == 1 ? true : false,
                                      FechaCaptura = S.FechaCaptura,
                                      FechaModifico = S.FechaModifico,
                                      UsuarioCaptura = S.UsuarioCaptura,
                                      UsuarioModifico = S.UsuarioModifico,
                                      Pagado = S.Pagado,       

                                      EstatusSolicitud = !string.IsNullOrWhiteSpace(ES.Nombre)
                                        ? new EstatusSolicitud { EstatusSolicitudID = S.EstatusSolicitudID, Nombre = ES.Nombre }
                                        : null,
                                         TipoConflicto = !string.IsNullOrWhiteSpace(TC.Nombre)
                                        ? new TipoConflicto { TipoConflictoID = Convert.ToInt16(S.TipoConflictoID), Nombre = TC.Nombre }
                                        : null,
                                        Excepcion = S.ExcepcionID.HasValue
                                        ? new Excepcion { ExcepcionID = (Int16)S.ExcepcionID }
                                        : null,
                                         SedeOrigenID = S.SedeOrigenID,
                                         SedeOrigen = S.SedeOrigenID > 0
                                        ? new Sede() { SedeID = S.SedeOrigenID }
                                        : null,
                                        SedeCompetencia = !string.IsNullOrWhiteSpace(SE.Nombre)
                                        ? new Sede() { SedeID = S.SedeCompetenciaID, Nombre = SE.Nombre, Activo = SE.Activo }
                                        : null,



                                      SolicitudValidada = SV != null
                                    ? new SolicitudValidada() { SolicitudValidadaID = SV.SolicitudValidadaID }
                                    : null,


                                      ////--< Solicitud >
                                      Solicitantes = new List<Solicitante>()
                                      {
                                          new Solicitante()
                                          {
                                              SolicitanteID = Guid.Parse(SOLI != null ? SOLI.SolicitanteID.ToString() : "00000000-0000-0000-0000-000000000000"),
                                              Persona = new Personas()
                                              {
                                                  PersonaID = Per != null ? Per.PersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                                  CURP = Per != null ? Per.CURP : "",
                                                  Nombre = Per != null ? Per.Nombre : "",
                                                  PrimerApellido = Per != null ? Per.PrimerApellido : "",
                                                  SegundoApellido = Per != null ? Per.SegundoApellido : "",
                                                  Domicilio = PDom != null
                                                        ? new Domicilio()
                                                        {
                                                            DomicilioID = PDom.DomicilioID,
                                                            CP = !string.IsNullOrWhiteSpace(PDom.CP) ? PDom.CP : "",
                                                            Colonia = !string.IsNullOrWhiteSpace(PDom.Colonia) ? PDom.Colonia : "",
                                                            CPVal = new CP()
                                                            {
                                                                CodPos = !string.IsNullOrWhiteSpace(PDom.CP) ? PDom.CP : "",
                                                                Asenta = !string.IsNullOrWhiteSpace(PDom.Colonia) ? PDom.Colonia : ""
                                                            },
                                                            TipoVialidad = PTV != null
                                                                ? new TipoVialidad()
                                                                {
                                                                    TipoVialidadID = PTV.TipoVialidadID,
                                                                    Nombre = !string.IsNullOrWhiteSpace(PTV.Nombre) ? PTV.Nombre : ""
                                                                }
                                                                : null
                                                        }
                                                        : null,
                                                    },
                                              Empresa = new Empresa()
                                              {
                                                  EmpresaID = Emp != null ? Emp.EmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                                  RFC = Emp != null ? Emp.RFC : "",
                                                  NombreComercial = Emp != null ? Emp.NombreComercial : "",
                                                  RazonSocial = Emp != null ? Emp.RazonSocial : "",

                                                  Domicilio = (EDom != null || ETV != null)
                                                ? new Domicilio()
                                                {
                                                    DomicilioID = EDom != null ? EDom.DomicilioID : 0,
                                                    CP = EDom != null ? EDom.CP : "",
                                                    Colonia = EDom != null ? EDom.Colonia : "",
                                                    CPVal = EDom != null ? new CP { CodPos = EDom.CP, Asenta = EDom.Colonia } : null,
                                                    TipoVialidad = ETV != null
                                                        ? new TipoVialidad
                                                        {
                                                            TipoVialidadID = ETV.TipoVialidadID,
                                                            Nombre = !string.IsNullOrEmpty(ETV.Nombre) ? ETV.Nombre : ""
                                                        }
                                                        : null
                                                }
                                                : null,





                                              },
                                              TipoPersonaID = SOLI.TipoPersonaID,

                                                   Domicilio = SOLI != null && SOLI.DomicilioID > 0
                                                    ? new Domicilio()
                                                {
                                                    DomicilioID = SOLI.DomicilioID,
                                                    CP = !string.IsNullOrWhiteSpace(SOLI.CP) ? SOLI.CP : "",
                                                    Calle = !string.IsNullOrWhiteSpace(SOLI.Calle) ? SOLI.Calle : "",
                                                    Colonia = !string.IsNullOrWhiteSpace(SOLI.Colonia) ? SOLI.Colonia : "",
                                                    NumeroExterior = !string.IsNullOrWhiteSpace(SOLI.NumeroExterior) ? SOLI.NumeroExterior : "",
                                                    TipoVialidad = new TipoVialidad()
                                                    {
                                                        TipoVialidadID = SOLI.TipoPersonaID > 0 ? SOLI.TipoPersonaID : 0
                                                    },
                                                    CPVal = new CP()
                                                    {
                                                        CodPos = !string.IsNullOrWhiteSpace(SOLI.CP) ? SOLI.CP : "",
                                                        Asenta = !string.IsNullOrWhiteSpace(SOLI.Colonia) ? SOLI.Colonia : ""
                                                    }
                                                }
                                                : null,
                                              Calle = SOLI.Calle,
                                              Colonia = SOLI.Colonia,
                                              NumeroExterior = SOLI.NumeroExterior,
                                              TipoVialidad = new TipoVialidad() { },


                                          },
                                      },
                                      DiasTramite = (AudS != null && AudS.FechaAudManual.HasValue && S.FechaHoraSolicitud.HasValue
               ? EF.Functions.DateDiffDay(S.FechaHoraSolicitud.Value, AudS.FechaAudManual.Value).ToString()
               : "0"),



                                      //DiasTramite = (AudS != null && AudS.FechaAudManual != null && AudS.FechaAudManual.Value.Date > DateTime.MinValue ? AudS.FechaAudManual.Value.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString() : "0"),
                                      //DiasTramiteAlDia = DateTime.Now.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString(),
                                      DiasTramiteAlDia = (S.FechaHoraSolicitud.HasValue
               ? DateTime.Now.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString()
               : "0"),



                                  };

                int con = 0;
                try
                {
                    foreach (Solicitud s in solicitudes)
                    {
                        con += 1;
                    }
                }
                catch (Exception ex)
                {

                };

                if (con == 0)
                {
                    //consultar expediente sin audiencia, 
                    var solicitudes2 = from S in _context.Solicitud
                                       join SE in _context.Set<Sede>() on S.SedeCompetenciaID equals SE.SedeID
                                       join SOLI in _context.Set<Solicitante>() on S.SolicitudID equals SOLI.SolicitudID
                                       join TS in _context.Set<TipoSujeto>() on SOLI.TipoPersonaID equals TS.TipoSujetoID

                                       join TC in _context.Set<TipoConflicto>() on S.TipoConflictoID equals TC.TipoConflictoID
                                       join ES in _context.Set<EstatusSolicitud>() on S.EstatusSolicitudID equals ES.EstatusSolicitudID
                                       //join EX in _context.Set<Excepcion>() on S.ExcepcionID equals EX.ExcepcionID 

                                       join P in _context.Set<Persona>() on SOLI.SolicitanteID equals P.PersonaID into PersonaLeft
                                       from Per in PersonaLeft.DefaultIfEmpty()
                                       join PDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals PDomicilio.DomicilioID into PDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                                       from PDom in PDomicilioLeft.DefaultIfEmpty()

                                       join PD in _context.Set<PersonaDomicilio>() on new { Per.PersonaID, PDom.DomicilioID } equals new { PD.PersonaID, PD.DomicilioID } into PerDom
                                       from PerD in PerDom.DefaultIfEmpty()

                                       join TVialidad in _context.Set<TipoVialidad>() on PDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadLeft
                                       from PTV in TVialidadLeft.DefaultIfEmpty()

                                       join E in _context.Set<Empresa>() on SOLI.SolicitanteID equals E.EmpresaID into EmpresaLeft
                                       from Emp in EmpresaLeft.DefaultIfEmpty()
                                       join EDomicilio in _context.Set<Domicilio>() on SOLI.DomicilioID equals EDomicilio.DomicilioID into EDomicilioLeft  //on PerD.DomicilioID equals PDomicilio.DomicilioID
                                       from EDom in EDomicilioLeft.DefaultIfEmpty()

                                       join ED in _context.Set<EmpresaDomicilio>() on new { Emp.EmpresaID, EDom.DomicilioID } equals new { ED.EmpresaID, ED.DomicilioID } into EmpDom
                                       from EmpD in EmpDom.DefaultIfEmpty()


                                       join TVialidad in _context.Set<TipoVialidad>() on EDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadEmpLeft
                                       from ETV in TVialidadEmpLeft.DefaultIfEmpty()


                                       where S.SedeCompetenciaID == Int16.Parse(SedeID) && (S.NumeroExpediente.Contains(NumExpediente) || S.NumeroIncompetencia.Contains(NumExpediente))
                                       orderby S.NumeroExpediente descending
                                       select new Solicitud()
                                       {
                                           SolicitudID = S.SolicitudID,
                                           NumeroExpediente = S.NumeroExpediente,
                                           FolioSolicitud = S.FolioSolicitud,
                                           FechaConflicto = S.FechaConflicto,
                                           ModoConflicto = S.ModoConflicto,
                                           LugarConflicto = S.LugarConflicto,
                                           FechaHoraSolicitud = S.FechaHoraSolicitud,
                                           Ocupacion = (!string.IsNullOrEmpty(S.Ocupacion) ? S.Ocupacion : ""),
                                           EsCompetenciaCentro = S.EsCompetenciaCentro,
                                           SePresentaronAmbos = S.SePresentaronAmbos,

                                           SolicitanteEntregaCitatorio = S.SolicitanteEntregaCitatorio,
                                           EsCasoExcepcion = S.EsCasoExcepcion,
                                           MotivoNoCompetencia = S.MotivoNoCompetencia,

                                           Activo = S.Activo,
                                           EstaActivo = S.Activo != null && S.Activo == 1 ? true : false,
                                           FechaCaptura = S.FechaCaptura,
                                           FechaModifico = S.FechaModifico,
                                           UsuarioCaptura = S.UsuarioCaptura,
                                           UsuarioModifico = S.UsuarioModifico,

                                           EstatusSolicitud = new EstatusSolicitud { EstatusSolicitudID = S.EstatusSolicitudID, Nombre = ES.Nombre },

                                           TipoConflicto = new TipoConflicto() { TipoConflictoID = Convert.ToInt16(S.TipoConflictoID), Nombre = TC.Nombre },
                                           Excepcion = new Excepcion { ExcepcionID = (Int16)S.ExcepcionID },

                                           SedeOrigenID = S.SedeOrigenID,
                                           SedeOrigen = new Sede() { SedeID = S.SedeOrigenID },
                                           SedeCompetencia = new Sede() { SedeID = S.SedeCompetenciaID, Nombre = SE.Nombre, Activo = SE.Activo },

                                           //--< Solicitud >
                                           Solicitantes = new List<Solicitante>()
                                      {
                                          new Solicitante()
                                          {
                                              SolicitanteID = Guid.Parse(SOLI != null ? SOLI.SolicitanteID.ToString() : "00000000-0000-0000-0000-000000000000"),
                                              Persona = new Personas()
                                              {
                                                  PersonaID = Per != null ? Per.PersonaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                                  CURP = Per != null ? Per.CURP : "",
                                                  Nombre = Per != null ? Per.Nombre : "",
                                                  PrimerApellido = Per != null ? Per.PrimerApellido : "",
                                                  SegundoApellido = Per != null ? Per.SegundoApellido : "",
                                                  Domicilio = new Domicilio()
                                                  {
                                                      DomicilioID = (PDom != null ? PDom.DomicilioID : 0),
                                                      CP = (PDom != null ? PDom.CP : ""),
                                                      Colonia = (PDom != null ? PDom.Colonia : ""),
                                                      CPVal = new CP() { CodPos = PDom.CP, Asenta = PDom.Colonia },
                                                      TipoVialidad = new TipoVialidad() {
                                                          TipoVialidadID = (PTV != null ? PTV.TipoVialidadID : 0),
                                                          Nombre = (PTV != null && !String.IsNullOrEmpty(PTV.Nombre) ? PTV.Nombre : "") }
                                                  }
                                              },
                                              Empresa = new Empresa()
                                              {
                                                  EmpresaID = Emp != null ? Emp.EmpresaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                                  RFC = Emp != null ? Emp.RFC : "",
                                                  NombreComercial = Emp != null ? Emp.NombreComercial : "",
                                                  RazonSocial = Emp != null ? Emp.RazonSocial : "",

                                                  Domicilio = new Domicilio()
                                                  {
                                                      DomicilioID = (EDom != null ? EDom.DomicilioID : 0),
                                                      CP = (EDom != null ? EDom.CP : ""),
                                                      Colonia = (EDom != null ? EDom.Colonia : ""),
                                                      CPVal = new CP() { CodPos = EDom.CP, Asenta = EDom.Colonia },
                                                      TipoVialidad = new TipoVialidad() {
                                                          TipoVialidadID = (ETV != null ? ETV.TipoVialidadID : 0),
                                                          Nombre = (ETV != null && !String.IsNullOrEmpty(ETV.Nombre) ? ETV.Nombre : "") }
                                                  }
                                              },
                                              TipoPersonaID = SOLI.TipoPersonaID,
                                              Domicilio = new Domicilio() { DomicilioID = SOLI.DomicilioID, CP = SOLI.CP, Calle = SOLI.Calle, Colonia = SOLI.Colonia,
                                                  NumeroExterior = SOLI.NumeroExterior, TipoVialidad = new TipoVialidad() { TipoVialidadID = SOLI.TipoPersonaID },
                                                  CPVal = new CP() { CodPos = SOLI.CP, Asenta = SOLI.Colonia },
                                              },
                                              Calle = SOLI.Calle,
                                              Colonia = SOLI.Colonia,
                                              NumeroExterior = SOLI.NumeroExterior,
                                              TipoVialidad = new TipoVialidad() { },


                                          },
                                      },

                                           DiasTramite = "0", // (AudS != null && AudS.FechaAudManual != null && AudS.FechaAudManual.Value.Date > DateTime.MinValue ? AudS.FechaAudManual.Value.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString() : "0"),
                                           DiasTramiteAlDia = "0", // DateTime.Now.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString(),



                                       };


                    return await solicitudes2.ToListAsync();
                }
                else
                {
                    return await solicitudes.ToListAsync();  //   var LstSol =
                }


                //if (con == 0)
                //{
                //    return await solicitudes.ToListAsync();  //   var LstSol =
                //}              



                //return LstSol;

            }
            catch (Exception ex)
            {
                return null;
            }

        }



        [HttpGet]
        [Route("GetCatalogByExpediente2/{SedeID}/{NumExpediente}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetCatalogByExpediente2(string SedeID, string NumExpediente)
        {
            try
            {
                NumExpediente = NumExpediente.Replace("_", "/");
                var solicitudes = from S in _context.Solicitud
                                  join SE in _context.Set<Sede>() on S.SedeCompetenciaID equals SE.SedeID
                                  join SOLI in _context.Set<Solicitante>() on S.SolicitudID equals SOLI.SolicitudID
                                  join TS in _context.Set<TipoSujeto>() on SOLI.TipoPersonaID equals TS.TipoSujetoID

                                  join TC in _context.Set<TipoConflicto>() on S.TipoConflictoID equals TC.TipoConflictoID
                                  join ES in _context.Set<EstatusSolicitud>() on S.EstatusSolicitudID equals ES.EstatusSolicitudID

                                  join P in _context.Set<Persona>() on SOLI.SolicitanteID equals P.PersonaID into PersonaLeft
                                  from Per in PersonaLeft.DefaultIfEmpty()
                                  join PD in _context.Set<PersonaDomicilio>() on Per.PersonaID equals PD.PersonaID into PerDom
                                  from PerD in PerDom.DefaultIfEmpty()
                                  join PDomicilio in _context.Set<Domicilio>() on PerD.DomicilioID equals PDomicilio.DomicilioID into PDomicilioLeft
                                  from PDom in PDomicilioLeft.DefaultIfEmpty()

                                  join TVialidad in _context.Set<TipoVialidad>() on PDom.TipoVialidadID equals TVialidad.TipoVialidadID into TVialidadLeft
                                  from PTV in TVialidadLeft.DefaultIfEmpty()
                                  join A in (from Aud in _context.Set<Audiencia>()
                                             where (Aud.SedeID == Int16.Parse(SedeID)) &&
                                               Aud.EstatusAudienciaID != (Int16)DBEstatusAudiencia.CANCELADA && Aud.Activo == 1
                                             group Aud by Aud.SolicitudID into g
                                             select new Audiencia() { SolicitudID = g.Key, FechaAudManual = g.Max(x => x.FechaAudManual) })

                                       //(from Sol in _context.Set<Solicitud>()
                                       //           join Aud in _context.Set<Audiencia>() on Sol.SolicitudID equals Aud.SolicitudID into AudLeft
                                       //           from Audi in AudLeft.DefaultIfEmpty()
                                       //           where (Sol.SedeCompetenciaID == Int16.Parse(SedeID)) && Sol.NumeroExpediente.Contains(NumExpediente)
                                       //           group Audi by Audi.SolicitudID into g
                                       //           select new Audiencia() { SolicitudID = (g != null ? g.Key : Guid.Parse("00000000-0000-0000-0000-000000000000")), FechaAudManual = g.Max(x => (x != null && x.FechaAudManual != null ? x.FechaAudManual : DateTime.Now)) })

                                       on S.SolicitudID equals A.SolicitudID into AudSol
                                  from AudS in AudSol.DefaultIfEmpty()

                                      //where (Per.PersonaID == PerD.PersonaID || Per == null) && SOLI.DomicilioID == PerD.DomicilioID
                                  where S.SedeCompetenciaID == Int16.Parse(SedeID) && (S.NumeroExpediente.Contains(NumExpediente) || S.NumeroIncompetencia.Contains(NumExpediente))
                                  orderby S.NumeroExpediente descending
                                  select new Solicitud()
                                  {
                                      SolicitudID = S.SolicitudID,
                                      NumeroExpediente = S.NumeroExpediente,
                                      NumeroIncompetencia = S.NumeroIncompetencia,
                                      FolioSolicitud = S.FolioSolicitud,
                                      FechaConflicto = S.FechaConflicto,
                                      ModoConflicto = S.ModoConflicto,
                                      LugarConflicto = S.LugarConflicto,
                                      FechaHoraSolicitud = S.FechaHoraSolicitud,
                                      Ocupacion = (!string.IsNullOrEmpty(S.Ocupacion) ? S.Ocupacion : ""),
                                      EsCompetenciaCentro = S.EsCompetenciaCentro,
                                      SePresentaronAmbos = S.SePresentaronAmbos,

                                      SolicitanteEntregaCitatorio = S.SolicitanteEntregaCitatorio,
                                      EsCasoExcepcion = S.EsCasoExcepcion,
                                      MotivoNoCompetencia = S.MotivoNoCompetencia,

                                      Activo = S.Activo,
                                      EstaActivo = S.Activo != null && S.Activo == 1 ? true : false,
                                      FechaCaptura = S.FechaCaptura,
                                      FechaModifico = S.FechaModifico,
                                      UsuarioCaptura = S.UsuarioCaptura,
                                      UsuarioModifico = S.UsuarioModifico,

                                      EstatusSolicitud = new EstatusSolicitud { EstatusSolicitudID = S.EstatusSolicitudID, Nombre = ES.Nombre },

                                      TipoConflicto = new TipoConflicto() { TipoConflictoID = Convert.ToInt16(S.TipoConflictoID), Nombre = TC.Nombre },
                                      Excepcion = new Excepcion { ExcepcionID = (Int16)S.ExcepcionID },

                                      SedeOrigenID = S.SedeOrigenID,
                                      SedeOrigen = new Sede() { SedeID = S.SedeOrigenID },
                                      SedeCompetencia = new Sede() { SedeID = S.SedeCompetenciaID, Nombre = SE.Nombre, Activo = SE.Activo },

                                      //--< Solicitud >
                                      Solicitantes = new List<Solicitante>()
                                      {
                                        new Solicitante()
                                        {
                                            SolicitanteID = Guid.Parse(SOLI != null ? SOLI.SolicitanteID.ToString(): "00000000-0000-0000-0000-000000000000"),
                                            Persona = new Personas()
                                            {
                                                PersonaID =Per.PersonaID, CURP = Per.CURP, Nombre = Per.Nombre, PrimerApellido = Per.PrimerApellido,
                                                                        SegundoApellido= Per.SegundoApellido,
                                                                        Domicilio = new Domicilio ()
                                                                        {
                                                                            DomicilioID = PDom.DomicilioID, CP = PDom.CP, Colonia = PDom.Colonia,
                                                                                CPVal = new CP(){ CodPos= PDom.CP, Asenta= PDom.Colonia },
                                                                                TipoVialidad = new TipoVialidad (){
                                                                                                                    TipoVialidadID = PTV !=null ? PTV.TipoVialidadID : 0,
                                                                                                                    Nombre = PTV != null && !String.IsNullOrEmpty(PTV.Nombre) ? PTV.Nombre : ""}
                                                                        }
                                            },
                                            TipoPersonaID = SOLI.TipoPersonaID,
                                            Domicilio = new Domicilio (){DomicilioID = SOLI.DomicilioID, CP = SOLI.CP,Calle = SOLI.Calle, Colonia = SOLI.Colonia,
                                                                        NumeroExterior = SOLI.NumeroExterior, TipoVialidad = new TipoVialidad (){ TipoVialidadID = SOLI.TipoPersonaID },
                                                                        CPVal = new CP(){ CodPos=SOLI.CP, Asenta = SOLI.Colonia },
                                            },
                                            Calle = SOLI.Calle,
                                            Colonia = SOLI.Colonia,
                                            NumeroExterior = SOLI.NumeroExterior,
                                            TipoVialidad = new TipoVialidad (){},


                                        },
                                    },

                                      DiasTramite = (AudS != null && AudS.FechaAudManual != null && AudS.FechaAudManual.Value.Date > DateTime.MinValue ? AudS.FechaAudManual.Value.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString() : "0"),
                                      DiasTramiteAlDia = DateTime.Now.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString(),



                                  };

                var LstSol = await solicitudes.ToListAsync();


                return LstSol;
            }
            catch (Exception ex)
            {
                return null;
            }

        }


        [HttpGet]
        [Route("GetSolPendientes/{SedeID}/{FechaInicio}/{FechaFin}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetSolPendientes(Int16 SedeID, DateTime FechaInicio, DateTime FechaFin)
        {
            //return await _context.Conciliador.FromSqlRaw("EXECUTE [dbo].[uspConciliador] {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", (Int16)DBAction.BUSCAR, null,null,null,null, sedeId,null,null,null,null,activo).ToListAsync();

            List<Solicitud> LstSol = new List<Solicitud>();

            //Numero de soliciudes recibidas y con audiencia que no han sido resueltas
            //union
            //Solicitudes recibidas en ese rango de fechas y que se resolvieron después de la fecha fin de búsqueda
            var solicitudes = (from S in _context.Solicitud
                               where S.SedeCompetenciaID == SedeID && S.Activo == 1 && S.EsCompetenciaCentro == 1 &&
                                     S.EstatusSolicitudID <= 2 && S.EstatusSolicitudID != 8 &&
                                     S.FechaHoraSolicitud.Value.Date >= FechaInicio.Date && S.FechaHoraSolicitud.Value.Date <= FechaFin.Date &&
                                     S.NumeroExpediente != String.Empty

                               select new Solicitud()
                               {
                                   NumeroExpediente = S.NumeroExpediente,
                                   SolicitudID = S.SolicitudID,


                               }).Union(from S2 in _context.Solicitud
                                        join A in _context.Set<Audiencia>() on S2.SolicitudID equals A.SolicitudID
                                        where S2.SedeCompetenciaID == SedeID && S2.Activo == 1 && S2.EsCompetenciaCentro == 1 &&
                                              S2.EstatusSolicitudID > 2 && S2.EstatusSolicitudID != 8 &&
                                              S2.FechaHoraSolicitud.Value.Date >= FechaInicio.Date && S2.FechaHoraSolicitud.Value.Date <= FechaFin.Date &&
                                              S2.NumeroExpediente != String.Empty && A.EstatusAudienciaID > 2 && A.EstatusAudienciaID != 6 &&
                                              A.FechaAudManual.Value.Date > FechaFin.Date
                                        orderby S2.NumeroExpediente
                                        select new Solicitud()
                                        {
                                            NumeroExpediente = S2.NumeroExpediente,
                                            SolicitudID = S2.SolicitudID,
                                            //FechaHoraSolicitud = S2.FechaHoraSolicitud,
                                            //UsuarioCaptura = S2.UsuarioCaptura,
                                            //FechaCaptura = S2.FechaCaptura,
                                            //UsuarioModifico = S2.UsuarioModifico,
                                            //FechaModifico = S2.FechaModifico,
                                            //Activo = S2.Activo,

                                        });


            //FROM SOLICITUD S WITH(NOLOCK) INNER JOIN AUDIENCIA A WITH(NOLOCK) ON S.SOLICITUDID = A.SOLICITUDID
            //WHERE S.ESCOMPETENCIACENTRO = 1 AND S.ACTIVO = 1 AND ESTATUSSOLICITUDID> 2 AND EstatusSolicitudID<> 8 AND
            //        FECHAHORASOLICITUD BETWEEN '2021-11-03T00:00:00.000' AND '2023-02-28T23:59:59.000'
            //        AND A.EstatusAudienciaID > 2 AND A.EstatusAudienciaID <> 6
            //        AND A.FECHAAUDMANUAL > '2023-12-28T23:59:59.000'
            //        AND SedeCompetenciaID = @SedeID AND NumeroExpediente<>''


            if (solicitudes.Any())
            {
                LstSol = await solicitudes.ToListAsync();
            }

            return LstSol;
        }


        [HttpGet]
        [Route("GetSolPendientes1/{SedeID}/{FechaInicio}/{FechaFin}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetSolPendientes1(Int16 SedeID, DateTime FechaInicio, DateTime FechaFin)
        {
            //return await _context.Conciliador.FromSqlRaw("EXECUTE [dbo].[uspConciliador] {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", (Int16)DBAction.BUSCAR, null,null,null,null, sedeId,null,null,null,null,activo).ToListAsync();

            List<Solicitud> LstSol = new List<Solicitud>();

            var solicitudes = from S in _context.Solicitud
                              where S.SedeCompetenciaID == SedeID && S.Activo == 1 && S.EsCompetenciaCentro == 1 &&
                                    S.EstatusSolicitudID <= 2 && S.EstatusSolicitudID != 8 &&
                                    S.FechaHoraSolicitud.Value.Date >= FechaInicio.Date && S.FechaHoraSolicitud.Value.Date <= FechaFin.Date &&
                                    S.NumeroExpediente != String.Empty
                              orderby S.NumeroExpediente
                              select new Solicitud()
                              {
                                  NumeroExpediente = S.NumeroExpediente,
                                  SolicitudID = S.SolicitudID,


                              };




            if (solicitudes.Any())
            {
                LstSol = await solicitudes.ToListAsync();
            }

            return LstSol;
        }

        [HttpGet]
        [Route("GetSolPendientes2/{SedeID}/{FechaInicio}/{FechaFin}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetSolPendientes2(Int16 SedeID, DateTime FechaInicio, DateTime FechaFin)
        {
            //return await _context.Conciliador.FromSqlRaw("EXECUTE [dbo].[uspConciliador] {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", (Int16)DBAction.BUSCAR, null,null,null,null, sedeId,null,null,null,null,activo).ToListAsync();

            List<Solicitud> LstSol = new List<Solicitud>();

            var solicitudes = from S2 in _context.Solicitud
                              join A in _context.Set<Audiencia>() on S2.SolicitudID equals A.SolicitudID
                              where S2.SedeCompetenciaID == SedeID && S2.Activo == 1 && S2.EsCompetenciaCentro == 1 &&
                                    S2.EstatusSolicitudID > 2 && S2.EstatusSolicitudID != 8 &&
                                    S2.FechaHoraSolicitud.Value.Date >= FechaInicio.Date && S2.FechaHoraSolicitud.Value.Date <= FechaFin.Date &&
                                    S2.NumeroExpediente != String.Empty && A.EstatusAudienciaID > 2 && A.EstatusAudienciaID != 6 &&
                                    A.FechaAudManual.Value.Date > FechaFin.Date
                              orderby S2.NumeroExpediente
                              select new Solicitud()
                              {
                                  NumeroExpediente = S2.NumeroExpediente,
                                  SolicitudID = S2.SolicitudID,
                                  //FechaHoraSolicitud = S2.FechaHoraSolicitud,
                                  //UsuarioCaptura = S2.UsuarioCaptura,
                                  //FechaCaptura = S2.FechaCaptura,
                                  //UsuarioModifico = S2.UsuarioModifico,
                                  //FechaModifico = S2.FechaModifico,
                                  //Activo = S2.Activo,

                              };


            //FROM SOLICITUD S WITH(NOLOCK) INNER JOIN AUDIENCIA A WITH(NOLOCK) ON S.SOLICITUDID = A.SOLICITUDID
            //WHERE S.ESCOMPETENCIACENTRO = 1 AND S.ACTIVO = 1 AND ESTATUSSOLICITUDID> 2 AND EstatusSolicitudID<> 8 AND
            //        FECHAHORASOLICITUD BETWEEN '2021-11-03T00:00:00.000' AND '2023-02-28T23:59:59.000'
            //        AND A.EstatusAudienciaID > 2 AND A.EstatusAudienciaID <> 6
            //        AND A.FECHAAUDMANUAL > '2023-12-28T23:59:59.000'
            //        AND SedeCompetenciaID = @SedeID AND NumeroExpediente<>''


            if (solicitudes.Any())
            {
                LstSol = await solicitudes.ToListAsync();
            }

            return LstSol;
        }


        [HttpPost]
        public async Task<ActionResult<Solicitud>> PostSolicitud(Solicitud solicitud)
        {
            _context.Solicitud.Add(solicitud);
            await _context.SaveChangesAsync();


            return CreatedAtAction("GetSolicitud", new { id = solicitud.SolicitudID }, solicitud);
        }



    }


}
