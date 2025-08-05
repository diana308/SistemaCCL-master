using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CCL.BusinessEntities;
using CCL.BusinessLogic;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
namespace SistemaCCL.PDF
{
    public class pdfRatificacionMuchosPatrones
    {
    //    public static TipoPago TipoPago { get; private set; }
    //    public static short TipoPersonaID { get; private set; }

    //    private static string GetNombreMes(int NumeroMes)
    //    {
    //        try
    //        {
    //            DateTimeFormatInfo formatoFecha = CultureInfo.CurrentCulture.DateTimeFormat;
    //            string nombreMes = formatoFecha.GetMonthName(NumeroMes);
    //            return nombreMes;
    //        }
    //        catch
    //        {
    //            return "Desconocido";
    //        }
    //    }
    //    public class Empleador
    //    {
    //        public Empleador()
    //        {
    //            LstPD = new List<PagoDiferido>();
    //        }
    //        public string NombreEmpleador { get; set; }
    //        public string NombreIdentificacionEmpleador { get; set; }
    //        public string ExpedidaPorEmpleador { get; set; }
    //        public string NumIdentificacionEmpleador { get; set; }
    //        public string NombreRepresentante { get; set; }
    //        public string NombreIdentificacionRepresentante { get; set; }
    //        public string ExpedidaPorRepresentante { get; set; }
    //        public string NumIdentificacionRepresentante { get; set; }
    //        public string OtorganteCartaPoder { get; set; }
    //        public string PuestoOtorganteCartaPoder { get; set; }
    //        public string DiaAcreditaCartaPoder { get; set; }
    //        public string AnioAcreditaCartaPoder { get; set; }
    //        public string DiaAcreditaTextoCartaPoder { get; set; }
    //        public string MesAcreditaTextoCartaPoder { get; set; }
    //        public string AnioAcreditaTextoCartaPoder { get; set; }
    //        public string DiaAcreditaEscritura { get; set; }
    //        public string AnioAcreditaEscritura { get; set; }
    //        public string DiaAcreditaTextoEscritura { get; set; }
    //        public string MesAcreditaTextoEscritura { get; set; }
    //        public string AnioAcreditaTextoEscritura { get; set; }
    //        public string NumeroEscritura { get; set; }
    //        public string Notario { get; set; }
    //        public Int16 NumNotaria { get; set; }
    //        public string MunicipioNotaria { get; set; }
    //        public string EntidadNotaria { get; set; }
    //        public TipoPago TipoPago { get; set; }
    //        public Int16 PersonalidadID { get; set; }
    //        public Int16 TipoPersonaID { get; set; }
    //        public Pago Pago { get; set; }
    //        public List<PagoDiferido> LstPD { get; set; }
    //    }
    //    public static void Ratificacion(Document pdf, PdfWriter writer, Ratificacion r, RamaEmpresa rama, GiroEmpresa giro, CCL.Core.BusinessEntities.Sede Sede, string NombreUsuario)
    //    {
    //        try
    //        {
    //            #region Declaracion de variables
    //            string TipoPer = string.Empty;
    //            Empleador[] EmpleadorArray = new Empleador[] { };
    //            string QrCodeRuta = @"C:\CCLArchivos\IMG\";
    //            DateTime hoy = DateTime.Now;
    //            string HoraActualTexto = UtileriasBL.GetHoraTexto(hoy.Hour);
    //            string MinutoActualTexto = UtileriasBL.GetMinutoTexto(hoy.Minute);
    //            string DiaActualTexto = UtileriasBL.ObtieneDiaATexto(hoy.Day);
    //            string MesActualTexto = UtileriasBL.GetNombreMes(hoy.Month);
    //            string AnioActualTexto = UtileriasBL.ObtieneAnioATexto(hoy.Year);

    //            string NombreConciliador = r != null && r.Conciliador != null ? r.Conciliador.Nombre + " " + r.Conciliador.PrimerApellido + " " + r.Conciliador.SegundoApellido : "";

    //            double CantidadEfectivo = Convert.ToDouble(r.Monto);
    //            string CantidadEfectivoLetra = UtileriasBL.GenerarCantidadALetra(r.Monto);

    //            string NombreTrabajador = r != null && r.PersonaEmpleado.PersonaID != Guid.Empty ? r.PersonaEmpleado.Nombre + " " + r.PersonaEmpleado.PrimerApellido + " " + r.PersonaEmpleado.SegundoApellido : "";
    //            string NombreIdentificacionTrabajador = UtileriasBL.GetNombreIdentificacion(r != null && r.PersonaEmpleado != null && r.PersonaEmpleado.TipoIdentificacion != null && r.PersonaEmpleado.TipoIdentificacion.TipoIdentificacionID > 0 ? r.PersonaEmpleado.TipoIdentificacion.TipoIdentificacionID : 0);
    //            string ExpedidaPorTrabajador = UtileriasBL.IdentificacionExpedidaPor(r != null && r.PersonaEmpleado != null && r.PersonaEmpleado.TipoIdentificacion != null && r.PersonaEmpleado.TipoIdentificacion.TipoIdentificacionID > 0 ? r.PersonaEmpleado.TipoIdentificacion.TipoIdentificacionID : 0);
    //            string NumIdentificacionTrabajador = r != null && r.PersonaEmpleado != null && r.PersonaEmpleado.NumeroIdentificacion != null ? r.PersonaEmpleado.NumeroIdentificacion : "";


    //            string OtorganteCartaPoder = string.Empty;
    //            string PuestoOtorganteCartaPoder = string.Empty;

    //            string DiaAcreditaCartaPoder = string.Empty;
    //            string AnioAcreditaCartaPoder = string.Empty;

    //            string DiaAcreditaTextoCartaPoder = string.Empty;
    //            string MesAcreditaTextoCartaPoder = string.Empty;
    //            string AnioAcreditaTextoCartaPoder = string.Empty;

    //            string DiaAcreditaEscritura = string.Empty;
    //            string AnioAcreditaEscritura = string.Empty;

    //            string DiaAcreditaTextoEscritura = string.Empty;
    //            string MesAcreditaTextoEscritura = string.Empty;
    //            string AnioAcreditaTextoEscritura = string.Empty;

