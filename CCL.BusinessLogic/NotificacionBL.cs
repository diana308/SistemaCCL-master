using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class NotificacionBL : Notificacion
    {


        public List<Notificacion> GetPendientesCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspNotificacionAux spNo = new ResourceAccess.Procedures.uspNotificacionAux();

            try
            {
                #region Consultar el listado de notificaciones


                spNo.UseTransaction = false;

                spNo.Prepare(tipo, null);  // listar buzones

                System.Data.DataSet ds = spNo.ToDataSet();

                List<Notificacion> ListNotificaciones = new List<Notificacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Notificacion N = new Notificacion()
                    {
                        //NotificacionID = Guid.Parse(dr["NotificacionID"] != null && dr["NotificacionID"] != DBNull.Value ? dr["NotificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        DestinatarioID = Guid.Parse(dr["DestinatarioID"] != null && dr["DestinatarioID"] != DBNull.Value ? dr["DestinatarioID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt64(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        FechaNotificacion = Convert.ToDateTime(dr["FechaNotificacion"] != null && dr["FechaNotificacion"] != DBNull.Value ? dr["FechaNotificacion"] : DateTime.MinValue),
                        Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : ""),
                        DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : 0),
                        Citatorio = Convert.ToString(dr["Citatorio"] != null && dr["Citatorio"] != DBNull.Value ? dr["Citatorio"] : ""),
                        Acta = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : ""),
                        ObservacionActa = Convert.ToString(dr["ObservacionActa"] != null && dr["ObservacionActa"] != DBNull.Value ? dr["ObservacionActa"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)
                    };

                    N.Clave = Convert.ToString(dr["Clave"] != null && dr["Clave"] != DBNull.Value ? dr["Clave"] : "");
                    N.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                    N.TipoNotificacion = new TipoNotificacion();
                    N.TipoNotificacion.TipoNotificacionID = Convert.ToInt16(dr["TipoNotificacion"] != null && dr["TipoNotificacion"] != DBNull.Value ? dr["TipoNotificacion"] : 0);


                    N.Notificador = new Usuario();
                    N.Notificador.UsuarioID = Convert.ToInt32(dr["NotificadorID"] != null && dr["NotificadorID"] != DBNull.Value ? dr["NotificadorID"] : 0);


                    N.Audiencia = new Audiencia();
                    N.Audiencia.AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000");


                    N.Domicilio = new Domicilio();
                    N.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"] : 0);

                    N.TipoDestinatario = new TipoSujeto();
                    N.TipoDestinatario.TipoSujetoID = Int16.Parse(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");

                    //N.TipoNotificacion = new TipoNotificacion();
                    //N.TipoNotificacion.TipoNotificacionID = Convert.ToInt16(dr["TipoNotificacionID"] != null && dr["TipoNotificacionID"] != DBNull.Value ? dr["TipoNotificacionID"] : 0);
                    N.EstatusNotificacion = new EstatusNotificacion();
                    N.EstatusNotificacion.EstatusNotificacionID = Convert.ToInt32(dr["EstatusNotificacionID"] != null && dr["EstatusNotificacionID"] != DBNull.Value ? dr["EstatusNotificacionID"] : 0);

                    N.Solicitud = new Solicitud();
                    N.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Solicitud.SolicitanteEntregaCitatorio = bool.Parse(dr["SolicitanteEntregaCitatorio"] != null && dr["SolicitanteEntregaCitatorio"] != DBNull.Value ? dr["SolicitanteEntregaCitatorio"].ToString() : "false");
                    N.Solicitud.SePresentaronAmbos = bool.Parse(dr["SePresentaronAmbos"] != null && dr["SePresentaronAmbos"] != DBNull.Value ? dr["SePresentaronAmbos"].ToString() : "false");

                    N.Buzon = new Buzon();
                    N.Buzon.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");


                    ListNotificaciones.Add(N);
                }




                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListNotificaciones;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spNo != null)
                {
                    spNo.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNo.Dispose();
                }
            }

        }




        public List<Notificacion> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspNotificacion spNo = new ResourceAccess.Procedures.uspNotificacion();

            try
            {
                #region Consultar el listado de notificaciones


                spNo.UseTransaction = false;

                spNo.Prepare(tipo, null);  // listar buzones

                System.Data.DataSet ds = spNo.ToDataSet();

                List<Notificacion> ListNotificaciones = new List<Notificacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Notificacion N = new Notificacion()
                    {
                        NotificacionID = Guid.Parse(dr["NotificacionID"] != null && dr["NotificacionID"] != DBNull.Value ? dr["NotificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        DestinatarioID = Guid.Parse(dr["DestinatarioID"] != null && dr["DestinatarioID"] != DBNull.Value ? dr["DestinatarioID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        ContraparteID = Convert.ToInt64(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value ? dr["ContraparteID"] : 0),
                        Consecutivo = Convert.ToInt64(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        FechaNotificacion = Convert.ToDateTime(dr["FechaNotificacion"] != null && dr["FechaNotificacion"] != DBNull.Value ? dr["FechaNotificacion"] : DateTime.MinValue),
                        Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : ""),
                        DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : 0),
                        Citatorio = Convert.ToString(dr["Citatorio"] != null && dr["Citatorio"] != DBNull.Value ? dr["Citatorio"] : ""),
                        Acta = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : ""),
                        ObservacionActa = Convert.ToString(dr["ObservacionActa"] != null && dr["ObservacionActa"] != DBNull.Value ? dr["ObservacionActa"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)
                    };

                    N.Notificador = new Usuario();
                    N.Notificador.UsuarioID = Convert.ToInt32(dr["NotificadorID"] != null && dr["NotificadorID"] != DBNull.Value ? dr["NotificadorID"] : 0);


                    N.Audiencia = new Audiencia();
                    N.Audiencia.AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Audiencia.AudienciaInicio = (dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? DateTime.Parse(dr["AudienciaInicio"].ToString()) : DateTime.MinValue);


                    N.Domicilio = new Domicilio();
                    N.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"] : 0);

                    N.TipoDestinatario = new TipoSujeto();
                    N.TipoDestinatario.TipoSujetoID = Int16.Parse(dr["TipoDestinatarioID"] != null && dr["TipoDestinatarioID"] != DBNull.Value ? dr["TipoDestinatarioID"].ToString() : "0");

                    //N.TipoNotificacion = new TipoNotificacion();
                    //N.TipoNotificacion.TipoNotificacionID = Convert.ToInt16(dr["TipoNotificacionID"] != null && dr["TipoNotificacionID"] != DBNull.Value ? dr["TipoNotificacionID"] : 0);
                    N.EstatusNotificacion = new EstatusNotificacion();
                    N.EstatusNotificacion.EstatusNotificacionID = Convert.ToInt32(dr["EstatusNotificacionID"] != null && dr["EstatusNotificacionID"] != DBNull.Value ? dr["EstatusNotificacionID"] : 0);

                    N.Solicitud = new Solicitud();
                    N.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    N.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);

                    N.Buzon = new Buzon();
                    N.Buzon.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    ListNotificaciones.Add(N);
                }




                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListNotificaciones;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spNo != null)
                {
                    spNo.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNo.Dispose();
                }
            }

        }





        public List<Notificacion> GetCatalogByPropietario(string PropietarioID)
        {
            string Ruta = "C:\\CCLArchivos\\";
            string[] datos = new string []{ };
            string sed = "";
            string anio = "";
            string servicio = "";



            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspNotificacion spNo = new ResourceAccess.Procedures.uspNotificacion();

            try
            {
                #region Consultar el listado de notificaciones

                spNo.UseTransaction = false;
                spNo.Prepare(tipo, Guid.Parse(PropietarioID), 1);  // listar buzones del propietario

                System.Data.DataSet ds = spNo.ToDataSet();

                List<Notificacion> ListNotificaciones = new List<Notificacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {

                    Notificacion N = new Notificacion()
                    {
                        NotificacionID = Guid.Parse(dr["NotificacionID"] != null && dr["NotificacionID"] != DBNull.Value ? dr["NotificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        DestinatarioID = Guid.Parse(dr["DestinatarioID"] != null && dr["DestinatarioID"] != DBNull.Value ? dr["DestinatarioID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        ContraparteID = Convert.ToInt64(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value ? dr["ContraparteID"] : 0),
                        Consecutivo = Convert.ToInt64(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        FechaNotificacion = Convert.ToDateTime(dr["FechaNotificacion"] != null && dr["FechaNotificacion"] != DBNull.Value ? dr["FechaNotificacion"] : DateTime.MinValue),
                        Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : ""),
                        DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : 0),
                        Citatorio = Convert.ToString(dr["Citatorio"] != null && dr["Citatorio"] != DBNull.Value ? dr["Citatorio"] : ""),
                        Acta = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : ""),
                        ObservacionActa = Convert.ToString(dr["ObservacionActa"] != null && dr["ObservacionActa"] != DBNull.Value ? dr["ObservacionActa"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)

                    };
                    N.Audiencia = new Audiencia();
                    N.Audiencia.AudienciaInicio = Convert.ToDateTime(dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? dr["AudienciaInicio"] : DateTime.MinValue);
                    N.Audiencia.FechaAudManual = Convert.ToDateTime(dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? dr["FechaAudManual"] : DateTime.MinValue);

                    N.Audiencia.Sede = new Sede();
                    N.Audiencia.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                        
                    N.Solicitud = new Solicitud();
                    N.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    N.Digitalizacion = new Digitalizacion();
                    N.Digitalizacion.Nombre = Convert.ToString(dr["NombreDigitalizacion"] != null && dr["NombreDigitalizacion"] != DBNull.Value ? dr["NombreDigitalizacion"] : "");

                    datos = N.Solicitud.NumeroExpediente.Split('/');

                    try
                    {
                        sed = datos != null && datos.Length > 1 ? datos[2] : "";
                        anio = datos != null && datos.Length >= 1 ? datos[1] : "";
                        servicio = datos != null && datos.Length > 2 ? datos[3] : "";
                    }
                    catch (Exception ex)
                    {

                    }

                    string filePath = Ruta + sed + "\\" + servicio + "\\" + anio + "\\" +
                  N.Solicitud.NumeroExpediente.Replace('/', '_') + "\\" + N.Digitalizacion.Nombre;

                    if (System.IO.File.Exists(filePath))
                    {
                        try
                        {
                            N.Documento = System.IO.File.ReadAllBytes(filePath);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error leyendo el archivo: {ex.Message}");
                            N.Documento = null; // Asignar un valor nulo si ocurre un error inesperado
                        }
                    }
                    else
                    {
                        // Si el archivo no existe, maneja el caso asignando un valor predeterminado o dejando N.Documento vacío.
                        Console.WriteLine($"El archivo no existe: {filePath}");
                        N.Documento = null;
                    }
 
                    //N.Documento = System.IO.File.ReadAllBytes(Ruta + sed + "\\" + servicio + "\\" + anio + "\\" + N.Solicitud.NumeroExpediente.Replace('/', '_') + "\\" + N.Digitalizacion.Nombre);


                    ListNotificaciones.Add(N);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListNotificaciones;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spNo != null)
                {
                    spNo.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNo.Dispose();
                }
            }




        }

        //GetByNotificador
        public List<Notificacion> GetCatalogByNotificador(string NotificadorID)
        {
            int tipo = (Int16)DBAction.BUSCAR_SEGUNDA;
            CCL.ResourceAccess.Procedures.uspNotificacion spNo = new ResourceAccess.Procedures.uspNotificacion();
            try
            {
                #region Consultar el listado de notificaciones por notificador

                spNo.UseTransaction = false;
                spNo.Prepare_1(tipo, Convert.ToInt32(NotificadorID), 1);  // listar buzones del notificador
                System.Data.DataSet ds = spNo.ToDataSet();
                List<Notificacion> ListNotificaciones = new List<Notificacion>();
                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Notificacion N = new Notificacion()
                    {
                        NotificacionID = Guid.Parse(dr["NotificacionID"] != null && dr["NotificacionID"] != DBNull.Value ? dr["NotificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        DestinatarioID = Guid.Parse(dr["DestinatarioID"] != null && dr["DestinatarioID"] != DBNull.Value ? dr["DestinatarioID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        ContraparteID = Convert.ToInt64(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value ? dr["ContraparteID"] : 0),
                        Clave = Convert.ToString(dr["Clave"] != null && dr["Clave"] != DBNull.Value ? dr["Clave"] : ""),
                        SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"] : 0),
                        Consecutivo = Convert.ToInt64(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        FechaNotificacion = Convert.ToDateTime(dr["FechaNotificacion"] != null && dr["FechaNotificacion"] != DBNull.Value ? dr["FechaNotificacion"] : DateTime.MinValue),
                        Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : ""),
                        EstatusNotificacionID = Convert.ToInt16(dr["EstatusNotificacionID"] != null && dr["EstatusNotificacionID"] != DBNull.Value ? dr["EstatusNotificacionID"] : 0),
                        DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : 0),
                        Citatorio = Convert.ToString(dr["Citatorio"] != null && dr["Citatorio"] != DBNull.Value ? dr["Citatorio"] : ""),
                        Acta = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : ""),
                        ObservacionActa = Convert.ToString(dr["ObservacionActa"] != null && dr["ObservacionActa"] != DBNull.Value ? dr["ObservacionActa"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        Diferencia = Convert.ToInt32(dr["Diferencia"] != null && dr["Diferencia"] != DBNull.Value ? dr["Diferencia"] : 0),
                    };


                    N.Domicilio = new Domicilio();
                    N.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"] : "");
                    N.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"] : "S/N");
                    N.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"] : "");
                    N.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    N.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");
                    N.Domicilio.Municipio = new Municipio();
                    N.Domicilio.Municipio.Nombre = Convert.ToString(dr["NombreMunicipio"] != null && dr["NombreMunicipio"] != DBNull.Value ? dr["NombreMunicipio"] : "");

                    N.EstatusNotificacion = new EstatusNotificacion();
                    N.EstatusNotificacion.EstatusNotificacionID = Convert.ToInt16(dr["EstatusNotificacionID"] != null && dr["EstatusNotificacionID"] != DBNull.Value ? dr["EstatusNotificacionID"] : "");

                    switch (N.EstatusNotificacion.EstatusNotificacionID)
                    {
                        case 1:
                            N.EstatusNotificacion.Nombre = DBEstatusNotificacion.NUEVA.ToString();
                            break;
                        case 2:
                            N.EstatusNotificacion.Nombre = DBEstatusNotificacion.ASIGNADA.ToString();
                            break;
                        case 3:
                            N.EstatusNotificacion.Nombre = DBEstatusNotificacion.NOTIFICADA.ToString();
                            break;
                        case 4:
                            N.EstatusNotificacion.Nombre = DBEstatusNotificacion.NO_SE_LOCALIZO.ToString();
                            break;
                        case 5:
                            N.EstatusNotificacion.Nombre = DBEstatusNotificacion.CANCELADA.ToString();
                            break;
                        case 6:
                            N.EstatusNotificacion.Nombre = DBEstatusNotificacion.REASIGNADA.ToString();
                            break;
                    }
                    N.TipoDestinatario = new TipoSujeto();
                    N.TipoDestinatario.TipoSujetoID = Int16.Parse(dr["TipoDestinatarioID"] != null && dr["TipoDestinatarioID"] != DBNull.Value ? dr["TipoDestinatarioID"].ToString() : "0");

                    N.TipoNotificacion = new TipoNotificacion();
                    N.TipoNotificacion.TipoNotificacionID = Convert.ToInt16(dr["TipoNotificacionID"] != null && dr["TipoNotificacionID"] != DBNull.Value ? dr["TipoNotificacionID"] : 0);

                    N.Solicitud = new Solicitud();
                    N.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Solicitud.FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue);
                    N.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    N.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);

                    N.Audiencia = new Audiencia();
                    N.Audiencia.AudienciaInicio = Convert.ToDateTime(dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? dr["AudienciaInicio"] : DateTime.MinValue);
                    try
                    {
                        N.Audiencia.FechaAudManual = Convert.ToDateTime(dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? dr["FechaAudManual"] : DateTime.MinValue);
                    }
                    catch { }

                    N.RamaEmpresa = new RamaEmpresa();
                    N.RamaEmpresa.Nombre = Convert.ToString(dr["NombreRama"] != null && dr["NombreRama"] != DBNull.Value ? dr["NombreRama"] : "");

                    N.GiroEmpresa = new GiroEmpresa();
                    N.GiroEmpresa.Nombre = Convert.ToString(dr["NombreGiro"] != null && dr["NombreGiro"] != DBNull.Value ? dr["NombreGiro"] : "");

                    N.Notificador = new Usuario();
                    N.Notificador.UsuarioID = Convert.ToInt32(dr["NotificadorID"] != null && dr["NotificadorID"] != DBNull.Value ? dr["NotificadorID"] : 0);

                    N.Buzon = new Buzon();
                    N.Buzon.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    N.Persona = new Persona();
                    N.Persona.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Persona.Nombre = Convert.ToString(dr["NombrePersona"] != null && dr["NombrePersona"] != DBNull.Value ? dr["NombrePersona"].ToString() : "");
                    N.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    N.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");

                    N.Empresa = new Empresa();
                    N.Empresa.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Empresa.NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"].ToString() : "");
                    N.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");

                    N.Contraparte = new Contraparte();
                    N.Contraparte.Nombre = Convert.ToString(dr["NombreContra"] != null && dr["NombreContra"] != DBNull.Value ? dr["NombreContra"].ToString() : "");
                    N.Contraparte.PrimerApellido = Convert.ToString(dr["PrimerApellidoContra"] != null && dr["PrimerApellidoContra"] != DBNull.Value ? dr["PrimerApellidoContra"].ToString() : "");
                    N.Contraparte.SegundoApellido = Convert.ToString(dr["SegundoApellidoContra"] != null && dr["SegundoApellidoContra"] != DBNull.Value ? dr["SegundoApellidoContra"].ToString() : "");
                    N.Contraparte.RazonSocial = Convert.ToString(dr["RazonSocialContra"] != null && dr["RazonSocialContra"] != DBNull.Value ? dr["RazonSocialContra"].ToString() : "");

                    N.Digitalizacion = new Digitalizacion();
                    N.Digitalizacion.Nombre = Convert.ToString(dr["NombreDigitalizacion"] != null && dr["NombreDigitalizacion"] != DBNull.Value ? dr["NombreDigitalizacion"].ToString() : "");

                    ListNotificaciones.Add(N);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListNotificaciones;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spNo != null)
                {
                    spNo.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNo.Dispose();
                }
            }
        }


        public Notificacion GetNotificacionByAudienciaDesID(string AudienciaID, string DestinatarioID)
        {

            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            CCL.ResourceAccess.Procedures.uspNotificacion spNo = new ResourceAccess.Procedures.uspNotificacion();

            try
            {
                #region Consultar LA NOTIFICACION


                spNo.UseTransaction = false;
                spNo.Prepare(tipo, Guid.Parse(AudienciaID), Guid.Parse(DestinatarioID));

                System.Data.DataSet ds = spNo.ToDataSet();

                Notificacion N = new Notificacion();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    N = new Notificacion()
                    {
                        NotificacionID = Guid.Parse(dr["NotificacionID"] != null && dr["NotificacionID"] != DBNull.Value ? dr["NotificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        DestinatarioID = Guid.Parse(dr["DestinatarioID"] != null && dr["DestinatarioID"] != DBNull.Value ? dr["DestinatarioID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        ContraparteID = Convert.ToInt64(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value ? dr["ContraparteID"] : 0),
                        Consecutivo = Convert.ToInt64(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        FechaNotificacion = Convert.ToDateTime(dr["FechaNotificacion"] != null && dr["FechaNotificacion"] != DBNull.Value ? dr["FechaNotificacion"] : DateTime.MinValue),
                        Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : ""),
                        DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : 0),
                        Citatorio = Convert.ToString(dr["Citatorio"] != null && dr["Citatorio"] != DBNull.Value ? dr["Citatorio"] : ""),
                        Clave = Convert.ToString(dr["Clave"] != null && dr["Clave"] != DBNull.Value ? dr["Clave"] : ""),
                        Acta = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : ""),
                        ObservacionActa = Convert.ToString(dr["ObservacionActa"] != null && dr["ObservacionActa"] != DBNull.Value ? dr["ObservacionActa"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)
                    };

                    N.Notificador = new Usuario();
                    N.Notificador.UsuarioID = Convert.ToInt32(dr["NotificadorID"] != null && dr["NotificadorID"] != DBNull.Value ? dr["NotificadorID"] : 0);

                    N.Audiencia = new Audiencia();
                    N.Audiencia.AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Audiencia.AudienciaInicio = (dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? DateTime.Parse(dr["AudienciaInicio"].ToString()) : DateTime.MinValue);

                    N.Domicilio = new Domicilio();
                    N.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"] : 0);
                    N.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    N.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");
                    N.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"] : "");
                    N.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"] : "");
                    N.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"] : "");
                    N.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"] : "");
                    N.Domicilio.NumeroInterior = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"] : "");
                    N.Domicilio.Municipio = new Municipio();
                    N.Domicilio.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"] : "");

                    N.EstatusNotificacion = new EstatusNotificacion();
                    N.EstatusNotificacion.EstatusNotificacionID = Convert.ToInt32(dr["EstatusNotificacionID"] != null && dr["EstatusNotificacionID"] != DBNull.Value ? dr["EstatusNotificacionID"] : 0);

                    N.TipoDestinatario = new TipoSujeto();
                    N.TipoDestinatario.TipoSujetoID = Int16.Parse(dr["TipoDestinatarioID"] != null && dr["TipoDestinatarioID"] != DBNull.Value ? dr["TipoDestinatarioID"].ToString() : "0");

                    N.TipoNotificacion = new TipoNotificacion();
                    N.TipoNotificacion.TipoNotificacionID = Convert.ToInt16(dr["TipoNotificacionID"] != null && dr["TipoNotificacionID"] != DBNull.Value ? dr["TipoNotificacionID"] : 0);

                    N.Solicitud = new Solicitud();
                    N.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    N.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);

                    N.Buzon = new Buzon();
                    N.Buzon.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    N.Persona = new Persona();
                    N.Empresa = new Empresa();

                    try
                    {

                        N.Empresa.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        N.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                        N.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");

                        N.Persona.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        N.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                        N.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                        N.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    }
                    catch (Exception e)
                    { }

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return N;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spNo != null)
                {
                    spNo.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNo.Dispose();
                }
            }
        }

        /// <summary>
        /// Fecha: 1 de Noviembre de 2022
        /// Descripción: Obtener Notificación de una Audiencia y determinada Contraparte
        /// </summary>
        /// <param name="AudienciaID"></param>
        /// <param name="ContraparteID"></param>
        /// <param name="Activo"></param>
        /// <returns></returns>
        //Buscar notificaciones de una audiencia y de una contraparte determinada
        public Notificacion GetNotificacionByAudienciaContraID(Guid AudienciaID, Int64 ContraparteID, Int16 Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            CCL.ResourceAccess.Procedures.uspNotificacion spNo = new ResourceAccess.Procedures.uspNotificacion();

            try
            {
                #region Consultar LA NOTIFICACION


                spNo.UseTransaction = false;
                spNo.Prepare(tipo, AudienciaID, ContraparteID, Activo);

                System.Data.DataSet ds = spNo.ToDataSet();

                Notificacion N = new Notificacion();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    N = new Notificacion()
                    {
                        NotificacionID = Guid.Parse(dr["NotificacionID"] != null && dr["NotificacionID"] != DBNull.Value ? dr["NotificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        DestinatarioID = Guid.Parse(dr["DestinatarioID"] != null && dr["DestinatarioID"] != DBNull.Value ? dr["DestinatarioID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        ContraparteID = Convert.ToInt64(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value ? dr["ContraparteID"] : 0),
                        Consecutivo = Convert.ToInt64(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        FechaNotificacion = Convert.ToDateTime(dr["FechaNotificacion"] != null && dr["FechaNotificacion"] != DBNull.Value ? dr["FechaNotificacion"] : DateTime.MinValue),
                        Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : ""),
                        DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : 0),
                        Citatorio = Convert.ToString(dr["Citatorio"] != null && dr["Citatorio"] != DBNull.Value ? dr["Citatorio"] : ""),
                        Clave = Convert.ToString(dr["Clave"] != null && dr["Clave"] != DBNull.Value ? dr["Clave"] : ""),
                        Acta = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : ""),
                        ObservacionActa = Convert.ToString(dr["ObservacionActa"] != null && dr["ObservacionActa"] != DBNull.Value ? dr["ObservacionActa"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)
                    };

                    N.Notificador = new Usuario();
                    N.Notificador.UsuarioID = Convert.ToInt32(dr["NotificadorID"] != null && dr["NotificadorID"] != DBNull.Value ? dr["NotificadorID"] : 0);

                    N.Audiencia = new Audiencia();
                    N.Audiencia.AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Audiencia.AudienciaInicio = (dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? DateTime.Parse(dr["AudienciaInicio"].ToString()) : DateTime.MinValue);

                    N.Domicilio = new Domicilio();
                    N.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"] : 0);
                    N.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    N.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");
                    N.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"] : "");
                    N.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"] : "");
                    N.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"] : "");
                    N.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"] : "");
                    N.Domicilio.NumeroInterior = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"] : "");
                    N.Domicilio.Municipio = new Municipio();
                    N.Domicilio.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"] : "");

                    N.EstatusNotificacion = new EstatusNotificacion();
                    N.EstatusNotificacion.EstatusNotificacionID = Convert.ToInt32(dr["EstatusNotificacionID"] != null && dr["EstatusNotificacionID"] != DBNull.Value ? dr["EstatusNotificacionID"] : 0);

                    N.TipoDestinatario = new TipoSujeto();
                    N.TipoDestinatario.TipoSujetoID = Int16.Parse(dr["TipoDestinatarioID"] != null && dr["TipoDestinatarioID"] != DBNull.Value ? dr["TipoDestinatarioID"].ToString() : "0");

                    N.TipoNotificacion = new TipoNotificacion();
                    N.TipoNotificacion.TipoNotificacionID = Convert.ToInt16(dr["TipoNotificacionID"] != null && dr["TipoNotificacionID"] != DBNull.Value ? dr["TipoNotificacionID"] : 0);

                    N.Solicitud = new Solicitud();
                    N.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    N.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);

                    N.Buzon = new Buzon();
                    N.Buzon.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    N.Persona = new Persona();
                    N.Empresa = new Empresa();

                    try
                    {

                        N.Empresa.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        N.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                        N.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");

                        N.Persona.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        N.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                        N.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                        N.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    }
                    catch (Exception e)
                    { }

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return N;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spNo != null)
                {
                    spNo.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNo.Dispose();
                }
            }
        }




        /// <summary>
        /// Regresa las Notificaciones hechas a un audiencia en Particular
        /// Se usa para listar los documentos digitalizados de una Audiencia
        /// </summary>
        /// <param name="AudienciaID"></param>
        /// <returns></returns>
        public List<Notificacion> GetNotificacionByAudiencia(string AudienciaID)
        {

            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            CCL.ResourceAccess.Procedures.uspNotificacion spNo = new ResourceAccess.Procedures.uspNotificacion();

            try
            {
                #region Consultar LA NOTIFICACION


                spNo.UseTransaction = false;
                spNo.Prepare(tipo, Guid.Parse(AudienciaID), null);

                System.Data.DataSet ds = spNo.ToDataSet();

                List<Notificacion> ListNotificaciones = new List<Notificacion>();
                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Notificacion N = new Notificacion()
                    {
                        NotificacionID = Guid.Parse(dr["NotificacionID"] != null && dr["NotificacionID"] != DBNull.Value ? dr["NotificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        DestinatarioID = Guid.Parse(dr["DestinatarioID"] != null && dr["DestinatarioID"] != DBNull.Value ? dr["DestinatarioID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        ContraparteID = Convert.ToInt64(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value ? dr["ContraparteID"] : 0),
                        Consecutivo = Convert.ToInt64(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        FechaNotificacion = Convert.ToDateTime(dr["FechaNotificacion"] != null && dr["FechaNotificacion"] != DBNull.Value ? dr["FechaNotificacion"] : DateTime.MinValue),
                        Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : ""),
                        DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : 0),
                        Citatorio = Convert.ToString(dr["Citatorio"] != null && dr["Citatorio"] != DBNull.Value ? dr["Citatorio"] : ""),
                        Clave = Convert.ToString(dr["Clave"] != null && dr["Clave"] != DBNull.Value ? dr["Clave"] : ""),
                        Acta = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : ""),
                        ObservacionActa = Convert.ToString(dr["ObservacionActa"] != null && dr["ObservacionActa"] != DBNull.Value ? dr["ObservacionActa"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)
                    };

                    N.Notificador = new Usuario();
                    N.Notificador.UsuarioID = Convert.ToInt32(dr["NotificadorID"] != null && dr["NotificadorID"] != DBNull.Value ? dr["NotificadorID"] : 0);

                    N.Audiencia = new Audiencia();
                    N.Audiencia.AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Audiencia.AudienciaInicio = (dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? DateTime.Parse(dr["AudienciaInicio"].ToString()) : DateTime.MinValue);

                    N.Domicilio = new Domicilio();
                    N.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"] : 0);
                    N.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    N.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");
                    N.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"] : "");
                    N.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"] : "");
                    N.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"] : "");
                    N.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"] : "");
                    N.Domicilio.NumeroInterior = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"] : "");
                    N.Domicilio.Municipio = new Municipio();
                    N.Domicilio.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"] : "");

                    N.EstatusNotificacion = new EstatusNotificacion();
                    N.EstatusNotificacion.EstatusNotificacionID = Convert.ToInt32(dr["EstatusNotificacionID"] != null && dr["EstatusNotificacionID"] != DBNull.Value ? dr["EstatusNotificacionID"] : 0);

                    N.TipoDestinatario = new TipoSujeto();
                    N.TipoDestinatario.TipoSujetoID = Int16.Parse(dr["TipoDestinatarioID"] != null && dr["TipoDestinatarioID"] != DBNull.Value ? dr["TipoDestinatarioID"].ToString() : "0");

                    N.TipoNotificacion = new TipoNotificacion();
                    N.TipoNotificacion.TipoNotificacionID = Convert.ToInt16(dr["TipoNotificacionID"] != null && dr["TipoNotificacionID"] != DBNull.Value ? dr["TipoNotificacionID"] : 0);

                    N.Solicitud = new Solicitud();
                    N.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    N.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);

                    N.Buzon = new Buzon();
                    N.Buzon.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    N.Persona = new Persona();
                    N.Empresa = new Empresa();

                    try
                    {

                        N.Empresa.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        N.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                        N.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");

                        N.Persona.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        N.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                        N.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                        N.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    }
                    catch (Exception e)
                    { }

                    ListNotificaciones.Add(N);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListNotificaciones;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spNo != null)
                {
                    spNo.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNo.Dispose();
                }
            }
        }

        public List<Notificacion> GetNotificacionByDigitalizacion(string digitalizacionID)
        {

            int tipo = (Int16)DBAction.BUSCAR_SEXTA;
            CCL.ResourceAccess.Procedures.uspNotificacion spNo = new ResourceAccess.Procedures.uspNotificacion();

            try
            {
                #region Consultar LA NOTIFICACION


                spNo.UseTransaction = false;
                spNo.Prepare(tipo, null, null, null, null, null, null, null, null, null, null, null,null,null, null, null, null, Convert.ToInt64(digitalizacionID), null, null, null, null, null, null, null, null );              
                        
                System.Data.DataSet ds = spNo.ToDataSet();

                List<Notificacion> ListNotificaciones = new List<Notificacion>();
                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Notificacion N = new Notificacion()
                    {
                        NotificacionID = Guid.Parse(dr["NotificacionID"] != null && dr["NotificacionID"] != DBNull.Value ? dr["NotificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        DestinatarioID = Guid.Parse(dr["DestinatarioID"] != null && dr["DestinatarioID"] != DBNull.Value ? dr["DestinatarioID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        ContraparteID = Convert.ToInt64(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value ? dr["ContraparteID"] : 0),
                        Consecutivo = Convert.ToInt64(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        FechaNotificacion = Convert.ToDateTime(dr["FechaNotificacion"] != null && dr["FechaNotificacion"] != DBNull.Value ? dr["FechaNotificacion"] : DateTime.MinValue),
                        Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : ""),
                        DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : 0),
                        Citatorio = Convert.ToString(dr["Citatorio"] != null && dr["Citatorio"] != DBNull.Value ? dr["Citatorio"] : ""),
                        Clave = Convert.ToString(dr["Clave"] != null && dr["Clave"] != DBNull.Value ? dr["Clave"] : ""),
                        Acta = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : ""),
                        ObservacionActa = Convert.ToString(dr["ObservacionActa"] != null && dr["ObservacionActa"] != DBNull.Value ? dr["ObservacionActa"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)
                    };

                    N.Notificador = new Usuario();
                    N.Notificador.UsuarioID = Convert.ToInt32(dr["NotificadorID"] != null && dr["NotificadorID"] != DBNull.Value ? dr["NotificadorID"] : 0);

                    N.Audiencia = new Audiencia();
                    N.Audiencia.AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Audiencia.AudienciaInicio = (dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? DateTime.Parse(dr["AudienciaInicio"].ToString()) : DateTime.MinValue);

                    N.Domicilio = new Domicilio();
                    N.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"] : 0);
                    N.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    N.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");
                    N.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"] : "");
                    N.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"] : "");
                    N.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"] : "");
                    N.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"] : "");
                    N.Domicilio.NumeroInterior = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"] : "");
                    N.Domicilio.Municipio = new Municipio();
                    N.Domicilio.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"] : "");

                    N.EstatusNotificacion = new EstatusNotificacion();
                    N.EstatusNotificacion.EstatusNotificacionID = Convert.ToInt32(dr["EstatusNotificacionID"] != null && dr["EstatusNotificacionID"] != DBNull.Value ? dr["EstatusNotificacionID"] : 0);

                    N.TipoDestinatario = new TipoSujeto();
                    N.TipoDestinatario.TipoSujetoID = Int16.Parse(dr["TipoDestinatarioID"] != null && dr["TipoDestinatarioID"] != DBNull.Value ? dr["TipoDestinatarioID"].ToString() : "0");

                    N.TipoNotificacion = new TipoNotificacion();
                    N.TipoNotificacion.TipoNotificacionID = Convert.ToInt16(dr["TipoNotificacionID"] != null && dr["TipoNotificacionID"] != DBNull.Value ? dr["TipoNotificacionID"] : 0);

                    N.Solicitud = new Solicitud();
                    N.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    N.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);

                    N.Buzon = new Buzon();
                    N.Buzon.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    N.Persona = new Persona();
                    N.Empresa = new Empresa();

                    try
                    {

                        N.Empresa.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        N.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                        N.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");

                        N.Persona.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        N.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                        N.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                        N.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    }
                    catch (Exception e)
                    { }

                    ListNotificaciones.Add(N);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListNotificaciones;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spNo != null)
                {
                    spNo.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNo.Dispose();
                }
            }
        }


        public Notificacion GetNotificacionByAudienciaDesClave(string AudienciaID, string Clave)
        {
            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            CCL.ResourceAccess.Procedures.uspNotificacion spNo = new ResourceAccess.Procedures.uspNotificacion();

            try
            {
                #region Consultar LA NOTIFICACION

                spNo.UseTransaction = false;
                spNo.Prepare(tipo, Guid.Parse(AudienciaID), null, Clave);

                System.Data.DataSet ds = spNo.ToDataSet();

                Notificacion N = new Notificacion();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    N = new Notificacion()
                    {
                        NotificacionID = Guid.Parse(dr["NotificacionID"] != null && dr["NotificacionID"] != DBNull.Value ? dr["NotificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        DestinatarioID = Guid.Parse(dr["DestinatarioID"] != null && dr["DestinatarioID"] != DBNull.Value ? dr["DestinatarioID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        ContraparteID = Convert.ToInt64(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value ? dr["ContraparteID"] : 0),
                        Consecutivo = Convert.ToInt64(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        FechaNotificacion = Convert.ToDateTime(dr["FechaNotificacion"] != null && dr["FechaNotificacion"] != DBNull.Value ? dr["FechaNotificacion"] : DateTime.MinValue),
                        Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : ""),
                        DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : 0),
                        Citatorio = Convert.ToString(dr["Citatorio"] != null && dr["Citatorio"] != DBNull.Value ? dr["Citatorio"] : ""),
                        Clave = Convert.ToString(dr["Clave"] != null && dr["Clave"] != DBNull.Value ? dr["Clave"] : ""),
                        Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                        Acta = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : ""),
                        ObservacionActa = Convert.ToString(dr["ObservacionActa"] != null && dr["ObservacionActa"] != DBNull.Value ? dr["ObservacionActa"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)
                    };

                    N.Notificador = new Usuario();
                    N.Notificador.UsuarioID = Convert.ToInt32(dr["NotificadorID"] != null && dr["NotificadorID"] != DBNull.Value ? dr["NotificadorID"] : 0);

                    N.Audiencia = new Audiencia();
                    N.Audiencia.AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Audiencia.AudienciaInicio = (dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? DateTime.Parse(dr["AudienciaInicio"].ToString()) : DateTime.MinValue);

                    N.Domicilio = new Domicilio();
                    N.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"] : 0);
                    N.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    N.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");
                    N.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"] : "");
                    N.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"] : "");
                    N.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"] : "");
                    N.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"] : "");
                    N.Domicilio.NumeroInterior = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"] : "");
                    N.Domicilio.Municipio = new Municipio();
                    N.Domicilio.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"] : "");

                    N.EstatusNotificacion = new EstatusNotificacion();
                    N.EstatusNotificacion.EstatusNotificacionID = Convert.ToInt32(dr["EstatusNotificacionID"] != null && dr["EstatusNotificacionID"] != DBNull.Value ? dr["EstatusNotificacionID"] : 0);

                    N.TipoDestinatario = new TipoSujeto();
                    N.TipoDestinatario.TipoSujetoID = Int16.Parse(dr["TipoDestinatarioID"] != null && dr["TipoDestinatarioID"] != DBNull.Value ? dr["TipoDestinatarioID"].ToString() : "0");

                    N.TipoNotificacion = new TipoNotificacion();
                    N.TipoNotificacion.TipoNotificacionID = Convert.ToInt16(dr["TipoNotificacionID"] != null && dr["TipoNotificacionID"] != DBNull.Value ? dr["TipoNotificacionID"] : 0);

                    N.Solicitud = new Solicitud();
                    N.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    N.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);

                    N.Buzon = new Buzon();
                    N.Buzon.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    N.Persona = new Persona();
                    N.Empresa = new Empresa();

                    try
                    {
                        try
                        {
                            N.Empresa.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                            N.Persona.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                            N.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                            N.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");

                            N.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                            N.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                            N.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                            N.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");

                        }
                        catch
                        {
                            N.Empresa.EmpresaID = Guid.Parse("00000000-0000-0000-0000-000000000000");
                            N.Persona.PersonaID = Guid.Parse("00000000-0000-0000-0000-000000000000");
                        }

                        if (N.TipoDestinatario.TipoSujetoID == 1 && (N.Persona.CURP == null || N.Persona.CURP == ""))
                        {
                            N.Persona.CURP = Convert.ToString(dr["Clave"] != null && dr["Clave"] != DBNull.Value ? dr["Clave"].ToString() : "");
                            N.Persona.Nombre = Convert.ToString(dr["NombreContra"] != null && dr["NombreContra"] != DBNull.Value ? dr["NombreContra"].ToString() : "");
                            N.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellidoContra"] != null && dr["PrimerApellidoContra"] != DBNull.Value ? dr["PrimerApellidoContra"].ToString() : "");
                            N.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellidoContra"] != null && dr["SegundoApellidoContra"] != DBNull.Value ? dr["SegundoApellidoContra"].ToString() : "");

                        }

                        if (N.TipoDestinatario.TipoSujetoID == 2 && (N.Empresa.RFC == null || N.Empresa.RFC == ""))
                        {
                            N.Empresa.RFC = Convert.ToString(dr["Clave"] != null && dr["Clave"] != DBNull.Value ? dr["Clave"].ToString() : "");
                            N.Empresa.NombreComercial = Convert.ToString(dr["NombreContra"] != null && dr["NombreContra"] != DBNull.Value ? dr["NombreContra"].ToString() : "");
                            N.Empresa.RazonSocial = Convert.ToString(dr["RazonSocialContra"] != null && dr["RazonSocialContra"] != DBNull.Value ? dr["RazonSocialContra"].ToString() : "");

                        }


                    }
                    catch (Exception e)
                    { }

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return N;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spNo != null)
                {
                    spNo.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNo.Dispose();
                }
            }
        }

        public Notificacion GetNotificacionByAudienciaDesNombre(string AudienciaID, string Nombre)
        {
            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            CCL.ResourceAccess.Procedures.uspNotificacion spNo = new ResourceAccess.Procedures.uspNotificacion();

            try
            {
                #region Consultar LA NOTIFICACION

                spNo.UseTransaction = false;
                spNo.Prepare(tipo, Guid.Parse(AudienciaID), null, null, Nombre.Replace('_', '&').Replace(';', '.'), 1);

                System.Data.DataSet ds = spNo.ToDataSet();

                Notificacion N = new Notificacion();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    N = new Notificacion()
                    {
                        NotificacionID = Guid.Parse(dr["NotificacionID"] != null && dr["NotificacionID"] != DBNull.Value ? dr["NotificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        DestinatarioID = Guid.Parse(dr["DestinatarioID"] != null && dr["DestinatarioID"] != DBNull.Value ? dr["DestinatarioID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        ContraparteID = Convert.ToInt64(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value ? dr["ContraparteID"] : 0),
                        Consecutivo = Convert.ToInt64(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        FechaNotificacion = Convert.ToDateTime(dr["FechaNotificacion"] != null && dr["FechaNotificacion"] != DBNull.Value ? dr["FechaNotificacion"] : DateTime.MinValue),
                        Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : ""),
                        DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : 0),
                        Citatorio = Convert.ToString(dr["Citatorio"] != null && dr["Citatorio"] != DBNull.Value ? dr["Citatorio"] : ""),
                        Clave = Convert.ToString(dr["Clave"] != null && dr["Clave"] != DBNull.Value ? dr["Clave"] : ""),
                        Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                        Acta = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : ""),
                        ObservacionActa = Convert.ToString(dr["ObservacionActa"] != null && dr["ObservacionActa"] != DBNull.Value ? dr["ObservacionActa"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)
                    };

                    N.Notificador = new Usuario();
                    N.Notificador.UsuarioID = Convert.ToInt32(dr["NotificadorID"] != null && dr["NotificadorID"] != DBNull.Value ? dr["NotificadorID"] : 0);

                    N.Audiencia = new Audiencia();
                    N.Audiencia.AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Audiencia.AudienciaInicio = (dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? DateTime.Parse(dr["AudienciaInicio"].ToString()) : DateTime.MinValue);

                    N.Domicilio = new Domicilio();
                    N.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"] : 0);
                    N.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    N.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");
                    N.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"] : "");
                    N.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"] : "");
                    N.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"] : "");
                    N.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"] : "");
                    N.Domicilio.NumeroInterior = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"] : "");
                    N.Domicilio.Municipio = new Municipio();
                    N.Domicilio.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"] : "");

                    N.EstatusNotificacion = new EstatusNotificacion();
                    N.EstatusNotificacion.EstatusNotificacionID = Convert.ToInt32(dr["EstatusNotificacionID"] != null && dr["EstatusNotificacionID"] != DBNull.Value ? dr["EstatusNotificacionID"] : 0);

                    N.TipoDestinatario = new TipoSujeto();
                    N.TipoDestinatario.TipoSujetoID = Int16.Parse(dr["TipoDestinatarioID"] != null && dr["TipoDestinatarioID"] != DBNull.Value ? dr["TipoDestinatarioID"].ToString() : "0");

                    N.TipoNotificacion = new TipoNotificacion();
                    N.TipoNotificacion.TipoNotificacionID = Convert.ToInt16(dr["TipoNotificacionID"] != null && dr["TipoNotificacionID"] != DBNull.Value ? dr["TipoNotificacionID"] : 0);

                    N.Solicitud = new Solicitud();
                    N.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    N.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);

                    N.Buzon = new Buzon();
                    N.Buzon.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    N.Persona = new Persona();
                    N.Empresa = new Empresa();

                    try
                    {
                        try
                        {
                            N.Empresa.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                            N.Persona.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                            N.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                            N.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");

                            N.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                            N.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                            N.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                            N.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");

                        }
                        catch
                        {
                            N.Empresa.EmpresaID = Guid.Parse("00000000-0000-0000-0000-000000000000");
                            N.Persona.PersonaID = Guid.Parse("00000000-0000-0000-0000-000000000000");
                        }

                        if (N.TipoDestinatario.TipoSujetoID == 1 && (N.Persona.CURP == null || N.Persona.CURP == ""))
                        {
                            N.Persona.CURP = Convert.ToString(dr["Clave"] != null && dr["Clave"] != DBNull.Value ? dr["Clave"].ToString() : "");
                            N.Persona.Nombre = Convert.ToString(dr["NombreContra"] != null && dr["NombreContra"] != DBNull.Value ? dr["NombreContra"].ToString() : "");
                            N.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellidoContra"] != null && dr["PrimerApellidoContra"] != DBNull.Value ? dr["PrimerApellidoContra"].ToString() : "");
                            N.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellidoContra"] != null && dr["SegundoApellidoContra"] != DBNull.Value ? dr["SegundoApellidoContra"].ToString() : "");

                        }

                        if (N.TipoDestinatario.TipoSujetoID == 2 && (N.Empresa.RFC == null || N.Empresa.RFC == ""))
                        {
                            N.Empresa.RFC = Convert.ToString(dr["Clave"] != null && dr["Clave"] != DBNull.Value ? dr["Clave"].ToString() : "");
                            N.Empresa.NombreComercial = Convert.ToString(dr["NombreContra"] != null && dr["NombreContra"] != DBNull.Value ? dr["NombreContra"].ToString() : "");
                            N.Empresa.RazonSocial = Convert.ToString(dr["RazonSocialContra"] != null && dr["RazonSocialContra"] != DBNull.Value ? dr["RazonSocialContra"].ToString() : "");

                        }


                    }
                    catch (Exception e)
                    { }

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return N;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spNo != null)
                {
                    spNo.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNo.Dispose();
                }
            }
        }


        public List<Notificacion> GetNotificacionCatalogByEstatus(string EstatusID, string SedeID)
        {

            int tipo = (Int16)DBAction.BUSCAR_CUARTA;
            CCL.ResourceAccess.Procedures.uspNotificacion spNo = new ResourceAccess.Procedures.uspNotificacion();

            try
            {
                #region Consultar el listado de notificaciones


                spNo.UseTransaction = false;
                spNo.Prepare(tipo, Int16.Parse(SedeID), Int16.Parse(EstatusID), 1);  // listar buzones del propietario

                System.Data.DataSet ds = spNo.ToDataSet();

                List<Notificacion> ListNotificaciones = new List<Notificacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Notificacion N = new Notificacion()
                    {
                        NotificacionID = Guid.Parse(dr["NotificacionID"] != null && dr["NotificacionID"] != DBNull.Value ? dr["NotificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        DestinatarioID = Guid.Parse(dr["DestinatarioID"] != null && dr["DestinatarioID"] != DBNull.Value ? dr["DestinatarioID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        ContraparteID = Convert.ToInt64(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value ? dr["ContraparteID"] : 0),
                        Consecutivo = Convert.ToInt64(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                        FechaNotificacion = Convert.ToDateTime(dr["FechaNotificacion"] != null && dr["FechaNotificacion"] != DBNull.Value ? dr["FechaNotificacion"] : DateTime.MinValue),
                        Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : ""),
                        DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : 0),
                        Citatorio = Convert.ToString(dr["Citatorio"] != null && dr["Citatorio"] != DBNull.Value ? dr["Citatorio"] : ""),
                        Acta = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : ""),
                        ObservacionActa = Convert.ToString(dr["ObservacionActa"] != null && dr["ObservacionActa"] != DBNull.Value ? dr["ObservacionActa"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)
                    };

                    N.Notificador = new Usuario();
                    N.Notificador.UsuarioID = Convert.ToInt32(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"] : 0);

                    N.Audiencia = new Audiencia();
                    N.Audiencia.AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Audiencia.AudienciaInicio = (dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? DateTime.Parse(dr["AudienciaInicio"].ToString()) : DateTime.MinValue);

                    N.Domicilio = new Domicilio();
                    N.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"] : 0);
                    N.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    N.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");
                    N.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"] : "");
                    N.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"] : "");
                    N.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"] : "");
                    N.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"] : "");
                    N.Domicilio.NumeroInterior = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"] : "");
                    N.Domicilio.Municipio = new Municipio();
                    N.Domicilio.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"] : "");

                    N.EstatusNotificacion = new EstatusNotificacion();
                    N.EstatusNotificacion.EstatusNotificacionID = Convert.ToInt32(dr["EstatusNotificacionID"] != null && dr["EstatusNotificacionID"] != DBNull.Value ? dr["EstatusNotificacionID"] : 0);

                    N.TipoDestinatario = new TipoSujeto();
                    N.TipoDestinatario.TipoSujetoID = Int16.Parse(dr["TipoDestinatarioID"] != null && dr["TipoDestinatarioID"] != DBNull.Value ? dr["TipoDestinatarioID"].ToString() : "0");

                    N.TipoNotificacion = new TipoNotificacion();
                    N.TipoNotificacion.TipoNotificacionID = Convert.ToInt16(dr["TipoNotificacionID"] != null && dr["TipoNotificacionID"] != DBNull.Value ? dr["TipoNotificacionID"] : 0);

                    N.Solicitud = new Solicitud();
                    N.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    N.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);

                    N.Buzon = new Buzon();
                    N.Buzon.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    N.Persona = new Persona();
                    N.Empresa = new Empresa();

                    try
                    {

                        N.Empresa.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        N.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                        N.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");

                        N.Persona.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        N.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                        N.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                        N.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    }
                    catch (Exception e)
                    { }
                    ListNotificaciones.Add(N);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListNotificaciones;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spNo != null)
                {
                    spNo.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNo.Dispose();
                }
            }
        }


        public List<Notificacion> GetNotificacionCatalogBySede(string SedeID)
        {

            int tipo = (Int16)DBAction.BUSCAR_TERCERA;
            CCL.ResourceAccess.Procedures.uspNotificacion spNo = new ResourceAccess.Procedures.uspNotificacion();

            try
            {
                #region Consultar el listado de notificaciones


                spNo.UseTransaction = false;
                spNo.Prepare(tipo, Int16.Parse(SedeID), null, 1);  // listar buzones del propietario

                System.Data.DataSet ds = spNo.ToDataSet();

                List<Notificacion> ListNotificaciones = new List<Notificacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Notificacion N = new Notificacion()
                    {
                        NotificacionID = Guid.Parse(dr["NotificacionID"] != null && dr["NotificacionID"] != DBNull.Value ? dr["NotificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        DestinatarioID = Guid.Parse(dr["DestinatarioID"] != null && dr["DestinatarioID"] != DBNull.Value ? dr["DestinatarioID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        ContraparteID = Convert.ToInt64(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value ? dr["ContraparteID"] : 0),
                        Consecutivo = Convert.ToInt64(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                        FechaNotificacion = Convert.ToDateTime(dr["FechaNotificacion"] != null && dr["FechaNotificacion"] != DBNull.Value ? dr["FechaNotificacion"] : DateTime.MinValue),
                        Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : ""),
                        DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : 0),
                        Citatorio = Convert.ToString(dr["Citatorio"] != null && dr["Citatorio"] != DBNull.Value ? dr["Citatorio"] : ""),
                        Acta = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : ""),
                        ObservacionActa = Convert.ToString(dr["ObservacionActa"] != null && dr["ObservacionActa"] != DBNull.Value ? dr["ObservacionActa"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        Diferencia = Convert.ToInt32(dr["Diferencia"] != null && dr["Diferencia"] != DBNull.Value ? dr["Diferencia"] : 0)
                    };

                    N.Notificador = new Usuario();
                    N.Notificador.UsuarioID = Convert.ToInt32(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"] : 0);
                    N.Notificador.Nombre = Convert.ToString(dr["NotificadorNombre"] != null && dr["NotificadorNombre"] != DBNull.Value ? dr["NotificadorNombre"] : "");

                    N.Audiencia = new Audiencia();
                    N.Audiencia.AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Audiencia.AudienciaInicio = (dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? DateTime.Parse(dr["AudienciaInicio"].ToString()) : DateTime.MinValue);

                    N.Domicilio = new Domicilio();
                    N.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"] : 0);
                    N.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    N.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");
                    N.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"] : "");
                    N.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"] : "");
                    N.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"] : "");
                    N.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"] : "");
                    N.Domicilio.NumeroInterior = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"] : "");
                    N.Domicilio.Municipio = new Municipio();
                    N.Domicilio.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"] : "");

                    N.EstatusNotificacion = new EstatusNotificacion();
                    N.EstatusNotificacion.EstatusNotificacionID = Convert.ToInt32(dr["EstatusNotificacionID"] != null && dr["EstatusNotificacionID"] != DBNull.Value ? dr["EstatusNotificacionID"] : 0);
                    switch (N.EstatusNotificacion.EstatusNotificacionID)
                    {
                        case 1:
                            N.EstatusNotificacion.Nombre = DBEstatusNotificacion.NUEVA.ToString();
                            break;
                        case 2:
                            N.EstatusNotificacion.Nombre = DBEstatusNotificacion.ASIGNADA.ToString();
                            break;
                        case 3:
                            N.EstatusNotificacion.Nombre = DBEstatusNotificacion.NOTIFICADA.ToString();
                            break;
                        case 4:
                            N.EstatusNotificacion.Nombre = DBEstatusNotificacion.NO_SE_LOCALIZO.ToString();
                            break;
                        case 5:
                            N.EstatusNotificacion.Nombre = DBEstatusNotificacion.CANCELADA.ToString();
                            break;
                        case 6:
                            N.EstatusNotificacion.Nombre = DBEstatusNotificacion.REASIGNADA.ToString();
                            break;
                    }
                    N.TipoDestinatario = new TipoSujeto();
                    N.TipoDestinatario.TipoSujetoID = Int16.Parse(dr["TipoDestinatarioID"] != null && dr["TipoDestinatarioID"] != DBNull.Value ? dr["TipoDestinatarioID"].ToString() : "0");

                    N.TipoNotificacion = new TipoNotificacion();
                    N.TipoNotificacion.TipoNotificacionID = Convert.ToInt16(dr["TipoNotificacionID"] != null && dr["TipoNotificacionID"] != DBNull.Value ? dr["TipoNotificacionID"] : 0);

                    N.Solicitud = new Solicitud();
                    N.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    N.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    N.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);

                    N.Buzon = new Buzon();
                    N.Buzon.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    N.Persona = new Persona();
                    N.Empresa = new Empresa();

                    try
                    {

                        N.Empresa.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        N.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                        N.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");
                        if (N.Empresa != null)
                        {
                            N.RamaEmpresa = new RamaEmpresa();
                            N.RamaEmpresa.Nombre = Convert.ToString(dr["RamaNombre"] != null && dr["RamaNombre"] != DBNull.Value ? dr["RamaNombre"].ToString() : "");

                            N.GiroEmpresa = new GiroEmpresa();
                            N.GiroEmpresa.Nombre = Convert.ToString(dr["GiroNombre"] != null && dr["GiroNombre"] != DBNull.Value ? dr["GiroNombre"].ToString() : "");

                        }

                        N.Persona.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        N.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                        N.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                        N.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    }
                    catch (Exception e)
                    { }
                    ListNotificaciones.Add(N);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListNotificaciones;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spNo != null)
                {
                    spNo.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNo.Dispose();
                }
            }
        }

        public Notificacion[] GetNotificacionBuscar(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin, string SedeID, string TipoNotificacionID, string Tipo)
        {
            int tipo = (Int16)DBAction.BUSCAR_QUINTA;

            CCL.ResourceAccess.Procedures.uspNotificacion spS = new ResourceAccess.Procedures.uspNotificacion();

            try
            {
                #region Consultar el listado 
                DateTime FechaInicio = new DateTime(Int16.Parse(AnioInicio), Int16.Parse(MesInicio), Int16.Parse(DiaInicio), 0, 0, 1);
                DateTime FechaFin = new DateTime(Int16.Parse(AnioFin), Int16.Parse(MesFin), Int16.Parse(DiaFin), 23, 59, 59);
                SedeID = SedeID != "0" ? SedeID : null;
                TipoNotificacionID = TipoNotificacionID == "5" ? null : TipoNotificacionID;
                spS.UseTransaction = false;
                spS.Prepare(tipo, Convert.ToDateTime(FechaInicio), Convert.ToDateTime(FechaFin), SedeID, 1, TipoNotificacionID, Tipo, null);
                System.Data.DataSet ds = spS.ToDataSet();
                spS.CloseConnection();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Notificacion[] ListNotificacion = new Notificacion[ds.Tables[0].Rows.Count];
                    int i = 0;
                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Notificacion N = new Notificacion()
                        {
                            NotificacionID = Guid.Parse(dr["NotificacionID"] != null && dr["NotificacionID"] != DBNull.Value ? dr["NotificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            ContraparteID = Convert.ToInt64(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value ? dr["ContraparteID"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            UsrCaptura = Convert.ToString(dr["UsrCaptura"] != null && dr["UsrCaptura"] != DBNull.Value ? dr["UsrCaptura"] : ""),
                            UsrModifico = Convert.ToString(dr["UsrModifico"] != null && dr["UsrModifico"] != DBNull.Value ? dr["UsrModifico"] : ""),
                        };
                        try
                        {
                            N.Audiencia = new Audiencia();
                            N.Audiencia.AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                            N.Audiencia.FechaAudManual = Convert.ToDateTime(dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? dr["FechaAudManual"] : DateTime.MinValue);
                            N.Audiencia.Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0);

                            N.TipoNotificacion = new TipoNotificacion();
                            N.TipoNotificacion.TipoNotificacionID = Convert.ToInt16(dr["TipoNotificacion"] != null && dr["TipoNotificacion"] != DBNull.Value ? dr["TipoNotificacion"] : 5);

                            switch (N.TipoNotificacion.TipoNotificacionID)
                            {
                                case 0:
                                    N.TipoNotificacion.Nombre = DBTipoNotificacion.SOLICITANTE.ToString();
                                    break;
                                case 1:
                                    N.TipoNotificacion.Nombre = DBTipoNotificacion.PERSONAL.ToString();
                                    break;
                                case 2:
                                    N.TipoNotificacion.Nombre = DBTipoNotificacion.ELECTRONICA.ToString();
                                    break;
                                case 3:
                                    N.TipoNotificacion.Nombre = DBTipoNotificacion.AMBAS.ToString();
                                    break;
                            }

                            N.Solicitud = new Solicitud();
                            N.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                            N.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");


                            N.Solicitud.SedeCompetencia = new Sede();
                            N.Solicitud.SedeCompetencia.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                            N.Solicitud.SedeCompetencia.Nombre = Convert.ToString(dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"] : "");

                        }
                        catch (Exception ex)
                        {
                        }
                        ListNotificacion[i] = N;
                        i += 1;
                    }
                    #endregion
                    return ListNotificacion;
                }
                return null;
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex);
                return null;
            }
            finally
            {
                if (spS != null)
                {
                    spS.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spS.Dispose();
                }
            }
        }


        public bool AddEntity(Notificacion notificacion)
        {
            bool result = false;
            ResourceAccess.Procedures.uspNotificacion spNo = new ResourceAccess.Procedures.uspNotificacion();

            if (notificacion != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spNo.UseTransaction = false;
                    //spNo.ActiveTransaction = tran;
                    spNo.Prepare(
                        action,
                        notificacion.NotificacionID,
                        notificacion.Audiencia != null ? notificacion.Audiencia.AudienciaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                        notificacion.DestinatarioID,
                        notificacion.ContraparteID,
                        notificacion.Clave,
                        notificacion.Nombre,
                        notificacion.Solicitud != null ? notificacion.Solicitud.SolicitudID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                        notificacion.Domicilio != null ? notificacion.Domicilio.DomicilioID : 0,
                        notificacion.Consecutivo,
                        DateTime.Now,
                        notificacion.Observacion,
                        notificacion.Notificador != null ? notificacion.Notificador.UsuarioID : 0,
                        1, //notificacion.EstatusNotificacion != null ? notificacion.EstatusNotificacion.EstatusNotificacionID : 1,
                        notificacion.TipoNotificacion != null ? notificacion.TipoNotificacion.TipoNotificacionID : 0,
                        notificacion.Buzon != null ? notificacion.Buzon.BuzonID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                        notificacion.TipoDestinatario != null ? notificacion.TipoDestinatario.TipoSujetoID : 0,
                        notificacion.DigitalizacionID,
                        notificacion.Citatorio,
                        notificacion.Acta,
                        notificacion.ObservacionActa,
                        notificacion.Activo,
                        notificacion.UsuarioCaptura,
                        DateTime.Now,
                        notificacion.UsuarioModifico,
                        DateTime.Now
                        );

                    spNo.Execute();

                    //tran.Commit();
                    result = true;
                }
                catch (Exception ex)
                {
                    //if (tran != null)
                    //{
                    //    tran.Rollback();
                    //}

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    result = false;
                }
                finally
                {
                    //if (tran != null)
                    //{
                    //    tran.Dispose();
                    //    tran = null;
                    //}
                    if (spNo != null)
                    {
                        spNo.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spNo.Dispose();
                    }
                }
            }

            return result;
        }

        /*
        public Usuario GetEntityByID(Int64 EntityID)
        {
            throw new NotImplementedException();
        }

        */

        public bool UpdateEntity(Notificacion notificacion)
        {
            bool result = false;
            ResourceAccess.Procedures.uspNotificacion spNo = new ResourceAccess.Procedures.uspNotificacion();

            if (notificacion != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spNo.UseTransaction = true;
                    spNo.ActiveTransaction = tran;
                    spNo.Prepare(
                        action,
                        notificacion.NotificacionID,
                        notificacion.Audiencia != null ? notificacion.Audiencia.AudienciaID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                        null,
                        notificacion.Contraparte,
                        notificacion.Clave,
                        notificacion.Nombre,
                        null,
                        notificacion.Domicilio != null ? notificacion.Domicilio.DomicilioID : 0,
                        notificacion.Consecutivo,
                        //DateTime.Now,
                        notificacion.FechaNotificacion,
                        notificacion.Observacion,
                        notificacion.Notificador != null ? notificacion.Notificador.UsuarioID : 0,
                        notificacion.EstatusNotificacionID,
                        notificacion.TipoNotificacion != null ? notificacion.TipoNotificacion.TipoNotificacionID : 0,
                        notificacion.Buzon != null ? notificacion.Buzon.BuzonID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                        notificacion.TipoDestinatario != null ? notificacion.TipoDestinatario.TipoSujetoID : 0,
                        notificacion.DigitalizacionID,
                        notificacion.Citatorio,
                        notificacion.Acta,
                        notificacion.ObservacionActa,
                        notificacion.Activo,
                        null,
                        null,
                        notificacion.UsuarioModifico,
                        DateTime.Now
                        );

                    spNo.Execute();

                    tran.Commit();
                    result = true;
                }
                catch (Exception ex)
                {
                    if (tran != null)
                    {
                        tran.Rollback();
                    }

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    result = false;
                }
                finally
                {
                    if (tran != null)
                    {
                        tran.Dispose();
                        tran = null;
                    }
                    if (spNo != null)
                    {
                        spNo.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spNo.Dispose();
                    }
                }
            }

            return result;
        }

        public bool UpdateNotificadorEntity(Notificacion notificacion)
        {
            bool result = false;
            ResourceAccess.Procedures.uspNotificacion spNo = new ResourceAccess.Procedures.uspNotificacion();

            if (notificacion != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spNo.UseTransaction = true;
                    spNo.ActiveTransaction = tran;
                    spNo.Prepare(
                        action,
                        notificacion.NotificacionID,
                        notificacion.Notificador != null ? notificacion.Notificador.UsuarioID : 0,
                        notificacion.EstatusNotificacion != null ? notificacion.EstatusNotificacion.EstatusNotificacionID : 0,
                        notificacion.FechaAsignacion,
                        notificacion.UsuarioModifico,
                        DateTime.Now
                        );

                    spNo.Execute();

                    tran.Commit();
                    result = true;
                }
                catch (Exception ex)
                {
                    if (tran != null)
                    {
                        tran.Rollback();
                    }

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    result = false;
                }
                finally
                {
                    if (tran != null)
                    {
                        tran.Dispose();
                        tran = null;
                    }
                    if (spNo != null)
                    {
                        spNo.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spNo.Dispose();
                    }
                }
            }

            return result;
        }

        public bool UpdateDigitalizacionEntity(Notificacion notificacion)
        {
            bool result = false;
            ResourceAccess.Procedures.uspNotificacion spNo = new ResourceAccess.Procedures.uspNotificacion();

            if (notificacion != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spNo.UseTransaction = true;
                    spNo.ActiveTransaction = tran;
                    spNo.Prepare(
                        action,
                        notificacion.NotificacionID,
                        notificacion.Audiencia,
                        null,
                        null,
                        notificacion.Clave,
                        notificacion.Nombre,
                        null,
                        notificacion.Domicilio,
                        notificacion.Consecutivo,
                        //DateTime.Now,
                        null,
                        notificacion.Observacion,
                        null,
                        notificacion.EstatusNotificacionID,
                        notificacion.TipoNotificacion,
                        null,
                        notificacion.TipoDestinatario,
                        notificacion.DigitalizacionID,
                        notificacion.Citatorio,
                        null,
                        null,
                        notificacion.Activo,
                        null,
                        null,
                        notificacion.UsuarioModifico,
                        DateTime.Now
                        );

                    spNo.Execute();

                    tran.Commit();
                    result = true;
                }
                catch (Exception ex)
                {
                    if (tran != null)
                    {
                        tran.Rollback();
                    }

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    result = false;
                }
                finally
                {
                    if (tran != null)
                    {
                        tran.Dispose();
                        tran = null;
                    }
                    if (spNo != null)
                    {
                        spNo.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spNo.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(Notificacion notificacion)
        {
            bool result = false;
            ResourceAccess.Procedures.uspNotificacion spNo = new ResourceAccess.Procedures.uspNotificacion();

            if (notificacion != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spNo.UseTransaction = true;
                    spNo.ActiveTransaction = tran;
                    spNo.Prepare(
                            action,
                            notificacion.NotificacionID,
                            notificacion.Activo,
                            notificacion.UsuarioModifico,
                            DateTime.Now);

                    spNo.Execute();

                    tran.Commit();
                    result = true;
                }
                catch (Exception ex)
                {
                    if (tran != null)
                    {
                        tran.Rollback();
                    }

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    result = false;
                }
                finally
                {
                    if (tran != null)
                    {
                        tran.Dispose();
                        tran = null;
                    }
                    if (spNo != null)
                    {
                        spNo.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spNo.Dispose();
                    }
                }
            }

            return result;
        }
    }
}
