using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class AudienciaBL : Audiencia
    {

        /// <summary>
        /// Se conjuntaron los cambios
        /// Obtiene el catalogo completo de Audiencias
        /// </summary>
        /// <returns></returns>
        public List<Audiencia> GetCatalog()
        {
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();
            int tipo = (Int16)DBAction.SELECT;

            try
            {
                #region Consultar el listado 


                spA.UseTransaction = false;

                spA.Prepare(tipo);  // listar Audiencias

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                List<Audiencia> ListAud = new List<Audiencia>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Audiencia A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,

                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),

                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),

                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        ActivoBool = dr["Activo"] != null && dr["Activo"] != DBNull.Value ?
                                     dr["Activo"].ToString() == "1" ? true : false : false

                    };

                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                    }
                    catch { }

                    A.MotivoNoConciliacion = new MotivoNoConciliacion();
                    A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");

                    A.Solicitud = new Solicitud();
                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    //Consultar Solicitante
                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                    SolicitanteBL SBL = new SolicitanteBL();
                    List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                    foreach (Solicitante sol in lstSol)
                    {
                        Persona P = new Persona();
                        Empresa E = new Empresa();

                        P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                        P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                        E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                        Solicitante Sol = new Solicitante();
                        Sol.Persona = new Persona();
                        Sol.Persona = P;
                        Sol.Empresa = new Empresa();
                        Sol.Empresa = E;
                        A.Solicitud.Solicitantes.Add(Sol);

                    }

                    A.Sala = new Sala();
                    A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);

                    A.Contraparte = new Contraparte();
                    A.Contraparte.ContraparteValidadoID = Guid.Parse(dr["ContraparteValidadoID"] != null && dr["ContraparteValidadoID"] != DBNull.Value ? dr["ContraparteValidadoID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.Nombre = Convert.ToString(dr["Ruta"] != null && dr["Ruta"] != DBNull.Value ? dr["Ruta"] : "");

                    ListAud.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListAud;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }

        public List<Audiencia> GetCatalogSedeActivo(Int16 SedeID, Int16 Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            try
            {
                #region Consultar el listado 


                spA.UseTransaction = false;

                spA.Prepare(tipo, null, null, null, null, SedeID, Activo);  // listar Audiencias                
                spA.CloseConnection();

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                List<Audiencia> ListAud = new List<Audiencia>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Audiencia A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                    };


                    A.Solicitud = new Solicitud();
                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                        A.SalaMan = new Sala();
                        A.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                        A.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");

                        A.Solicitud.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                        A.Solicitud.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");

                        A.Solicitud.EstatusSolicitud = new EstatusSolicitud();
                        A.Solicitud.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"] : 0);
                    }

                    catch { }

                    A.MotivoNoConciliacion = new MotivoNoConciliacion();
                    A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");

                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    A.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    A.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");
                    
                    A.Sala = new Sala();
                    A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    A.Sala.Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : "");
                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");

                    //Se quito de usp ya que duplica registros
                    //A.Contraparte = new Contraparte();
                    //A.Contraparte.ContraparteValidadoID = Guid.Parse(dr["ContraparteValidadoID"] != null && dr["ContraparteValidadoID"] != DBNull.Value ? dr["ContraparteValidadoID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    //A.Contraparte.DomicilioValidadoID = Convert.ToInt64(dr["DomicilioValidadoID"] != null && dr["DomicilioValidadoID"] != DBNull.Value ? dr["DomicilioValidadoID"] : 0);

                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);
                    A.EstatusAudiencia.Nombre = Convert.ToString(dr["EstatusAudiencia"] != null && dr["EstatusAudiencia"] != DBNull.Value ? dr["EstatusAudiencia"] : "");

                    try
                    {
                        A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0");
                        A.Contador = Convert.ToInt16(dr["Contador"] != null && dr["Contador"] != DBNull.Value ? dr["Contador"] : 0);
                    }
                    catch (Exception ex) { }


                    //Cargar Solicitantes
                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    SolicitanteBL SBL = new SolicitanteBL();

                    try
                    {
                        List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                        foreach (Solicitante sol in lstSol)
                        {
                            Persona P = new Persona();
                            Empresa E = new Empresa();

                            P.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");

                            P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                            P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                            P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                            P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                            E.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                            E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                            E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                            Solicitante Sol = new Solicitante();
                            Sol.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                            Sol.Persona = new Persona();
                            Sol.Persona = P;
                            Sol.Empresa = new Empresa();
                            Sol.Empresa = E;
                            A.Solicitud.Solicitantes.Add(Sol);

                        }
                    }
                    catch { }


                    ListAud.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListAud;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }

        /// <summary>
        /// Autor: Claudia
        /// Descripción: obtener el catalogo de audiencias por Sede y
        /// por Sala, filtradas por activas o inactivas
        /// </summary>
        /// <param name="SalaID"></param>
        /// <param name="SedeID"></param>
        /// <param name="Activo"></param>
        /// <returns></returns>
        public List<Audiencia> GetCatalogBySalaSede(string SalaID, string SedeID, string Activo)
        {
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();
            int tipo = (Int16)DBAction.BUSCAR;

            try
            {
                #region Consultar el listado 

                spA.UseTransaction = false;

                spA.Prepare(tipo, null, null, null, Int16.Parse(SalaID), Int16.Parse(SedeID), bool.Parse(Activo));  // listar Audiencias por Solicitud ID
                spA.CloseConnection();

                System.Data.DataSet ds = spA.ToDataSet();

                List<Audiencia> ListAud = new List<Audiencia>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Audiencia A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };


                    A.Solicitud = new Solicitud();
                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                        A.SalaMan = new Sala();
                        A.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                        A.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");

                        A.Solicitud.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                        A.Solicitud.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");

                        A.Solicitud.EstatusSolicitud = new EstatusSolicitud();
                        A.Solicitud.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"] : 0);
                    }
                    catch { }


                    A.MotivoNoConciliacion = new MotivoNoConciliacion();
                    A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");

                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                    A.Sala = new Sala();
                    A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);

                    try
                    {
                        A.Contador = Convert.ToInt16(dr["Contador"] != null && dr["Contador"] != DBNull.Value ? dr["Contador"] : 0);
                        A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0");
                    }
                    catch (Exception ex) { }

                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    SolicitanteBL SBL = new SolicitanteBL();
                    List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                    foreach (Solicitante sol in lstSol)
                    {
                        Persona P = new Persona();
                        Empresa E = new Empresa();

                        P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                        P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                        E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                        Solicitante Sol = new Solicitante();
                        Sol.Persona = new Persona();
                        Sol.Persona = P;
                        Sol.Empresa = new Empresa();
                        Sol.Empresa = E;
                        A.Solicitud.Solicitantes.Add(Sol);

                    }

                    ListAud.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListAud;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }


        /// <summary>
        /// Autor: Claudia
        /// Descripción : trae el catalogo de audiencias por SolicitudID y su estatus
        /// Modificación: se agrego el parametro EstatusAudiencia
        /// </summary>
        /// <param name="SolID"></param>
        /// <param name="EstatusAudiencia"></param>
        /// <returns></returns>
        public List<Audiencia> GetCatalogBySolID(string SolID, string EstatusAudiencia)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            try
            {
                #region Consultar el listado 

                spA.UseTransaction = false;

                spA.Prepare(tipo, null, Guid.Parse(SolID), Int16.Parse(EstatusAudiencia), null, null, null, null);  // listar Audiencias por Solicitud ID

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                List<Audiencia> ListAud = new List<Audiencia>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Audiencia A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                    };


                    A.Solicitud = new Solicitud();

                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                        A.SalaMan = new Sala();
                        A.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                        A.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");

                        A.Solicitud.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                        A.Solicitud.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");

                        A.Solicitud.EstatusSolicitud = new EstatusSolicitud();
                        A.Solicitud.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"] : 0);
                    }

                    catch { }
                    A.MotivoNoConciliacion = new MotivoNoConciliacion();
                    A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");

                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                    try 
                    {
                        A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0"); A.Sala = new Sala();
                        A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                        A.Sala.Conciliador = new Conciliador();
                        A.Sala.Conciliador.ConciliadorID = Convert.ToInt16(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"] : 0);
                        A.Sala.Conciliador.NombreCompleto = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"] : "");
                    }
                    catch { };
                   

                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);


                    A.ConciliadorID = Convert.ToInt16(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"] : 0);
                    

                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    SolicitanteBL SBL = new SolicitanteBL();
                    List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                    foreach (Solicitante sol in lstSol)
                    {
                        Persona P = new Persona();
                        Empresa E = new Empresa();

                        P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                        P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                        E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                        Solicitante Sol = new Solicitante();
                        Sol.Persona = new Persona();
                        Sol.Persona = P;
                        Sol.Empresa = new Empresa();
                        Sol.Empresa = E;
                        A.Solicitud.Solicitantes.Add(Sol);

                    }

                    ListAud.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListAud;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }

        //se quito digitalizacionid parametro null

        /// <summary>
        /// Recupera la primer Audiencia se usa en Nueva Solicitud
        /// Para generar el acuse o documento de citatorio a Audiencia
        /// </summary>
        /// <param name="SolID"></param>
        /// <param name="EstatusAudiencia"></param>
        /// <returns></returns>
        public Audiencia GetAudienciaBySolID(string SolID, string EstatusAudiencia)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            try
            {
                #region Consultar el listado 

                spA.UseTransaction = false;

                spA.Prepare(tipo, null, Guid.Parse(SolID), null, null, null, null, Int16.Parse(EstatusAudiencia),
                    null, null, null, null,null, null, null, null, null, null, null, null, null, null, null, 1, null);  // listar Audiencias por Solicitud ID

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                Audiencia A = new Audiencia();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];
                    A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),
                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),

                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                    };


                    A.Solicitud = new Solicitud();

                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                        A.SalaMan = new Sala();
                        A.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                        A.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");

                        A.Solicitud.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                        A.Solicitud.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");

                        A.Solicitud.EstatusSolicitud = new EstatusSolicitud();
                        A.Solicitud.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"] : 0);
                        A.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);
                    }

                    catch { }

                    A.MotivoNoConciliacion = new MotivoNoConciliacion();
                    A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");

                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                    try { A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0"); }
                    catch { };

                    A.Sala = new Sala();
                    A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    A.Sala.Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : "");

                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");
                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);

                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    SolicitanteBL SBL = new SolicitanteBL();
                    List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                    foreach (Solicitante sol in lstSol)
                    {
                        Persona P = new Persona();
                        Empresa E = new Empresa();

                        P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                        P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                        E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                        Solicitante Sol = new Solicitante();
                        Sol.Persona = new Persona();
                        Sol.Persona = P;
                        Sol.Empresa = new Empresa();
                        Sol.Empresa = E;
                        A.Solicitud.Solicitantes.Add(Sol);

                    }



                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return A;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }


        public Audiencia GetAudienciaBySolIDCons(string SolID, Int16 Consecutivo)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            try
            {
                #region Consultar el listado 


                spA.UseTransaction = false;

                spA.Prepare(tipo, Guid.Parse(SolID), Consecutivo);  // listar Audiencias por Solicitud ID

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();

                Audiencia A = new Audiencia();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];
                    A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                    };


                    A.Solicitud = new Solicitud();

                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                        A.SalaMan = new Sala();
                        A.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                        A.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");

                        A.Solicitud.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                        A.Solicitud.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");

                        A.Solicitud.EstatusSolicitud = new EstatusSolicitud();
                        A.Solicitud.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"] : 0);
                        A.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);
                    }

                    catch { }
                    A.MotivoNoConciliacion = new MotivoNoConciliacion();
                    A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");

                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                    try { A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0"); }
                    catch { };

                    A.Sala = new Sala();
                    A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    A.Sala.Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : "");

                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");
                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);

                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    SolicitanteBL SBL = new SolicitanteBL();
                    List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                    foreach (Solicitante sol in lstSol)
                    {
                        Persona P = new Persona();
                        Empresa E = new Empresa();

                        P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                        P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                        E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                        Solicitante Sol = new Solicitante();
                        Sol.Persona = new Persona();
                        Sol.Persona = P;
                        Sol.Empresa = new Empresa();
                        Sol.Empresa = E;
                        A.Solicitud.Solicitantes.Add(Sol);

                    }



                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return A;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }

        //se quito digitalizacionid parametro null

        /// <summary>
        /// buscar por AudienciaID
        /// </summary>
        /// <param name="AudID"></param>
        /// <returns></returns>
        public List<Audiencia> GetListAudienciaByAudID(string AudID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            try
            {
                #region Consultar el listado 

                spA.UseTransaction = false;

                spA.Prepare(tipo, Guid.Parse(AudID), null, null, null, null, null, null,
                    null, null, null, null, null,null, null, null, null, null, null, null, null, null, null, 1, null);  // listar Audiencias por Solicitud ID

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                List<Audiencia> ListAud = new List<Audiencia>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Audiencia A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                    };

                    A.Solicitud = new Solicitud();

                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                        A.SalaMan = new Sala();
                        A.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                        A.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");

                        A.Solicitud.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                        A.Solicitud.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");

                        A.Solicitud.EstatusSolicitud = new EstatusSolicitud();
                        A.Solicitud.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"] : 0);
                        A.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);
                    }

                    catch { }
                    A.MotivoNoConciliacion = new MotivoNoConciliacion();
                    A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");


                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                    try { A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0"); }

                    catch { };
                    A.Sala = new Sala();
                    A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    A.Sala.Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : "");

                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");
                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);

                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    SolicitanteBL SBL = new SolicitanteBL();
                    List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                    foreach (Solicitante sol in lstSol)
                    {
                        Persona P = new Persona();
                        Empresa E = new Empresa();

                        P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                        P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                        E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                        Solicitante Sol = new Solicitante();
                        Sol.Persona = new Persona();
                        Sol.Persona = P;
                        Sol.Empresa = new Empresa();
                        Sol.Empresa = E;
                        A.Solicitud.Solicitantes.Add(Sol);

                    }

                    ListAud.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListAud;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }

        public Audiencia GetAudienciaByAudID(string AudID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            try
            {
                #region Consultar el listado 

                spA.UseTransaction = false;

                spA.Prepare(tipo, Guid.Parse(AudID), null, null, null, null, null, null,
                    null, null, null, null, null, null,null, null, null, null, null, null, null, null, null, 1, null);  //  Audiencia por Audiencia ID

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();

                Audiencia A = new Audiencia();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                    };

                    A.Solicitud = new Solicitud();

                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                        A.SalaMan = new Sala();
                        A.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                        A.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");

                        A.Solicitud.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                        A.Solicitud.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");

                        A.Solicitud.EstatusSolicitud = new EstatusSolicitud();
                        A.Solicitud.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"] : 0);
                        A.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);
                        
                        A.ConciliadorID = Convert.ToInt16(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"] : 0);
                        A.Solicitud.FechaConflicto = Convert.ToDateTime(dr["FechaConflicto"] != null && dr["FechaConflicto"] != DBNull.Value ? dr["FechaConflicto"] : DateTime.MinValue);
                    }

                    catch { }


                    A.MotivoNoConciliacion = new MotivoNoConciliacion();
                    A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");


                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                    try { A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0"); }
                    catch { };

                    A.Sala = new Sala();
                    A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    A.Sala.Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : "");

                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");
                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);
                    A.EstatusAudiencia.Nombre = Convert.ToString(dr["EstatusAudiencia"] != null && dr["EstatusAudiencia"] != DBNull.Value ? dr["EstatusAudiencia"] : "");

                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    SolicitanteBL SBL = new SolicitanteBL();
                    List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                    foreach (Solicitante sol in lstSol)
                    {
                        Persona P = new Persona();
                        Empresa E = new Empresa();

                        P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                        P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                        E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                        Solicitante Sol = new Solicitante();
                        Sol.Persona = new Persona();
                        Sol.Persona = P;
                        Sol.Empresa = new Empresa();
                        Sol.Empresa = E;
                        A.Solicitud.Solicitantes.Add(Sol);

                    }



                }

                return A;
                //ds.Tables[0].Rows[0].ItemArray
                #endregion


            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }


        //se quito digitalizacionid parametro null
        public List<Audiencia> GetListAudienciaBySolID(string SolID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            try
            {
                #region Consultar el listado 


                spA.UseTransaction = false;

                spA.Prepare(tipo, null, Guid.Parse(SolID), null, null, null, null, null,
                    null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 1, null);  // listar Audiencias por Solicitud ID

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();

                List<Audiencia> ListAud = new List<Audiencia>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Audiencia A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                    };


                    A.Solicitud = new Solicitud();
                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                        A.SalaMan = new Sala();
                        A.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                        A.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");

                        A.Solicitud.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                        A.Solicitud.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");

                        A.Solicitud.EstatusSolicitud = new EstatusSolicitud();
                        A.Solicitud.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"] : 0);
                        A.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);

                        A.SalaMan.Activo = Convert.ToBoolean(dr["SalaManualActivo"] != null && dr["SalaManualActivo"] != DBNull.Value ? dr["SalaManualActivo"] : "false");
                        A.Sala.Activo = Convert.ToBoolean(dr["SalaActivo"] != null && dr["SalaActivo"] != DBNull.Value ? dr["SalaActivo"] : "false");
                        A.SalaMan.Conciliador.Activo = Convert.ToInt16(dr["ConciliadorActivo"] != null && dr["ConciliadorActivo"] != DBNull.Value ? dr["ConciliadorActivo"] : 0);

                    }

                    catch { }

                    A.MotivoNoConciliacion = new MotivoNoConciliacion();
                    A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");


                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                    try { A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0"); }
                    catch { };

                    A.Sala = new Sala();
                    A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    A.Sala.Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : "");

                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");
                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);

                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    SolicitanteBL SBL = new SolicitanteBL();
                    List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                    foreach (Solicitante sol in lstSol)
                    {
                        Persona P = new Persona();
                        Empresa E = new Empresa();

                        P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                        P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                        E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                        Solicitante Sol = new Solicitante();
                        Sol.Persona = new Persona();
                        Sol.Persona = P;
                        Sol.Empresa = new Empresa();
                        Sol.Empresa = E;
                        A.Solicitud.Solicitantes.Add(Sol);

                    }

                    ListAud.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListAud;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }



        //se quito digitalizacionid parametro null
        public Audiencia GetAudienciaMaxBySolID(string SolID)
        {
            int tipo = (Int16)DBAction.BUSCAR_TERCERA;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            try
            {
                #region Consultar el listado

                spA.UseTransaction = false;

                spA.Prepare(tipo, null, Guid.Parse(SolID), null, null, null, null, null,
                    null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 1, null);  // listar Audiencias por Solicitud ID

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();

                Audiencia Aud = new Audiencia();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Audiencia A = new Audiencia()
                    {
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                    };


                    A.Solicitud = new Solicitud();

                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");


                    Aud = A;

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return Aud;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }



        //se quito digitalizacionid parametro null
        /// <summary>
        /// Obtiene una lista de audiencias por solicitud id
        /// por activas o inactivas y distintas a cierto estatus, ejemplo no esten canceladas.
        /// </summary>
        /// <param name="SolID"></param>
        /// <returns></returns>
        public List<Audiencia> GetListAudienciaActivasBySolID(string SolID, string Activo)
        {
            int tipo = (Int16)DBAction.BUSCAR_QUINTA;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            try
            {
                #region Consultar el listado 


                spA.UseTransaction = false;

                spA.Prepare(tipo, null, Guid.Parse(SolID), null, null, null, null, DBEstatusAudiencia.CANCELADA,
                    null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, Int16.Parse(Activo), null);  // listar Audiencias por Solicitud ID

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();

                List<Audiencia> ListAud = new List<Audiencia>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Audiencia A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                    };

                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                        A.SalaMan = new Sala();
                        A.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);

                    }

                    catch { }

                    A.Solicitud = new Solicitud();
                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                    try { A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0"); }
                    catch { };

                    A.Sala = new Sala();
                    A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);

                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    //A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");
                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);

                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    ListAud.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListAud;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }


        /// <summary>
        /// Autor: Claudia
        /// Descripción trae el catalogo completo de Audiencias de
        /// todas las sedes
        /// Modifico: se agrego objetos Solicitud, Sala, Solicitantes
        /// </summary>
        /// <returns></returns>
        public Audiencia[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            try
            {
                #region Consultar el listado 


                spA.UseTransaction = false;

                spA.Prepare(tipo);  // listar 

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    Audiencia[] ListAud = new Audiencia[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Audiencia A = new Audiencia()
                        {
                            AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                            AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                            AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                            AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                            AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                            Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                            Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                        };

                        try
                        {
                            A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                            A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                            A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");


                        }


                        catch { }
                        A.MotivoNoConciliacion = new MotivoNoConciliacion();
                        A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                        A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");

                        A.Solicitud = new Solicitud();
                        A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");

                        A.Digitalizacion = new Digitalizacion();
                        A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                        try { A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0"); }
                        catch { };

                        A.Sala = new Sala();
                        A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                        A.Sede = new Sede();
                        A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                        A.EstatusAudiencia = new EstatusAudiencia();
                        A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);

                        A.Solicitud.Solicitantes = new List<Solicitante>();

                        SolicitanteBL SBL = new SolicitanteBL();
                        List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                        foreach (Solicitante sol in lstSol)
                        {
                            Persona P = new Persona();
                            Empresa E = new Empresa();

                            P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                            P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                            P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                            P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                            E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                            E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                            Solicitante Sol = new Solicitante();
                            Sol.Persona = new Persona();
                            Sol.Persona = P;
                            Sol.Empresa = new Empresa();
                            Sol.Empresa = E;
                            A.Solicitud.Solicitantes.Add(Sol);

                        }

                        ListAud[i] = A;

                        i += 1;
                    }

                    return ListAud;
                }
                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return null;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }

        /// <summary>
        /// Autor: Claudia
        /// Descripcion: Traer el catalogo de Audiencias por Fecha y Sede, Sala, filtrando activas o inactivas
        /// Modifico: se agregaron los objetos Solicitud, Sala, Solicitantes
        /// </summary>
        /// <param name="Anio"></param>
        /// <param name="Mes"></param>
        /// <param name="Dia"></param>
        /// <param name="SalaID"></param>
        /// <param name="SedeID"></param>
        /// <param name="Activo"></param>
        /// <returns></returns>
        public List<Audiencia> GetCatalogByFecha(string Anio, string Mes, string Dia, string SalaID, string SedeID, bool Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            try
            {
                #region Consultar el listado 

                DateTime FechaInicio = new DateTime(Int16.Parse(Anio), Int16.Parse(Mes), Int16.Parse(Dia));

                spA.UseTransaction = false;

                spA.Prepare(tipo, FechaInicio, null, null, Int16.Parse(SalaID), Int16.Parse(SedeID), Activo);  // listar Audiencias

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();

                List<Audiencia> ListAud = new List<Audiencia>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Audiencia A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                    };

                    A.Solicitud = new Solicitud();

                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                        A.SalaMan = new Sala();
                        A.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                        A.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");
                        A.SalaMan.Conciliador = new Conciliador();
                        A.SalaMan.Conciliador.ConciliadorID = Convert.ToInt16(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"] : 0);

                        A.Solicitud.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                        A.Solicitud.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");
                        A.Solicitud.EstatusSolicitud = new EstatusSolicitud();
                        A.Solicitud.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"] : 0);
                        A.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);
                        A.Solicitud.Pagado = Convert.ToBoolean(dr["Pagado"] != null && dr["Pagado"] != DBNull.Value ? dr["Pagado"] : "false");

                        A.SalaMan.Activo = Convert.ToBoolean(dr["SalaManualActivo"] != null && dr["SalaManualActivo"] != DBNull.Value ? dr["SalaManualActivo"] : "false");
                        A.SalaMan.Conciliador.Activo = Convert.ToInt16(dr["ConciliadorActivo"] != null && dr["ConciliadorActivo"] != DBNull.Value ? dr["ConciliadorActivo"] : 0);

                        A.SalaMan.Conciliador.NombreCompleto = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"] : "");


                    }

                    catch { }

                    A.MotivoNoConciliacion = new MotivoNoConciliacion();
                    A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");


                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    A.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    A.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                    try 
                    { 
                        A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0");
                        A.DigitalizacionActa = new Digitalizacion();
                        A.DigitalizacionActa.Nombre = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : "");
                        A.DigitalizacionActa.DigitalizacionID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0");
                    }
                    catch { };

                    A.Sala = new Sala();
                    A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    A.Sala.Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : "");
                    try
                    {
                        A.Sala.Activo = Convert.ToBoolean(dr["SalaActivo"] != null && dr["SalaActivo"] != DBNull.Value ? dr["SalaActivo"] : "false");
                    }
                    catch { }


                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");

                    //Se quito de usp ya que duplica registros
                    //A.Contraparte = new Contraparte();
                    //A.Contraparte.ContraparteValidadoID = Guid.Parse(dr["ContraparteValidadoID"] != null && dr["ContraparteValidadoID"] != DBNull.Value ? dr["ContraparteValidadoID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    //A.Contraparte.DomicilioValidadoID = Convert.ToInt64(dr["DomicilioValidadoID"] != null && dr["DomicilioValidadoID"] != DBNull.Value ? dr["DomicilioValidadoID"] : 0);

                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);
                    A.EstatusAudiencia.Nombre = Convert.ToString(dr["EstatusAudiencia"] != null && dr["EstatusAudiencia"] != DBNull.Value ? dr["EstatusAudiencia"] : "");

                    try
                    {
                        A.Contador = Convert.ToInt16(dr["Contador"] != null && dr["Contador"] != DBNull.Value ? dr["Contador"] : 0);
                    }
                    catch (Exception ex) { }


                    //Cargar Solicitantes
                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    SolicitanteBL SBL = new SolicitanteBL();
                    List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                    foreach (Solicitante sol in lstSol)
                    {
                        Persona P = new Persona();
                        Empresa E = new Empresa();

                        P.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");

                        P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                        P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        E.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                        E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                        Solicitante Sol = new Solicitante();
                        Sol.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                        Sol.Persona = new Persona();
                        Sol.Persona = P;
                        Sol.Empresa = new Empresa();
                        Sol.Empresa = E;
                        A.Solicitud.Solicitantes.Add(Sol);

                    }

                    ListAud.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListAud;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }


        /// <summary>
        /// Autor: Claudia
        /// Descripcion: Traer el catalogo de Audiencias por Fecha y Sede, Conciliador, filtrando activas o inactivas
        /// Modifico: se agregaron los objetos Solicitud, Conciliador, Solicitantes
        /// </summary>
        /// <param name="Anio"></param>
        /// <param name="Mes"></param>
        /// <param name="Dia"></param>
        /// <param name="SalaID"></param>
        /// <param name="SedeID"></param>
        /// <param name="Activo"></param>
        /// <returns></returns>
        public List<Audiencia> GetCatalogByFechaConciliador(string Anio, string Mes, string Dia, string ConciliadorID, string SedeID, bool Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            try
            {
                #region Consultar el listado 

                DateTime FechaInicio = new DateTime(Int16.Parse(Anio), Int16.Parse(Mes), Int16.Parse(Dia));

                spA.UseTransaction = false;

                spA.PrepareXConciliador(tipo, FechaInicio, null, null, null, Int16.Parse(SedeID), Activo, ConciliadorID);  // listar Audiencias

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();

                List<Audiencia> ListAud = new List<Audiencia>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Audiencia A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                    };

                    A.Solicitud = new Solicitud();

                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                        A.SalaMan = new Sala();
                        A.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                        A.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");
                        A.SalaMan.Conciliador = new Conciliador();
                        A.SalaMan.Conciliador.ConciliadorID = Convert.ToInt16(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"] : 0);

                        A.Solicitud.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                        A.Solicitud.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");
                        A.Solicitud.EstatusSolicitud = new EstatusSolicitud();
                        A.Solicitud.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"] : 0);
                        A.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);
                        A.Solicitud.Pagado = Convert.ToBoolean(dr["Pagado"] != null && dr["Pagado"] != DBNull.Value ? dr["Pagado"] : "false");

                        A.SalaMan.Activo = Convert.ToBoolean(dr["SalaManualActivo"] != null && dr["SalaManualActivo"] != DBNull.Value ? dr["SalaManualActivo"] : "false");
                        A.SalaMan.Conciliador.Activo = Convert.ToInt16(dr["ConciliadorActivo"] != null && dr["ConciliadorActivo"] != DBNull.Value ? dr["ConciliadorActivo"] : 0);

                        A.SalaMan.Conciliador.NombreCompleto = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"] : "");

                        A.ConciliadorID = Convert.ToInt16(dr["ConciliadorIDAud"] != null && dr["ConciliadorIDAud"] != DBNull.Value ? dr["ConciliadorIDAud"] : 0);
                        A.Conciliador = Convert.ToString(dr["ConciliadorAud"] != null && dr["ConciliadorAud"] != DBNull.Value ? dr["ConciliadorAud"] : "");


                    }

                    catch { }

                    A.MotivoNoConciliacion = new MotivoNoConciliacion();
                    A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");


                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    A.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    A.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                    try
                    {
                        A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0");
                        A.DigitalizacionActa = new Digitalizacion();
                        A.DigitalizacionActa.Nombre = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : "");
                        A.DigitalizacionActa.DigitalizacionID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0");
                    }
                    catch { };

                    A.Sala = new Sala();
                    A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    A.Sala.Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : "");
                    try
                    {
                        A.Sala.Activo = Convert.ToBoolean(dr["SalaActivo"] != null && dr["SalaActivo"] != DBNull.Value ? dr["SalaActivo"] : "false");
                    }
                    catch { }


                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");

                    //Se quito de usp ya que duplica registros
                    //A.Contraparte = new Contraparte();
                    //A.Contraparte.ContraparteValidadoID = Guid.Parse(dr["ContraparteValidadoID"] != null && dr["ContraparteValidadoID"] != DBNull.Value ? dr["ContraparteValidadoID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    //A.Contraparte.DomicilioValidadoID = Convert.ToInt64(dr["DomicilioValidadoID"] != null && dr["DomicilioValidadoID"] != DBNull.Value ? dr["DomicilioValidadoID"] : 0);

                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);
                    A.EstatusAudiencia.Nombre = Convert.ToString(dr["EstatusAudiencia"] != null && dr["EstatusAudiencia"] != DBNull.Value ? dr["EstatusAudiencia"] : "");

                    try
                    {
                        A.Contador = Convert.ToInt16(dr["Contador"] != null && dr["Contador"] != DBNull.Value ? dr["Contador"] : 0);
                    }
                    catch (Exception ex) { }


                    //Cargar Solicitantes
                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    SolicitanteBL SBL = new SolicitanteBL();
                    List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                    foreach (Solicitante sol in lstSol)
                    {
                        Persona P = new Persona();
                        Empresa E = new Empresa();

                        P.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");

                        P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                        P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        E.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                        E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                        Solicitante Sol = new Solicitante();
                        Sol.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                        Sol.Persona = new Persona();
                        Sol.Persona = P;
                        Sol.Empresa = new Empresa();
                        Sol.Empresa = E;
                        A.Solicitud.Solicitantes.Add(Sol);

                    }

                    ListAud.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListAud;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }


        public List<Audiencia> GetCatalogByFechaIniSede(string Anio, string Mes, string Dia, string SedeID, bool Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            try
            {
                #region Consultar el listado 

                DateTime FechaInicio = new DateTime(Int16.Parse(Anio), Int16.Parse(Mes), Int16.Parse(Dia));

                spA.UseTransaction = false;

                spA.Prepare(tipo, FechaInicio, null, null, null, null, null, Int16.Parse(SedeID), Activo);  // listar Audiencias

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();

                List<Audiencia> ListAud = new List<Audiencia>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Audiencia A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                    };

                    A.Solicitud = new Solicitud();

                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                        A.SalaMan = new Sala();
                        A.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                        A.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");

                        A.Solicitud.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                        A.Solicitud.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");

                        A.Solicitud.EstatusSolicitud = new EstatusSolicitud();
                        A.Solicitud.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"] : 0);
                        A.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);
                        A.Solicitud.Pagado = Convert.ToBoolean(dr["Pagado"] != null && dr["Pagado"] != DBNull.Value ? dr["Pagado"] : "false");
                        
                        A.SalaMan.Activo = Convert.ToBoolean(dr["SalaManualActivo"] != null && dr["SalaManualActivo"] != DBNull.Value ? dr["SalaManualActivo"] : "false");
                        A.SalaMan.Conciliador.Activo = Convert.ToInt16(dr["ConciliadorActivo"] != null && dr["ConciliadorActivo"] != DBNull.Value ? dr["ConciliadorActivo"] : 0);

                        A.SalaMan.Conciliador.NombreCompleto = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"] : "");

                    }

                    catch { }

                    A.MotivoNoConciliacion = new MotivoNoConciliacion();
                    A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");


                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    A.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    A.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                    try 
                    { 
                        A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0");
                        A.DigitalizacionActa = new Digitalizacion();
                        A.DigitalizacionActa.Nombre = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : "");
                        A.DigitalizacionActa.DigitalizacionID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0");
                    }
                    catch { };

                    A.Sala = new Sala();
                    A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    A.Sala.Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : "");
                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");
                    try
                    {
                        A.Sala.Activo = Convert.ToBoolean(dr["SalaActivo"] != null && dr["SalaActivo"] != DBNull.Value ? dr["SalaActivo"] : "false");
                    }
                    catch { }


                    //Se quito de usp ya que duplica registros
                    //A.Contraparte = new Contraparte();
                    //A.Contraparte.ContraparteValidadoID = Guid.Parse(dr["ContraparteValidadoID"] != null && dr["ContraparteValidadoID"] != DBNull.Value ? dr["ContraparteValidadoID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    //A.Contraparte.DomicilioValidadoID = Convert.ToInt64(dr["DomicilioValidadoID"] != null && dr["DomicilioValidadoID"] != DBNull.Value ? dr["DomicilioValidadoID"] : 0);

                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);
                    A.EstatusAudiencia.Nombre = Convert.ToString(dr["EstatusAudiencia"] != null && dr["EstatusAudiencia"] != DBNull.Value ? dr["EstatusAudiencia"] : "");

                    try
                    {
                        A.Contador = Convert.ToInt16(dr["Contador"] != null && dr["Contador"] != DBNull.Value ? dr["Contador"] : 0);
                    }
                    catch (Exception ex) { }


                    //Cargar Solicitantes
                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    SolicitanteBL SBL = new SolicitanteBL();
                    List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                    foreach (Solicitante sol in lstSol)
                    {
                        Persona P = new Persona();
                        Empresa E = new Empresa();

                        P.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");

                        P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                        P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        E.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                        E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                        Solicitante Sol = new Solicitante();
                        Sol.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                        Sol.Persona = new Persona();
                        Sol.Persona = P;
                        Sol.Empresa = new Empresa();
                        Sol.Empresa = E;
                        A.Solicitud.Solicitantes.Add(Sol);

                    }

                    ListAud.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListAud;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }


        /// <summary>
        ///Autor: Claudia
        /// Descripcion: Traer el catalogo de Audiencias por Fecha y Sede, Sala, filtrando activas o inactivas y dependiendo de la fecha por sistema o manual
        /// Modifico: se agregaron los objetos Solicitud, Sala, Solicitantes
        /// Fecha :6 nov 2021 por cambio de funcionamiento
        /// </summary>
        /// <param name="Anio"></param>
        /// <param name="Mes"></param>
        /// <param name="Dia"></param>
        /// <param name="SalaID"></param>
        /// <param name="SedeID"></param>        
        /// <param name="Activo"></param>
        /// <returns></returns>
        public List<Audiencia> GetCatalogByFechaManual(string Anio, string Mes, string Dia, string SalaID, string SedeID, bool Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();
            try
            {
                #region Consultar el listado 

                DateTime FechaInicio = new DateTime(Int16.Parse(Anio), Int16.Parse(Mes), Int16.Parse(Dia));

                spA.UseTransaction = false;

                spA.Prepare(tipo, null, FechaInicio, null, null, null, Int16.Parse(SalaID), null, Int16.Parse(SedeID), Activo);  // listar Audiencias                


                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                List<Audiencia> ListAud = new List<Audiencia>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Audiencia A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                    };

                    A.Solicitud = new Solicitud();

                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                        A.SalaMan = new Sala();
                        A.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                        A.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");

                        A.Solicitud.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                        A.Solicitud.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");

                        A.Solicitud.EstatusSolicitud = new EstatusSolicitud();
                        A.Solicitud.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"] : 0);
                        A.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);
                        A.Solicitud.Pagado = Convert.ToBoolean(dr["Pagado"] != null && dr["Pagado"] != DBNull.Value ? dr["Pagado"] : "false");
                        
                        A.SalaMan.Activo = Convert.ToBoolean(dr["SalaManualActivo"] != null && dr["SalaManualActivo"] != DBNull.Value ? dr["SalaManualActivo"] : "false");
                        A.SalaMan.Conciliador = A.SalaMan.Conciliador != null ? A.SalaMan.Conciliador : new Conciliador();
                        A.SalaMan.Conciliador.Activo = Convert.ToInt16(dr["ConciliadorActivo"] != null && dr["ConciliadorActivo"] != DBNull.Value ? dr["ConciliadorActivo"] : 0);
                        A.SalaMan.Conciliador.ConciliadorID = Convert.ToInt16(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"] : 0);

                        A.SalaMan.Conciliador.NombreCompleto = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"] : "");

                        A.ConciliadorID = Convert.ToInt16(dr["ConciliadorIDAud"] != null && dr["ConciliadorIDAud"] != DBNull.Value ? dr["ConciliadorIDAud"] : 0);
                        A.Conciliador = Convert.ToString(dr["ConciliadorAud"] != null && dr["ConciliadorAud"] != DBNull.Value ? dr["ConciliadorAud"] : "");


                    }

                    catch { }

                    A.MotivoNoConciliacion = new MotivoNoConciliacion();
                    A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");


                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    A.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    A.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                    try 
                    { 
                        A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0");
                        A.DigitalizacionActa = new Digitalizacion();
                        A.DigitalizacionActa.Nombre = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : "");
                        A.DigitalizacionActa.DigitalizacionID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0");
                    }
                    catch { };

                    A.Sala = new Sala();
                    A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    A.Sala.Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : "");
                    try
                    {
                        A.Sala.Activo = Convert.ToBoolean(dr["SalaActivo"] != null && dr["SalaActivo"] != DBNull.Value ? dr["SalaActivo"] : "false");
                    }
                    catch { }
                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");

                    //Se quito de usp ya que duplica registros
                    //A.Contraparte = new Contraparte();
                    //A.Contraparte.ContraparteValidadoID = Guid.Parse(dr["ContraparteValidadoID"] != null && dr["ContraparteValidadoID"] != DBNull.Value ? dr["ContraparteValidadoID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    //A.Contraparte.DomicilioValidadoID = Convert.ToInt64(dr["DomicilioValidadoID"] != null && dr["DomicilioValidadoID"] != DBNull.Value ? dr["DomicilioValidadoID"] : 0);

                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);
                    A.EstatusAudiencia.Nombre = Convert.ToString(dr["EstatusAudiencia"] != null && dr["EstatusAudiencia"] != DBNull.Value ? dr["EstatusAudiencia"] : "");

                    try
                    {
                        A.Contador = Convert.ToInt16(dr["Contador"] != null && dr["Contador"] != DBNull.Value ? dr["Contador"] : 0);
                    }
                    catch (Exception ex) { }


                    //Cargar Solicitantes
                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    SolicitanteBL SBL = new SolicitanteBL();
                    List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                    foreach (Solicitante sol in lstSol)
                    {
                        Persona P = new Persona();
                        Empresa E = new Empresa();

                        P.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");

                        P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                        P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        E.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                        E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                        Solicitante Sol = new Solicitante();
                        Sol.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                        Sol.Persona = new Persona();
                        Sol.Persona = P;
                        Sol.Empresa = new Empresa();
                        Sol.Empresa = E;
                        A.Solicitud.Solicitantes.Add(Sol);

                    }

                    ListAud.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListAud;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }

        //Buscar sin incluir canceladas e inactivas
        public List<Audiencia> GetCatalogByFechaManualSede(string Anio, string Mes, string Dia, string SedeID, bool Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR_SEPTIMA;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            try
            {
                #region Consultar el listado 

                DateTime FechaInicio = new DateTime(Int16.Parse(Anio), Int16.Parse(Mes), Int16.Parse(Dia));

                spA.UseTransaction = false;

                spA.Prepare(tipo, null, FechaInicio, null, null, null, null, null, Int16.Parse(SedeID), Activo);  // listar Audiencias                


                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                List<Audiencia> ListAud = new List<Audiencia>();


                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Audiencia A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                    };


                    A.Solicitud = new Solicitud();
                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                        A.SalaMan = new Sala();
                        A.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                        A.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");
                        A.SalaMan.Conciliador = new Conciliador();
                        A.SalaMan.Conciliador.ConciliadorID = Convert.ToInt16(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"] : 0);

                        A.Solicitud.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                        A.Solicitud.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");

                        A.Solicitud.EstatusSolicitud = new EstatusSolicitud();
                        A.Solicitud.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"] : 0);
                        A.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);
                        A.Solicitud.Pagado = Convert.ToBoolean(dr["Pagado"] != null && dr["Pagado"] != DBNull.Value ? dr["Pagado"] : "false");

                        A.SalaMan.Activo = Convert.ToBoolean(dr["SalaManualActivo"] != null && dr["SalaManualActivo"] != DBNull.Value ? dr["SalaManualActivo"] : "false");
                        A.SalaMan.Conciliador.Activo = Convert.ToInt16(dr["ConciliadorActivo"] != null && dr["ConciliadorActivo"] != DBNull.Value ? dr["ConciliadorActivo"] : 0);
                        A.SalaMan.Conciliador.NombreCompleto = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"] : "");

                        A.ConciliadorID = Convert.ToInt16(dr["ConciliadorIDAud"] != null && dr["ConciliadorIDAud"] != DBNull.Value ? dr["ConciliadorIDAud"] : 0);
                        A.Conciliador = Convert.ToString(dr["ConciliadorAud"] != null && dr["ConciliadorAud"] != DBNull.Value ? dr["ConciliadorAud"] : "");

                    }

                    catch { }

                    A.MotivoNoConciliacion = new MotivoNoConciliacion();
                    A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");


                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    A.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    A.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                    try 
                    { 
                        A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0");
                        A.DigitalizacionActa = new Digitalizacion();
                        A.DigitalizacionActa.Nombre = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : "");
                        A.DigitalizacionActa.DigitalizacionID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0");
                    }
                    catch { };

                    A.Sala = new Sala();
                    A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    A.Sala.Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : "");
                    try
                    {
                        A.Sala.Activo = Convert.ToBoolean(dr["SalaActivo"] != null && dr["SalaActivo"] != DBNull.Value ? dr["SalaActivo"] : "false");
                    }
                    catch { }

                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");

                    //Se quito de usp ya que duplica registros
                    //A.Contraparte = new Contraparte();
                    //A.Contraparte.ContraparteValidadoID = Guid.Parse(dr["ContraparteValidadoID"] != null && dr["ContraparteValidadoID"] != DBNull.Value ? dr["ContraparteValidadoID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    //A.Contraparte.DomicilioValidadoID = Convert.ToInt64(dr["DomicilioValidadoID"] != null && dr["DomicilioValidadoID"] != DBNull.Value ? dr["DomicilioValidadoID"] : 0);

                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);
                    A.EstatusAudiencia.Nombre = Convert.ToString(dr["EstatusAudiencia"] != null && dr["EstatusAudiencia"] != DBNull.Value ? dr["EstatusAudiencia"] : "");

                    try
                    {
                        A.Contador = Convert.ToInt16(dr["Contador"] != null && dr["Contador"] != DBNull.Value ? dr["Contador"] : 0);
                    }
                    catch (Exception ex) { }


                    //Cargar Solicitantes
                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    SolicitanteBL SBL = new SolicitanteBL();
                    List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                    foreach (Solicitante sol in lstSol)
                    {
                        Persona P = new Persona();
                        Empresa E = new Empresa();

                        P.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");

                        P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                        P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        E.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                        E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                        Solicitante Sol = new Solicitante();
                        Sol.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                        Sol.Persona = new Persona();
                        Sol.Persona = P;
                        Sol.Empresa = new Empresa();
                        Sol.Empresa = E;
                        A.Solicitud.Solicitantes.Add(Sol);

                    }

                    ListAud.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListAud;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }


        /// <summary>
        /// Consultar Audiencias por Fecha Hora, Sala, Sede y Activo
        /// Para comprobar disponibilidad
        /// </summary>
        /// <param name="Anio"></param>
        /// <param name="Mes"></param>
        /// <param name="Dia"></param>
        /// <param name="Hora"></param>
        /// <param name="Minuto"></param>
        /// <param name="SalaID"></param>
        /// <param name="SedeID"></param>
        /// <param name="Activo"></param>
        /// <returns></returns>
        public Audiencia GetAudienciaByFechaHoraSedeSala(string Anio, string Mes, string Dia, string Hora, string Minuto, string SalaID, string SedeID, bool Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR_SEGUNDA;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();
            try
            {
                #region Consultar el listado 

                DateTime FechaInicio = new DateTime(Int16.Parse(Anio), Int16.Parse(Mes), Int16.Parse(Dia), Int16.Parse(Hora), Int16.Parse(Minuto), Int16.Parse("0"));


                spA.UseTransaction = false;

                // buscar audiencias en determinada fecha y hora, sala, sede y activo
                spA.Prepare(tipo, FechaInicio, null, null, Int16.Parse(SalaID), Int16.Parse(SedeID), Activo);

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                Audiencia A = new Audiencia();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];
                    A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                    };

                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                    }

                    catch { }
                    A.MotivoNoConciliacion = new MotivoNoConciliacion();
                    A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");

                    A.Solicitud = new Solicitud();
                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    A.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                    try { A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0"); }
                    catch { };

                    A.Sala = new Sala();
                    A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    A.Sala.Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : "");
                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");

                    //Se quito de usp ya que duplica registros
                    //A.Contraparte = new Contraparte();
                    //A.Contraparte.ContraparteValidadoID = Guid.Parse(dr["ContraparteValidadoID"] != null && dr["ContraparteValidadoID"] != DBNull.Value ? dr["ContraparteValidadoID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    //A.Contraparte.DomicilioValidadoID = Convert.ToInt64(dr["DomicilioValidadoID"] != null && dr["DomicilioValidadoID"] != DBNull.Value ? dr["DomicilioValidadoID"] : 0);

                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);

                    try
                    {
                        A.Contador = Convert.ToInt16(dr["Contador"] != null && dr["Contador"] != DBNull.Value ? dr["Contador"] : 0);
                    }
                    catch (Exception ex) { }


                    //Cargar Solicitantes
                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    SolicitanteBL SBL = new SolicitanteBL();
                    List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                    foreach (Solicitante sol in lstSol)
                    {
                        Persona P = new Persona();
                        Empresa E = new Empresa();

                        P.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");

                        P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                        P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        E.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                        E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                        Solicitante Sol = new Solicitante();
                        Sol.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                        Sol.Persona = new Persona();
                        Sol.Persona = P;
                        Sol.Empresa = new Empresa();
                        Sol.Empresa = E;
                        A.Solicitud.Solicitantes.Add(Sol);

                    }



                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return A;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }


        /// <summary>
        /// Buscar si existe una cita generada para ese fecha, sala y sede
        /// en fecha de audiencia Manual
        /// Fecha 22 de Nov 2021
        /// </summary>
        /// <param name="Anio"></param>
        /// <param name="Mes"></param>
        /// <param name="Dia"></param>
        /// <param name="Hora"></param>
        /// <param name="Minuto"></param>
        /// <param name="SalaID"></param>
        /// <param name="SedeID"></param>
        /// <param name="Activo"></param>
        /// <returns></returns>
        public Audiencia GetAudienciaByFechaHoraManualSedeSala(string Anio, string Mes, string Dia, string Hora, string Minuto, string SalaID, string SedeID, bool Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR_TERCERA;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();
            try
            {
                #region Consultar el listado 

                DateTime FechaInicio = new DateTime(Int16.Parse(Anio), Int16.Parse(Mes), Int16.Parse(Dia), Int16.Parse(Hora), Int16.Parse(Minuto), Int16.Parse("0"));


                spA.UseTransaction = false;

                // buscar audiencias en determinada fecha y hora, sala, sede y activo
                spA.Prepare(tipo, null, FechaInicio, null, null, null, Int16.Parse(SalaID), null, Int16.Parse(SedeID), Activo);

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                Audiencia A = new Audiencia();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];
                    A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                    };

                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                    }

                    catch { }
                    A.MotivoNoConciliacion = new MotivoNoConciliacion();
                    A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");

                    A.Solicitud = new Solicitud();
                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    A.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                    try { A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0"); }
                    catch { };

                    A.Sala = new Sala();
                    A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    A.Sala.Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : "");
                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");

                    //Se quito de usp ya que duplica registros
                    //A.Contraparte = new Contraparte();
                    //A.Contraparte.ContraparteValidadoID = Guid.Parse(dr["ContraparteValidadoID"] != null && dr["ContraparteValidadoID"] != DBNull.Value ? dr["ContraparteValidadoID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    //A.Contraparte.DomicilioValidadoID = Convert.ToInt64(dr["DomicilioValidadoID"] != null && dr["DomicilioValidadoID"] != DBNull.Value ? dr["DomicilioValidadoID"] : 0);

                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);

                    try
                    {
                        A.Contador = Convert.ToInt16(dr["Contador"] != null && dr["Contador"] != DBNull.Value ? dr["Contador"] : 0);
                    }
                    catch (Exception ex) { }


                    //Cargar Solicitantes
                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    SolicitanteBL SBL = new SolicitanteBL();
                    List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                    foreach (Solicitante sol in lstSol)
                    {
                        Persona P = new Persona();
                        Empresa E = new Empresa();

                        P.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");

                        P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                        P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        E.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                        E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                        Solicitante Sol = new Solicitante();
                        Sol.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                        Sol.Persona = new Persona();
                        Sol.Persona = P;
                        Sol.Empresa = new Empresa();
                        Sol.Empresa = E;
                        A.Solicitud.Solicitantes.Add(Sol);

                    }



                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return A;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }

        /// <summary>
        /// Reporte solicitud
        /// en fecha de audiencia Manual
        /// Febrero
        /// </summary>
        /// <param name="AnioInicio"></param>
        /// <param name="MesInicio"></param>
        /// <param name="DiaInicio"></param>
        /// <param name="AnioFin"></param>
        /// <param name="MesFin"></param>
        /// <param name="DiaInicio"></param>
        /// <param name="DiaFin"></param>
        /// <param name="EstatusAudienciaID"></param>
        /// <param name="SedeID"></param>
        /// <param name="SalaAudID"></param>
        /// <param name="Tipo"></param>
        /// <returns></returns>
        public Audiencia[] GetAudienciaBuscar(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin, string EstatusAudienciaID, string SedeID, string SalaAudID, string Tipo, string ConciliadorID)
        {
            int tipo = (Int16)DBAction.BUSCAR_CUARTA;

            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            try
            {
                #region Consultar el listado 
                DateTime FechaInicio = new DateTime(Int16.Parse(AnioInicio), Int16.Parse(MesInicio), Int16.Parse(DiaInicio), 0, 0, 1);
                DateTime FechaFin = new DateTime(Int16.Parse(AnioFin), Int16.Parse(MesFin), Int16.Parse(DiaFin), 23, 59, 59);
                EstatusAudienciaID = EstatusAudienciaID != "0" ? EstatusAudienciaID : null;
                SedeID = SedeID != "0" ? SedeID : null;
                SalaAudID = SalaAudID != "0" ? SalaAudID : null;
                ConciliadorID = ConciliadorID != "0" ? ConciliadorID : null;
                spA.UseTransaction = false;
                spA.Prepare_buscar(tipo, Convert.ToDateTime(FechaInicio), Convert.ToDateTime(FechaFin), EstatusAudienciaID, SedeID, SalaAudID, Convert.ToInt16(Tipo), ConciliadorID);
                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Audiencia[] ListAud = new Audiencia[ds.Tables[0].Rows.Count];
                    int i = 0;
                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Audiencia A = new Audiencia()
                        {
                            AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                            AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                            AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                            AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                            AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                            Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),
                            Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                            Conciliador = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"] : ""),
                            UsrCaptura = Convert.ToString(dr["UsrCaptura"] != null && dr["UsrCaptura"] != DBNull.Value ? dr["UsrCaptura"] : ""),
                            UsrModifico = Convert.ToString(dr["UsrModifico"] != null && dr["UsrModifico"] != DBNull.Value ? dr["UsrModifico"] : ""),
                            SalaNombre = Convert.ToString(dr["SalaNombre"] != null && dr["SalaNombre"] != DBNull.Value ? dr["SalaNombre"] : ""),
                            DetalleEstatus = Convert.ToString(dr["DetalleEstatus"] != null && dr["DetalleEstatus"] != DBNull.Value ? dr["DetalleEstatus"] : ""),
                            Monto = Convert.ToDouble(dr["CantidadAPagar"] != null && dr["CantidadAPagar"] != DBNull.Value ? dr["CantidadAPagar"] : 0),
                            DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"] : ""),
                            ActaDiligencia = Convert.ToString(dr["ActaDiligencia"] != null && dr["ActaDiligencia"] != DBNull.Value ? dr["ActaDiligencia"] : ""),


                        };
                        try
                        {
                            A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                            A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                            A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                            A.SalaMan = new Sala();
                            A.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                            A.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");
                        }
                        catch { }
                        A.Solicitud = new Solicitud();
                        A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        A.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                        A.Solicitud.Solicitante = Convert.ToString(dr["Solicitante"] != null && dr["Solicitante"] != DBNull.Value ? dr["Solicitante"] : ""); 
                        A.Solicitud.ContraparteSinValidar = Convert.ToString(dr["ContraparteSinValidar"] != null && dr["ContraparteSinValidar"] != DBNull.Value ? dr["ContraparteSinValidar"] : "");
                        A.Solicitud.ContraparteValidado = Convert.ToString(dr["ContraparteValidado"] != null && dr["ContraparteValidado"] != DBNull.Value ? dr["ContraparteValidado"] : "");
                        A.Solicitud.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"] : "");
                        A.Solicitud.SolicitudValidada = Convert.ToInt16(dr["SolicitudValidada"] != null && dr["SolicitudValidada"] != DBNull.Value ? dr["SolicitudValidada"] : 0);
                        A.Solicitud.Validador = Convert.ToString(dr["Validador"] != null && dr["Validador"] != DBNull.Value ? dr["Validador"] : "");
                        A.Solicitud.FechaValidacion = Convert.ToDateTime(dr["FechaValidacion"] != null && dr["FechaValidacion"] != DBNull.Value ? dr["FechaValidacion"] : DateTime.MinValue);

                        A.Digitalizacion = new Digitalizacion();
                        A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                        try { A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0"); }
                        catch { };

                        A.Sede = new Sede();
                        A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                        A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");
                        A.EstatusAudiencia = new EstatusAudiencia();
                        A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);
                        A.EstatusAudiencia.Nombre = Convert.ToString(dr["NombreEstatusAudiencia"] != null && dr["NombreEstatusAudiencia"] != DBNull.Value ? dr["NombreEstatusAudiencia"] : "");


                        ListAud[i] = A;
                        i += 1;
                    }
                    #endregion
                    return ListAud;
                }
                return null;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }
            }
        }

        /// 
        public List<Audiencia> GetCatalogByNumeroExpediente(string NumeroExpediente)
        {

            int tipo = (Int16)DBAction.BUSCAR_SEXTA;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            try
            {
                #region Consultar el listado                

                spA.UseTransaction = false;

                spA.Prepare(tipo, NumeroExpediente.Replace('_', '/'));  // listar Audiencias

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();

                List<Audiencia> ListAud = new List<Audiencia>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Audiencia A = new Audiencia()
                    {
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                        AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                        AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                        AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                        AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),

                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                    };

                    A.Solicitud = new Solicitud();

                    try
                    {
                        A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                        A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                        A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                        A.SalaMan = new Sala();
                        A.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                        A.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");
                        A.SalaMan.Conciliador = new Conciliador();
                        A.SalaMan.Conciliador.ConciliadorID = Convert.ToInt16(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"] : 0);

                        A.Solicitud.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                        A.Solicitud.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");
                        A.Solicitud.EstatusSolicitud = new EstatusSolicitud();
                        A.Solicitud.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"] : 0);
                        A.Solicitud.FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue);
                        A.Solicitud.Pagado = Convert.ToBoolean(dr["Pagado"] != null && dr["Pagado"] != DBNull.Value ? dr["Pagado"] : "false");

                        A.SalaMan.Activo = Convert.ToBoolean(dr["SalaManualActivo"] != null && dr["SalaManualActivo"] != DBNull.Value ? dr["SalaManualActivo"] : "false");
                        A.SalaMan.Conciliador.Activo = Convert.ToInt16(dr["ConciliadorActivo"] != null && dr["ConciliadorActivo"] != DBNull.Value ? dr["ConciliadorActivo"] : 0);

                        A.SalaMan.Conciliador.NombreCompleto = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"] : "");

                        A.ConciliadorID = Convert.ToInt16(dr["ConciliadorIDAud"] != null && dr["ConciliadorIDAud"] != DBNull.Value ? dr["ConciliadorIDAud"] : 0);
                        A.Conciliador = Convert.ToString(dr["ConciliadorAud"] != null && dr["ConciliadorAud"] != DBNull.Value ? dr["ConciliadorAud"] : "");

                    }

                    catch { }

                    A.MotivoNoConciliacion = new MotivoNoConciliacion();
                    A.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    A.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : "");


                    A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    A.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                    A.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");

                    A.Digitalizacion = new Digitalizacion();
                    A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                    try 
                    { 
                        A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0");

                        A.DigitalizacionActa = new Digitalizacion();
                        A.DigitalizacionActa.Nombre = Convert.ToString(dr["Acta"] != null && dr["Acta"] != DBNull.Value ? dr["Acta"] : "");
                        A.DigitalizacionActa.DigitalizacionID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0");
                    }
                    catch { };

                    A.Sala = new Sala();
                    A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    A.Sala.Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : "");

                    try
                    {
                        A.Sala.Activo = Convert.ToBoolean(dr["SalaActivo"] != null && dr["SalaActivo"] != DBNull.Value ? dr["SalaActivo"] : "false");
                    }
                    catch { }

                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");

                    //Se quito de usp ya que duplica registros
                    //A.Contraparte = new Contraparte();
                    //A.Contraparte.ContraparteValidadoID = Guid.Parse(dr["ContraparteValidadoID"] != null && dr["ContraparteValidadoID"] != DBNull.Value ? dr["ContraparteValidadoID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    //A.Contraparte.DomicilioValidadoID = Convert.ToInt64(dr["DomicilioValidadoID"] != null && dr["DomicilioValidadoID"] != DBNull.Value ? dr["DomicilioValidadoID"] : 0);

                    A.EstatusAudiencia = new EstatusAudiencia();
                    A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);
                    A.EstatusAudiencia.Nombre = Convert.ToString(dr["EstatusAudiencia"] != null && dr["EstatusAudiencia"] != DBNull.Value ? dr["EstatusAudiencia"] : "");

                    try
                    {
                        A.Contador = Convert.ToInt16(dr["Contador"] != null && dr["Contador"] != DBNull.Value ? dr["Contador"] : 0);
                    }
                    catch (Exception ex) { }


                    //Cargar Solicitantes
                    A.Solicitud.Solicitantes = new List<Solicitante>();

                    SolicitanteBL SBL = new SolicitanteBL();
                    List<Solicitante> lstSol = SBL.GetSolicitanteBySolID(A.Solicitud.SolicitudID.ToString());

                    foreach (Solicitante sol in lstSol)
                    {
                        Persona P = new Persona();
                        Empresa E = new Empresa();

                        P.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");

                        P.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"] : "");
                        P.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        P.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        P.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        E.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        E.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"] : "");
                        E.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");

                        Solicitante Sol = new Solicitante();
                        Sol.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                        Sol.Persona = new Persona();
                        Sol.Persona = P;
                        Sol.Empresa = new Empresa();
                        Sol.Empresa = E;
                        A.Solicitud.Solicitantes.Add(Sol);

                    }

                    ListAud.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListAud;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }

        public Audiencia[] GetAudienciaBoletin(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin, string EstatusAudienciaID, string SedeID, string SalaAudID, string Tipo, string ConciliadorID)
        {
            int tipo = (Int16)DBAction.BUSCAR_OCTAVA;
            CCL.ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            try
            {
                #region Consultar el listado 
                DateTime FechaInicio = new DateTime(Int16.Parse(AnioInicio), Int16.Parse(MesInicio), Int16.Parse(DiaInicio), 0, 0, 1);
                DateTime FechaFin = new DateTime(Int16.Parse(AnioFin), Int16.Parse(MesFin), Int16.Parse(DiaFin), 23, 59, 59);
                EstatusAudienciaID = EstatusAudienciaID != "0" ? EstatusAudienciaID : null;
                SedeID = SedeID != "0" ? SedeID : null;
                SalaAudID = SalaAudID != "0" ? SalaAudID : null;
                ConciliadorID = ConciliadorID != "0" ? ConciliadorID : null;
                spA.UseTransaction = false;
                spA.Prepare_buscar(tipo, Convert.ToDateTime(FechaInicio), Convert.ToDateTime(FechaFin), EstatusAudienciaID, SedeID, SalaAudID, Convert.ToInt16(Tipo), ConciliadorID);
                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Audiencia[] ListAud = new Audiencia[ds.Tables[0].Rows.Count];
                    int i = 0;
                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Audiencia A = new Audiencia()
                        {
                            AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0),
                            AudienciaInicio = dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaInicio"].ToString()) : DateTime.MinValue,
                            AudienciaTermino = dr["AudienciaTermino"] != null && dr["AudienciaTermino"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["AudienciaTermino"].ToString()) : DateTime.MinValue,
                            AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"].ToString() : "0"),
                            AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"].ToString() : "0"),
                            Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),
                            Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),

                            Conciliador = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"] : ""),
                            UsrCaptura = Convert.ToString(dr["UsrCaptura"] != null && dr["UsrCaptura"] != DBNull.Value ? dr["UsrCaptura"] : ""),
                            UsrModifico = Convert.ToString(dr["UsrModifico"] != null && dr["UsrModifico"] != DBNull.Value ? dr["UsrModifico"] : ""),
                            SalaNombre = Convert.ToString(dr["SalaNombre"] != null && dr["SalaNombre"] != DBNull.Value ? dr["SalaNombre"] : ""),
                            DetalleEstatus = Convert.ToString(dr["DetalleEstatus"] != null && dr["DetalleEstatus"] != DBNull.Value ? dr["DetalleEstatus"] : ""),
                            Monto = Convert.ToDouble(dr["CantidadAPagar"] != null && dr["CantidadAPagar"] != DBNull.Value ? dr["CantidadAPagar"] : 0),
                            DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"] : ""),
                            ContraparteC = Convert.ToString(dr["ContraparteC"] != null && dr["ContraparteC"] != DBNull.Value ? dr["ContraparteC"] : ""),
                            SolicitanteC = Convert.ToString(dr["SolicitanteC"] != null && dr["SolicitanteC"] != DBNull.Value ? dr["SolicitanteC"] : ""),



                        };
                        try
                        {
                            A.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                            A.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                            A.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");

                            A.SalaMan = new Sala();
                            A.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                            A.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");
                        }
                        catch { }
                        A.Solicitud = new Solicitud();
                        A.Solicitud.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        A.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");

                        A.Digitalizacion = new Digitalizacion();
                        A.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : "0");

                        try { A.ActaID = Convert.ToInt64(dr["ActaID"] != null && dr["ActaID"] != DBNull.Value ? dr["ActaID"] : "0"); }
                        catch { };

                        A.Sede = new Sede();
                        A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                        A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");
                        A.Sede.Domicilio = new Domicilio();
                        A.Sede.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"] : "");
                        A.Sede.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"] : "");
                        A.Sede.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"] : "");
                        A.Sede.Domicilio.Municipio = new Municipio();
                        A.Sede.Domicilio.Municipio.Nombre = Convert.ToString(dr["NombreMunicipio"] != null && dr["NombreMunicipio"] != DBNull.Value ? dr["NombreMunicipio"] : "");
                        A.Sede.Domicilio.Entidad = new Entidad();
                        A.Sede.Domicilio.Entidad.Nombre = Convert.ToString(dr["NombreEntidad"] != null && dr["NombreEntidad"] != DBNull.Value ? dr["NombreEntidad"] : "");


                        A.EstatusAudiencia = new EstatusAudiencia();
                        A.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);
                        A.EstatusAudiencia.Nombre = Convert.ToString(dr["NombreEstatusAudiencia"] != null && dr["NombreEstatusAudiencia"] != DBNull.Value ? dr["NombreEstatusAudiencia"] : "");

                        A.Sala = new Sala();
                        A.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                        A.Sala.Nombre = Convert.ToString(dr["SalaNombre"] != null && dr["SalaNombre"] != DBNull.Value ? dr["SalaNombre"] : "");

                   
                        ListAud[i] = A;
                        i += 1;
                    }
                    #endregion
                    return ListAud;
                }
                return null;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }
            }
        }

        /// <summary>
        /// Descripción: Agregar una Audiencia Nueva
        /// </summary>
        /// <param name="audiencia"></param>
        /// <returns></returns>
        public Guid AddEntity(Audiencia audiencia)
        {
            bool result = false;
            Guid ResultID = Guid.Parse("00000000-0000-0000-0000-000000000000");
            ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            if (audiencia != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    //  tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spA.UseTransaction = false; // true;
                    //spA.ActiveTransaction = tran;
                    spA.Prepare(action, null,
                        audiencia.Solicitud != null ? audiencia.Solicitud.SolicitudID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                        audiencia.AudienciaInicio, audiencia.AudienciaTermino,
                        audiencia.Sala != null ? audiencia.Sala.SalaID : 0,
                        audiencia.Sede.SedeID,
                        audiencia.EstatusAudiencia.EstatusAudienciaID,
                        audiencia.AsistioSolicitante,
                        audiencia.AsistioContraparte,
                        audiencia.MotivoNoConciliacion != null ? audiencia.MotivoNoConciliacion.MotivoNoConciliacionID : 0,
                        audiencia.Acuerdo,
                        audiencia.ActaID,
                        (audiencia.Digitalizacion != null ? audiencia.Digitalizacion.DigitalizacionID : 0),
                        null,
                        audiencia.Observaciones,
                        audiencia.FechaAudManual,
                        audiencia.SalaAudManual,
                        audiencia.SalaAudID,
                        audiencia.UsuarioCaptura, DateTime.Now, audiencia.UsuarioModifico, DateTime.Now, audiencia.Activo,
                        audiencia.ConciliadorID);

                    spA.Execute();

                    ResultID = Guid.Parse(spA.Parameters["ResultID"].Value.ToString());
                    spA.CloseConnection();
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
                    if (spA != null)
                    {
                        spA.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spA.Dispose();
                    }

                }
            }
            return ResultID;
        }



        //public Guid AddEntity(Audiencia audiencia)
        //{
        //    bool result = false;
        //    Guid ResultID = Guid.Parse("00000000-0000-0000-0000-000000000000");

        //    if (audiencia != null)
        //    {
        //        //System.Data.SqlClient.SqlTransaction tran = null;
        //        try
        //        {
        //            int action = (Int16)DBAction.INSERT;
        //            //  tran = CCL.ResourceAccess.Transaction.BeginTransaction();
        //            ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

        //            spA.UseTransaction = false; // true;
        //            //spA.ActiveTransaction = tran;
        //            spA.Prepare(action, null, audiencia.SolicitudID, audiencia.AudienciaInicio, audiencia.AudienciaTermino, audiencia.SalaID,
        //                audiencia.Sede.SedeID,
        //                //audiencia.EstatusAudiencia.EstatusAudienciaID,
        //                audiencia.AsistioSolicitante, audiencia.AsistioContraparte, audiencia.Acuerdo, audiencia.Observaciones,
        //                audiencia.UsuarioCaptura, DateTime.Now, audiencia.UsuarioModifico, DateTime.Now, audiencia.Activo);

        //            spA.Execute();

        //            ResultID = Guid.Parse(spA.Parameters["ResultID"].Value.ToString());

        //            //tran.Commit();
        //            result = true;
        //        }
        //        catch (Exception ex)
        //        {
        //            //if (tran != null)
        //            //{
        //            //    tran.Rollback();
        //            //}
        //            //Bitacora de errores XML
        //            //System.Common.Log.LogAnException(ex);
        //            result = false;
        //        }
        //        finally
        //        {
        //            //if (tran != null)
        //            //{
        //            //    tran.Dispose();
        //            //    tran = null;
        //            //}
        //        }
        //    }
        //    return ResultID;
        //}


        //public bool UpdateEntity(Audiencia audiencia)
        //{
        //    bool result = false;
        //    if (audiencia != null)
        //    {
        //        //System.Data.SqlClient.SqlTransaction tran = null;

        //        try
        //        {
        //            int action = (Int16)DBAction.UPDATE;
        //            //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

        //            ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

        //            spA.UseTransaction = false; // true;
        //            //spA.ActiveTransaction = tran;
        //            spA.Prepare(action, null, audiencia.SolicitudID, audiencia.AudienciaInicio, audiencia.AudienciaTermino, audiencia.SalaID,
        //                audiencia.Sede.SedeID,
        //                //audiencia.EstatusAudiencia.EstatusAudienciaID,
        //                audiencia.AsistioSolicitante, audiencia.AsistioContraparte, audiencia.Acuerdo, audiencia.Observaciones,
        //                audiencia.UsuarioCaptura, DateTime.Now, audiencia.UsuarioModifico, DateTime.Now, audiencia.Activo);

        //            spA.Execute();

        //            //tran.Commit();

        //            result = true;
        //        }
        //        catch (Exception ex)
        //        {
        //            //if (tran != null)
        //            //{
        //            //    tran.Rollback();
        //            //}

        //            //Bitacora de errores XML
        //            //System.Common.Log.LogAnException(ex);
        //            result = false;
        //        }
        //        finally
        //        {
        //            //if (tran != null)
        //            //{
        //            //    tran.Dispose();
        //            //    tran = null;
        //            //}
        //        }
        //    }
        //    return result;
        //}
        public bool DeleteLogicEntity(Audiencia audiencia)
        {
            bool result = false;
            ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            if (audiencia != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();


                    spA.UseTransaction = false;   // true;
                    //spA.ActiveTransaction = tran;
                    spA.Prepare(action, audiencia.AudienciaID, audiencia.UsuarioModifico, DateTime.Now, audiencia.Activo);
                    spA.Execute();

                    //tran.Commit();
                    result = true;
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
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
                    if (spA != null)
                    {
                        spA.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spA.Dispose();
                    }

                }
            }
            return result;
        }

        /// <summary>
        /// Actualiza una Audiencia
        /// </summary>
        /// <param name="audiencia"></param>
        /// <returns></returns>
        public bool UpdateEntity(Audiencia audiencia)
        {
            bool result = false;
            ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            if (audiencia != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();


                    spA.UseTransaction = false; // true;
                    //spA.ActiveTransaction = tran;
                    spA.Prepare(action,
                        audiencia.AudienciaID,
                        audiencia.Solicitud != null ? audiencia.Solicitud.SolicitudID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                        audiencia.AudienciaInicio, audiencia.AudienciaTermino,
                        audiencia.Sala != null ? audiencia.Sala.SalaID : 0,
                        audiencia.Sede != null ? audiencia.Sede.SedeID : 0,
                        audiencia.EstatusAudiencia != null ? audiencia.EstatusAudiencia.EstatusAudienciaID : 0,
                        audiencia.AsistioSolicitante,
                        audiencia.AsistioContraparte,
                        audiencia.MotivoNoConciliacion != null ? audiencia.MotivoNoConciliacion.MotivoNoConciliacionID : 0,
                        audiencia.Acuerdo,
                        audiencia.ActaID,
                        (audiencia.Digitalizacion != null ? audiencia.Digitalizacion.DigitalizacionID : 0),
                        null,
                        audiencia.Observaciones,
                        audiencia.FechaAudManual,
                        audiencia.SalaAudManual,
                        audiencia.SalaAudID,
                        null, null, audiencia.UsuarioModifico, DateTime.Now, audiencia.Activo,
                        audiencia.ConciliadorID);

                    spA.Execute();

                    //tran.Commit();

                    result = true;
                    spA.CloseConnection();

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
                    if (spA != null)
                    {
                        spA.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spA.Dispose();
                    }

                }

            }
            return result;
        }



        public bool UpdateEntityCita(Audiencia audiencia)
        {
            bool result = false;
            ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            if (audiencia != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.UPDATE_PRIMERA;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();


                    spA.UseTransaction = false; // true;
                    //spA.ActiveTransaction = tran;
                    spA.Prepare(action,
                        audiencia.AudienciaID,
                        audiencia.Solicitud != null ? audiencia.Solicitud.SolicitudID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                        audiencia.AudienciaInicio, audiencia.AudienciaTermino,
                        audiencia.Sala != null ? audiencia.Sala.SalaID : 0,
                        audiencia.Sede != null ? audiencia.Sede.SedeID : 0,
                        audiencia.EstatusAudiencia != null ? audiencia.EstatusAudiencia.EstatusAudienciaID : 0,
                        audiencia.AsistioSolicitante,
                        audiencia.AsistioContraparte,
                        audiencia.MotivoNoConciliacion != null ? audiencia.MotivoNoConciliacion.MotivoNoConciliacionID : 0,
                        audiencia.Acuerdo,

                        audiencia.Observaciones,
                        audiencia.FechaAudManual,
                        audiencia.SalaAudManual,
                        audiencia.SalaAudID,
                        audiencia.FechaReagendo,
                        audiencia.UsuarioModifico, DateTime.Now, audiencia.Activo,
                        audiencia.ConciliadorID);

                    spA.Execute();

                    //tran.Commit();

                    result = true;
                    spA.CloseConnection();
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
                    if (spA != null)
                    {
                        spA.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spA.Dispose();
                    }

                }
            }
            return result;
        }


        public bool UpdateAudienciaEstatus(Audiencia audiencia)
        {
            bool result = false;
            ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            if (audiencia != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.UPDATE_PRIMERA;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    spA.UseTransaction = false; // true;
                                                //spA.ActiveTransaction = tran;


                    spA.Prepare(action,
                        audiencia.AudienciaID,
                        null,
                        null, null,
                        null,
                        null,
                        audiencia.EstatusAudiencia != null ? audiencia.EstatusAudiencia.EstatusAudienciaID : 0,
                        null,
                        null,
                        null,
                        audiencia.Acuerdo != null ? audiencia.Acuerdo : null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        audiencia.UsuarioModifico, DateTime.Now, audiencia.Activo,
                        null);




                    spA.Execute();

                    //tran.Commit();

                    result = true;
                    spA.CloseConnection();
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
                    if (spA != null)
                    {
                        spA.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spA.Dispose();
                    }

                }
            }
            return result;
        }



        /// <summary>
        /// Actualizar Digitalizacion Acuse
        /// </summary>
        /// <param name="audiencia"></param>
        /// <returns></returns>
        public bool UpdateDigAcuseEntity(Audiencia audiencia)
        {
            bool result = false;
            ResourceAccess.Procedures.uspAudiencia spA = new ResourceAccess.Procedures.uspAudiencia();

            if (audiencia != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();


                    spA.UseTransaction = false; // true;
                    //spA.ActiveTransaction = tran;
                    spA.Prepare(action,
                        audiencia.AudienciaID,
                        null,
                        null,
                        null,
                        (audiencia.DigitalizacionAcuse != null ? audiencia.DigitalizacionAcuse.DigitalizacionID : 0),
                        audiencia.Activo,
                        audiencia.UsuarioModifico, DateTime.Now);

                    spA.Execute();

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
                    if (spA != null)
                    {
                        spA.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spA.Dispose();
                    }

                }
            }
            return result;
        }


        /// <summary>
        /// Autor : Claudia
        /// Descripcion: Verifica si en la fecha de la Audiencia hay horarios disponibles y encuentra la sala y hora del día
        /// </summary>
        /// <param name="lstAud"></param>
        /// <param name="P"></param>
        /// <param name="FechaAud"></param>
        /// <param name="NumCitas"></param>
        /// <param name="SalaID"></param>
        /// <param name="Audiencia"></param>
        /// <returns></returns>
        public bool VerificaSalaHora(List<Audiencia> lstAud, Parametro P, DateTime FechaAud, Double NumCitas, Int16 SalaID, String NombreSala, out Audiencia Audiencia)
        {
            Audiencia Aud = new Audiencia();

            //lstAud = GetCatalogByFecha(FechaAud, s.SalaID, sol.SedeCompetencia.SedeID, true);
            if (lstAud != null && lstAud.Count > 0)
            {
                if (NumCitas > lstAud.Count) //si numcitas es mayor (que la lista agendada) significa que hay citas disponibles ese día
                {
                    Aud.Sala = new Sala();
                    Aud.Sala.SalaID = SalaID; //s.SalaID;
                    Aud.Sala.Nombre = NombreSala;
                    TimeSpan HoraDisponible = ObtenerHoraInicio(lstAud, P);
                    Aud.AudienciaInicio = FechaAud.Date + HoraDisponible;
                    Aud.AudienciaTermino = Aud.AudienciaInicio + P.RangoCita;
                    Audiencia = Aud;
                    return true;
                    //break;  //salir ya que se encontro disponibilidad
                }
            }
            else
            { //No hay citas registradas ese día
                Aud.Sala = new Sala();
                Aud.Sala.SalaID = SalaID;
                Aud.Sala.Nombre = NombreSala;
                TimeSpan HoraDisponible = P.HoraInicio;
                Aud.AudienciaInicio = FechaAud.Date + HoraDisponible;
                Aud.AudienciaTermino = Aud.AudienciaInicio + P.RangoCita;
                Audiencia = Aud;
                return true;
                //break;  //salir ya que se encontro disponibilidad
            }

            Audiencia = new Audiencia();
            return false;
        }

        /// <summary>
        /// Autor: Claudia
        /// Descripción: Obtiene la hora de inicio disponible para la Audiencia
        /// 
        /// </summary>
        /// <param name="Aud"></param>
        /// <param name="Par"></param>
        /// <returns></returns>
        public TimeSpan ObtenerHoraInicio(List<Audiencia> Aud, Parametro Par)
        {
            TimeSpan HoraIni = new TimeSpan();
            bool existe = true;
            HoraIni = Par.HoraInicio;

            while (existe)
            {
                foreach (Audiencia A in Aud)
                {
                    if (HoraIni == A.AudienciaInicio.TimeOfDay)
                    {
                        existe = true;
                        HoraIni = HoraIni + Par.RangoCita;
                        break;
                    }
                    else
                    {
                        existe = false;
                    }
                }
            }

            return HoraIni;

        }


        /// <summary>
        /// Obtiene un día una hora disponible en la sede
        /// a partir del día especificado en Parametro de la sede, ya sea cita normal o 
        /// se cuando se presentan ambos.
        /// </summary>
        /// <param name="sol"></param>
        /// <returns></returns>
        public DateTime ObtenerFechaAudiencia(Int16 SedeID, bool SePresentaronAmbos, bool SolicitanteEntregaCitatorio, DateTime FechaSolicitud, Parametro P, Sala[] lstSala, out Double NumCitas)
        {
            Audiencia Aud = new Audiencia();
            ParametroBL PBL = new ParametroBL();
            Int16 DiasParaCita = 0;

            SalaBL SBL = new SalaBL();
            NumCitas = 0;

            //(sol != null && sol.SedeCompetencia != null && sol.SedeCompetencia.SedeID > 0)
            if (SedeID > 0)
            {
                List<Audiencia> lstAud = new List<Audiencia>();

                //si acuden los dos o si acude solicitante

                Aud.Sede = new Sede();
                Aud.Sede.SedeID = SedeID;//sol.SedeCompetencia.SedeID;

                //Consultar cuantas citas son por día
                TimeSpan HorasDif = P.HoraFin.Subtract(P.HoraInicio);

                //Numero de Citas máxima por día en la Sede 
                NumCitas = (HorasDif.Hours) / (P.RangoCita.TotalHours);

                DiasParaCita = P.CitaNormal;
                if (SePresentaronAmbos || SolicitanteEntregaCitatorio)   //sol.SePresentaronAmbos
                {
                    DiasParaCita = P.CitaSePresentanAmbos;
                }

                //agregar a la cantidad de días para cita, los días inhabiles que esten en intermedio

                DateTime fechainicio = FechaSolicitud;
                DateTime fechafin = FechaSolicitud.AddDays(DiasParaCita);
                Int16 dia = 0;
                while (fechainicio <= fechafin)
                {
                    fechainicio = fechainicio.AddDays(1);
                    if (fechainicio.DayOfWeek == DayOfWeek.Sunday || fechainicio.DayOfWeek == DayOfWeek.Saturday)
                    {
                        dia += 1;
                    }

                    //verificar si hay un día festivo intermedio entre inicio y fecha fin o día de cita


                }


                DiasParaCita += dia;

                //VERIFICAR ESE DÍA SEA HABIL O  recorrerlo al siguiente habil  ******
                DateTime FechaAud = FechaSolicitud.AddDays(DiasParaCita);  // sol.FechaHoraSolicitud.AddDays(DiasParaCita);




                //verificar si esta disponible


                return FechaAud;
            }
            else
            {
                return new DateTime(1900, 1, 1);
            }

        }


        /// <summary>
        /// Verifica que el día de fecha de audiencia no sea inhabil por calendario
        /// que es el parametro DI y que no sea Sabado o Domingo
        /// </summary>
        /// <param name="FechaAud"></param>
        /// <param name="DI"></param>
        /// <returns></returns>
        public bool VerificaDiaAudiencia(DateTime FechaAud, DiaInhabil DI)
        {
            bool EsInhabil = false;
            try
            {
                //DiaInhabilBL DBL = new DiaInhabilBL();
                // DiaInhabil DI = DBL.GetCatalogBySedeFecha(Aud.Sede.SedeID.ToString(), FechaAud.ToString());

                EsInhabil = false; //si no regresa fecha inhabil, se da por día habil
                if (DI != null && DI.Sede != null)
                {
                    FechaAud = FechaAud.AddDays(1);
                    EsInhabil = true;
                }

                if ((FechaAud.DayOfWeek == DayOfWeek.Saturday) || (FechaAud.DayOfWeek == DayOfWeek.Sunday))
                {
                    EsInhabil = true;
                }
            }
            catch (Exception ex) { }


            return EsInhabil;
        }



    }
}