    //            string NumeroEscritura = string.Empty;

    //            string Notario = string.Empty;     

    //            string MunicipioNotaria = string.Empty;
    //            string EntidadNotaria = string.Empty;

    //            string iniciales = string.Empty;

    //            //Iniciales del usuario
    //            try
    //            {
    //                if (NombreUsuario != null && NombreUsuario != string.Empty && NombreUsuario != "")
    //                {
    //                    iniciales = string.Empty;
    //                    var datos = (from inic in NombreUsuario.Split(' ') where Char.IsUpper(Convert.ToChar(inic.Substring(0, 1))) select inic.Substring(0, 1));
    //                    foreach (string inic in datos)
    //                    {
    //                        iniciales += inic != string.Empty && inic != null && inic != "" ? inic : "";
    //                    }
    //                }
    //            }
    //            catch (Exception ex)
    //            {
    //            }
    //            //


    //            if (r.LstPatron != null && r.LstPatron.Length > 0)
    //            {
    //                foreach (var Emp in r.LstPatron)
    //                {
    //                    if (Emp.TipoPersonaID == 1 && Emp.Representante != null && Emp.Representante.RepresentanteID <= 0 && (Emp.Representante.Nombre != null || Emp.Representante.Nombre == string.Empty || Emp.Representante.Nombre != ""))
    //                    {
    //                        Array.Resize(ref EmpleadorArray, EmpleadorArray.Length + 1);
    //                        EmpleadorArray[EmpleadorArray.Length - 1] = new Empleador
    //                        {
    //                            NombreEmpleador = Emp.Nombre != null && Emp.Nombre != string.Empty && Emp.Nombre != "" ? Emp.Nombre + " " + Emp.PrimerApellido + " " + Emp.SegundoApellido : "",
    //                            NombreIdentificacionEmpleador = UtileriasBL.GetNombreIdentificacion(Emp.TipoIdentificacion != null && Emp.TipoIdentificacion.TipoIdentificacionID > 0 ? Emp.TipoIdentificacion.TipoIdentificacionID : 0),
    //                            ExpedidaPorEmpleador = UtileriasBL.GetNombreIdentificacion(Emp.TipoIdentificacion != null && Emp.TipoIdentificacion.TipoIdentificacionID > 0 ? Emp.TipoIdentificacion.TipoIdentificacionID : 0),
    //                            NumIdentificacionEmpleador = Emp.NumeroIdentificacion != null && Emp.NumeroIdentificacion != string.Empty && Emp.NumeroIdentificacion != "" ? Emp.NumeroIdentificacion : "",
    //                            PersonalidadID = Emp.TipoPersonaID,
    //                            TipoPersonaID = Emp.TipoSujeto.TipoSujetoID,
    //                            TipoPago = Emp.TipoPago,
    //                            Pago = new Pago()
    //                            {
    //                                TipoPagoID = Convert.ToInt16(Emp != null && Emp.TipoPago != null && Emp.TipoPago.TipoPagoID > 0 ? Emp.TipoPago.TipoPagoID : 0),
    //                                //FechaPago = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.FechaPago : DateTime.MinValue,
    //                                Monto = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Monto : 0,
    //                                Cheque = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Cheque : "",
    //                                Cuenta = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Cuenta : "",
    //                                Banco = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Banco : "",
    //                                //Objeto = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Objeto : "",
    //                                //Especifique = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Especifique : "",
    //                                SalarioDiario = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.SalarioDiario : 0,
    //                                MontoLetra = UtileriasBL.GenerarCantidadALetra(Emp != null && Emp.Pago != null && Emp.Pago.Monto > 0 ? Emp.Pago.Monto : 0),
    //                                SalarioDiarioLetra = UtileriasBL.GenerarCantidadALetra(Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.SalarioDiario : 0),
    //                            },

    //                            LstPD = Emp.LstPD
    //                        };
    //                    }
    //                    if (Emp.TipoPersonaID == 1 && Emp.Representante == null && (Emp.Representante.Nombre != null || Emp.Representante.Nombre == string.Empty || Emp.Representante.Nombre != ""))
    //                    {
    //                        Array.Resize(ref EmpleadorArray, EmpleadorArray.Length + 1);
    //                        EmpleadorArray[EmpleadorArray.Length - 1] = new Empleador
    //                        {
    //                            NombreEmpleador = Emp.Nombre != null && Emp.Nombre != string.Empty && Emp.Nombre != "" ? Emp.Nombre + " " + Emp.PrimerApellido + " " + Emp.SegundoApellido : "",
    //                            NombreIdentificacionEmpleador = UtileriasBL.GetNombreIdentificacion(Emp.TipoIdentificacion != null && Emp.TipoIdentificacion.TipoIdentificacionID > 0 ? Emp.TipoIdentificacion.TipoIdentificacionID : 0),
    //                            ExpedidaPorEmpleador = UtileriasBL.GetNombreIdentificacion(Emp.TipoIdentificacion != null && Emp.TipoIdentificacion.TipoIdentificacionID > 0 ? Emp.TipoIdentificacion.TipoIdentificacionID : 0),
    //                            NumIdentificacionEmpleador = Emp.NumeroIdentificacion != null && Emp.NumeroIdentificacion != string.Empty && Emp.NumeroIdentificacion != "" ? Emp.NumeroIdentificacion : "",
    //                            PersonalidadID = Emp.TipoPersonaID,
    //                            TipoPersonaID = Emp.TipoSujeto.TipoSujetoID,
    //                            TipoPago = Emp.TipoPago,
    //                            //Pago = Emp.Pago,
    //                            Pago = new Pago()
    //                            {
    //                                TipoPagoID = Convert.ToInt16(Emp != null && Emp.TipoPago != null && Emp.TipoPago.TipoPagoID > 0 ? Emp.TipoPago.TipoPagoID : 0),
    //                                //FechaPago = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.FechaPago : DateTime.MinValue,
    //                                Monto = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Monto : 0,
    //                                Cheque = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Cheque : "",
    //                                Cuenta = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Cuenta : "",
    //                                Banco = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Banco : "",
    //                                //Objeto = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Objeto : "",
    //                                //Especifique = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Especifique : "",
    //                                SalarioDiario = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.SalarioDiario : 0,
    //                                MontoLetra = UtileriasBL.GenerarCantidadALetra(Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Monto : 0),
    //                                SalarioDiarioLetra = UtileriasBL.GenerarCantidadALetra(Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.SalarioDiario : 0),
    //                            },
    //                            LstPD = Emp.LstPD
    //                        };
    //                    }
    //                    if (Emp.TipoPersonaID == 1 && Emp.Representante != null && Emp.Representante.Nombre != null && Emp.Representante.Nombre != string.Empty && Emp.Representante.Nombre != "")
    //                    {
    //                        Array.Resize(ref EmpleadorArray, EmpleadorArray.Length + 1);
    //                        EmpleadorArray[EmpleadorArray.Length - 1] = new Empleador
    //                        {
    //                            NombreEmpleador = Emp.Nombre != null && Emp.Nombre != string.Empty && Emp.Nombre != "" ? Emp.Nombre + " " + Emp.PrimerApellido + " " + Emp.SegundoApellido : "",
    //                            NombreIdentificacionEmpleador = UtileriasBL.GetNombreIdentificacion(Emp.TipoIdentificacion != null && Emp.TipoIdentificacion.TipoIdentificacionID > 0 ? Emp.TipoIdentificacion.TipoIdentificacionID : 0),
    //                            ExpedidaPorEmpleador = UtileriasBL.GetNombreIdentificacion(Emp.TipoIdentificacion != null && Emp.TipoIdentificacion.TipoIdentificacionID > 0 ? Emp.TipoIdentificacion.TipoIdentificacionID : 0),
    //                            NumIdentificacionEmpleador = Emp.NumeroIdentificacion != null && Emp.NumeroIdentificacion != string.Empty && Emp.NumeroIdentificacion != "" ? Emp.NumeroIdentificacion : "",

