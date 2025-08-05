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
    public class DigitalizacionPruebaController : ControllerBase
    {

        private readonly CCLContext _context;

        public DigitalizacionPruebaController(CCLContext context)
        {
            _context = context;
        }

        //[HttpGet("{numeroExpediente}")]
        [HttpGet]
        //[Route("DigitalizacionPJ")]
        [Route("DigitalizacionPJ")]  //DigitalizacionPJ_CambiarEtiquetaEnProdComoLaAnterior

        //public async Task<ActionResult<IEnumerable<DigitalizacionPJ>>> GetDigitalizacion(string numeroExpediente)
        public async Task<ActionResult<IEnumerable<DigitalizacionPJ>>> GetDigitalizacion(string numeroExpediente)
        {
            //var digitalizacion = await _context.Digitalizacion.FindAsync(id);
            #region variables
            string Ruta = "C:\\CCLArchivos\\";
            string[] datos = numeroExpediente.Split('_');
            string sed = "";
            string anio = "";
            string servicio = "";
            string obs = "";
            int nofile = 0;
            BitacoraPJ BitPJ = new BitacoraPJ();
            List<DigitalizacionPJ> lstDigitalizacionPJ = new List<DigitalizacionPJ>();
            Int64 ResultID = 0;
            List<Digitalizacion> items;
            #endregion 

            try
            {
                try
                {
                    sed = datos != null && datos.Length > 1 ? datos[2] : "";
                    anio = datos != null && datos.Length >= 1 ? datos[1] : "";
                    servicio = datos != null && datos.Length > 2 ? datos[3] : "";
                }
                catch { }

                Int16 SedeID = 0;
                SedeID = sed == "CL" ? Int16.Parse("4") : SedeID;
                SedeID = sed == "IR" ? Int16.Parse("3") : SedeID;
                SedeID = sed == "GT" ? Int16.Parse("2") : SedeID;
                SedeID = sed == "LN" ? Int16.Parse("1") : SedeID;
                //Registrar en bitacora

                //Obtener fecha de ultima audiencia donde esta debe ser mayor a 48 horas habiles
                var audiencia = from S in _context.Solicitud
                                join Aud in _context.Set<Audiencia>() on S.SolicitudID equals Aud.SolicitudID
                                where S.NumeroExpediente == numeroExpediente.Replace('_', '/')
                                where ((S.EstatusSolicitudID ?? 0) == (Int16)DBEstatusSolicitud.NO_CONCILIACION) || ((S.EstatusSolicitudID ?? 0) == (Int16)DBEstatusSolicitud.CONVENIO)
                                group Aud by true into r
                                select new Audiencia
                                {
                                    FechaModifico = r.Max(z => z.FechaModifico)
                                };

                Audiencia A = new Audiencia();


                var lAud = await audiencia.ToListAsync();
                A = lAud.FirstOrDefault();

                Int16 cantidadDias = 2;
                int contador = 0;

                if (A != null && A.FechaModifico != null)
                {
                    #region Revisar fecha de modificación de la resolución tenga 2 días habiles

                    DateTime FechaMod = A.FechaModifico.Value;

                    while (contador < 2)
                    {
                        bool EsDisponible = true;
                        FechaMod = FechaMod.AddDays(1);
                        //bool EsDisponible = await Helpers.DigitalizacionHelper.EsFechaDisponible(SedeID, FechaMod); //Int16.Parse(sed)

                        #region Incrementar 2 días habiles para saber si ya pasaron

                        DiaInhabil DI = new DiaInhabil();
                        bool EsInhabil = true;
                        var dias = from DIA in _context.DiaInhabil
                                   join SED in _context.Set<Sede>() on DIA.SedeID equals SED.SedeID
                                   where DIA.SedeID == SedeID && DIA.Activo == 1
                                   where DIA.Fecha.Value.Year == FechaMod.Year && DIA.Fecha.Value.Month == FechaMod.Month && DIA.Fecha.Value.Day == FechaMod.Day
                                   select new DiaInhabil()
                                   {
                                       SedeID = DIA.SedeID,
                                       Sede = new Sede() { SedeID = DIA.SedeID },
                                       Fecha = DIA.Fecha,
                                       Activo = DIA.Activo,
                                       Observaciones = DIA.Observaciones,
                                       UsuarioCaptura = DIA.UsuarioCaptura,
                                       FechaCaptura = DIA.FechaCaptura

                                   };

                        if (dias.Any())
                        {
                            var lstcon = await dias.ToListAsync();
                            DI = lstcon.FirstOrDefault();

                        }

                        //Verifica Día Audiencia
                        EsInhabil = Helpers.DigitalizacionHelper.VerificaDiaAudiencia(FechaMod, DI);
                        EsDisponible = !EsInhabil;

                        #endregion

                        if (!EsDisponible) //!EsDisponible
                        {
                            cantidadDias++;
                        }
                        else { contador++; }
                    }

                    #endregion fin revisar fecha

                    //Verificar estatus del expediente y fecha de audiencia sea anterior a fecha actual

                    if (A.FechaModifico.Value.AddDays(cantidadDias) < DateTime.Now)
                    {

                        items = await _context.Digitalizacion.FromSqlRaw("EXECUTE [dbo].[uspDigitalizacion] {0},{1},{2},{3},{4},{5},{6}  ", (Int16)DBAction.BUSCAR_TERCERA, ResultID, null, null, null, null, numeroExpediente.Replace('_', '/')).ToListAsync();

                        if (items == null)
                        {
                            try
                            {
                                obs = "no regreso registros ";

                                try
                                {
                                    BitPJ.Anio = Int16.Parse(anio);
                                    BitPJ.Fecha = DateTime.Now;
                                    BitPJ.NumeroExpediente = numeroExpediente.Replace("_", "/");
                                    BitPJ.Servicio = servicio;
                                    BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJ.SedeID.ToString());
                                    BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("GT") ? "2" : BitPJ.SedeID.ToString());
                                    BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("IR") ? "3" : BitPJ.SedeID.ToString());
                                    BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("CL") ? "4" : BitPJ.SedeID.ToString());
                                    BitPJ.Usuario = "PJ";
                                    BitPJ.Observaciones = obs;

                                    _context.BitacoraPJ.Add(BitPJ);
                                    await _context.SaveChangesAsync();

                                }
                                catch (Exception ex) { }
                            }
                            catch { }

                            return NotFound();
                        }
                        else
                        {
                            string NombreDocumento = " - ";
                            foreach (Digitalizacion d in items)
                            {
                                DigitalizacionPJ Dpj = new DigitalizacionPJ();
                                Dpj.DigitalizacionID = d.DigitalizacionID;
                                Dpj.Orden = d.Orden;
                                Dpj.TipoDocumentoID = d.TipoDocumentoID;
                                Dpj.NumeroExpediente = d.NumeroExpediente;
                                Dpj.Nombre = d.Nombre;
                                //Dpj.Activo = d.Activo;

                                try
                                {

                                    Dpj.Documento = System.IO.File.ReadAllBytes(Ruta + sed + "\\" + servicio + "\\" + anio + "\\" + numeroExpediente + "\\" + d.Nombre);
                                    NombreDocumento = NombreDocumento + (!string.IsNullOrEmpty(d.Nombre) ? d.Nombre : "") + ", ";
                                    lstDigitalizacionPJ.Add(Dpj);
                                }
                                catch (Exception ex)
                                {
                                    nofile += 1;
                                    Dpj.Documento = null;
                                }

                            }

                            obs = "numero de archivos consultados: " + items.Count() + " sin archivo: " + nofile + " " + NombreDocumento;
                            //NO USADO AddBitacoraPJ(anio, sed, servicio, numeroExpediente, obs );                    
                            try
                            {
                                BitPJ.Anio = Int16.Parse(anio);
                                BitPJ.Fecha = DateTime.Now;
                                BitPJ.NumeroExpediente = numeroExpediente.Replace("_", "/");
                                BitPJ.Servicio = servicio;
                                BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJ.SedeID.ToString());
                                BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("GT") ? "2" : BitPJ.SedeID.ToString());
                                BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("IR") ? "3" : BitPJ.SedeID.ToString());
                                BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("CL") ? "4" : BitPJ.SedeID.ToString());
                                BitPJ.Usuario = "PJ";
                                BitPJ.Observaciones = obs;

                                _context.BitacoraPJ.Add(BitPJ);
                                await _context.SaveChangesAsync();

                            }
                            catch (Exception ex) { }
                        }

                    }
                    else
                    {  //si la fecha esta dentro de los primeros 48 horas habiles de que se resolvio o mayor a la fecha actual
                        DigitalizacionPJ Dpj = new DigitalizacionPJ();
                        Dpj.DigitalizacionID = 0;
                        Dpj.Orden = 0;
                        Dpj.TipoDocumentoID = 0;
                        Dpj.NumeroExpediente = numeroExpediente;
                        Dpj.Nombre = "El expediente tiene menos de 48 horas resuelto " + numeroExpediente.Replace('_', '/');
                        lstDigitalizacionPJ.Add(Dpj);

                        obs = "El expediente tiene menos de 48 horas resuelto " + numeroExpediente.Replace('_', '/');
                        //AddBitacoraPJ(anio, sed, servicio, numeroExpediente, obs );                    
                        try
                        {
                            BitPJ.Anio = Int16.Parse(anio);
                            BitPJ.Fecha = DateTime.Now;
                            BitPJ.NumeroExpediente = numeroExpediente.Replace("_", "/");
                            BitPJ.Servicio = servicio;
                            BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJ.SedeID.ToString());
                            BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("GT") ? "2" : BitPJ.SedeID.ToString());
                            BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("IR") ? "3" : BitPJ.SedeID.ToString());
                            BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("CL") ? "4" : BitPJ.SedeID.ToString());
                            BitPJ.Usuario = "PJ";
                            BitPJ.Observaciones = obs;

                            _context.BitacoraPJ.Add(BitPJ);
                            await _context.SaveChangesAsync();

                        }
                        catch (Exception ex) { }

                    }
                }
                else
                {
                    try
                    {
                        obs = "El Expediente no existe o no esta resuelto.";
                        BitPJ.Anio = Int16.Parse(anio);
                        BitPJ.Fecha = DateTime.Now;
                        BitPJ.NumeroExpediente = numeroExpediente.Replace("_", "/");
                        BitPJ.Servicio = servicio;
                        BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJ.SedeID.ToString());
                        BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("GT") ? "2" : BitPJ.SedeID.ToString());
                        BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("IR") ? "3" : BitPJ.SedeID.ToString());
                        BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("CL") ? "4" : BitPJ.SedeID.ToString());
                        BitPJ.Usuario = "PJ";
                        BitPJ.Observaciones = obs;

                        _context.BitacoraPJ.Add(BitPJ);
                        await _context.SaveChangesAsync();

                    }
                    catch (Exception ex) { }

                    return NotFound();
                }


            }
            catch { }


            return lstDigitalizacionPJ;
        }


        //[HttpGet("{numeroExpediente}")]
        [HttpGet]
        [Route("DigitalizacionPruebaPJ")]  //{numeroExpediente}
        public async Task<ActionResult<IEnumerable<DigitalizacionPJ>>> DigitalizacionPruebaPJ(string numeroExpediente)
        {
            //var digitalizacion = await _context.Digitalizacion.FindAsync(id);
            #region variables
            string Ruta = "C:\\CCLArchivos\\";
            string[] datos = numeroExpediente.Split('_');
            string sed = "";
            string anio = "";
            string servicio = "";
            string obs = "";
            int nofile = 0;
            BitacoraPJPrueba BitPJ = new BitacoraPJPrueba();
            BitacoraPJPruebaDet BitPJDet = new BitacoraPJPruebaDet();
            List<DigitalizacionPJ> lstDigitalizacionPJ = new List<DigitalizacionPJ>();
            Int64 ResultID = 0;
            List<Digitalizacion> items;
            #endregion 

            try
            {
                try
                {
                    sed = datos != null && datos.Length > 1 ? datos[2] : "";
                    anio = datos != null && datos.Length >= 1 ? datos[1] : "";
                    servicio = datos != null && datos.Length > 2 ? datos[3] : "";
                }
                catch { }

                Int16 SedeID = 0;
                SedeID = sed == "CL" ? Int16.Parse("4") : SedeID;
                SedeID = sed == "IR" ? Int16.Parse("3") : SedeID;
                SedeID = sed == "GT" ? Int16.Parse("2") : SedeID;
                SedeID = sed == "LN" ? Int16.Parse("1") : SedeID;
                //Registrar en bitacora

                //Obtener fecha de ultima audiencia donde esta debe ser mayor a 48 horas habiles
                var audiencia = from S in _context.Solicitud
                                join Aud in _context.Set<Audiencia>() on S.SolicitudID equals Aud.SolicitudID
                                where S.NumeroExpediente == numeroExpediente.Replace('_', '/')
                                where ((S.EstatusSolicitudID ?? 0) == (Int16)DBEstatusSolicitud.NO_CONCILIACION) || ((S.EstatusSolicitudID ?? 0) == (Int16)DBEstatusSolicitud.CONVENIO)
                                group Aud by true into r
                                select new Audiencia
                                {
                                    FechaModifico = r.Max(z => z.FechaModifico)
                                };

                Audiencia A = new Audiencia();


                var lAud = await audiencia.ToListAsync();
                A = lAud.FirstOrDefault();

                Int16 cantidadDias = 2;
                int contador = 0;

                if (A != null && A.FechaModifico != null)
                {
                    #region Revisar fecha de modificación de la resolución tenga 2 días habiles

                    DateTime FechaMod = A.FechaModifico.Value;

                    while (contador < 2)
                    {
                        bool EsDisponible = true;
                        FechaMod = FechaMod.AddDays(1);
                        //bool EsDisponible = await Helpers.DigitalizacionHelper.EsFechaDisponible(SedeID, FechaMod); //Int16.Parse(sed)

                        #region Incrementar 2 días habiles para saber si ya pasaron

                        DiaInhabil DI = new DiaInhabil();
                        bool EsInhabil = true;
                        var dias = from DIA in _context.DiaInhabil
                                   join SED in _context.Set<Sede>() on DIA.SedeID equals SED.SedeID
                                   where DIA.SedeID == SedeID && DIA.Activo == 1
                                   where DIA.Fecha.Value.Year == FechaMod.Year && DIA.Fecha.Value.Month == FechaMod.Month && DIA.Fecha.Value.Day == FechaMod.Day
                                   select new DiaInhabil()
                                   {
                                       SedeID = DIA.SedeID,
                                       Sede = new Sede() { SedeID = DIA.SedeID },
                                       Fecha = DIA.Fecha,
                                       Activo = DIA.Activo,
                                       Observaciones = DIA.Observaciones,
                                       UsuarioCaptura = DIA.UsuarioCaptura,
                                       FechaCaptura = DIA.FechaCaptura

                                   };

                        if (dias.Any())
                        {
                            var lstcon = await dias.ToListAsync();
                            DI = lstcon.FirstOrDefault();

                        }

                        //Verifica Día Audiencia
                        EsInhabil = Helpers.DigitalizacionHelper.VerificaDiaAudiencia(FechaMod, DI);
                        EsDisponible = !EsInhabil;

                        #endregion

                        if (!EsDisponible) //!EsDisponible
                        {
                            cantidadDias++;
                        }
                        else { contador++; }

                    }

                    #endregion fin revisar fecha

                    //Verificar estatus del expediente y fecha de audiencia sea anterior a fecha actual

                    if (A.FechaModifico.Value.AddDays(cantidadDias) < DateTime.Now)
                    {

                        items = await _context.Digitalizacion.FromSqlRaw("EXECUTE [dbo].[uspDigitalizacion] {0},{1},{2},{3},{4},{5},{6}  ", (Int16)DBAction.BUSCAR_TERCERA, ResultID, null, null, null, null, numeroExpediente.Replace('_', '/')).ToListAsync();

                        if (items == null)
                        {
                            try
                            {
                                obs = "no regreso registros ";

                                try
                                {
                                    BitPJ.Anio = Int16.Parse(anio);
                                    BitPJ.Fecha = DateTime.Now;
                                    BitPJ.NumeroExpediente = numeroExpediente.Replace("_", "/");
                                    BitPJ.Servicio = servicio;
                                    BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJ.SedeID.ToString());
                                    BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("GT") ? "2" : BitPJ.SedeID.ToString());
                                    BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("IR") ? "3" : BitPJ.SedeID.ToString());
                                    BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("CL") ? "4" : BitPJ.SedeID.ToString());
                                    BitPJ.Usuario = "PJ";
                                    BitPJ.Observaciones = obs;

                                    _context.BitacoraPJPrueba.Add(BitPJ);
                                    await _context.SaveChangesAsync();

                                }
                                catch (Exception ex) { }
                            }
                            catch { }

                            return NotFound();
                        }
                        else
                        {

                            string NombreDocumento = "";
                            foreach (Digitalizacion d in items)
                            {
                                DigitalizacionPJ Dpj = new DigitalizacionPJ();
                                Dpj.DigitalizacionID = d.DigitalizacionID;
                                Dpj.Orden = d.Orden;
                                Dpj.TipoDocumentoID = d.TipoDocumentoID;
                                Dpj.NumeroExpediente = d.NumeroExpediente;
                                Dpj.Nombre = d.Nombre;
                                //Dpj.Activo = d.Activo;

                                try
                                {

                                    Dpj.Documento = System.IO.File.ReadAllBytes(Ruta + sed + "\\" + servicio + "\\" + anio + "\\" + numeroExpediente + "\\" + d.Nombre);
                                    NombreDocumento = NombreDocumento + (!string.IsNullOrEmpty(d.Nombre) ? d.Nombre : "") + ", ";
                                    lstDigitalizacionPJ.Add(Dpj);
                                }
                                catch (Exception ex)
                                {
                                    nofile += 1;
                                    Dpj.Documento = null;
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

                            BitacoraPJPrueba BID = new BitacoraPJPrueba();
                            obs = "numero de archivos consultados: " + items.Count() + " sin archivo: " + nofile + " - " + NombreDocumento;
                            //NO USADO AddBitacoraPJ(anio, sed, servicio, numeroExpediente, obs );                    
                            try
                            {
                                BitPJ.Anio = Int16.Parse(anio);
                                BitPJ.Fecha = DateTime.Now;
                                BitPJ.NumeroExpediente = numeroExpediente.Replace("_", "/");
                                BitPJ.Servicio = servicio;
                                BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJ.SedeID.ToString());
                                BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("GT") ? "2" : BitPJ.SedeID.ToString());
                                BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("IR") ? "3" : BitPJ.SedeID.ToString());
                                BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("CL") ? "4" : BitPJ.SedeID.ToString());
                                BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("PR") ? "5" : BitPJ.SedeID.ToString());
                                BitPJ.Usuario = "PJ";
                                BitPJ.SolicitanteID = (solic != null ? solic.SolicitanteID : Guid.Parse("00000000-0000-0000-0000-000000000000"));
                                BitPJ.Observaciones = obs;
                                BitPJ.CantidadArchivos = (Int16)items.Count();
                                BitPJ.CantidadSinArchivos = (Int16)nofile;
                                BitPJ.NombreDocumento = NombreDocumento;

                                _context.BitacoraPJPrueba.Add(BitPJ);
                                await _context.SaveChangesAsync();

                                BID = _context.BitacoraPJPrueba.OrderByDescending(x => x.BitacoraPJPruebaID).FirstOrDefault();
                            }
                            catch (Exception ex) { }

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

                                    var lstExp = await OtrosExpedientes.ToListAsync();
                                    nofile = 0;

                                    if (lstExp != null)
                                    {
                                        foreach (Digitalizacion d in lstExp)
                                        {
                                            NombreDocumento = String.Empty;
                                            numeroExpediente = d.NumeroExpediente.Replace('/', '_');
                                            datos = numeroExpediente.Split('_');
                                            try
                                            {
                                                sed = datos != null && datos.Length > 1 ? datos[2] : "";
                                                anio = datos != null && datos.Length >= 1 ? datos[1] : "";
                                                servicio = datos != null && datos.Length > 2 ? datos[3] : "";
                                            }
                                            catch { }

                                            SedeID = 0;
                                            SedeID = sed == "CL" ? Int16.Parse("4") : SedeID;
                                            SedeID = sed == "IR" ? Int16.Parse("3") : SedeID;
                                            SedeID = sed == "GT" ? Int16.Parse("2") : SedeID;
                                            SedeID = sed == "LN" ? Int16.Parse("1") : SedeID;
                                            SedeID = sed == "PR" ? Int16.Parse("5") : SedeID;

                                            DigitalizacionPJ Dpj = new DigitalizacionPJ();
                                            Dpj.DigitalizacionID = d.DigitalizacionID;
                                            Dpj.Orden = d.Orden;
                                            Dpj.TipoDocumentoID = d.TipoDocumentoID;
                                            Dpj.NumeroExpediente = d.NumeroExpediente;
                                            Dpj.Nombre = d.Nombre;
                                            //Dpj.Activo = d.Activo;

                                            try
                                            {
                                                Dpj.Documento = System.IO.File.ReadAllBytes(Ruta + sed + "\\" + servicio + "\\" + anio + "\\" + numeroExpediente + "\\" + d.Nombre);
                                                NombreDocumento = NombreDocumento + (!string.IsNullOrEmpty(d.Nombre) ? d.Nombre : "") + ", ";
                                                lstDigitalizacionPJ.Add(Dpj);
                                            }
                                            catch (Exception ex)
                                            {
                                                nofile += 1;
                                                Dpj.Documento = null;
                                            }

                                            obs = "numero de archivos consultados: " + OtrosExpedientes.Count() + " sin archivo: " + nofile + " - " + NombreDocumento;
                                            try
                                            {
                                                BitPJDet.BitacoraPJPruebaDetID = 0;
                                                BitPJDet.BitacoraPJPruebaID = BID.BitacoraPJPruebaID;
                                                BitPJDet.Anio = Int16.Parse(anio);
                                                BitPJDet.NumeroExpediente = numeroExpediente.Replace("_", "/");
                                                BitPJDet.Servicio = servicio;
                                                BitPJDet.SedeID = SedeID; //Int16.Parse(BitPJDet.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJDet.SedeID.ToString());                                               
                                                BitPJDet.Usuario = "PJ";
                                                BitPJDet.Observaciones = obs;
                                                BitPJDet.CantidadArchivos = (Int16)OtrosExpedientes.Count();
                                                BitPJDet.CantidadSinArchivos = (Int16)nofile;
                                                BitPJDet.NombreDocumento = NombreDocumento;

                                                _context.BitacoraPJPruebaDet.Add(BitPJDet);
                                                await _context.SaveChangesAsync();

                                            }
                                            catch (Exception ex) { }

                                        }

                                    }

                                }
                            }
                            #endregion

                            #endregion


                        }

                    }
                    else
                    {  //si la fecha esta dentro de los primeros 48 horas habiles de que se resolvio o mayor a la fecha actual
                        DigitalizacionPJ Dpj = new DigitalizacionPJ();
                        Dpj.DigitalizacionID = 0;
                        Dpj.Orden = 0;
                        Dpj.TipoDocumentoID = 0;
                        Dpj.NumeroExpediente = numeroExpediente;
                        Dpj.Nombre = "El expediente tiene menos de 48 horas resuelto " + numeroExpediente.Replace('_', '/');
                        lstDigitalizacionPJ.Add(Dpj);

                        obs = "El expediente tiene menos de 48 horas resuelto " + numeroExpediente.Replace('_', '/');
                        //AddBitacoraPJ(anio, sed, servicio, numeroExpediente, obs );                    
                        try
                        {
                            BitPJ.Anio = Int16.Parse(anio);
                            BitPJ.Fecha = DateTime.Now;
                            BitPJ.NumeroExpediente = numeroExpediente.Replace("_", "/");
                            BitPJ.Servicio = servicio;
                            BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJ.SedeID.ToString());
                            BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("GT") ? "2" : BitPJ.SedeID.ToString());
                            BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("IR") ? "3" : BitPJ.SedeID.ToString());
                            BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("CL") ? "4" : BitPJ.SedeID.ToString());
                            BitPJ.Usuario = "PJ";
                            BitPJ.Observaciones = obs;

                            _context.BitacoraPJPrueba.Add(BitPJ);
                            await _context.SaveChangesAsync();

                        }
                        catch (Exception ex) { }

                    }
                }
                else
                {
                    try
                    {
                        obs = "El Expediente no existe o no esta resuelto.";
                        BitPJ.Anio = Int16.Parse(anio);
                        BitPJ.Fecha = DateTime.Now;
                        BitPJ.NumeroExpediente = numeroExpediente.Replace("_", "/");
                        BitPJ.Servicio = servicio;
                        BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("LN") ? "1" : BitPJ.SedeID.ToString());
                        BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("GT") ? "2" : BitPJ.SedeID.ToString());
                        BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("IR") ? "3" : BitPJ.SedeID.ToString());
                        BitPJ.SedeID = Int16.Parse(BitPJ.SedeID == 0 && sed.Equals("CL") ? "4" : BitPJ.SedeID.ToString());
                        BitPJ.Usuario = "PJ";
                        BitPJ.Observaciones = obs;

                        _context.BitacoraPJPrueba.Add(BitPJ);
                        await _context.SaveChangesAsync();

                    }
                    catch (Exception ex) { }

                    return NotFound();
                }


            }
            catch { }


            return lstDigitalizacionPJ;
        }


    }
}
