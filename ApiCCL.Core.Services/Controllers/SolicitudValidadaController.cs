using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiCCL.Core.Services.Data;
using CCL.Core.BusinessEntities;

namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SolicitudValidadaController : ControllerBase
    {
        private readonly CCLContext _context;

        public SolicitudValidadaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/SolicitudValidada
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SolicitudValidada>>> GetSolicitudValidada()
        {
            return await _context.SolicitudValidada.ToListAsync();
        }

        // GET: api/SolicitudValidada/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SolicitudValidada>> GetSolicitudValidada(long id)
        {
            var solvalidada = await _context.SolicitudValidada.FindAsync(id);

            if (solvalidada == null)
            {
                return NotFound();
            }

            return solvalidada;
        }


        // GET: api/SolicitudValidada/GetSolicitudValidadaPorSol/GUID
        [HttpGet]
        [Route("GetSolicitudValidadaPorSol/{SolicitudID}")]
        public async Task<ActionResult<SolicitudValidada>> GetSolicitudValidadaPorSol(Guid SolicitudID)
        {
            SolicitudValidada SolV = new SolicitudValidada();

            var solval = from SV in _context.SolicitudValidada
                         where SV.SolicitudID == SolicitudID
                         select new SolicitudValidada()
                         {
                             SolicitudID = SV.SolicitudID,
                             SolicitudValidadaID = SV.SolicitudValidadaID
                         };

            if (solval == null)
            {
                return NotFound();
            }
            else
            {
                var lstSolV = solval.ToList();
                if (lstSolV != null && lstSolV.Count > 0)
                {
                    SolV = lstSolV[0];
                }
            }
            return SolV;
        }



        [HttpGet]
        [Route("GetCatalogBySedeMesAnioResueltos/{SedeID}/{Mes}/{Anio}/{ConciliadorID}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetCatalogBySedeMesAnioResueltos(string SedeID, Int16 Mes, Int16 Anio, Int16 ConciliadorID)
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
                                         where Aud.SedeID == Int16.Parse(SedeID) && Aud.ConciliadorID == ConciliadorID &&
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
                                    S.FechaHoraSolicitud.Value.Year == Anio &&
                                    (S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.CONVENIO || 
                                    S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.NO_CONCILIACION || 
                                    S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.ARCHIVADA ||
                                    S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.ARCHIVADA_INCOMPETENCIA)  //SE AGREGO NUEVO ESTATUS DE RESOLUCION //&& SOLI.DomicilioID == PD.DomicilioID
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
        [Route ("GetReportSolicitudesVal/{SedeID}/{ConciliadorID}/{FechaInicio}/{FechaFinal}/{Tipo}")]
        public async Task<ActionResult<IEnumerable<ReporteConciliadorExpValidadas>>> GetReportSolicitudesVal(string SedeID, Int16 ConciliadorID, DateTime FechaInicio, DateTime FechaFinal, Int16 Tipo)
        {


            var reporte = from S in _context.Set<Solicitud>()
                          join SE in _context.Set<Sede>() on S.SedeCompetenciaID equals SE.SedeID
                              join SOLI in _context.Set<Solicitante>() on S.SolicitudID equals SOLI.SolicitudID
                              join TS in _context.Set<TipoSujeto>() on SOLI.TipoPersonaID equals TS.TipoSujetoID

                              join TC in _context.Set<TipoConflicto>() on S.TipoConflictoID equals TC.TipoConflictoID
                              join ES in _context.Set<EstatusSolicitud>() on S.EstatusSolicitudID equals ES.EstatusSolicitudID                                                            

                              join A in (from Sol in _context.Solicitud
                                         join
                                            Aud in _context.Set<Audiencia>() on Sol.SolicitudID equals Aud.SolicitudID
                                         where Aud.SedeID == Int16.Parse(SedeID) && Aud.ConciliadorID == ConciliadorID &&                                              
                                               Aud.EstatusAudienciaID != (Int16)DBEstatusAudiencia.CANCELADA &&
                                               Aud.EstatusAudienciaID != (Int16)DBEstatusAudiencia.REAGENDADA &&    //SE AGREGO REAGENDADA
                                               Aud.Activo == 1 &&
                                            (
                                             (Tipo == 1 && Aud.FechaCaptura.Value.Date >= FechaInicio.Date && Aud.FechaCaptura.Value.Date <= FechaFinal.Date) ||
                                             (Tipo == 2 && Aud.FechaAudManual.Value.Date >= FechaInicio.Date && Aud.FechaAudManual.Value.Date <= FechaFinal.Date) ||
                                             (Tipo == 3 && Aud.FechaModifico.Value.Date >= FechaInicio.Date && Aud.FechaModifico.Value.Date <= FechaFinal.Date)
                                             )
                                         //(Aud.FechaAudManual.Value.Date >= FechaInicio.Date &&
                                         // Aud.FechaAudManual.Value.Date <= FechaFinal.Date)
                                         group Aud by Aud.SolicitudID into g
                                         select new Audiencia() { SolicitudID = g.Key, FechaAudManual = g.Max(x => x.FechaAudManual), Contador = g.Count() })


                                   on S.SolicitudID equals A.SolicitudID
                              join Audi in _context.Set<Audiencia>() on A.SolicitudID equals Audi.SolicitudID
                              join EAud in _context.Set<EstatusAudiencia>() on Audi.EstatusAudienciaID equals EAud.EstatusAudienciaID into EAudLeft
                              from EA in EAudLeft
                              join SolVal in _context.Set<SolicitudValidada>() on S.SolicitudID equals SolVal.SolicitudID into TSolValLeft
                              from SolV in TSolValLeft.DefaultIfEmpty()
                              join MNC in _context.Set<MotivoNoConciliacion >() on Audi.MotivoNoConciliacionID equals MNC.MotivoNoConciliacionID into TMotivosLeft
                              from MNCon in TMotivosLeft.DefaultIfEmpty()
                              join C in _context.Set<Convenio>() on Audi.AudienciaID equals C.AudienciaID into ConvenioLeft
                              from Con in ConvenioLeft.DefaultIfEmpty()
                              join TipConv in _context.Set<TipoConvenio>() on Con.TipoConvenioID equals TipConv.TipoConvenioID into TipConvLeft
                              from TConv in TipConvLeft.DefaultIfEmpty()

                              //join Dig in _context.Set<Digitalizacion>() on S.SolicitudID equals Dig.SolicitudID into DigLeft
                              //from DiAcu in DigLeft.DefaultIfEmpty()

                              //join DigAc in _context.Set<Digitalizacion>() on S.SolicitudID equals DigAc.SolicitudID into DigActaLeft
                              //from DiActa in DigActaLeft.DefaultIfEmpty()
                              

                                  //join A in (from Aud in _context.Set<Audiencia>()
                                  //           where (Aud.SedeID == Int16.Parse(SedeID) || Aud.SedeID == null)
                                  //           group Aud by Aud.SolicitudID into g
                                  //           select new Audiencia() { SolicitudID = g.Key, FechaAudManual = g.Max(x => x.FechaAudManual) })

                                  //      on S.SolicitudID equals A.SolicitudID into AudLeft
                                  //from Aud in AudLeft.DefaultIfEmpty()

                              where S.SedeCompetenciaID == Int16.Parse(SedeID) &&
                                    (S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.CONVENIO || 
                                    S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.NO_CONCILIACION || 
                                    S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.ARCHIVADA ||
                                    S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.ARCHIVADA_INCOMPETENCIA) && //&& SOLI.DomicilioID == PD.DomicilioID
                                    Audi.FechaAudManual == A.FechaAudManual &&   
                                    (
                                     (Tipo == 1 && Audi.FechaCaptura.Value.Date >= FechaInicio.Date && Audi.FechaCaptura.Value.Date <= FechaFinal.Date) ||
                                     (Tipo == 2 && Audi.FechaAudManual.Value.Date >= FechaInicio.Date && Audi.FechaAudManual.Value.Date <= FechaFinal.Date) ||
                                     (Tipo == 3 && Audi.FechaModifico.Value.Date >= FechaInicio.Date && Audi.FechaModifico.Value.Date <= FechaFinal.Date)
                                     )

                          //&&   //Usar por Tipo de fecha
                          //(A.FechaAudManual.Value.Date >= FechaInicio.Date && A.FechaAudManual.Value.Date <= FechaFinal.Date) 


                          //&&
                          //DiAcu.DigitalizacionID == Audi.DigitalizacionID &&
                          //(DiAcu.TipoDocumentoID == (Int16) DBNombreDocumento.CONVENIO || 
                          // DiAcu.TipoDocumentoID == (Int16)DBNombreDocumento.CONVENIO_NO_CONCILIA ||
                          // (DiAcu.TipoDocumentoID == (Int16)DBNombreDocumento.ACUERDO ) ) 



                          // &&
                          //(DiActa.TipoDocumentoID == (Int16)DBNombreDocumento.ACTA_NOTIFICACION )
                          orderby S.NumeroExpediente descending

                              select new ReporteConciliadorExpValidadas()
                              {
                                  Solicitud = new Solicitud()
                                  {
                                      SolicitudID = S.SolicitudID,
                                      FechaCaptura = S != null ? S.FechaCaptura : DateTime.Now,
                                      FechaModifico = S != null ? S.FechaModifico : DateTime.Now,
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
                                     
                                      UsuarioCaptura = S.UsuarioCaptura,
                                      UsuarioModifico = S.UsuarioModifico,
                                      
                                      EstatusSolicitud = new EstatusSolicitud { EstatusSolicitudID = S.EstatusSolicitudID, Nombre = ES.Nombre },

                                      TipoConflicto = new TipoConflicto() { TipoConflictoID = Convert.ToInt16(S.TipoConflictoID), Nombre = TC.Nombre },
                                      Excepcion = new Excepcion { ExcepcionID = (Int16)S.ExcepcionID },

                                      SedeOrigenID = S.SedeOrigenID,
                                      SedeOrigen = new Sede() { SedeID = S.SedeOrigenID },
                                      SedeCompetencia = new Sede() { SedeID = S.SedeCompetenciaID, Nombre = SE.Nombre, Activo = SE.Activo },

                                      Solicitantes = new List<Solicitante>()
                                      {
                                      new Solicitante()
                                      {
                                          SolicitanteID = Guid.Parse(SOLI != null ? SOLI.SolicitanteID.ToString() : "00000000-0000-0000-0000-000000000000"),
                                          Persona = new Personas()
                                          {
                                             
                                          },
                                          Empresa = new Empresa()
                                          {
                                              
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


                                        },  //Solicitante
                                      },

                                      DiasTramite = (A != null && A.FechaAudManual != null ? A.FechaAudManual.Value.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString() : "0"),
                                      DiasTramiteAlDia = DateTime.Now.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString(),

                                      Audiencia = new Audiencia()
                                      {
                                          AudienciaID = Audi.AudienciaID,
                                          FechaAudManual = Audi.FechaAudManual,
                                          Acuerdo = Audi.Acuerdo,
                                          ActaID = Audi.ActaID,
                                          Contador = A.Contador,
                                          Activo = Audi.Activo,
                                          AsistioContraparte = Audi.AsistioContraparte,
                                          FechaModifico = Audi != null ? Audi.FechaModifico : DateTime.Now,
                                          UsuarioModifico = (Audi != null ? Audi.UsuarioModifico : ""),
                                          EstatusAudiencia  = new EstatusAudiencia() { EstatusAudienciaID = EA != null ? EA.EstatusAudienciaID : Int16.Parse("0"), Nombre = (EA != null ? EA.Nombre : "")  },
                                          MotivoNoConciliacion = new MotivoNoConciliacion() 
                                          { 
                                              Activo = (MNCon != null ? MNCon.Activo : 1),
                                              FechaCaptura = (MNCon != null && MNCon.FechaCaptura != null ? MNCon.FechaCaptura : DateTime.Now),
                                              FechaModifico = (MNCon != null && MNCon.FechaModifico != null ? MNCon.FechaModifico : DateTime.Now),  
                                              Nombre = (MNCon != null ? MNCon.Nombre : ""),
                                              UsuarioCaptura  = (MNCon != null ? MNCon.UsuarioCaptura : ""),
                                              UsuarioModifico = (MNCon != null ? MNCon.UsuarioModifico : ""),
                                              MotivoNoConciliacionID = (MNCon != null ? MNCon.MotivoNoConciliacionID : 0),

                                          },
                                          Convenio = new Convenio() 
                                          {
                                              Activo = (Con != null ? Con.Activo : 0),
                                              FechaConvenio = (Con != null && Con.FechaConvenio != null ? Con.FechaConvenio : DateTime.Now),
                                              TipoConvenio = new TipoConvenio()
                                              {
                                                 TipoConvenioID = TConv != null ? TConv.TipoConvenioID : Int16.Parse("0"),
                                                 Nombre = TConv != null && TConv.Nombre != "" ? TConv.Nombre : String.Empty,
                                              } 
                                          }
                                      },
                                  },

                                  SolicitudValidada = new SolicitudValidada()
                                  {
                                      SolicitudValidadaID = ( SolV != null ? SolV.SolicitudValidadaID : 0),
                                      SolicitudID = (SolV != null ? SolV.SolicitudID : Guid.Parse("00000000-0000-0000-0000-000000000000")),
                                      Activo = (SolV != null ? SolV.Activo : Int16.Parse("0")),
                                      Validado = (SolV != null ? SolV.Validado : Int16.Parse("0")),
                                      UsuarioCaptura = (SolV != null ? SolV.UsuarioCaptura : ""),
                                      UsuarioModifico = (SolV != null ? SolV.UsuarioModifico : ""),
                                      FechaCaptura = SolV != null  ? SolV.FechaCaptura : DateTime.Now,
                                      FechaModifico = SolV != null ? SolV.FechaModifico : DateTime.Now //(SolV != null  ? SolV.FechaModifico : DateTime.MinValue)  // new DateTime(2000, 1, 1)
                                  },

                                  //DigAcuerdo = new Digitalizacion()
                                  //{
                                  //    DigitalizacionID = DiAcu != null ? DiAcu.DigitalizacionID : 0,
                                  //    Activo = DiAcu != null ? DiAcu.Activo : 0,
                                  //    FechaCaptura = DiAcu != null ? DiAcu.FechaCaptura : DateTime.MinValue,
                                  //    FechaModifico = DiAcu != null ? DiAcu.FechaModifico : DateTime.MinValue,
                                  //    Nombre = DiAcu != null ? DiAcu.Nombre : "",
                                  //    NumeroExpediente = DiAcu != null ? DiAcu.NumeroExpediente : "",
                                  //    Orden = DiAcu != null ? DiAcu.Orden : 0,
                                  //    SolicitudID = DiAcu != null ? DiAcu.SolicitudID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                  //    TipoDocumentoID = DiAcu != null ? DiAcu.TipoDocumentoID : Int16.Parse("0"),
                                  //    UsuarioCaptura = (DiAcu != null ? DiAcu.UsuarioCaptura : ""),
                                  //    UsuarioModifico = (DiAcu != null ? DiAcu.UsuarioModifico : ""),
                                  //},
                                  //DigActaAud = new Digitalizacion()
                                  //{
                                  //    DigitalizacionID = DiActa != null ? DiActa.DigitalizacionID : 0,
                                  //    Activo = DiActa != null ? DiActa.Activo : 0,
                                  //    FechaCaptura = DiActa != null ? DiActa.FechaCaptura : DateTime.MinValue,
                                  //    FechaModifico = DiActa != null ? DiActa.FechaModifico : DateTime.MinValue,
                                  //    Nombre = DiActa != null ? DiActa.Nombre : "",
                                  //    NumeroExpediente = DiActa != null ? DiActa.NumeroExpediente : "",
                                  //    Orden = DiActa != null ? DiActa.Orden : 0,
                                  //    SolicitudID = DiActa != null ? DiActa.SolicitudID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                                  //    TipoDocumentoID = DiActa != null ? DiActa.TipoDocumentoID : Int16.Parse("0"),
                                  //    UsuarioCaptura = (DiActa != null ? DiActa.UsuarioCaptura : ""),
                                  //    UsuarioModifico = (DiActa != null ? DiActa.UsuarioModifico : ""),
                                  //}

                              };


            var LstRep = await reporte.ToListAsync();

            //List<Solicitud> LstSol2 = new List<Solicitud>();
            //var LstSol2 = await solicitudes2.ToListAsync();

            //var LstConcat =  LstSol.Concat(LstSol2);



            return LstRep;
        }
        //Consulta de expedientes por conciliador y por sede
        [HttpGet]
        [Route("GetCatalogBySedeResueltos/{SedeID}/{ConciliadorID}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetCatalogBySedeResueltos(string SedeID, Int16 ConciliadorID)
        {
            //Lista de validadas para no mostrarse en consulta general de resueltos 
            var solval = from SV in _context.SolicitudValidada
                         join S in _context.Set<Solicitud>() on SV.SolicitudID equals S.SolicitudID
                         join A in _context.Set<Audiencia>() on S.SolicitudID equals A.SolicitudID
                         where S.SedeCompetenciaID == Int16.Parse(SedeID) && SV.Activo == 1 && SV.Validado == 1
                         where A.Activo == 1 && A.ConciliadorID == ConciliadorID &&
                               A.EstatusAudienciaID != (Int16)DBEstatusAudiencia.REAGENDADA &&
                               A.EstatusAudienciaID != (Int16)DBEstatusAudiencia.CANCELADA 
                         select new Solicitud()
                         {                             
                             SolicitudID = SV.SolicitudID,                               
                             UsuarioCaptura = SV.UsuarioCaptura,
                             FechaCaptura = SV.FechaCaptura,
                             UsuarioModifico = SV.UsuarioModifico,
                             FechaModifico = SV.FechaModifico,
                             Activo = SV.Activo
                         };

            var lstSV = await solval.ToListAsync();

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
                                         where Aud.SedeID == Int16.Parse(SedeID) && Aud.ConciliadorID == ConciliadorID &&
                                               Aud.EstatusAudienciaID != (Int16)DBEstatusAudiencia.REAGENDADA &&
                                               Aud.EstatusAudienciaID != (Int16)DBEstatusAudiencia.CANCELADA && Aud.Activo == 1   //23/02/2023
                                         group Aud by Aud.SolicitudID into g
                                         select new Audiencia() { SolicitudID = g.Key, FechaAudManual = g.Max(x => x.FechaAudManual) })


                                   on S.SolicitudID equals A.SolicitudID
                              join Audi in _context.Set<Audiencia>() on A.SolicitudID equals Audi.SolicitudID   

                              //join A in (from Aud in _context.Set<Audiencia>()
                              //           where (Aud.SedeID == Int16.Parse(SedeID) || Aud.SedeID == null)
                              //           group Aud by Aud.SolicitudID into g
                              //           select new Audiencia() { SolicitudID = g.Key, FechaAudManual = g.Max(x => x.FechaAudManual) })

                              //      on S.SolicitudID equals A.SolicitudID into AudLeft
                              //from Aud in AudLeft.DefaultIfEmpty()

                              where S.SedeCompetenciaID == Int16.Parse(SedeID) &&
                                    (S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.CONVENIO || S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.NO_CONCILIACION || 
                                    S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.ARCHIVADA ||
                                    S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.ARCHIVADA_INCOMPETENCIA) && //&& SOLI.DomicilioID == PD.DomicilioID
                                    !lstSV.Contains(S) && Audi.FechaAudManual == A.FechaAudManual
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

                                  Audiencia = new Audiencia() { AudienciaID = Audi.AudienciaID , FechaAudManual = Audi.FechaAudManual, 
                                      Acuerdo = Audi.Acuerdo, ActaID = Audi.ActaID, Contador = 0, Activo = Audi.Activo, AsistioContraparte = Audi.AsistioContraparte },

                              };


            var LstSol = await solicitudes.ToListAsync();

            //List<Solicitud> LstSol2 = new List<Solicitud>();
            //var LstSol2 = await solicitudes2.ToListAsync();

            //var LstConcat =  LstSol.Concat(LstSol2);



            return LstSol;
        }

        ///{FechaInicio}/{FechaFin}
        [HttpGet]
        [Route("GetCatalogBySedeFechaResueltos/{SedeID}/{ConciliadorID}/{FechaInicio}/{FechaFinal}/{Tipo}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetCatalogBySedeFechaResueltos(string SedeID, Int16 ConciliadorID, DateTime FechaInicio, DateTime FechaFinal, Int16 Tipo)
        {
            try
            {
                //Lista de validadas para no mostrarse en consulta general de resueltos                 

                var solval = from SV in _context.SolicitudValidada
                             join S in _context.Set<Solicitud>() on SV.SolicitudID equals S.SolicitudID
                             join A in _context.Set<Audiencia>() on S.SolicitudID equals A.SolicitudID
                             where S.SedeCompetenciaID == Int16.Parse(SedeID) && SV.Activo == 1 && SV.Validado == 1
                             where A.EstatusAudienciaID != (Int16)DBEstatusAudiencia.CANCELADA &&
                                   A.EstatusAudienciaID != (Int16)DBEstatusAudiencia.REAGENDADA && A.Activo == 1 &&
                                   (
                                      (Tipo == 1 && A.FechaCaptura.Value.Date >= FechaInicio.Date && A.FechaCaptura.Value.Date <= FechaFinal.Date) ||
                                      (Tipo == 2 && A.FechaAudManual.Value.Date >= FechaInicio.Date && A.FechaAudManual.Value.Date <= FechaFinal.Date) ||
                                      (Tipo == 3 && A.FechaModifico.Value.Date >= FechaInicio.Date && A.FechaModifico.Value.Date <= FechaFinal.Date)
                                   )
                             select new Solicitud()
                            {
                             SolicitudID = SV.SolicitudID,
                             UsuarioCaptura = SV.UsuarioCaptura,
                             FechaCaptura = SV.FechaCaptura,
                             UsuarioModifico = SV.UsuarioModifico,
                             FechaModifico = SV.FechaModifico,
                             Activo = SV.Activo
                            };



            var lstSV = await solval.ToListAsync();
            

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

                                  join A in (from Sol in _context.Solicitud
                                             join
                                                Aud in _context.Set<Audiencia>() on Sol.SolicitudID equals Aud.SolicitudID
                                             where Aud.SedeID == Int16.Parse(SedeID) && Aud.ConciliadorID == ConciliadorID  && Aud.Activo == 1 &&
                                                Aud.EstatusAudienciaID != (Int16)DBEstatusAudiencia.CANCELADA &&
                                                Aud.EstatusAudienciaID != (Int16)DBEstatusAudiencia.REAGENDADA &&
                                               (
                                                   (Tipo == 1 && Aud.FechaCaptura.Value.Date >= FechaInicio.Date && Aud.FechaCaptura.Value.Date <= FechaFinal.Date) ||
                                                   (Tipo == 2 && Aud.FechaAudManual.Value.Date >= FechaInicio.Date && Aud.FechaAudManual.Value.Date <= FechaFinal.Date) ||
                                                   (Tipo == 3 && Aud.FechaModifico.Value.Date >= FechaInicio.Date && Aud.FechaModifico.Value.Date <= FechaFinal.Date)
                                               ) 
                                                

                                             //&&
                                             //      (Sol.FechaHoraSolicitud.Value.Date >= FechaInicio.Date && 
                                             //       Sol.FechaHoraSolicitud.Value.Date <= FechaFinal.Date)
                                             group Aud by Aud.SolicitudID into g
                                             select new Audiencia() { SolicitudID = g.Key, FechaAudManual = g.Max(x => x.FechaAudManual) })


                                       on S.SolicitudID equals A.SolicitudID
                                  
                             join Audi in _context.Set<Audiencia>() on A.SolicitudID equals Audi.SolicitudID

                             //join A in (from Aud in _context.Set<Audiencia>()
                             //           where (Aud.SedeID == Int16.Parse(SedeID) || Aud.SedeID == null)
                             //           group Aud by Aud.SolicitudID into g
                             //           select new Audiencia() { SolicitudID = g.Key, FechaAudManual = g.Max(x => x.FechaAudManual) })

                             //      on S.SolicitudID equals A.SolicitudID into AudLeft
                             //from Aud in AudLeft.DefaultIfEmpty()

                             where S.SedeCompetenciaID == Int16.Parse(SedeID) &&
                                   (S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.CONVENIO || 
                                   S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.NO_CONCILIACION || 
                                   S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.ARCHIVADA ||
                                   S.EstatusSolicitudID == (Int16)DBEstatusSolicitud.ARCHIVADA_INCOMPETENCIA) && //&& SOLI.DomicilioID == PD.DomicilioID
                                    Audi.FechaAudManual == A.FechaAudManual &&
                                     (
                                      (Tipo == 1 && Audi.FechaCaptura.Value.Date >= FechaInicio.Date && Audi.FechaCaptura.Value.Date <= FechaFinal.Date) ||
                                      (Tipo == 2 && Audi.FechaAudManual.Value.Date >= FechaInicio.Date && Audi.FechaAudManual.Value.Date <= FechaFinal.Date) ||
                                      (Tipo == 3 && Audi.FechaModifico.Value.Date >= FechaInicio.Date && Audi.FechaModifico.Value.Date <= FechaFinal.Date)
                                     )
                              where !lstSV.Contains(S)

                                  //prueba timeout  !lstSV.Contains(S) &&
                                  //&&
                                  //(S.FechaHoraSolicitud.Value.Date >= FechaInicio.Date && S.FechaHoraSolicitud.Value.Date <= FechaFinal.Date)
                                  orderby S.NumeroExpediente descending
                                  select new Solicitud()
                                  {
                                      SolicitudID = S.SolicitudID,
                                      NumeroExpediente = (S.NumeroExpediente !=null ? S.NumeroExpediente: ""),
                                      FolioSolicitud = (S.FolioSolicitud != null ? S.FolioSolicitud : ""),
                                      FechaConflicto = S.FechaConflicto,
                                      ModoConflicto = (!string.IsNullOrEmpty(S.ModoConflicto) ?  S.ModoConflicto : ""),
                                      LugarConflicto = (!string.IsNullOrEmpty(S.LugarConflicto) ? S.LugarConflicto : ""),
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
                                      UsuarioCaptura = (S.UsuarioCaptura != null ? S.UsuarioCaptura : ""),
                                      UsuarioModifico = (S.UsuarioModifico != null ? S.UsuarioModifico : ""),

                                      EstatusSolicitud = new EstatusSolicitud { EstatusSolicitudID = S.EstatusSolicitudID, Nombre = ES.Nombre },

                                      TipoConflicto = new TipoConflicto() { TipoConflictoID = Convert.ToInt16(S.TipoConflictoID), Nombre = TC.Nombre },
                                      Excepcion = new Excepcion { ExcepcionID = S != null && S.ExcepcionID != null ? (Int16)S.ExcepcionID : Int16.Parse("0") },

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
                                                CURP = Per != null && Per.CURP != null ? Per.CURP : "",
                                                Nombre = Per != null && Per.Nombre != null ? Per.Nombre : "",
                                                PrimerApellido = Per != null && Per.PrimerApellido !=null ? Per.PrimerApellido : "",
                                                SegundoApellido= Per != null && Per.SegundoApellido != null ? Per.SegundoApellido : "",
                                                                        Domicilio = new Domicilio ()
                                                                        {
                                                                            DomicilioID = (PDom != null ? PDom.DomicilioID : 0),
                                                                            CP = (PDom != null ? PDom.CP : ""),
                                                                            Colonia = (PDom != null ? PDom.Colonia : ""),
                                                                            CPVal = new CP(){ CodPos= (PDom != null && PDom.CP != null ? PDom.CP : ""), Asenta= (PDom != null && PDom.Colonia != null ? PDom.Colonia :"") },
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

                                      
                                      Audiencia = new Audiencia()
                                      {
                                          AudienciaID = Audi.AudienciaID,
                                          FechaAudManual = Audi.FechaAudManual,
                                          Acuerdo = (Audi.Acuerdo != null ? Audi.Acuerdo : ""),
                                          ActaID = Audi.ActaID,
                                          Contador = 0,
                                          Activo = Audi.Activo,
                                          AsistioContraparte = Audi.AsistioContraparte,
                                          FechaCaptura = Audi.FechaCaptura,
                                          FechaModifico = Audi.FechaModifico,
                                          UsuarioCaptura = Audi.UsuarioCaptura,
                                          UsuarioModifico = Audi.UsuarioModifico
                                      },
                                      
                                      
                                  };

            

            var LstSol = await solicitudes.ToListAsync();

               

            //List<Solicitud> LstSol2 = new List<Solicitud>();
            //var LstSol2 = await solicitudes2.ToListAsync();

                //var LstConcat =  LstSol.Concat(LstSol2);



                return LstSol;
            }
            catch (Exception ex) {
                return NotFound();
            }
        }



        //Consulta de expedientes por sede, numero expediente y conciliador
        [HttpGet]
        [Route("GetSolicitudByExpediente/{SedeID}/{NumExpediente}/{ConciliadorID}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetSolicitudByExpediente(string SedeID, string NumExpediente, Int16 ConciliadorID)
        {
            try
            {
                NumExpediente = NumExpediente.Replace("_", "/");

                //Lista de validadas para no mostrarse en consulta general de resueltos 
                var solval = from SV in _context.SolicitudValidada
                             join S in _context.Set<Solicitud>() on SV.SolicitudID equals S.SolicitudID
                             where S.NumeroExpediente.Contains(NumExpediente) && SV.Activo == 1 && SV.Validado == 1
                             select new Solicitud()
                             {
                                 SolicitudID = SV.SolicitudID,
                                 UsuarioCaptura = SV.UsuarioCaptura,
                                 FechaCaptura = SV.FechaCaptura,
                                 UsuarioModifico = SV.UsuarioModifico,
                                 FechaModifico = SV.FechaModifico,
                                 Activo = SV.Activo
                             };

                var lstSV = await solval.ToListAsync();

                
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
                                             where (Aud.SedeID == Int16.Parse(SedeID)) && 
                                             Aud.ConciliadorID == ConciliadorID &&
                                             Aud.EstatusAudienciaID != (Int16)DBEstatusAudiencia.NUEVA &&
                                             Aud.EstatusAudienciaID != (Int16)DBEstatusAudiencia.REAGENDADA &&
                                             Aud.EstatusAudienciaID != (Int16)DBEstatusAudiencia.CANCELADA && Aud.Activo == 1
                                             group Aud by Aud.SolicitudID into g
                                             select new Audiencia() { SolicitudID = g.Key, FechaAudManual = g.Max(x => x.FechaAudManual) })


                                      on S.SolicitudID equals A.SolicitudID into AudSol
                                  from AudS in AudSol.DefaultIfEmpty()
                                  join Audi in _context.Set<Audiencia>() on AudS.SolicitudID equals Audi.SolicitudID

                                  where S.SedeCompetenciaID == Int16.Parse(SedeID) && S.NumeroExpediente.Contains(NumExpediente)  && !lstSV.Contains(S)
                                  && AudS.FechaAudManual == Audi.FechaAudManual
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

                                      DiasTramite = (AudS != null && AudS.FechaAudManual != null && AudS.FechaAudManual.Value.Date > DateTime.MinValue ? AudS.FechaAudManual.Value.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString() : "0"),
                                      DiasTramiteAlDia = DateTime.Now.Date.Subtract(S.FechaHoraSolicitud.Value.Date).Days.ToString(),

                                      Audiencia = new Audiencia()
                                      {
                                          AudienciaID = Audi.AudienciaID,
                                          FechaAudManual = Audi.FechaAudManual,
                                          FechaCaptura = Audi.FechaCaptura,
                                          FechaModifico = Audi.FechaModifico,
                                          Acuerdo = Audi.Acuerdo,
                                          ActaID = Audi.ActaID,
                                          Contador = 0,
                                          Activo = Audi.Activo,
                                          AsistioContraparte = Audi.AsistioContraparte
                                      },


                                  };

                int con = 0;
                try
                {
                    foreach (Solicitud s in solicitudes)
                    {
                        con += 1;
                    }
                }
                catch { };

                              
                
                return await solicitudes.ToListAsync();  
              
            }
            catch (Exception ex)
            {
                return null;
            }

        }


        [HttpGet]
        [Route("GetExpedientesXConcXEstatusXSede/{SedeID}/{ConciliadorID}/{EstatusAudienciaID}/{FechaInicio}/{FechaFin}/{Tipo}")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetExpedientesXConcXEstatusXSede(Int16 SedeID, Int16 ConciliadorID, Int16 EstatusAudienciaID, DateTime FechaInicio, DateTime FechaFin, Int16 Tipo)
        {
            var efic = from S in _context.Solicitud
                       join A in _context.Set<Audiencia>() on S.SolicitudID equals A.SolicitudID
                       join SE in _context.Set<Sede>() on S.SedeCompetenciaID equals SE.SedeID
                       where (A.EstatusAudienciaID == EstatusAudienciaID) && A.ConciliadorID == ConciliadorID && S.SedeCompetenciaID == SedeID && 
                              S.Activo == 1 && A.Activo == 1 && 
                              A.EstatusAudienciaID != (Int16)DBEstatusAudiencia.REAGENDADA &&
                              A.EstatusAudienciaID != (Int16)DBEstatusAudiencia.CANCELADA &&
                               //S.EstatusSolicitudID != (Int16)DBEstatusSolicitud.CON_INVITACION && 
                               //S.EstatusSolicitudID != (Int16) DBEstatusSolicitud.CANCELADO &&
                               (
                                (Tipo == 1 && A.FechaCaptura.Value.Date >= FechaInicio.Date && A.FechaCaptura.Value.Date <= FechaFin.Date) ||
                                (Tipo == 2 && A.FechaAudManual.Value.Date >= FechaInicio.Date && A.FechaAudManual.Value.Date <= FechaFin.Date) ||
                                (Tipo == 3 && A.FechaModifico.Value.Date >= FechaInicio.Date && A.FechaModifico.Value.Date <= FechaFin.Date) 
                               )

                               //&&
                               //A.FechaAudManual.Value.Date >= FechaInicio.Date && A.FechaAudManual.Value.Date <= FechaFin.Date

                       select new Solicitud()
                       {
                           SolicitudID = S.SolicitudID,
                           NumeroExpediente = S.NumeroExpediente,
                           EstatusSolicitudID = S.EstatusSolicitudID,
                           Activo  = S.Activo ,
                           SedeCompetenciaID = S.SedeCompetenciaID,  
                           Servicio = "SCL"
                       };

            return await efic.ToListAsync();
        }

        [HttpGet]
        [Route("GetCatalogNoConcXConciliadorXSede/{SedeID}/{ConciliadorID}/{MotivoID}/{FechaInicio}/{FechaFin}/{Tipo}")]
        ///NO Conciliación POR Motivo INCOMPARECENCIA 2, 6, Y Por conciliador
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetCatalogNoConcXConciliadorXSede(Int16 SedeID,Int16 ConciliadorID, Int16 MotivoID, DateTime FechaInicio, DateTime FechaFin, Int16 Tipo)
        {
            var lstSol = from S in _context.Set<Solicitud>()
                       join A in _context.Set<Audiencia>() on S.SolicitudID equals A.SolicitudID
                       where (  A.ConciliadorID == ConciliadorID &&
                                A.EstatusAudienciaID == (Int16)DBEstatusAudiencia.NO_CONCILIADA && 
                                A.MotivoNoConciliacionID == MotivoID) &&
                                S.SedeCompetenciaID == SedeID && S.Activo == 1 &&
                               (
                                (Tipo == 1 && A.FechaCaptura.Value.Date >= FechaInicio.Date && A.FechaCaptura.Value.Date <= FechaFin.Date) ||
                                (Tipo == 2 && A.FechaAudManual.Value.Date >= FechaInicio.Date && A.FechaAudManual.Value.Date <= FechaFin.Date) ||
                                (Tipo == 3 && A.FechaModifico.Value.Date >= FechaInicio.Date && A.FechaModifico.Value.Date <= FechaFin.Date)
                               )
                               //&&
                               // A.FechaAudManual.Value.Date >= FechaInicio.Date && A.FechaAudManual.Value.Date <= FechaFin.Date
                         select new Solicitud()
                       {
                           SolicitudID = S.SolicitudID,
                           SedeCompetenciaID = SedeID,                           
                           NumeroExpediente = S.NumeroExpediente,
                           Servicio = "SCL",
                           Activo = S.Activo,
                           UsuarioCaptura = S.UsuarioCaptura,
                           UsuarioModifico = S.UsuarioModifico,
                           FechaCaptura = S.FechaCaptura,   
                           FechaModifico = S.FechaModifico       
                       };

            return await lstSol.ToListAsync();
        }


        // PUT: api/SolicitudValidada/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSolicitudValidada(long id, SolicitudValidada solvalidada)
        {
            if (id != solvalidada.SolicitudValidadaID)
            {
                return BadRequest();
            }

            _context.Entry(solvalidada).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SolicitudValidadaExists(id))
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

        // POST: api/SolicitudValidada
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<SolicitudValidada>> PostSolicitudValidada(SolicitudValidada solvalidada)
        {
            var solval = from SV in _context.SolicitudValidada
                         where SV.SolicitudID == solvalidada.SolicitudID 
                         select new SolicitudValidada
                         {
                             SolicitudID = SV.SolicitudID,
                             SolicitudValidadaID = SV.SolicitudValidadaID,
                             Activo = SV.Activo

                         };

            var lstsv = await solval.ToListAsync();
            SolicitudValidada svalidada = new SolicitudValidada();

            if (lstsv != null && lstsv.Count > 0)
            {
                svalidada = lstsv[0];
                solvalidada.SolicitudValidadaID = svalidada.SolicitudValidadaID; 
            }

            if (solvalidada.SolicitudValidadaID >0)
            {
                _context.Entry(solvalidada).State = EntityState.Modified;
            }
            else
            {                
                _context.SolicitudValidada.Add(solvalidada);               
                    
            }
            
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetSolicitudValidada", new { id = solvalidada.SolicitudValidadaID }, solvalidada);
        }

        // DELETE: api/SolicitudValidada/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSolicitudValidada(long id)
        {
            var solvalidada = await _context.SolicitudValidada.FindAsync(id);
            if (solvalidada == null)
            {
                return NotFound();
            }

            _context.SolicitudValidada.Remove(solvalidada);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SolicitudValidadaExists(long id)
        {
            return _context.SolicitudValidada.Any(e => e.SolicitudValidadaID == id);
        }


    }
}