    //                            NombreRepresentante = Emp.Representante != null ? Emp.Representante.Nombre + " " + Emp.Representante.PrimerApellido + " " + Emp.Representante.SegundoApellido : "",
    //                            NombreIdentificacionRepresentante = UtileriasBL.GetNombreIdentificacion(Emp.Representante != null && Emp.Representante.TipoIdentificacion != null && Emp.Representante.TipoIdentificacion.TipoIdentificacionID > 0 ? Emp.Representante.TipoIdentificacion.TipoIdentificacionID : 0),
    //                            ExpedidaPorRepresentante = UtileriasBL.IdentificacionExpedidaPor(Emp.Representante != null && Emp.Representante.TipoIdentificacion != null && Emp.Representante.TipoIdentificacion.TipoIdentificacionID > 0 ? Emp.Representante.TipoIdentificacion.TipoIdentificacionID : 0),
    //                            NumIdentificacionRepresentante = Emp.Representante != null && Emp.Representante.NumeroIdentificacion != null ? Emp.Representante.NumeroIdentificacion : "",
    //                            OtorganteCartaPoder = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.Otorgante != null && Emp.Representante.RepresentanteAcredita.Otorgante != string.Empty && Emp.Representante.RepresentanteAcredita.Otorgante != "" ? Emp.Representante.RepresentanteAcredita.Otorgante : "",
    //                            PuestoOtorganteCartaPoder = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.Puesto != null && Emp.Representante.RepresentanteAcredita.Puesto != string.Empty && Emp.Representante.RepresentanteAcredita.Puesto != "" ? Emp.Representante.RepresentanteAcredita.Puesto : "",


    //                            DiaAcreditaCartaPoder = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaCartaPoder != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaCartaPoder.Day.ToString("00") : DateTime.MinValue.Day.ToString("00"),
    //                            AnioAcreditaCartaPoder = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaCartaPoder != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaCartaPoder.Year.ToString() : DateTime.MinValue.Year.ToString("00"),

    //                            DiaAcreditaTextoCartaPoder = UtileriasBL.ObtieneDiaATexto(Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaCartaPoder != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaCartaPoder.Day : DateTime.MinValue.Day),
    //                            MesAcreditaTextoCartaPoder = UtileriasBL.GetNombreMes(Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaCartaPoder != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaCartaPoder.Month : DateTime.MinValue.Month),
    //                            AnioAcreditaTextoCartaPoder = UtileriasBL.ObtieneAnioATexto(Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaCartaPoder != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaCartaPoder.Year : DateTime.MinValue.Year),

    //                            DiaAcreditaEscritura = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaEscritura != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaEscritura.Day.ToString("00") : DateTime.MinValue.Day.ToString("00"),
    //                            AnioAcreditaEscritura = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaEscritura != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaEscritura.Year.ToString() : DateTime.MinValue.Year.ToString(),


    //                            DiaAcreditaTextoEscritura = UtileriasBL.ObtieneDiaATexto(Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaEscritura != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaEscritura.Day : DateTime.MinValue.Day),
    //                            MesAcreditaTextoEscritura = UtileriasBL.GetNombreMes(Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaEscritura != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaEscritura.Month : DateTime.MinValue.Month),
    //                            AnioAcreditaTextoEscritura = UtileriasBL.ObtieneAnioATexto(Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaEscritura != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaEscritura.Year : DateTime.MinValue.Year),

    //                            NumeroEscritura = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.Numero != null && Emp.Representante.RepresentanteAcredita.Numero != string.Empty && Emp.Representante.RepresentanteAcredita.Numero != "" ? Emp.Representante.RepresentanteAcredita.Numero : "",
    //                            Notario = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.Notario != null && Emp.Representante.RepresentanteAcredita.Notario != String.Empty && Emp.Representante.RepresentanteAcredita.Notario != "" ? Emp.Representante.RepresentanteAcredita.Notario : "",
    //                            NumNotaria = (short)(Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.NumNotaria > 0 ? Emp.Representante.RepresentanteAcredita.NumNotaria : 0),

    //                            EntidadNotaria = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.Entidad != null && Emp.Representante.RepresentanteAcredita.Entidad.EntidadID != null && Emp.Representante.RepresentanteAcredita.Entidad.EntidadID != String.Empty && Emp.Representante.RepresentanteAcredita.Entidad.EntidadID != "" ? Emp.Representante.RepresentanteAcredita.Entidad.Nombre : "",
    //                            MunicipioNotaria = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.Municipio != null && Emp.Representante.RepresentanteAcredita.Municipio.MunicipioID != null && Emp.Representante.RepresentanteAcredita.Municipio.MunicipioID != String.Empty && Emp.Representante.RepresentanteAcredita.Municipio.MunicipioID != "" ? Emp.Representante.RepresentanteAcredita.Municipio.Nombre : "",

