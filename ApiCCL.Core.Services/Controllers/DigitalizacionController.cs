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
using System.Text.RegularExpressions;




namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DigitalizacionController : ControllerBase
    {
        private readonly CCLContext _context;
        private readonly Regex expedienteRegex = new Regex(@"^\d{5}_\d{4}_(LN|GT|IR|CL|PR)_SCL$");

        public DigitalizacionController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Digitalizacion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Digitalizacion>>> GetDigitalizacion()
        {
            return await _context.Digitalizacion.ToListAsync();
        }

        // GET: api/Digitalizacion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Digitalizacion>> GetDigitalizacion(long id)
        {
            var digitalizacion = await _context.Digitalizacion.FindAsync(id);

            if (digitalizacion == null)
            {
                return NotFound();
            }

            return digitalizacion;
        }


        //Consultar Digitalizacion cruzado con DetalleValidado
        [HttpGet]
        [Route("GetDigitalizacionPorSol/{solicitudid}")]
        public async Task<ActionResult<IEnumerable<Digitalizacion>>> GetDigitalizacionPorSol(string solicitudid)
        {
            List<Digitalizacion> lstDigitalizacion = new List<Digitalizacion>();

            var lstDigi = from S in _context.Solicitud
                          join Dig in _context.Set<Digitalizacion>() on S.SolicitudID equals Dig.SolicitudID
                          join TD in _context.Set<TipoDocumento>() on Dig.TipoDocumentoID equals TD.TipoDocumentoID
                          join DV in _context.Set<DetalleValidado>() on Dig.DigitalizacionID equals DV.DigitalizacionID into DetValLeft
                          from DetVal in DetValLeft.DefaultIfEmpty()
                          join Aud in _context.Set<Audiencia>() on Dig.DigitalizacionID equals Aud.DigitalizacionID into AudDigLeft
                          from A in AudDigLeft.DefaultIfEmpty()

                          where S.SolicitudID == Guid.Parse(solicitudid) && TD.Validar == 1 && Dig.Activo == 1 &&
                                (
                                  (Dig.TipoDocumentoID == (Int16)DBNombreDocumento.ACUERDO &&
                                    Dig.DigitalizacionID == A.DigitalizacionID &&
                                    A.EstatusAudienciaID == (Int16)DBEstatusAudiencia.ARCHIVADA
                                   ) ||
                                   (Dig.TipoDocumentoID == (Int16)DBNombreDocumento.ACUSE_NOCOMPETE &&
                                    Dig.DigitalizacionID == A.DigitalizacionID &&
                                    A.EstatusAudienciaID == (Int16)DBEstatusAudiencia.ARCHIVADA_INCOMPETENCIA
                                    ) ||
                                    Dig.TipoDocumentoID != (Int16)DBNombreDocumento.ACUERDO
                                 )
                          where ((S.EstatusSolicitudID ?? 0) == (Int16)DBEstatusSolicitud.NO_CONCILIACION) ||
                                ((S.EstatusSolicitudID ?? 0) == (Int16)DBEstatusSolicitud.CONVENIO) ||
                                ((S.EstatusSolicitudID ?? 0) == (Int16)DBEstatusSolicitud.ARCHIVADA) ||
                                ((S.EstatusSolicitudID ?? 0) == (Int16)DBEstatusSolicitud.ARCHIVADA_INCOMPETENCIA)
                          select new Digitalizacion
                          {
                              DigitalizacionID = Dig.DigitalizacionID,
                              NumeroExpediente = Dig.NumeroExpediente,
                              Nombre = Dig.Nombre,
                              SolicitudID = Dig.SolicitudID,
                              TipoDocumentoID = Dig.TipoDocumentoID,
                              TipoDocumento = new TipoDocumento() { TipoDocumentoID = Dig.TipoDocumentoID ?? 0, Nombre = (TD != null && TD.Nombre != null ? TD.Nombre : "") },
                              Activo = Dig.Activo,
                              UsuarioCaptura = Dig.UsuarioCaptura,
                              UsuarioModifico = Dig.UsuarioModifico,
                              FechaCaptura = Dig.FechaCaptura,
                              FechaModifico = Dig.FechaModifico,
                              DetalleValidado = new DetalleValidado()
                              {
                                  DigitalizacionID = Dig.DigitalizacionID,
                                  DetalleValidadoID = DetVal != null ? DetVal.DetalleValidadoID : 0,
                                  Activo = DetVal != null ? DetVal.Activo : 0,
                                  Validado = DetVal != null ? DetVal.Validado : false
                              }
                          };

            lstDigitalizacion = await lstDigi.ToListAsync();


            return lstDigitalizacion;
        }

        //Consultar Digitalizacion cruzado con DetalleValidado
        [HttpGet]
        [Route("GetDigitalizacionPorSolActaNoti/{solicitudid}/{FechaAudiencia}")]
        public async Task<ActionResult<IEnumerable<Digitalizacion>>> GetDigitalizacionPorSolActaNoti(string solicitudid, DateTime FechaAudiencia)
        {
            List<Digitalizacion> lstDigitalizacion = new List<Digitalizacion>();

            var lstDigi = from S in _context.Solicitud
                          join Dig in _context.Set<Digitalizacion>() on S.SolicitudID equals Dig.SolicitudID
                          join TD in _context.Set<TipoDocumento>() on Dig.TipoDocumentoID equals TD.TipoDocumentoID
                          join AN in _context.Set<ActaNotificacion>() on Dig.DigitalizacionID equals AN.DigitalizacionID into ANLeft
                          from ANot in ANLeft.DefaultIfEmpty()
                          join Aud in _context.Set<Audiencia>() on ANot.AudienciaID equals Aud.AudienciaID into AudDigLeft
                          from A in AudDigLeft.DefaultIfEmpty()
                          where S.SolicitudID == Guid.Parse(solicitudid) && A.FechaAudManual.Value.Date == FechaAudiencia.Date && Dig.Activo == 1 && ANot.Activo == 1

                          select new Digitalizacion
                          {
                              DigitalizacionID = Dig.DigitalizacionID,
                              NumeroExpediente = Dig.NumeroExpediente,
                              Nombre = Dig.Nombre,
                              SolicitudID = Dig.SolicitudID,
                              TipoDocumentoID = Dig.TipoDocumentoID,
                              TipoDocumento = new TipoDocumento() { TipoDocumentoID = Dig.TipoDocumentoID ?? 0, Nombre = (TD != null && TD.Nombre != null ? TD.Nombre : "") },
                              Activo = Dig.Activo,
                              UsuarioCaptura = Dig.UsuarioCaptura,
                              UsuarioModifico = Dig.UsuarioModifico,
                              FechaCaptura = Dig.FechaCaptura,
                              FechaModifico = Dig.FechaModifico

                          };

            lstDigitalizacion = await lstDigi.ToListAsync();


            return lstDigitalizacion;
        }



        [HttpGet]
        [Route("GetDigitalizacionAValidar/{solicitudid}")]
        public async Task<ActionResult<IEnumerable<Digitalizacion>>> GetDigitalizacionAValidar(string solicitudid)
        {
            List<Digitalizacion> lstDigitalizacion = new List<Digitalizacion>();

            var lstDigi = from S in _context.Solicitud
                          join Dig in _context.Set<Digitalizacion>() on S.SolicitudID equals Dig.SolicitudID
                          join TD in _context.Set<TipoDocumento>() on Dig.TipoDocumentoID equals TD.TipoDocumentoID

                          where S.SolicitudID == Guid.Parse(solicitudid) && TD.Validar == 1
                          where ((S.EstatusSolicitudID ?? 0) == (Int16)DBEstatusSolicitud.NO_CONCILIACION) ||
                                ((S.EstatusSolicitudID ?? 0) == (Int16)DBEstatusSolicitud.CONVENIO) ||
                                ((S.EstatusSolicitudID ?? 0) == (Int16)DBEstatusSolicitud.ARCHIVADA)
                          select new Digitalizacion
                          {
                              DigitalizacionID = Dig.DigitalizacionID,
                              NumeroExpediente = Dig.NumeroExpediente,
                              Nombre = Dig.Nombre,
                              SolicitudID = Dig.SolicitudID,
                              TipoDocumentoID = Dig.TipoDocumentoID,
                              TipoDocumento = new TipoDocumento() { TipoDocumentoID = Dig.TipoDocumentoID ?? 0, Nombre = (TD != null && TD.Nombre != null ? TD.Nombre : "") },
                              Activo = Dig.Activo,
                              UsuarioCaptura = Dig.UsuarioCaptura,
                              UsuarioModifico = Dig.UsuarioModifico,
                              FechaCaptura = Dig.FechaCaptura,
                              FechaModifico = Dig.FechaModifico

                          };

            lstDigitalizacion = await lstDigi.ToListAsync();


            return lstDigitalizacion;
        }



        [HttpGet]
        [Route("GetTipoDocAValidar")]
        public async Task<ActionResult<IEnumerable<TipoDocumento>>> GetTipoDocAValidar()
        {
            List<TipoDocumento> lstTipos = new List<TipoDocumento>();

            var lstTD = from TD in _context.Set<TipoDocumento>()
                        where TD.Validar == 1
                        select new TipoDocumento
                        {
                            Abreviatura = TD.Abreviatura,
                            Nombre = TD.Nombre,
                            TipoDocumentoID = TD.TipoDocumentoID,
                            Activo = TD.Activo,
                            UsuarioCaptura = TD.UsuarioCaptura,
                            UsuarioModifico = TD.UsuarioModifico,
                            FechaCaptura = TD.FechaCaptura,
                            FechaModifico = TD.FechaModifico

                        };

            lstTipos = await lstTD.ToListAsync();


            return lstTipos;
        }




        //Anterior al 14/04/2023
        //[HttpGet]        
        //[Route("DigitalizacionPJ")]  //DigitalizacionPJ_CambiarEtiquetaEnProdComoLaAnterior        
        //public async Task<ActionResult<IEnumerable<DigitalizacionPJ>>> GetDigitalizacion(string numeroExpediente)
        //{
        //    //var digitalizacion = await _context.Digitalizacion.FindAsync(id);
        //    #region variables
        //    string Ruta = "C:\\CCLArchivos\\";
        //    string[] datos = numeroExpediente.Split('_');
        //    string sed = "";
        //    string anio = "";
        //    string servicio = "";
        //    string obs = "";
        //    int nofile = 0;
        //    BitacoraPJ BitPJ = new BitacoraPJ();
        //    List<DigitalizacionPJ> lstDigitalizacionPJ = new List<DigitalizacionPJ>();
        //    Int64 ResultID = 0;
        //    List<Digitalizacion> items;
        //    #endregion 

        //    try
        //    {
        //        try
        //        {
        //            sed = datos != null && datos.Length > 1 ? datos[2] : "";
        //            anio = datos != null && datos.Length >= 1 ? datos[1] : "";
        //            servicio = datos != null && datos.Length > 2 ? datos[3] : "";
        //        }
        //        catch { }

        //        Int16 SedeID = 0;
        //        SedeID = sed == "CL" ? Int16.Parse("4") : SedeID;
        //        SedeID = sed == "IR" ? Int16.Parse("3") : SedeID;
        //        SedeID = sed == "GT" ? Int16.Parse("2") : SedeID;
        //        SedeID = sed == "LN" ? Int16.Parse("1") : SedeID;
        //        //Registrar en bitacora

        //        //Obtener fecha de ultima audiencia donde esta debe ser mayor a 48 horas habiles
        //        var audiencia = from S in _context.Solicitud
        //                        join Aud in _context.Set<Audiencia>() on S.SolicitudID equals Aud.SolicitudID
        //                        where S.NumeroExpediente == numeroExpediente.Replace('_', '/')
        //                        where ((S.EstatusSolicitudID ?? 0) == (Int16)DBEstatusSolicitud.NO_CONCILIACION) || ((S.EstatusSolicitudID ?? 0) == (Int16)DBEstatusSolicitud.CONVENIO)
        //                        group Aud by true into r
        //                        select new Audiencia
        //                        {
        //                            FechaModifico = r.Max(z => z.FechaModifico)
        //                        };

        //        Audiencia A = new Audiencia();


        //        var lAud = await audiencia.ToListAsync();
        //        A = lAud.FirstOrDefault();

        //        Int16 cantidadDias = 2;
        //        int contador = 0;

        //        if (A != null && A.FechaModifico != null)
        //        {
        //            #region Revisar fecha de modificación de la resolución tenga 2 días habiles

        //            DateTime FechaMod = A.FechaModifico.Value;

        //            while (contador < 2)
        //            {
        //                bool EsDisponible = true;
        //                FechaMod = FechaMod.AddDays(1);
        //                //bool EsDisponible = await Helpers.DigitalizacionHelper.EsFechaDisponible(SedeID, FechaMod); //Int16.Parse(sed)

        //                #region Incrementar 2 días habiles para saber si ya pasaron

        //                DiaInhabil DI = new DiaInhabil();
        //                bool EsInhabil = true;
        //                var dias = from DIA in _context.DiaInhabil
        //                           join SED in _context.Set<Sede>() on DIA.SedeID equals SED.SedeID
        //                           where DIA.SedeID == SedeID && DIA.Activo == 1
        //                           where DIA.Fecha.Value.Year == FechaMod.Year && DIA.Fecha.Value.Month == FechaMod.Month && DIA.Fecha.Value.Day == FechaMod.Day
        //                           select new DiaInhabil()
        //                           {
        //                               SedeID = DIA.SedeID,
        //                               Sede = new Sede() { SedeID = DIA.SedeID },
        //                               Fecha = DIA.Fecha,
        //                               Activo = DIA.Activo,
        //                               Observaciones = DIA.Observaciones,
        //                               UsuarioCaptura = DIA.UsuarioCaptura,
        //                               FechaCaptura = DIA.FechaCaptura

        //                           };

        //                if (dias.Any())
        //                {
        //                    var lstcon = await dias.ToListAsync();
        //                    DI = lstcon.FirstOrDefault();

        //                }

        //                //Verifica Día Audiencia
        //                EsInhabil = Helpers.DigitalizacionHelper.VerificaDiaAudiencia(FechaMod, DI);
        //                EsDisponible = !EsInhabil;

        //                #endregion

        //                if (!EsDisponible) //!EsDisponible
        //                {
        //                    cantidadDias++;
        //                }
        //                else { contador++; }
        //            }

        //            #endregion fin revisar fecha

        //            //Verificar estatus del expediente y fecha de audiencia sea anterior a fecha actual

        //            if (A.FechaModifico.Value.AddDays(cantidadDias) < DateTime.Now)
        //            {

        //                items = await _context.Digitalizacion.FromSqlRaw("EXECUTE [dbo].[uspDigitalizacion] {0},{1},{2},{3},{4},{5},{6}  ", (Int16)DBAction.BUSCAR_TERCERA, ResultID, null, null, null, null, numeroExpediente.Replace('_', '/')).ToListAsync();

        //                if (items == null)
        //                {
        //                    try
        //                    {
        //                        obs = "no regreso registros ";

        //                        try
        //                        {
        //                            BitPJ.Anio = Int16.Parse(anio);
        //                            BitPJ.Fecha = DateTime.Now;
        //                            BitPJ.NumeroExpediente = numeroExpediente.Replace("_", "/");
        //                            BitPJ.Servicio = servicio;
        //                            BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJ.SedeID.ToString());
        //                            BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("GT") ? "2" : BitPJ.SedeID.ToString());
        //                            BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("IR") ? "3" : BitPJ.SedeID.ToString());
        //                            BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("CL") ? "4" : BitPJ.SedeID.ToString());
        //                            BitPJ.Usuario = "PJ";
        //                            BitPJ.Observaciones = obs;

        //                            _context.BitacoraPJ.Add(BitPJ);
        //                            await _context.SaveChangesAsync();

        //                        }
        //                        catch (Exception ex) { }
        //                    }
        //                    catch { }

        //                    return NotFound();
        //                }
        //                else
        //                {
        //                    string NombreDocumento = " - ";
        //                    foreach (Digitalizacion d in items)
        //                    {
        //                        DigitalizacionPJ Dpj = new DigitalizacionPJ();
        //                        Dpj.DigitalizacionID = d.DigitalizacionID;
        //                        Dpj.Orden = d.Orden;
        //                        Dpj.TipoDocumentoID = d.TipoDocumentoID;
        //                        Dpj.NumeroExpediente = d.NumeroExpediente;
        //                        Dpj.Nombre = d.Nombre;
        //                        //Dpj.Activo = d.Activo;

        //                        try
        //                        {

        //                            Dpj.Documento = System.IO.File.ReadAllBytes(Ruta + sed + "\\" + servicio + "\\" + anio + "\\" + numeroExpediente + "\\" + d.Nombre);
        //                            NombreDocumento = NombreDocumento + (!string.IsNullOrEmpty(d.Nombre) ? d.Nombre : "") + ", ";
        //                            lstDigitalizacionPJ.Add(Dpj);
        //                        }
        //                        catch (Exception ex)
        //                        {
        //                            nofile += 1;
        //                            Dpj.Documento = null;
        //                        }

        //                    }

        //                    obs = "numero de archivos consultados: " + items.Count() + " sin archivo: " + nofile + " " + NombreDocumento;
        //                    //NO USADO AddBitacoraPJ(anio, sed, servicio, numeroExpediente, obs );                    
        //                    try
        //                    {
        //                        BitPJ.Anio = Int16.Parse(anio);
        //                        BitPJ.Fecha = DateTime.Now;
        //                        BitPJ.NumeroExpediente = numeroExpediente.Replace("_", "/");
        //                        BitPJ.Servicio = servicio;
        //                        BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJ.SedeID.ToString());
        //                        BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("GT") ? "2" : BitPJ.SedeID.ToString());
        //                        BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("IR") ? "3" : BitPJ.SedeID.ToString());
        //                        BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("CL") ? "4" : BitPJ.SedeID.ToString());
        //                        BitPJ.Usuario = "PJ";
        //                        BitPJ.Observaciones = obs;

        //                        _context.BitacoraPJ.Add(BitPJ);
        //                        await _context.SaveChangesAsync();

        //                    }
        //                    catch (Exception ex) { }
        //                }

        //            }
        //            else
        //            {  //si la fecha esta dentro de los primeros 48 horas habiles de que se resolvio o mayor a la fecha actual
        //                DigitalizacionPJ Dpj = new DigitalizacionPJ();
        //                Dpj.DigitalizacionID = 0;
        //                Dpj.Orden = 0;
        //                Dpj.TipoDocumentoID = 0;
        //                Dpj.NumeroExpediente = numeroExpediente;
        //                Dpj.Nombre = "El expediente tiene menos de 48 horas resuelto " + numeroExpediente.Replace('_', '/');
        //                lstDigitalizacionPJ.Add(Dpj);

        //                obs = "El expediente tiene menos de 48 horas resuelto " + numeroExpediente.Replace('_', '/');
        //                //AddBitacoraPJ(anio, sed, servicio, numeroExpediente, obs );                    
        //                try
        //                {
        //                    BitPJ.Anio = Int16.Parse(anio);
        //                    BitPJ.Fecha = DateTime.Now;
        //                    BitPJ.NumeroExpediente = numeroExpediente.Replace("_", "/");
        //                    BitPJ.Servicio = servicio;
        //                    BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJ.SedeID.ToString());
        //                    BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("GT") ? "2" : BitPJ.SedeID.ToString());
        //                    BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("IR") ? "3" : BitPJ.SedeID.ToString());
        //                    BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("CL") ? "4" : BitPJ.SedeID.ToString());
        //                    BitPJ.Usuario = "PJ";
        //                    BitPJ.Observaciones = obs;

        //                    _context.BitacoraPJ.Add(BitPJ);
        //                    await _context.SaveChangesAsync();

        //                }
        //                catch (Exception ex) { }

        //            }
        //        }
        //        else
        //        {
        //            try
        //            {
        //                obs = "El Expediente no existe o no esta resuelto.";
        //                BitPJ.Anio = Int16.Parse(anio);
        //                BitPJ.Fecha = DateTime.Now;
        //                BitPJ.NumeroExpediente = numeroExpediente.Replace("_", "/");
        //                BitPJ.Servicio = servicio;
        //                BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJ.SedeID.ToString());
        //                BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("GT") ? "2" : BitPJ.SedeID.ToString());
        //                BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("IR") ? "3" : BitPJ.SedeID.ToString());
        //                BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("CL") ? "4" : BitPJ.SedeID.ToString());
        //                BitPJ.Usuario = "PJ";
        //                BitPJ.Observaciones = obs;

        //                _context.BitacoraPJ.Add(BitPJ);
        //                await _context.SaveChangesAsync();

        //            }
        //            catch (Exception ex) { }

        //            return NotFound();
        //        }


        //    }
        //    catch { }


        //    return lstDigitalizacionPJ;
        //}


        //[HttpGet]
        //[Route("DigitalizacionPJ")]  //{numeroExpediente}
        //public async Task<ActionResult<IEnumerable<DigitalizacionPJ>>> GetDigitalizacion(string numeroExpediente)
        //{
        //    //var digitalizacion = await _context.Digitalizacion.FindAsync(id);
        //    #region variables
        //    string Ruta = "C:\\CCLArchivos\\";
        //    string[] datos = numeroExpediente.Split('_');
        //    string sed = "";
        //    string anio = "";
        //    string servicio = "";
        //    string obs = "";
        //    int nofile = 0;
        //    BitacoraPJ BitPJ = new BitacoraPJ();
        //    BitacoraPJDet BitPJDet = new BitacoraPJDet();
        //    List<DigitalizacionPJ> lstDigitalizacionPJ = new List<DigitalizacionPJ>();
        //    Int64 ResultID = 0;
        //    List<Digitalizacion> items;
        //    #endregion 

        //    try
        //    {
        //        try
        //        {
        //            sed = datos != null && datos.Length > 1 ? datos[2] : "";
        //            anio = datos != null && datos.Length >= 1 ? datos[1] : "";
        //            servicio = datos != null && datos.Length > 2 ? datos[3] : "";
        //        }
        //        catch { }

        //        Int16 SedeID = 0;
        //        SedeID = sed == "CL" ? Int16.Parse("4") : SedeID;
        //        SedeID = sed == "IR" ? Int16.Parse("3") : SedeID;
        //        SedeID = sed == "GT" ? Int16.Parse("2") : SedeID;
        //        SedeID = sed == "LN" ? Int16.Parse("1") : SedeID;
        //        //Registrar en bitacora

        //        //Obtener fecha de ultima audiencia donde esta debe ser mayor a 48 horas habiles
        //        var audiencia = from S in _context.Solicitud
        //                        join Aud in _context.Set<Audiencia>() on S.SolicitudID equals Aud.SolicitudID
        //                        where S.NumeroExpediente == numeroExpediente.Replace('_', '/')
        //                        where ((S.EstatusSolicitudID ?? 0) == (Int16)DBEstatusSolicitud.NO_CONCILIACION) || ((S.EstatusSolicitudID ?? 0) == (Int16)DBEstatusSolicitud.CONVENIO)
        //                        group Aud by true into r
        //                        select new Audiencia
        //                        {
        //                            FechaModifico = r.Max(z => z.FechaModifico)
        //                        };

        //        Audiencia A = new Audiencia();


        //        var lAud = await audiencia.ToListAsync();
        //        A = lAud.FirstOrDefault();

        //        Int16 cantidadDias = 2;
        //        int contador = 0;

        //        if (A != null && A.FechaModifico != null)
        //        {
        //            #region Revisar fecha de modificación de la resolución tenga 2 días habiles

        //            DateTime FechaMod = A.FechaModifico.Value;

        //            while (contador < 2)
        //            {
        //                bool EsDisponible = true;
        //                FechaMod = FechaMod.AddDays(1);
        //                //bool EsDisponible = await Helpers.DigitalizacionHelper.EsFechaDisponible(SedeID, FechaMod); //Int16.Parse(sed)

        //                #region Incrementar 2 días habiles para saber si ya pasaron

        //                DiaInhabil DI = new DiaInhabil();
        //                bool EsInhabil = true;
        //                var dias = from DIA in _context.DiaInhabil
        //                           join SED in _context.Set<Sede>() on DIA.SedeID equals SED.SedeID
        //                           where DIA.SedeID == SedeID && DIA.Activo == 1
        //                           where DIA.Fecha.Value.Year == FechaMod.Year && DIA.Fecha.Value.Month == FechaMod.Month && DIA.Fecha.Value.Day == FechaMod.Day
        //                           select new DiaInhabil()
        //                           {
        //                               SedeID = DIA.SedeID,
        //                               Sede = new Sede() { SedeID = DIA.SedeID },
        //                               Fecha = DIA.Fecha,
        //                               Activo = DIA.Activo,
        //                               Observaciones = DIA.Observaciones,
        //                               UsuarioCaptura = DIA.UsuarioCaptura,
        //                               FechaCaptura = DIA.FechaCaptura

        //                           };

        //                if (dias.Any())
        //                {
        //                    var lstcon = await dias.ToListAsync();
        //                    DI = lstcon.FirstOrDefault();

        //                }

        //                //Verifica Día Audiencia
        //                EsInhabil = Helpers.DigitalizacionHelper.VerificaDiaAudiencia(FechaMod, DI);
        //                EsDisponible = !EsInhabil;

        //                #endregion

        //                if (!EsDisponible) //!EsDisponible
        //                {
        //                    cantidadDias++;
        //                }
        //                else { contador++; }

        //            }

        //            #endregion fin revisar fecha

        //            //Verificar estatus del expediente y fecha de audiencia sea anterior a fecha actual

        //            if (A.FechaModifico.Value.AddDays(cantidadDias) < DateTime.Now)
        //            {

        //                items = await _context.Digitalizacion.FromSqlRaw("EXECUTE [dbo].[uspDigitalizacion] {0},{1},{2},{3},{4},{5},{6}  ", (Int16)DBAction.BUSCAR_TERCERA, ResultID, null, null, null, null, numeroExpediente.Replace('_', '/')).ToListAsync();

        //                if (items == null)
        //                {
        //                    try
        //                    {
        //                        obs = "no regreso registros ";

        //                        try
        //                        {
        //                            BitPJ.Anio = Int16.Parse(anio);
        //                            BitPJ.Fecha = DateTime.Now;
        //                            BitPJ.NumeroExpediente = numeroExpediente.Replace("_", "/");
        //                            BitPJ.Servicio = servicio;
        //                            BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJ.SedeID.ToString());
        //                            BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("GT") ? "2" : BitPJ.SedeID.ToString());
        //                            BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("IR") ? "3" : BitPJ.SedeID.ToString());
        //                            BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("CL") ? "4" : BitPJ.SedeID.ToString());
        //                            BitPJ.Usuario = "PJ";
        //                            BitPJ.Observaciones = obs;

        //                            _context.BitacoraPJ.Add(BitPJ);
        //                            await _context.SaveChangesAsync();

        //                        }
        //                        catch (Exception ex) { }
        //                    }
        //                    catch { }

        //                    return NotFound();
        //                }
        //                else
        //                {

        //                    string NombreDocumento = "";
        //                    foreach (Digitalizacion d in items)
        //                    {
        //                        DigitalizacionPJ Dpj = new DigitalizacionPJ();
        //                        Dpj.DigitalizacionID = d.DigitalizacionID;
        //                        Dpj.Orden = d.Orden;
        //                        Dpj.TipoDocumentoID = d.TipoDocumentoID;
        //                        Dpj.NumeroExpediente = d.NumeroExpediente;
        //                        Dpj.Nombre = d.Nombre;
        //                        //Dpj.Activo = d.Activo;

        //                        try
        //                        {

        //                            Dpj.Documento = System.IO.File.ReadAllBytes(Ruta + sed + "\\" + servicio + "\\" + anio + "\\" + numeroExpediente + "\\" + d.Nombre);
        //                            NombreDocumento = NombreDocumento + (!string.IsNullOrEmpty(d.Nombre) ? d.Nombre : "") + ", ";
        //                            lstDigitalizacionPJ.Add(Dpj);
        //                        }
        //                        catch (Exception ex)
        //                        {
        //                            nofile += 1;
        //                            Dpj.Documento = null;
        //                        }

        //                    }

        //                    #region consultar solicitante
        //                    var solicitante = from S in _context.Solicitud
        //                                      join Soli in _context.Set<Solicitante>() on S.SolicitudID equals Soli.SolicitudID
        //                                      where S.NumeroExpediente == numeroExpediente.Replace('_', '/')

        //                                      select new Solicitante
        //                                      {
        //                                          SolicitanteID = Soli.SolicitanteID,
        //                                          SolicitudID = Soli.SolicitudID
        //                                      };
        //                    Solicitante solic = new Solicitante();
        //                    if (solicitante != null)
        //                    {
        //                        var lstSolic = await solicitante.ToListAsync();
        //                        solic = lstSolic.FirstOrDefault();
        //                    }

        //                    #endregion


        //                    BitacoraPJ BID = new BitacoraPJ();
        //                    obs = "numero de archivos consultados: " + items.Count() + " sin archivo: " + nofile + " - " + NombreDocumento;
        //                    //NO USADO AddBitacoraPJ(anio, sed, servicio, numeroExpediente, obs );                    
        //                    try
        //                    {
        //                        BitPJ.Anio = Int16.Parse(anio);
        //                        BitPJ.Fecha = DateTime.Now;
        //                        BitPJ.NumeroExpediente = numeroExpediente.Replace("_", "/");
        //                        BitPJ.Servicio = servicio;
        //                        BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJ.SedeID.ToString());
        //                        BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("GT") ? "2" : BitPJ.SedeID.ToString());
        //                        BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("IR") ? "3" : BitPJ.SedeID.ToString());
        //                        BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("CL") ? "4" : BitPJ.SedeID.ToString());
        //                        BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("PR") ? "5" : BitPJ.SedeID.ToString());
        //                        BitPJ.Usuario = "PJ";
        //                        BitPJ.SolicitanteID = (solic != null ? solic.SolicitanteID : Guid.Parse("00000000-0000-0000-0000-000000000000"));
        //                        BitPJ.Observaciones = obs;
        //                        BitPJ.CantidadArchivos = (Int16)items.Count();
        //                        BitPJ.CantidadSinArchivos = (Int16)nofile;
        //                        BitPJ.NombreDocumento = NombreDocumento;

        //                        _context.BitacoraPJ.Add(BitPJ);
        //                        await _context.SaveChangesAsync();

        //                        BID = _context.BitacoraPJ.OrderByDescending(x => x.BitacoraPJID).FirstOrDefault();
        //                    }
        //                    catch (Exception ex) { }

        //                    #region Agregar la Lista de Expedientes No Conciliados del Solicitante distintos al consultado

        //                    #region obtener solicitante

        //                    if (solicitante != null)
        //                    {

        //                        if (solic != null)
        //                        {
        //                            var OtrosExpedientes = from S in _context.Solicitud
        //                                                   join Soli in _context.Set<Solicitante>() on S.SolicitudID equals Soli.SolicitudID
        //                                                   join Aud in _context.Set<Audiencia>() on S.SolicitudID equals Aud.SolicitudID
        //                                                   join Dig in _context.Set<Digitalizacion>() on S.SolicitudID equals Dig.SolicitudID
        //                                                   where Soli.SolicitanteID == solic.SolicitanteID && S.NumeroExpediente != numeroExpediente.Replace('_', '/') && S.Activo == 1
        //                                                   where (Aud.EstatusAudienciaID == (Int16)DBEstatusAudiencia.NO_CONCILIADA)
        //                                                   where Dig.TipoDocumentoID == (Int16)DBNombreDocumento.CONVENIO_NO_CONCILIA && Dig.Activo == 1

        //                                                   select new Digitalizacion
        //                                                   {
        //                                                       DigitalizacionID = Dig.DigitalizacionID,
        //                                                       SolicitudID = Dig.SolicitudID,
        //                                                       NumeroExpediente = Dig.NumeroExpediente,
        //                                                       Nombre = Dig.Nombre,
        //                                                       Activo = Dig.Activo,
        //                                                       TipoDocumentoID = Dig.TipoDocumentoID,
        //                                                       Orden = Dig.Orden
        //                                                   };

        //                            var lstExp = await OtrosExpedientes.ToListAsync();
        //                            nofile = 0;

        //                            if (lstExp != null)
        //                            {
        //                                foreach (Digitalizacion d in lstExp)
        //                                {
        //                                    NombreDocumento = String.Empty;
        //                                    numeroExpediente = d.NumeroExpediente.Replace('/', '_');
        //                                    datos = numeroExpediente.Split('_');
        //                                    try
        //                                    {
        //                                        sed = datos != null && datos.Length > 1 ? datos[2] : "";
        //                                        anio = datos != null && datos.Length >= 1 ? datos[1] : "";
        //                                        servicio = datos != null && datos.Length > 2 ? datos[3] : "";
        //                                    }
        //                                    catch { }

        //                                    SedeID = 0;
        //                                    SedeID = sed == "CL" ? Int16.Parse("4") : SedeID;
        //                                    SedeID = sed == "IR" ? Int16.Parse("3") : SedeID;
        //                                    SedeID = sed == "GT" ? Int16.Parse("2") : SedeID;
        //                                    SedeID = sed == "LN" ? Int16.Parse("1") : SedeID;
        //                                    SedeID = sed == "PR" ? Int16.Parse("5") : SedeID;

        //                                    DigitalizacionPJ Dpj = new DigitalizacionPJ();
        //                                    Dpj.DigitalizacionID = d.DigitalizacionID;
        //                                    Dpj.Orden = d.Orden;
        //                                    Dpj.TipoDocumentoID = d.TipoDocumentoID;
        //                                    Dpj.NumeroExpediente = d.NumeroExpediente;
        //                                    Dpj.Nombre = d.Nombre;
        //                                    //Dpj.Activo = d.Activo;

        //                                    try
        //                                    {
        //                                        Dpj.Documento = System.IO.File.ReadAllBytes(Ruta + sed + "\\" + servicio + "\\" + anio + "\\" + numeroExpediente + "\\" + d.Nombre);
        //                                        NombreDocumento = NombreDocumento + (!string.IsNullOrEmpty(d.Nombre) ? d.Nombre : "") + ", ";
        //                                        lstDigitalizacionPJ.Add(Dpj);
        //                                    }
        //                                    catch (Exception ex)
        //                                    {
        //                                        nofile += 1;
        //                                        Dpj.Documento = null;
        //                                    }

        //                                    obs = "numero de archivos consultados: " + OtrosExpedientes.Count() + " sin archivo: " + nofile + " - " + NombreDocumento;
        //                                    try
        //                                    {
        //                                        BitPJDet.BitacoraPJDetID = 0;
        //                                        BitPJDet.BitacoraPJID = BID.BitacoraPJID;
        //                                        BitPJDet.Anio = Int16.Parse(anio);
        //                                        BitPJDet.NumeroExpediente = numeroExpediente.Replace("_", "/");
        //                                        BitPJDet.Servicio = servicio;
        //                                        BitPJDet.SedeID = SedeID; //Int16.Parse(BitPJDet.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJDet.SedeID.ToString());                                               
        //                                        BitPJDet.Usuario = "PJ";
        //                                        BitPJDet.Observaciones = obs;
        //                                        BitPJDet.CantidadArchivos = (Int16)OtrosExpedientes.Count();
        //                                        BitPJDet.CantidadSinArchivos = (Int16)nofile;
        //                                        BitPJDet.NombreDocumento = NombreDocumento;

        //                                        _context.BitacoraPJDet.Add(BitPJDet); //BitacoraPJPruebaDet
        //                                        await _context.SaveChangesAsync();

        //                                    }
        //                                    catch (Exception ex) { }

        //                                }

        //                            }

        //                        }
        //                    }
        //                    #endregion

        //                    #endregion


        //                }

        //            }
        //            else
        //            {  //si la fecha esta dentro de los primeros 48 horas habiles de que se resolvio o mayor a la fecha actual
        //                DigitalizacionPJ Dpj = new DigitalizacionPJ();
        //                Dpj.DigitalizacionID = 0;
        //                Dpj.Orden = 0;
        //                Dpj.TipoDocumentoID = 0;
        //                Dpj.NumeroExpediente = numeroExpediente;
        //                Dpj.Nombre = "El expediente tiene menos de 48 horas resuelto " + numeroExpediente.Replace('_', '/');
        //                lstDigitalizacionPJ.Add(Dpj);

        //                obs = "El expediente tiene menos de 48 horas resuelto " + numeroExpediente.Replace('_', '/');
        //                //AddBitacoraPJ(anio, sed, servicio, numeroExpediente, obs );                    
        //                try
        //                {
        //                    BitPJ.Anio = Int16.Parse(anio);
        //                    BitPJ.Fecha = DateTime.Now;
        //                    BitPJ.NumeroExpediente = numeroExpediente.Replace("_", "/");
        //                    BitPJ.Servicio = servicio;
        //                    BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJ.SedeID.ToString());
        //                    BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("GT") ? "2" : BitPJ.SedeID.ToString());
        //                    BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("IR") ? "3" : BitPJ.SedeID.ToString());
        //                    BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("CL") ? "4" : BitPJ.SedeID.ToString());
        //                    BitPJ.Usuario = "PJ";
        //                    BitPJ.Observaciones = obs;

        //                    _context.BitacoraPJ.Add(BitPJ);
        //                    await _context.SaveChangesAsync();

        //                }
        //                catch (Exception ex) { }

        //            }
        //        }
        //        else
        //        {
        //            try
        //            {
        //                obs = "El Expediente no existe o no esta resuelto.";
        //                BitPJ.Anio = Int16.Parse(anio);
        //                BitPJ.Fecha = DateTime.Now;
        //                BitPJ.NumeroExpediente = numeroExpediente.Replace("_", "/");
        //                BitPJ.Servicio = servicio;
        //                BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJ.SedeID.ToString());
        //                BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("GT") ? "2" : BitPJ.SedeID.ToString());
        //                BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("IR") ? "3" : BitPJ.SedeID.ToString());
        //                BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("CL") ? "4" : BitPJ.SedeID.ToString());
        //                BitPJ.Usuario = "PJ";
        //                BitPJ.Observaciones = obs;

        //                _context.BitacoraPJ.Add(BitPJ);
        //                await _context.SaveChangesAsync();

        //            }
        //            catch (Exception ex) { }

        //            return NotFound();
        //        }


        //    }
        //    catch { }


        //    return lstDigitalizacionPJ;
        //}


        //11-02-2025 --se reestructura y añaden mensajes---
        [HttpGet]
        [Route("DigitalizacionPJ")]
        public async Task<ActionResult<IEnumerable<DigitalizacionPJ>>> GetDigitalizacion(string numeroExpediente)
        {
            string rutaBase = "C:\\CCLArchivos\\";
            var datos = numeroExpediente.Split('_');

            string anio = datos[1];
            string sedeCodigo = datos[2];
            string servicio = datos.Length > 3 ? datos[3] : "";
            int archivosSinDocumento = 0;
            DigitalizacionPJ Dpj = new DigitalizacionPJ();
            List<DigitalizacionPJ> lstDigitalizacionPJ = new List<DigitalizacionPJ>();


            short sedeID = sedeCodigo switch
            {
                "PR" => 5,
                "CL" => 4,
                "IR" => 3,
                "GT" => 2,
                "LN" => 1,
                _ => 0
            };

            // Validación del formato del número de expediente utilizando una expresión regular.
            if (!expedienteRegex.IsMatch(numeroExpediente))
            {
                await RegistrarBitacora(anio, sedeID, servicio, numeroExpediente, "El formato del expediente no es válido");// Si el formato no es válido, se registra en la bitácora y se responde con un error.
                return BadRequest(new { message = "El formato del expediente no es válido. Debe ser: 00012/2025/LN/SCL" });
            }

            // Consulta para obtener la última fecha de modificación del expediente y verificar su estatus.
            var audiencia = await (from S in _context.Solicitud
                                   join Aud in _context.Audiencia on S.SolicitudID equals Aud.SolicitudID
                                   where S.NumeroExpediente == numeroExpediente.Replace('_', '/')
                                   && ((S.EstatusSolicitudID ?? 0) == (int)DBEstatusSolicitud.NO_CONCILIACION
                                       || (S.EstatusSolicitudID ?? 0) == (int)DBEstatusSolicitud.CONVENIO)
                                   group Aud by true into r
                                   select new { FechaModifico = r.Max(z => z.FechaModifico) })
                                   .FirstOrDefaultAsync();

            // Si no se encontró una fecha de modificación, se devuelve un error.
            if (audiencia?.FechaModifico == null)
            {
                await RegistrarBitacora(anio, sedeID, servicio, numeroExpediente, "El expediente no existe o no esta resuelto.");
                return BadRequest(new { message = "El expediente no existe o no esta resuelto." });
            }

            DateTime fechaModificada = audiencia.FechaModifico.Value;
            int diasHabiles = 2; // Se definirán 2 días hábiles para la validación.
            int contador = 0;

            // Bucle para verificar si los días son hábiles (saltándose días inhábiles).
            while (contador < diasHabiles)
            {
                fechaModificada = fechaModificada.AddDays(1);
                bool esInhabil = await _context.DiaInhabil
                                    .AnyAsync(d => d.SedeID == sedeID && d.Fecha == fechaModificada && d.Activo == 1);
                if (!esInhabil) contador++;
            }

            // Si el expediente no ha pasado los 2 días hábiles requeridos, se devuelve un error.
            if (fechaModificada.AddDays(diasHabiles) >=   DateTime.Now )
            {
                await RegistrarBitacora(anio, sedeID, servicio, numeroExpediente, "El expediente tiene menos de 48 horas de haber sido resuelto.");
                return BadRequest(new { message = "El expediente " + numeroExpediente.Replace('_', '/') + " tiene menos de 48 horas de haber sido resuelto" });
            }

            // Ejecución de un procedimiento almacenado para obtener los documentos asociados al expediente.
            var documentos = await _context.Digitalizacion
                .FromSqlRaw("EXECUTE [dbo].[uspDigitalizacion] {0},{1},{2},{3},{4},{5},{6}",
                    (int)DBAction.BUSCAR_TERCERA, 0, null, null, null, null, numeroExpediente.Replace('_', '/'))
                .ToListAsync();

            // Si no se encontraron documentos, se registra el error y se responde con un mensaje.
            if (documentos == null || !documentos.Any())
            {
                await RegistrarBitacora(anio, sedeID, servicio, numeroExpediente, "El expediente ya tiene resolución, pero no se tienen documentos registrados");
                return BadRequest(new { message = "El expediente ya tienen resolución, pero no se tiene documentos registrados" });
            }

            // Iteración sobre los documentos encontrados para generar un resultado con los archivos.
            var resultado = new List<DigitalizacionPJ>();
            string nombresDocumentosConArchivo = "";
            string nombresDocumentosSinArchivo = "";

            foreach (var doc in documentos)
            {
                try
                {
                    string rutaArchivo = (rutaBase + sedeCodigo + "\\" + servicio + "\\" + anio + "\\" + numeroExpediente + "\\" + doc.Nombre);  //Path.Combine(rutaBase, sedeCodigo, servicio, anio, numeroExpediente, doc.Nombre);

                    // Verificación si el archivo existe
                    if (System.IO.File.Exists(rutaArchivo))
                    {
                        // Si el archivo existe, se lee y se agrega al resultado
                        resultado.Add(new DigitalizacionPJ
                        {
                            DigitalizacionID = doc.DigitalizacionID,
                            Orden = doc.Orden,
                            TipoDocumentoID = doc.TipoDocumentoID,
                            NumeroExpediente = doc.NumeroExpediente,
                            Nombre = doc.Nombre,
                            Documento = System.IO.File.ReadAllBytes(rutaArchivo) // Lectura del archivo en bytes.
                        });
                        nombresDocumentosConArchivo += doc.Nombre + ", "; // Se va acumulando el nombre de los documentos procesados
                    }
                    else
                    {
                        // Si el archivo no existe, incrementar el contador de archivos no encontrados
                        archivosSinDocumento++;
                        nombresDocumentosSinArchivo += doc.Nombre + ", ";
                        // Aquí podrías agregar un mensaje o alguna acción adicional para registrar este caso
                        // Ejemplo: Registrar en la bitácora que no se encontró el archivo
                        //await RegistrarBitacora(anio, sedeID, servicio, numeroExpediente, $"No se encontró el archivo: {doc.Nombre}");
                    }
                }
                catch (Exception ex)
                {
                    archivosSinDocumento++;// Se incrementa el contador si ocurre un error al leer el archivo.
                }
            }



            #region consultar solicitante
            var solicitante = from S in _context.Solicitud
                              join Soli in _context.Set<Solicitante>() on S.SolicitudID equals Soli.SolicitudID
                              where S.NumeroExpediente == numeroExpediente.Replace('_', '/')

                              select new Solicitante
                              {
                                  SolicitanteID = Soli.SolicitanteID,
                                  SolicitudID = Soli.SolicitudID
                              };
            Solicitante solic = new Solicitante();
            if (solicitante != null)
            {
                var lstSolic = await solicitante.ToListAsync();
                solic = lstSolic.FirstOrDefault();
            }
            #endregion

            #region Agregar la Lista de Expedientes No Conciliados del Solicitante distintos al consultado

            #region obtener solicitante

            if (solicitante != null)
            {
                if (solic != null)
                {
                    var OtrosExpedientes = from S in _context.Solicitud
                                           join Soli in _context.Set<Solicitante>() on S.SolicitudID equals Soli.SolicitudID
                                           join Aud in _context.Set<Audiencia>() on S.SolicitudID equals Aud.SolicitudID
                                           join Dig in _context.Set<Digitalizacion>() on S.SolicitudID equals Dig.SolicitudID
                                           where Soli.SolicitanteID == solic.SolicitanteID && S.NumeroExpediente != numeroExpediente.Replace('_', '/') && S.Activo == 1
                                           where (Aud.EstatusAudienciaID == (Int16)DBEstatusAudiencia.NO_CONCILIADA)
                                           where Dig.TipoDocumentoID == (Int16)DBNombreDocumento.CONVENIO_NO_CONCILIA && Dig.Activo == 1

                                           select new Digitalizacion
                                           {
                                               DigitalizacionID = Dig.DigitalizacionID,
                                               SolicitudID = Dig.SolicitudID,
                                               NumeroExpediente = Dig.NumeroExpediente,
                                               Nombre = Dig.Nombre,
                                               Activo = Dig.Activo,
                                               TipoDocumentoID = Dig.TipoDocumentoID,
                                               Orden = Dig.Orden
                                           };

                    var otrosDocumentos = await OtrosExpedientes.ToListAsync();
                    //nofile = 0;



                    foreach (var doc1 in otrosDocumentos)
                    {
                        try
                        {
                            string rutaArchivo = (rutaBase + doc1.NumeroExpediente.Split('/')[2] + "\\" + doc1.NumeroExpediente.Split('/')[3] + "\\" + doc1.NumeroExpediente.Split('/')[1] + "\\" + doc1.NumeroExpediente.Replace('/' ,'_') + "\\" + doc1.Nombre);  //Path.Combine(rutaBase, sedeCodigo, servicio, anio, numeroExpediente, doc.Nombre);

                            // Verificación si el archivo existe
                            if (System.IO.File.Exists(rutaArchivo))
                            {
                                // Si el archivo existe, se lee y se agrega al resultado
                                resultado.Add(new DigitalizacionPJ
                                {
                                    DigitalizacionID = doc1.DigitalizacionID,
                                    Orden = doc1.Orden,
                                    TipoDocumentoID = doc1.TipoDocumentoID,
                                    NumeroExpediente = doc1.NumeroExpediente,
                                    Nombre = doc1.Nombre,
                                    Documento = System.IO.File.ReadAllBytes(rutaArchivo) // Lectura del archivo en bytes.
                                });
                                nombresDocumentosConArchivo += doc1.Nombre + ", "; // Se va acumulando el nombre de los documentos procesados
                            }
                            else
                            {
                                // Si el archivo no existe, incrementar el contador de archivos no encontrados
                                archivosSinDocumento++;
                                nombresDocumentosSinArchivo += doc1.Nombre + ", ";
                                // Aquí podrías agregar un mensaje o alguna acción adicional para registrar este caso
                                // Ejemplo: Registrar en la bitácora que no se encontró el archivo
                                //await RegistrarBitacora(anio, sedeID, servicio, numeroExpediente, $"No se encontró el archivo: {doc.Nombre}");
                            }
                        }
                        catch (Exception ex)
                        {
                            archivosSinDocumento++;// Se incrementa el contador si ocurre un error al leer el archivo.
                        }
                    }





                }

            }
            #endregion

            #endregion

            if (archivosSinDocumento == documentos.Count)
            {
                await RegistrarBitacora(anio, sedeID, servicio, numeroExpediente, "No se pudieron cargar los documentos.");

                return BadRequest(new { message = "No se pudieron cargar los documentos." });
            }

            string observaciones = $"Número de archivos consultados: {documentos.Count}, sin archivo: {archivosSinDocumento}, Documentos con archivo: {nombresDocumentosConArchivo} +  Documentos sin archivo: {nombresDocumentosSinArchivo}";
            await RegistrarBitacora(anio, sedeID, servicio, numeroExpediente, observaciones);

            return resultado; // Se devuelve la lista de documentos digitalizados encontrados.
        }


      


        [HttpGet]
        [Route("DigitalizacionCitado/{numeroExpediente}/{DigitalizacionID}")]
        public async Task<ActionResult<Documento>> GetDigitalizacionCitado(string numeroExpediente, Int64 DigitalizacionID)
        {
            string rutaBase = "C:\\CCLArchivos\\";
            var datos = numeroExpediente.Split('_');

            string anio = datos[1];
            string sedeCodigo = datos[2];
            string servicio = datos.Length > 3 ? datos[3] : "";  
            Documento Ddoc = new Documento();
       


            short sedeID = sedeCodigo switch
            {
                "PR" => 5,
                "CL" => 4,
                "IR" => 3,
                "GT" => 2,
                "LN" => 1,
                _ => 0
            };

            // Validación del formato del número de expediente utilizando una expresión regular.
            if (!expedienteRegex.IsMatch(numeroExpediente))
            {
                await RegistrarBitacora(anio, sedeID, servicio, numeroExpediente, "El formato del expediente no es válido");// Si el formato no es válido, se registra en la bitácora y se responde con un error.
                return BadRequest(new { message = "El formato del expediente no es válido. Debe ser: 00012/2025/LN/SCL" });
            }

            // Consulta para obtener la última fecha de modificación del expediente y verificar su estatus.
            var d = await (from S in _context.Solicitud
                                   join Dig in _context.Digitalizacion on S.SolicitudID equals Dig.SolicitudID
                                   where S.NumeroExpediente == numeroExpediente.Replace('_', '/')
                                         && Dig.DigitalizacionID == DigitalizacionID 
                                         //&& Dig.TipoDocumentoID == 29
                                         && Dig.Activo == 1
                                   select new { S, Dig }) // Puedes ajustar esto si solo quieres S o Dig
                                  .FirstOrDefaultAsync();
     


            try
            {
                if (d != null)
                {
                    string rutaArchivo = (rutaBase + sedeCodigo + "\\" + servicio + "\\" + anio + "\\" + numeroExpediente + "\\" + d.Dig.Nombre);  //Path.Combine(rutaBase, sedeCodigo, servicio, anio, numeroExpediente, doc.Nombre);

                    if (System.IO.File.Exists(rutaArchivo))
                    {
                        {
                            if (d != null)
                            {
                                Ddoc = new Documento
                                {
                                    TipoDocumentoID = d.Dig.TipoDocumentoID,
                                    RutaDocumento = rutaArchivo,
                                    NombreDocumento = d.Dig.Nombre,
                                    Doc = System.IO.File.ReadAllBytes(rutaArchivo),
                                    Observaciones = d.Dig.NumeroExpediente
                                };
                            }
                            else
                            {
                                // El registro no fue encontrado en la base de datos
                                // Puedes inicializar con valores por defecto o dejarlo como null
                                Ddoc = new Documento
                                {
                                    RutaDocumento = rutaArchivo,
                                    NombreDocumento = System.IO.Path.GetFileName(rutaArchivo),
                                    Observaciones = "No se encontró información en base de datos."
                                };
                            }
                        }
                    }

                }
                else
                {
                    // Manejo cuando no se encuentra el expediente o digitalización
                    throw new Exception("No se encontró el expediente o digitalización especificada.");
                }
                
            }
            catch (Exception ex)
            {
            }            

        
            return Ddoc; // Se devuelve la lista de documentos digitalizados encontrados.
        }

        private async Task RegistrarBitacora(string anio, short sedeID, string servicio, string numeroExpediente, string observaciones)
        {
            var bitacora = new BitacoraPJ
            {
                Anio = short.Parse(anio),
                Fecha = DateTime.Now,
                NumeroExpediente = numeroExpediente.Replace("_", "/"),
                Servicio = servicio,
                SedeID = sedeID,
                Usuario = "PJ",
                Observaciones = observaciones
            };
            _context.BitacoraPJ.Add(bitacora);
            await _context.SaveChangesAsync();
        }



        //public async Task<bool> EsFechaDisponible(Int16 SedeID, DateTime Fecha)
        //{

        //    bool EsInhabil = true;

        //    try
        //    {
        //        //si es fecha menor a la del día no es valida
        //        if (Fecha >= DateTime.Now.Date)
        //        {
        //            DiaInhabil DI = new DiaInhabil();

        //            //DI = await Http.GetJsonAsync<DiaInhabil>("DiaInhabil/v1/GetDiaInhabilCatalogPorSedeFecha/" + SedeID.ToString() + "/" + Fecha.Year.ToString() + "/" + Fecha.Month.ToString() + "/" + Fecha.Day.ToString());
        //            var dias = from DIA in _context.DiaInhabil
        //                       join SED in _context.Set<Sede>() on DIA.SedeID equals SED.SedeID
        //                       where DIA.SedeID == SedeID && DIA.Activo == true
        //                       where DIA.Fecha.Value.Year == Fecha.Year && DIA.Fecha.Value.Month == Fecha.Month && DIA.Fecha.Value.Day == Fecha.Day
        //                       select new DiaInhabil()
        //                       {
        //                           SedeID = DIA.SedeID,
        //                           Fecha = DIA.Fecha,
        //                           Activo = DIA.Activo,
        //                           Observaciones = DIA.Observaciones,
        //                           UsuarioCaptura = DIA.UsuarioCaptura,
        //                           FechaCaptura = DIA.FechaCaptura

        //                       };

        //            if (dias.Any())
        //            {
        //                var lstcon = await dias.ToListAsync();
        //                DI = lstcon.FirstOrDefault();

        //            }


        //            //Verifica Día Audiencia
        //            EsInhabil = Helpers.DigitalizacionHelper.VerificaDiaAudiencia(Fecha, DI);
        //            Fecha = EsInhabil ? Fecha.AddDays(1) : Fecha;


        //            if ((Fecha.DayOfWeek == DayOfWeek.Saturday) || (Fecha.DayOfWeek == DayOfWeek.Sunday))
        //            {
        //                EsInhabil = true;
        //            }

        //        }

        //    }
        //    catch (Exception ex) { }
        //    return !EsInhabil;

        //}



        // PUT: api/Digitalizacion/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDigitalizacion(long id, Digitalizacion digitalizacion)
        {
            if (id != digitalizacion.DigitalizacionID)
            {
                return BadRequest();
            }

            _context.Entry(digitalizacion).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DigitalizacionExists(id))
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

        // POST: api/Digitalizacion
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Digitalizacion>> PostDigitalizacion(Digitalizacion digitalizacion)
        {
            if (digitalizacion.DigitalizacionID > 0)
            {
                _context.Entry(digitalizacion).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetDigitalizacion", new { id = digitalizacion.DigitalizacionID }, digitalizacion);
            }
            else
            {
                _context.Digitalizacion.Add(digitalizacion);
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetDigitalizacion", new { id = digitalizacion.DigitalizacionID }, digitalizacion);
            }
        }

        // DELETE: api/Digitalizacion/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDigitalizacion(long id)
        {
            var digitalizacion = await _context.Digitalizacion.FindAsync(id);
            if (digitalizacion == null)
            {
                return NotFound();
            }

            _context.Digitalizacion.Remove(digitalizacion);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DigitalizacionExists(long id)
        {
            return _context.Digitalizacion.Any(e => e.DigitalizacionID == id);
        }
    }
}