    //                            PersonalidadID = Emp.TipoPersonaID,
    //                            TipoPersonaID = Emp.TipoSujeto.TipoSujetoID,

    //                            TipoPago = Emp.TipoPago,
    //                            //Pago = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago : null,
    //                            Pago = new Pago()
    //                            {
    //                                TipoPagoID = Convert.ToInt16(Emp != null && Emp.TipoPago != null && Emp.TipoPago.TipoPagoID > 0 ? Emp.TipoPago.TipoPagoID : 0),
    //                                //FechaPago = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.FechaPago : DateTime.MinValue,
    //                                Monto = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Monto : 0,
    //                                Cheque = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Cheque : "",
    //                                Cuenta = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Cuenta : "",
    //                                Banco = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Banco : "",
    //                                //Objeto = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Objeto : "",
    //                                //Especifique = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Especifique : "",
    //                                SalarioDiario = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.SalarioDiario : 0,
    //                                MontoLetra = UtileriasBL.GenerarCantidadALetra(Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Monto : 0),
    //                                SalarioDiarioLetra = UtileriasBL.GenerarCantidadALetra(Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.SalarioDiario : 0),
    //                            },
    //                            LstPD = Emp.LstPD
    //                        };
    //                    }
    //                    if (Emp.TipoPersonaID == 2 && Emp.Representante != null && Emp.Representante.Nombre != null && Emp.Representante.Nombre != string.Empty && Emp.Representante.Nombre != "")
    //                    {
    //                        Array.Resize(ref EmpleadorArray, EmpleadorArray.Length + 1);
    //                        EmpleadorArray[EmpleadorArray.Length - 1] = new Empleador()
    //                        {
    //                            NombreEmpleador = Emp.Nombre != null && Emp.Nombre != string.Empty && Emp.Nombre != "" ? Emp.Nombre + " " + Emp.RazonSocial : "",

    //                            NombreRepresentante = Emp.Representante != null ? Emp.Representante.Nombre + " " + Emp.Representante.PrimerApellido + " " + Emp.Representante.SegundoApellido : "",
    //                            NombreIdentificacionRepresentante = UtileriasBL.GetNombreIdentificacion(Emp.Representante != null && Emp.Representante.TipoIdentificacion != null && Emp.Representante.TipoIdentificacion.TipoIdentificacionID > 0 ? Emp.Representante.TipoIdentificacion.TipoIdentificacionID : 0),
    //                            ExpedidaPorRepresentante = UtileriasBL.IdentificacionExpedidaPor(Emp.Representante != null && Emp.Representante.TipoIdentificacion != null && Emp.Representante.TipoIdentificacion.TipoIdentificacionID > 0 ? Emp.Representante.TipoIdentificacion.TipoIdentificacionID : 0),
    //                            NumIdentificacionRepresentante = Emp.Representante != null && Emp.Representante.NumeroIdentificacion != null ? Emp.Representante.NumeroIdentificacion : "",
    //                            OtorganteCartaPoder = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.Otorgante != null && Emp.Representante.RepresentanteAcredita.Otorgante != string.Empty && Emp.Representante.RepresentanteAcredita.Otorgante != "" ? Emp.Representante.RepresentanteAcredita.Otorgante : "",
    //                            PuestoOtorganteCartaPoder = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.Puesto != null && Emp.Representante.RepresentanteAcredita.Puesto != string.Empty && Emp.Representante.RepresentanteAcredita.Puesto != "" ? Emp.Representante.RepresentanteAcredita.Puesto : "",


    //                            DiaAcreditaCartaPoder = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaCartaPoder != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaCartaPoder.Day.ToString("00") : DateTime.MinValue.Day.ToString("00"),
    //                            AnioAcreditaCartaPoder = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaCartaPoder != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaCartaPoder.Year.ToString() : DateTime.MinValue.Year.ToString("00"),

    //                            DiaAcreditaTextoCartaPoder = UtileriasBL.ObtieneDiaATexto(Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaCartaPoder != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaCartaPoder.Day : DateTime.MinValue.Day),
    //                            MesAcreditaTextoCartaPoder = UtileriasBL.GetNombreMes(Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaCartaPoder != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaCartaPoder.Month : DateTime.MinValue.Month),
    //                            AnioAcreditaTextoCartaPoder = UtileriasBL.ObtieneAnioATexto(Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaCartaPoder != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaCartaPoder.Year : DateTime.MinValue.Year),

    //                            DiaAcreditaEscritura = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaEscritura != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaEscritura.Day.ToString("00") : DateTime.MinValue.Day.ToString("00"),
    //                            AnioAcreditaEscritura = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaEscritura != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaEscritura.Year.ToString() : DateTime.MinValue.Year.ToString(),

    //                            DiaAcreditaTextoEscritura = UtileriasBL.ObtieneDiaATexto(Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaEscritura != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaEscritura.Day : DateTime.MinValue.Day),
    //                            MesAcreditaTextoEscritura = UtileriasBL.GetNombreMes(Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaEscritura != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaEscritura.Month : DateTime.MinValue.Month),
    //                            AnioAcreditaTextoEscritura = UtileriasBL.ObtieneAnioATexto(Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.FechaEscritura != DateTime.MinValue ? Emp.Representante.RepresentanteAcredita.FechaEscritura.Year : DateTime.MinValue.Year),

    //                            NumeroEscritura = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.Numero != null && Emp.Representante.RepresentanteAcredita.Numero != string.Empty && Emp.Representante.RepresentanteAcredita.Numero != "" ? Emp.Representante.RepresentanteAcredita.Numero : "",
    //                            Notario = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.Notario != null && Emp.Representante.RepresentanteAcredita.Notario != String.Empty && Emp.Representante.RepresentanteAcredita.Notario != "" ? Emp.Representante.RepresentanteAcredita.Notario : "",
    //                            NumNotaria = (short)(Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.NumNotaria > 0 ? Emp.Representante.RepresentanteAcredita.NumNotaria : 0),

    //                            EntidadNotaria = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.Entidad != null && Emp.Representante.RepresentanteAcredita.Entidad.EntidadID != null && Emp.Representante.RepresentanteAcredita.Entidad.EntidadID != String.Empty && Emp.Representante.RepresentanteAcredita.Entidad.EntidadID != "" ? Emp.Representante.RepresentanteAcredita.Entidad.Nombre : "",
    //                            MunicipioNotaria = Emp.Representante != null && Emp.Representante.RepresentanteAcredita != null && Emp.Representante.RepresentanteAcredita.Municipio != null && Emp.Representante.RepresentanteAcredita.Municipio.MunicipioID != null && Emp.Representante.RepresentanteAcredita.Municipio.MunicipioID != String.Empty && Emp.Representante.RepresentanteAcredita.Municipio.MunicipioID != "" ? Emp.Representante.RepresentanteAcredita.Municipio.Nombre : "",

    //                            PersonalidadID = Emp.TipoPersonaID,
    //                            TipoPersonaID = Emp.TipoSujeto.TipoSujetoID,

    //                            TipoPago = Emp.TipoPago,
    //                            // Pago = Emp.Pago,
    //                            Pago = new Pago()
    //                            {
    //                                TipoPagoID = Convert.ToInt16(Emp != null && Emp.TipoPago != null && Emp.TipoPago.TipoPagoID > 0 ? Emp.TipoPago.TipoPagoID : 0),
    //                                //FechaPago = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.FechaPago : DateTime.MinValue,
    //                                Monto = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Monto : 0,
    //                                Cheque = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Cheque : "",
    //                                Cuenta = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Cuenta : "",
    //                                Banco = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Banco : "",
    //                                //Objeto = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Objeto : "",
    //                                //Especifique = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Especifique : "",
    //                                SalarioDiario = Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.SalarioDiario : 0,
    //                                MontoLetra = UtileriasBL.GenerarCantidadALetra(Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.Monto : 0),
    //                                SalarioDiarioLetra = UtileriasBL.GenerarCantidadALetra(Emp != null && Emp.Pago != null && Emp.Pago.PagoID > 0 ? Emp.Pago.SalarioDiario : 0),
    //                            },
    //                            LstPD = Emp.LstPD
    //                        };
    //                    }
    //                };
    //            }



    //            #endregion

    //            //if (!System.IO.Directory.Exists(QrCodeRuta))
    //            //{
    //            //    System.IO.Directory.CreateDirectory(QrCodeRuta);
    //            //}

    //            //byte[] bQrCode = null;

    //            //QrCodeRuta = CCL.BusinessLogic.UtileriasBL.GenerarQRCodeEnLinea(r.NumeroExpediente, r.RatificacionID.ToString(), Sede.Abreviatura, QrCodeRuta, out bQrCode, 100, 100);

    //            // MemoryStream ms = new MemoryStream();
    //            ///PdfWriter writer = PdfWriter.GetInstance(pdf, ms);
    //            pdf.SetPageSize(PageSize.Letter);//Tamaño de página-carta
    //            pdf.AddAuthor("Centro de Conciliación Laboral");
    //            pdf.AddTitle("Ratificación de convenio");
    //            //pdf.Open();

    //            BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1252, false);
    //            iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 16f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

    //            BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
    //            iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 12f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

    //            BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
    //            iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 10f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

    //            BaseFont _detalle = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
    //            iTextSharp.text.Font detalle = new iTextSharp.text.Font(_detalle, 10f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

    //            //iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(Path.Combine("img", "logo_sg.png"));

    //            Image logo = Image.GetInstance($"{Directory.GetCurrentDirectory()}{@"\wwwroot\img\LOGO-CCL-ESFERA-B.png"}");
    //            logo.ScaleToFit(100f, 100f);

    //            Image qr = Image.GetInstance(QrCodeRuta);
    //            qr.ScaleToFit(90f, 90f);

    //            var tbl = new PdfPTable(new float[] { 30, 10 }) { WidthPercentage = 100 };
    //            tbl.AddCell(new PdfPCell(logo) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_LEFT });
    //            tbl.AddCell(new PdfPCell(new Phrase(" ", subtitulo)) { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE, HorizontalAlignment = Element.ALIGN_CENTER, Colspan = 2 });
    //            pdf.Add(tbl);

    //            pdf.Add(new Chunk("\n"));
    //            pdf.Add(new Paragraph("CENTRO DE CONCILIACIÓN LABORAL DEL ESTADO DE GUANAJUATO", subtitulo) { Alignment = Element.ALIGN_CENTER });
    //            pdf.Add(new Paragraph("RATIFICACIÓN DE CONVENIO LABORAL", subtitulo) { Alignment = Element.ALIGN_CENTER });
    //            pdf.Add(new Chunk("\n"));

    //            string texto = string.Empty;
    //            texto = "En la ciudad de " + Sede.Nombre + ", estado de Guanajuato, siendo las " + hoy.Hour.ToString("00") + ":" + hoy.Minute.ToString("00") +
    //                      " " + HoraActualTexto + " horas con " + MinutoActualTexto + " minutos, del día " + hoy.Day.ToString("00") + " " + DiaActualTexto +
    //                     " de " + MesActualTexto + " de " + hoy.Year.ToString() + " " + AnioActualTexto.ToLower() + ", y bajo la Fe Pública del ciudadano " +
    //                     "licenciado " + NombreConciliador + ", CONCILIADOR adscrito a la Delegación Regional " + Sede.Nombre + ", del Centro de Conciliación Laboral del " +
    //                     "Estado de Guanajuato, quien se encuentra legalmente en funciones. Hace constar que comparece por una parte el ciudadano " + NombreTrabajador +
    //                     ", en su carácter de trabajador, quien se identifica con su " + NombreIdentificacionTrabajador + " " + ExpedidaPorTrabajador + " con folio número " +
    //                     NumIdentificacionTrabajador + ", y por la otra parte ";

    //            if (EmpleadorArray != null && EmpleadorArray.Length > 0)
    //            {
    //                foreach (var e in EmpleadorArray)
    //                {
    //                    if (e.TipoPersonaID == 1 && (e.NombreRepresentante == string.Empty || e.NombreRepresentante == string.Empty || e.NombreRepresentante == null || e.NombreRepresentante == ""))
    //                    {
    //                        //PatronPersona física con representación propia
    //                        texto = texto + "el ciudadano " + e.NombreEmpleador + " quien se identifica con su " + e.NombreIdentificacionEmpleador + " " + e.ExpedidaPorEmpleador + " con folio número " + e.NumIdentificacionEmpleador + ", como parte patronal, ";
                                
    //                    }
    //                    if (e.TipoPersonaID == 1 && e.NombreRepresentante != null && e.NombreRepresentante != string.Empty && e.NombreRepresentante != null && e.NombreRepresentante != "")
    //                    {
    //                        TipoPer = string.Empty;
    //                        TipoPer = e.TipoPersonaID == 1 ? " del ciudadano " : " de la persona moral denominada ";

    //                        //PatronPersona física con representante
    //                        texto = texto + "el ciudadano " + e.NombreRepresentante + " quien se identifica con su " + e.NombreIdentificacionRepresentante + " " + e.ExpedidaPorRepresentante +
    //                        " con folio número " + e.NumIdentificacionRepresentante + ", en su carácter de representante legal " + TipoPer + e.NombreEmpleador +
    //                        ", como parte patronal, exhibiendo el segundo de los comparecientes para acreditar la personalidad con la que comparece, ";// +

    //                        if (e.PersonalidadID == 2)
    //                        {
    //                            //*CARTA PORDER *// REQUIERE ESCRITURA YA SEA ACTA CONSTITUTIVA O PODER NOTARIAL
    //                            texto = texto + "carta poder de fecha " + e.DiaAcreditaCartaPoder + " " + e.DiaAcreditaTextoCartaPoder + " de " + e.MesAcreditaTextoCartaPoder + " de " + e.AnioAcreditaCartaPoder +
    //                             " " + e.AnioAcreditaTextoCartaPoder.ToLower() + ", otorgada a su favor por el ciudadano " + e.OtorganteCartaPoder + " en su carácter de " + e.PuestoOtorganteCartaPoder +
    //                             " de la citada persona moral, lo cual justifica con el testimonio de la escritura pública número " + e.NumeroEscritura + " de fecha " + e.DiaAcreditaEscritura + " " + e.DiaAcreditaTextoEscritura + " de " +
    //                             e.MesAcreditaTextoEscritura + " del " + e.AnioAcreditaEscritura + " " + e.AnioAcreditaTextoEscritura.ToLower() + ", otorgada ante la fe del licenciado " + e.Notario + ", titular de la notaría pública número " + e.NumNotaria +
    //                             " en legal ejercicio en la ciudad de " + e.MunicipioNotaria + ", " + e.EntidadNotaria + ", "; // +
    //                        }
    //                        if (e.PersonalidadID == 1 || e.PersonalidadID == 3)
    //                        {
    //                            //* PODER NOTARIAL * NO REQUIERE MÁS INFORMACIÓN 
    //                            texto = texto + " el testimonio de la escritura pública número " + e.NumeroEscritura + " de fecha " + e.DiaAcreditaEscritura + " " + e.DiaAcreditaTextoEscritura + " de " + e.MesAcreditaTextoEscritura + " del " + e.AnioAcreditaEscritura + " " + e.AnioAcreditaTextoEscritura.ToLower() +
    //                            ", otorgada ante la fe del licenciado " + e.Notario + " titular de la notaría pública número " + e.NumNotaria + " en legal ejercicio en" +
    //                            " la ciudad de " + e.MunicipioNotaria + ", " + e.EntidadNotaria + ", ";
    //                        }
    //                    }
    //                    if (e.TipoPersonaID == 2 && e.NombreRepresentante != null && e.NombreRepresentante != string.Empty && e.NombreRepresentante != null && e.NombreRepresentante != "")
    //                    {
    //                        TipoPer = string.Empty;
    //                        TipoPer = e.TipoPersonaID == 1 ? " del ciudadano " : " de la persona moral denominada ";

    //                        //PatronPersona física con representante
    //                        texto = texto + "el ciudadano " + e.NombreRepresentante + " quien se identifica con su " + e.NombreIdentificacionRepresentante + " " + e.ExpedidaPorRepresentante +
    //                        " con folio número " + e.NumIdentificacionRepresentante + ", en su carácter de representante legal " + TipoPer + e.NombreEmpleador +
    //                        ", como parte patronal, exhibiendo el segundo de los comparecientes para acreditar la personalidad con la que comparece, ";// +

    //                        if (e.PersonalidadID == 2)
    //                        {
    //                            //*CARTA PORDER *// REQUIERE ESCRITURA YA SEA ACTA CONSTITUTIVA O PODER NOTARIAL
    //                            texto = texto + "carta poder de fecha " + e.DiaAcreditaCartaPoder + " " + e.DiaAcreditaTextoCartaPoder + " de " + e.MesAcreditaTextoCartaPoder + " de " + e.AnioAcreditaCartaPoder +
    //                             " " + e.AnioAcreditaTextoCartaPoder.ToLower() + ", otorgada a su favor por el ciudadano " + e.OtorganteCartaPoder + " en su carácter de " + e.PuestoOtorganteCartaPoder +
    //                             " de la citada persona moral, lo cual justifica con el testimonio de la escritura pública número " + e.NumeroEscritura + " de fecha " + e.DiaAcreditaEscritura + " " + e.DiaAcreditaTextoEscritura + " de " +
    //                             e.MesAcreditaTextoEscritura + " del " + e.AnioAcreditaEscritura + " " + e.AnioAcreditaTextoEscritura.ToLower() + ", otorgada ante la fe del licenciado " + e.Notario + ", titular de la notaría pública número " + e.NumNotaria +
    //                             " en legal ejercicio en la ciudad de " + e.MunicipioNotaria + ", " + e.EntidadNotaria + ", "; // +
    //                        }
    //                        if (e.PersonalidadID == 1 || e.PersonalidadID == 3)
    //                        {
    //                            //* PODER NOTARIAL * NO REQUIERE MÁS INFORMACIÓN 
    //                            texto = texto + " el testimonio de la escritura pública número " + e.NumeroEscritura + " de fecha " + e.DiaAcreditaEscritura + " " + e.DiaAcreditaTextoEscritura + " de " + e.MesAcreditaTextoEscritura + " del " + e.AnioAcreditaEscritura + " " + e.AnioAcreditaTextoEscritura.ToLower() +
    //                            ", otorgada ante la fe del licenciado " + e.Notario + " titular de la notaría pública número " + e.NumNotaria + " en legal ejercicio en" +
    //                            " la ciudad de " + e.MunicipioNotaria + ", " + e.EntidadNotaria + ", ";
    //                        }
    //                    }
    //                }
    //            }
            
    //            //* Complemento de patrones *
    //            texto = texto + "documentales de las que se desprende  la calidad con la que ostenta. Quienes manifiestan " +
    //                        "que vienen a ratificar el convenio de fecha " + r.FechaConvenio.Day.ToString("00") + " " + DiaConvenioTexto + " de " + MesConvenioTexto + " del " +
    //                        r.FechaConvenio.Year.ToString() + " " + AnioConvenioTexto.ToLower() + ", solicitando que el mismo sea elevado a la categoría de Cosa Juzgada. --------------------------------------";//, parrafo){ Alignment = Element.ALIGN_JUSTIFIED });

    //                pdf.Add(new Paragraph(texto, parrafo) { Alignment = Element.ALIGN_JUSTIFIED });

    //                pdf.Add(new Paragraph("Manifiestan los comparecientes tener pleno conocimiento del contenido del convenio que vienen a ratificar en todas y cada una de sus partes, al derivarse de un acuerdo de voluntades; reconociendo y ratificando las firmas que aparecen asentadas en sus respectivos nombres. " +
    //                                      "Igualmente, las partes manifiestan que es su voluntad someterse a la competencia por materia de este Centro de Conciliación Laboral del Estado de Guanajuato, Delegación Regional " + Sede.Nombre + "." +
    //                                        " Así mismo, las partes manifiestan que se reconocen mutuamente la calidad de trabajador y patrón, así como la relación laboral a que hace referencia el convenio laboral que en este momento ratifican ante el suscrito conciliador." +
    //                                        "------------------------------------------------------------------------------------------------------------", parrafo)
    //                { Alignment = Element.ALIGN_JUSTIFIED });

    //                pdf.Add(new Paragraph("En virtud de lo anterior y dada la manifestación hecha por los comparecientes y al encontrarse en pleno ejercicio de sus derechos, así como la manifestación de su libre voluntad de sujetarse al cumplimiento del convenio presentado, es por lo que este " +
    //                               "Centro de Conciliación Laboral del Estado de Guanajuato, Delegación Regional " + Sede.Nombre + ", a través del ciudadano licenciado " + NombreConciliador + ", Conciliador, ratifica legalmente en todas y cada una de sus partes el convenio presentado y celebrado " +
    //                               "por los comparecientes al no contener renuncia de derechos, elevándose a la categoría de Cosa Juzgada y el cual consta de  fojas útiles por ambos lados y " + r.UtilUnLado + "fojas útiles por un lado, lo anterior con fundamento en lo dispuesto por los artículos 33, 684-E " +
    //                               "fracción XIII y XIV y 987 de la Ley federal del Trabajo. Regístrese la presente ratificación del convenio laboral bajo el número de expediente " + r.NumeroExpediente + ". DOY FE. ------------------------------------------------------------------------------", parrafo)
    //                { Alignment = Element.ALIGN_JUSTIFIED });
    //                            //De acuerdo al tipo de pago cuanddo el patrón es físico y por representación propia
    //                string number;
    //                string pago = string.Empty;
    //                if (EmpleadorArray != null && EmpleadorArray.Length > 0)
    //                {
    //                foreach (var e in EmpleadorArray)
    //                {
    //                    //if (e.PagoDiferido != null && e.PagoDiferido.PagoDiferidoID > 0)
    //                    if (e.Pago != null)
    //                    {
    //                        switch (e.TipoPago.TipoPagoID) //(e.TipoPago != null && e.TipoPago.TipoPagoID > 0
    //                        {
    //                            case 1://Efectivo
    //                                pago = pago + "Se hace constar que la parte patronal " + e.NombreEmpleador + "  hace entrega al trabajador " + NombreTrabajador + " de la cantidad de $" + e.Pago.Monto.ToString("0.00") + " pesos (" + e.Pago.MontoLetra + "), en efectivo, la cual recibe de conformidad y a su entera satisfacción.";
    //                                break;
    //                            case 2://Cheque
    //                                pago = pago + "Se hace constar que se entrega al trabajador " + NombreTrabajador + " la cantidad de $ " + e.Pago.Monto.ToString("0.00") + " ( " + e.Pago.MontoLetra + ") mediante CHEQUE exhibido con número " + e.Pago.Cheque + ", de la cuenta " + e.Pago.Cuenta + ", de la institución bancaria " + e.Pago.Banco +
    //                                                   ", título de crédito que se recibe salvo buen cobro. Así mismo, las partes convienen como clausula convencional penal el pago de un salario diario equivalente a $" + e.Pago.SalarioDiario.ToString("0.00") + " pesos (" + e.Pago.SalarioDiarioLetra + ") para el caso de incumplimiento del convenio " +
    //                                                   "por causas imputables a la patronal la cual se hará efectiva por cada día de mora en que incurra la patronal hasta el cumplimiento total del mismo.";
    //                                break;
    //                            case 3: //Transferencia
    //                                pago = pago + "Se hace constar que el trabajador " + NombreTrabajador + " manifiesta que el patrón " + e.NombreEmpleador + ", realizó a su favor la trasferencia electrónica de la cantidad de $ " + e.Pago.Monto.ToString("0.00") + " pesos (" + e.Pago.MontoLetra + " ) a su cuenta bancaria, la cual dicho" +
    //                                " trabajador recibe de conformidad y a su entera satisfacción, firmando al margen y al calce para debida constancia.";
    //                                break;
    //                            case 4: //Diferido
    //                                pago = pago + "Se hace constar que el patrón " + e.NombreEmpleador + ", se obliga a realizar el pago al trabajador " + NombreTrabajador + " de la cantidad de $" + e.Pago.Monto.ToString("0.00") + " pesos (" + e.Pago.MontoLetra + "), en las siguientes fechas: ";
    //                                for (int i = 0; i < e.LstPD.Count; i++)
    //                                {
    //                                     e.LstPD[i].NumeroOrdinal = UtileriasBL.ObtieneNumeroOrdinal(e.LstPD[i].Numero);
    //                                    PagoDiferido p = e.LstPD[i];
    //                                    pago = pago + p.NumeroOrdinal + " pago por la cantidad de $" + p.Monto.ToString("0.00") + " el día " + p.FechaPago.ToString("D", CultureInfo.CreateSpecificCulture("es-MX")) + ", ";
    //                                }
    //                                pago = pago + "Forma de pago con la cual el trabajador manifiesta su conformidad, firmando al margen y al calce para debida constancia.";
    //                                break;
    //                            //case 5: //En especie
    //                            //    pago = pago + "Pagado con antelación " + e.Pago.Objeto;
    //                            //    break;
    //                            //case 6: //Pagado con antelación
    //                            //    pago = pago + "Pagado con antelación " + e.Pago.Monto ;
    //                            //    break;
    //                            //case 7: //Otro
    //                            //    pago = pago + "Otro " + e.Pago.Especifique;
    //                            //    break;
    //                            default:
    //                                number = "Error";
    //                                break;
    //                        }
    //                    }
    //                }
    //                pago = pago + r.Especifique + " Firmando al margen y al calce para debida constancia. Concluido el convenio se ordena el archivo definitivo del presente expediente. Se ordena agregar las presentes constancias al expediente con número " + r.NumeroExpediente + ".- DOY FE.--------------------------------------------------";
    //                pdf.Add(new Paragraph(pago, parrafo) { Alignment = Element.ALIGN_JUSTIFIED });
    //            }

    //                pdf.Add(new Chunk("\n"));
    //                pdf.Add(new Chunk("\n"));
    //                pdf.Add(new Chunk("\n"));

    //                var tbl5 = new PdfPTable(new float[] { 1 }) { WidthPercentage = 30 };
    //                tbl5.HorizontalAlignment = Element.ALIGN_CENTER;
    //                tbl5.AddCell(new PdfPCell(new Phrase("              ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                tbl5.AddCell(new PdfPCell(new Phrase("              ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                tbl5.AddCell(new PdfPCell(new Phrase("              ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                tbl5.AddCell(new PdfPCell(new Phrase(NombreConciliador, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER, BorderWidthTop = 1 });
    //                tbl5.AddCell(new PdfPCell(new Phrase("CONCILIADOR", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                tbl5.AddCell(new PdfPCell(new Phrase("              ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                tbl5.AddCell(new PdfPCell(new Phrase("              ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                tbl5.AddCell(new PdfPCell(new Phrase("              ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                tbl5.AddCell(new PdfPCell(new Phrase(NombreTrabajador, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER, BorderWidthTop = 1 });
    //                tbl5.AddCell(new PdfPCell(new Phrase("FIRMA DEL TRABAJADOR", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //            if (EmpleadorArray != null && EmpleadorArray.Length > 0)
    //            {
    //                foreach (var i in EmpleadorArray)
    //                {

    //                    if (i.NombreRepresentante != null && i.NombreRepresentante != string.Empty && i.NombreRepresentante != "" && i.TipoPersonaID > 0 && i.TipoPersonaID == 1)
    //                    {
    //                        tbl5.AddCell(new PdfPCell(new Phrase("              ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                        tbl5.AddCell(new PdfPCell(new Phrase("              ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                        tbl5.AddCell(new PdfPCell(new Phrase("              ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                        tbl5.AddCell(new PdfPCell(new Phrase(i.NombreRepresentante, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER, VerticalAlignment = Element.ALIGN_BOTTOM, BorderWidthTop = 1 });
    //                        tbl5.AddCell(new PdfPCell(new Phrase("FIRMA DE LA PARTE PATRONAL", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                    }
    //                    else if (i.NombreRepresentante != null && i.NombreRepresentante != string.Empty && i.NombreRepresentante != "" && i.TipoPersonaID > 0 && i.TipoPersonaID == 2)
    //                    {
    //                        tbl5.AddCell(new PdfPCell(new Phrase("              ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                        tbl5.AddCell(new PdfPCell(new Phrase("              ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                        tbl5.AddCell(new PdfPCell(new Phrase("              ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                        tbl5.AddCell(new PdfPCell(new Phrase(i.NombreRepresentante, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER, VerticalAlignment = Element.ALIGN_BOTTOM, BorderWidthTop = 1 });
    //                        tbl5.AddCell(new PdfPCell(new Phrase(i.NombreEmpleador, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                        tbl5.AddCell(new PdfPCell(new Phrase("FIRMA DE LA PARTE PATRONAL", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                    }
    //                    else
    //                    {
    //                        tbl5.AddCell(new PdfPCell(new Phrase("              ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                        tbl5.AddCell(new PdfPCell(new Phrase("              ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                        tbl5.AddCell(new PdfPCell(new Phrase("              ", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                        tbl5.AddCell(new PdfPCell(new Phrase(i.NombreEmpleador, parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER, VerticalAlignment = Element.ALIGN_BOTTOM, BorderWidthTop = 1 });
    //                        tbl5.AddCell(new PdfPCell(new Phrase("FIRMA DE LA PARTE PATRONAL", parrafo)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
    //                    }
    //                }
    //            }
    //            var phrase = new Phrase();
    //            Paragraph parag = new Paragraph(phrase); 
    //            if (NombreUsuario != null && NombreUsuario != string.Empty && NombreUsuario != "")
    //            {
    //                phrase = new Phrase();
    //                phrase.Add(new Chunk("Capturó: " + iniciales, parrafo));
    //                parag = new Paragraph(phrase);
    //                parag.SetAlignment("Left");
    //                pdf.Add(parag);
    //            }
    //            pdf.Add(new Chunk("\n"));
    //            pdf.Add(new Chunk("\n"));
    //            pdf.Add(new Chunk("\n"));

    //            pdf.Add(tbl5);
    //        }
    //        catch (Exception ex)
    //        {

    //        }
    //    }
    }
}