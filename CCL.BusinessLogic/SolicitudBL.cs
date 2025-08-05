using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    //SolicitudBL
    public class SolicitudBL : Solicitud
    {
        public List<Solicitud> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspSolicitud spS = new ResourceAccess.Procedures.uspSolicitud();

            try
            {
                #region Consultar el listado de Solicitud

                spS.UseTransaction = false;

                spS.Prepare(tipo, null);  // listar usuarios

                System.Data.DataSet ds = spS.ToDataSet();

                List<Solicitud> ListS = new List<Solicitud>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Solicitud S = new Solicitud()
                    {
                        SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        FolioSolicitud = Convert.ToString(dr["FolioSolicitud"] != null && dr["FolioSolicitud"] != DBNull.Value ? dr["FolioSolicitud"].ToString() : ""),
                        NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"].ToString() : ""),
                        FechaHoraSolicitud = dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaHoraSolicitud"].ToString()) : DateTime.MinValue,
                        FechaConflicto = dr["FechaConflicto"] != null && dr["FechaConflicto"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaConflicto"].ToString()) : DateTime.MinValue,
                        ModoConflicto = Convert.ToString(dr["ModoConflicto"] != null && dr["ModoConflicto"] != DBNull.Value ? dr["ModoConflicto"].ToString() : ""),
                        LugarConflicto = Convert.ToString(dr["LugarConflicto"] != null && dr["LugarConflicto"] != DBNull.Value ? dr["LugarConflicto"].ToString() : ""),
                        Ocupacion = Convert.ToString(dr["Ocupacion"] != null && dr["Ocupacion"] != DBNull.Value ? dr["Ocupacion"].ToString() : ""),
                        EsCompetenciaCentro = Convert.ToInt16(dr["EsCompetenciaCentro"] != null && dr["EsCompetenciaCentro"] != DBNull.Value ? dr["EsCompetenciaCentro"].ToString() : "0"),
                        SePresentaronAmbos = bool.Parse(dr["SePresentaronAmbos"] != null && dr["SePresentaronAmbos"] != DBNull.Value ? dr["SePresentaronAmbos"].ToString() : "false"),
                        SolicitanteEntregaCitatorio = bool.Parse(dr["SolicitanteEntregaCitatorio"] != null && dr["SolicitanteEntregaCitatorio"] != DBNull.Value ? dr["SolicitanteEntregaCitatorio"].ToString() : "false"),
                        EsCasoExcepcion = bool.Parse(dr["EsCasoExcepcion"] != null && dr["EsCasoExcepcion"] != DBNull.Value ? dr["EsCasoExcepcion"].ToString() : "false"),
                        MotivoNoCompetencia = Convert.ToString(dr["MotivoNoCompetencia"] != null && dr["MotivoNoCompetencia"] != DBNull.Value ? dr["MotivoNoCompetencia"].ToString() : ""),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : ""),
                        FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : ""),
                        FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                        Activo = Convert.ToInt16(dr["Activo"])
                    };

                    S.TipoConflicto = new TipoConflicto();
                    S.TipoConflicto.TipoConflictoID = Convert.ToInt16(dr["TipoConflictoID"] != null && dr["TipoConflictoID"] != DBNull.Value ? dr["TipoConflictoID"].ToString() : "0");

                    S.Excepcion = new Excepcion();
                    S.Excepcion.ExcepcionID = Convert.ToInt16(dr["ExcepcionID"] != null && dr["ExcepcionID"] != DBNull.Value ? dr["ExcepcionID"].ToString() : "0");

                    S.EstatusSolicitud = new EstatusSolicitud();
                    S.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"].ToString() : "0");
                    S.EstatusSolicitud.Nombre = Convert.ToString(dr["EstatusSolicitud"] != null && dr["EstatusSolicitud"] != DBNull.Value ? dr["EstatusSolicitud"].ToString() : "");

                    S.SedeOrigen = new Sede();
                    S.SedeOrigen.SedeID = Convert.ToInt16(dr["SedeOrigenID"] != null && dr["SedeOrigenID"] != DBNull.Value ? dr["SedeOrigenID"].ToString() : "0");

                    S.SedeCompetencia = new Sede();
                    S.SedeCompetencia.SedeID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"].ToString() : "0");
                    S.SedeCompetencia.Nombre = dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"].ToString() : "";


                    ListS.Add(S);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListS;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                try
                {
                    var l = new List<string>();

                    l.Add("----Error detectado -------");
                    l.Add(ex.Message);
                    l.Add(ex.StackTrace);
                    System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                }
                catch { }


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

        public Solicitud[] GetCatValue()
        {
            CCL.ResourceAccess.Procedures.uspSolicitud spS = new ResourceAccess.Procedures.uspSolicitud();
            int tipo = (Int16)DBAction.SELECT;

            try
            {
                #region Consultar el listado de Solicitudes


                spS.UseTransaction = false;

                spS.Prepare(tipo, null);  // listar Solicitud

                System.Data.DataSet ds = spS.ToDataSet();
                spS.CloseConnection();
                Solicitud[] ListSol = new Solicitud[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {

                    Solicitud s = new Solicitud()
                    {
                        SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        FolioSolicitud = Convert.ToString(dr["FolioSolicitud"] != null && dr["FolioSolicitud"] != DBNull.Value ? dr["FolioSolicitud"].ToString() : ""),
                        NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"].ToString() : ""),
                        FechaHoraSolicitud = dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaHoraSolicitud"].ToString()) : DateTime.MinValue,
                        FechaConflicto = dr["FechaConflicto"] != null && dr["FechaConflicto"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaConflicto"].ToString()) : DateTime.MinValue,
                        ModoConflicto = Convert.ToString(dr["ModoConflicto"] != null && dr["ModoConflicto"] != DBNull.Value ? dr["ModoConflicto"].ToString() : ""),
                        LugarConflicto = Convert.ToString(dr["LugarConflicto"] != null && dr["LugarConflicto"] != DBNull.Value ? dr["LugarConflicto"].ToString() : ""),
                        ActividadID = Convert.ToInt16(dr["ActividadID"] != null && dr["ActividadID"] != DBNull.Value ? dr["ActividadID"].ToString() : ""),
                        Ocupacion = Convert.ToString(dr["Ocupacion"] != null && dr["Ocupacion"] != DBNull.Value ? dr["Ocupacion"].ToString() : ""),
                        EsCompetenciaCentro = Convert.ToInt16(dr["EsCompetenciaCentro"] != null && dr["EsCompetenciaCentro"] != DBNull.Value ? dr["EsCompetenciaCentro"].ToString() : "0"),
                        SePresentaronAmbos = bool.Parse(dr["SePresentaronAmbos"] != null && dr["SePresentaronAmbos"] != DBNull.Value ? dr["SePresentaronAmbos"].ToString() : "false"),
                        SolicitanteEntregaCitatorio = bool.Parse(dr["SolicitanteEntregaCitatorio"] != null && dr["SolicitanteEntregaCitatorio"] != DBNull.Value ? dr["SolicitanteEntregaCitatorio"].ToString() : "false"),
                        EsCasoExcepcion = bool.Parse(dr["EsCasoExcepcion"] != null && dr["EsCasoExcepcion"] != DBNull.Value ? dr["EsCasoExcepcion"].ToString() : "false"),
                        MotivoNoCompetencia = Convert.ToString(dr["MotivoNoCompetencia"] != null && dr["MotivoNoCompetencia"] != DBNull.Value ? dr["MotivoNoCompetencia"].ToString() : ""),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : ""),
                        FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : ""),
                        FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                        Activo = Convert.ToInt16(dr["Activo"])
                    };

                    s.TipoConflicto = new TipoConflicto();
                    s.TipoConflicto.TipoConflictoID = Convert.ToInt16(dr["TipoConflictoID"] != null && dr["TipoConflictoID"] != DBNull.Value ? dr["TipoConflictoID"].ToString() : "0");

                    s.Excepcion = new Excepcion();
                    s.Excepcion.ExcepcionID = Convert.ToInt16(dr["ExcepcionID"] != null && dr["ExcepcionID"] != DBNull.Value ? dr["ExcepcionID"].ToString() : "0");

                    s.EstatusSolicitud = new EstatusSolicitud();
                    s.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"].ToString() : "0");
                    s.EstatusSolicitud.Nombre = Convert.ToString(dr["EstatusSolicitud"] != null && dr["EstatusSolicitud"] != DBNull.Value ? dr["EstatusSolicitud"].ToString() : "");

                    s.SedeOrigen = new Sede();
                    s.SedeOrigen.SedeID = Convert.ToInt16(dr["SedeOrigenID"] != null && dr["SedeOrigenID"] != DBNull.Value ? dr["SedeOrigenID"].ToString() : "0");

                    s.SedeCompetencia = new Sede();
                    s.SedeCompetencia.SedeID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"].ToString() : "0");

                    ListSol[i] = s;
                    i += 1;

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListSol;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                try
                {
                    var l = new List<string>();

                    l.Add("----Error detectado -------");
                    l.Add(ex.Message);
                    l.Add(ex.StackTrace);
                    System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                }
                catch { }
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


        public List<Solicitud> GetCatalogBySede(string SedeID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            List<Solicitud> ListS = null;


            CCL.ResourceAccess.Procedures.uspSolicitud spS = new ResourceAccess.Procedures.uspSolicitud();
            try
            {
                #region Consultar la Solicitud por Sede


                spS.UseTransaction = false;

                spS.Prepare(tipo, null, null, SedeID);  // CONSULTAR solicitud

                System.Data.DataSet ds = spS.ToDataSet();  //cambiar a async
                spS.CloseConnection();
                ListS = new List<Solicitud>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Solicitud S = new Solicitud()
                    {

                        SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        FolioSolicitud = Convert.ToString(dr["FolioSolicitud"] != null && dr["FolioSolicitud"] != DBNull.Value ? dr["FolioSolicitud"].ToString() : ""),
                        NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"].ToString() : ""),
                        FechaHoraSolicitud = dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaHoraSolicitud"].ToString()) : DateTime.MinValue,
                        FechaConflicto = dr["FechaConflicto"] != null && dr["FechaConflicto"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaConflicto"].ToString()) : DateTime.MinValue,
                        ModoConflicto = Convert.ToString(dr["ModoConflicto"] != null && dr["ModoConflicto"] != DBNull.Value ? dr["ModoConflicto"].ToString() : ""),
                        LugarConflicto = Convert.ToString(dr["LugarConflicto"] != null && dr["LugarConflicto"] != DBNull.Value ? dr["LugarConflicto"].ToString() : ""),
                        ActividadID = Convert.ToInt16(dr["ActividadID"] != null && dr["ActividadID"] != DBNull.Value ? dr["ActividadID"].ToString() : "0"),
                        Ocupacion = Convert.ToString(dr["Ocupacion"] != null && dr["Ocupacion"] != DBNull.Value ? dr["Ocupacion"].ToString() : ""),
                        EsCompetenciaCentro = Convert.ToInt16(dr["EsCompetenciaCentro"] != null && dr["EsCompetenciaCentro"] != DBNull.Value ? dr["EsCompetenciaCentro"].ToString() : "0"),
                        SePresentaronAmbos = bool.Parse(dr["SePresentaronAmbos"] != null && dr["SePresentaronAmbos"] != DBNull.Value ? dr["SePresentaronAmbos"].ToString() : "false"),
                        SolicitanteEntregaCitatorio = bool.Parse(dr["SolicitanteEntregaCitatorio"] != null && dr["SolicitanteEntregaCitatorio"] != DBNull.Value ? dr["SolicitanteEntregaCitatorio"].ToString() : "false"),
                        EsCasoExcepcion = bool.Parse(dr["EsCasoExcepcion"] != null && dr["EsCasoExcepcion"] != DBNull.Value ? dr["EsCasoExcepcion"].ToString() : "false"),
                        MotivoNoCompetencia = Convert.ToString(dr["MotivoNoCompetencia"] != null && dr["MotivoNoCompetencia"] != DBNull.Value ? dr["MotivoNoCompetencia"].ToString() : ""),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : ""),
                        FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : ""),
                        FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                        Activo = Convert.ToInt16(dr["Activo"])
                    };

                    S.EstaActivo = bool.Parse(dr["Activo"] != null && dr["Activo"] != DBNull.Value && dr["Activo"].ToString() == "1" ? "true" : "false");

                    S.TipoConflicto = new TipoConflicto();
                    S.TipoConflicto.TipoConflictoID = Convert.ToInt16(dr["TipoConflictoID"] != null && dr["TipoConflictoID"] != DBNull.Value ? dr["TipoConflictoID"].ToString() : "0");
                    S.TipoConflicto.Nombre = Convert.ToString(dr["TipoConflicto"] != null && dr["TipoConflicto"] != DBNull.Value ? dr["TipoConflicto"].ToString() : "");

                    S.Excepcion = new Excepcion();
                    S.Excepcion.ExcepcionID = Convert.ToInt16(dr["ExcepcionID"] != null && dr["ExcepcionID"] != DBNull.Value ? dr["ExcepcionID"].ToString() : "0");
                    S.Excepcion.Nombre = Convert.ToString(dr["Excepcion"] != null && dr["Excepcion"] != DBNull.Value ? dr["Excepcion"].ToString() : "");


                    S.EstatusSolicitud = new EstatusSolicitud();
                    S.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"].ToString() : "0");
                    S.EstatusSolicitud.Nombre = Convert.ToString(dr["EstatusSolicitud"] != null && dr["EstatusSolicitud"] != DBNull.Value ? dr["EstatusSolicitud"].ToString() : "");

                    S.SedeOrigen = new Sede();
                    S.SedeOrigen.SedeID = Convert.ToInt16(dr["SedeOrigenID"] != null && dr["SedeOrigenID"] != DBNull.Value ? dr["SedeOrigenID"].ToString() : "0");

                    S.SedeCompetencia = new Sede();
                    S.SedeCompetencia.SedeID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"].ToString() : "0");
                    S.SedeCompetencia.Nombre = dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"].ToString() : "";

                    try
                    {
                        S.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                        S.DiasTramiteAlDia = Convert.ToString(dr["DiasTramiteAlDia"] != null && dr["DiasTramiteAlDia"] != DBNull.Value ? dr["DiasTramiteAlDia"].ToString() : "0");

                    }
                    catch { }

                    S.Solicitantes = new List<Solicitante>();
                    Solicitante Soli = new Solicitante();

                    Soli.SolicitanteID = Guid.Parse(dr["SolicitanteID"] != null && dr["SolicitanteID"] != DBNull.Value ? dr["SolicitanteID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    Soli.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");

                    Soli.Domicilio = new Domicilio();
                    Soli.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    Soli.Domicilio.CP = Convert.ToString(dr["CPSolicitante"] != null && dr["CPSolicitante"] != DBNull.Value ? dr["CPSolicitante"].ToString() : "");

                    Soli.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "");
                    Soli.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    Soli.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"].ToString() : "");
                    Soli.Domicilio.TipoVialidad = new TipoVialidad();
                    Soli.Domicilio.TipoVialidad.TipoVialidadID = Convert.ToInt32(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value && dr["TipoVialidadID"].ToString() != "" ? dr["TipoVialidadID"].ToString() : "0");
                    Soli.Domicilio.CPVal = new CP();
                    Soli.Domicilio.CPVal.Asenta = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");

                    Soli.Persona = new Persona();
                    Soli.Persona.PersonaID = dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? Guid.Parse(dr["PersonaID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000");
                    Soli.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                    Soli.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    Soli.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    Soli.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    Soli.Persona.Correo = Convert.ToString(dr["CorreoPersona"] != null && dr["CorreoPersona"] != DBNull.Value ? dr["CorreoPersona"].ToString() : "");

                    Soli.Persona.Domicilio = new Domicilio();
                    Soli.Persona.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioIDPersona"] != null && dr["DomicilioIDPersona"] != DBNull.Value ? dr["DomicilioIDPersona"].ToString() : "0");
                    Soli.Persona.Domicilio.CP = Convert.ToString(dr["CPPersona"] != null && dr["CPPersona"] != DBNull.Value ? dr["CPPersona"].ToString() : "");
                    Soli.Persona.Domicilio.Colonia = Convert.ToString(dr["ColoniaPersona"] != null && dr["ColoniaPersona"] != DBNull.Value ? dr["ColoniaPersona"].ToString() : "");
                    Soli.Persona.Domicilio.CPVal = new CP();
                    Soli.Persona.Domicilio.CPVal.CodPos = Convert.ToString(dr["CPPersona"] != null && dr["CPPersona"] != DBNull.Value ? dr["CPPersona"].ToString() : "");
                    Soli.Persona.Domicilio.CPVal.Asenta = Convert.ToString(dr["ColoniaPersona"] != null && dr["ColoniaPersona"] != DBNull.Value ? dr["ColoniaPersona"].ToString() : "");
                    Soli.Persona.Domicilio.TipoVialidad = new TipoVialidad();
                    Soli.Persona.Domicilio.TipoVialidad.TipoVialidadID = Convert.ToInt32(dr["TipoVialidadIDPersona"] != null && dr["TipoVialidadIDPersona"] != DBNull.Value ? dr["TipoVialidadIDPersona"].ToString() : "0");
                    Soli.Persona.Domicilio.TipoVialidad.Nombre = Convert.ToString(dr["TipoVialidadPersona"] != null && dr["TipoVialidadPersona"] != DBNull.Value ? dr["TipoVialidadPersona"].ToString() : "0");

                    Soli.Empresa = new Empresa();
                    Soli.Empresa.EmpresaID = dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? Guid.Parse(dr["EmpresaID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000");
                    Soli.Empresa.NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"].ToString() : "");
                    Soli.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");
                    Soli.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                    Soli.Empresa.Domicilio = new Domicilio();
                    Soli.Empresa.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioIDEmpresa"] != null && dr["DomicilioIDEmpresa"] != DBNull.Value ? dr["DomicilioIDEmpresa"].ToString() : "0");

                    Soli.Empresa.Domicilio.CP = Convert.ToString(dr["CPEmpresa"] != null && dr["CPEmpresa"] != DBNull.Value ? dr["CPEmpresa"].ToString() : "");
                    Soli.Empresa.Domicilio.CPVal = new CP();
                    Soli.Empresa.Domicilio.CPVal.CodPos = Convert.ToString(dr["CPEmpresa"] != null && dr["CPEmpresa"] != DBNull.Value ? dr["CPEmpresa"].ToString() : "");
                    Soli.Empresa.Domicilio.CPVal.Asenta = Convert.ToString(dr["ColoniaEmpresa"] != null && dr["ColoniaEmpresa"] != DBNull.Value ? dr["ColoniaEmpresa"].ToString() : "");
                    Soli.Empresa.Domicilio.TipoVialidad = new TipoVialidad();
                    Soli.Empresa.Domicilio.TipoVialidad.TipoVialidadID = Convert.ToInt32(dr["TipoVialidadIDEmpresa"] != null && dr["TipoVialidadIDEmpresa"] != DBNull.Value ? dr["TipoVialidadIDEmpresa"].ToString() : "0");
                    Soli.Empresa.Domicilio.TipoVialidad.Nombre = Convert.ToString(dr["TipoVialidadEmpresa"] != null && dr["TipoVialidadEmpresa"] != DBNull.Value ? dr["TipoVialidadEmpresa"].ToString() : "");


                    S.Solicitantes.Add(Soli);

                    //Obtener Contrapartes
                    S.Contrapartes = new List<Contraparte>();
                    //Obtener el listado de contrapartes después de obtener la solicitud

                    ListS.Add(S);
                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                try
                {
                    var l = new List<string>();

                    l.Add("----Error detectado GetSolictudesPorSede-------");
                    l.Add("Fecha: " + DateTime.Now.ToString());
                    l.Add(ex.Message);
                    l.Add(ex.StackTrace);
                    System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                }
                catch { }

                string msg = ex.Message;
                //return null;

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



            return ListS;


        }


         public List<Solicitud> GetConvenioNoPagadoHoy()
        {
            int tipo = (Int16)DBAction.BUSCAR_SEXTA;
            CCL.ResourceAccess.Procedures.uspSolicitud spS = new ResourceAccess.Procedures.uspSolicitud();

            try
            {
                #region Consultar el listado de Solicitud

                spS.UseTransaction = false;

                spS.Prepare(tipo, null);  // listar usuarios

                System.Data.DataSet ds = spS.ToDataSet();

                List<Solicitud> ListS = new List<Solicitud>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Solicitud S = new Solicitud()
                    {
                        NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"].ToString() : ""),
                        Ocupacion = Convert.ToString(dr["Correo"] != null && dr["Correo"] != DBNull.Value ? dr["Correo"].ToString() : ""),
                        BreveNarracion = Convert.ToString(dr["Patron"] != null && dr["Patron"] != DBNull.Value ? dr["Patron"].ToString() : ""),
                        FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                        Pagado = Convert.ToBoolean(dr["Pagado"]),
                      
                };
                    S.SedeCompetencia = new Sede();
                    S.SedeCompetencia.SedeID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"].ToString() : "0");


                    ListS.Add(S);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListS;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                try
                {
                    var l = new List<string>();

                    l.Add("----Error detectado -------");
                    l.Add(ex.Message);
                    l.Add(ex.StackTrace);
                    System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                }
                catch { }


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
        public Solicitud GetSolicitudByID(string SolicitudID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspSolicitud spS = new ResourceAccess.Procedures.uspSolicitud();

            try
            {
                #region Consultar la Solicitud


                spS.UseTransaction = false;

                spS.Prepare(tipo, Guid.Parse(SolicitudID));  // CONSULTAR solicitud

                System.Data.DataSet ds = spS.ToDataSet();
                spS.CloseConnection();

                Solicitud S = new Solicitud();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    S = new Solicitud()
                    {
                        SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        FolioSolicitud = Convert.ToString(dr["FolioSolicitud"] != null && dr["FolioSolicitud"] != DBNull.Value ? dr["FolioSolicitud"].ToString() : ""),
                        NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"].ToString() : ""),
                        FechaHoraSolicitud = dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaHoraSolicitud"].ToString()) : DateTime.MinValue,
                        FechaConflicto = dr["FechaConflicto"] != null && dr["FechaConflicto"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaConflicto"].ToString()) : DateTime.MinValue,
                        ModoConflicto = Convert.ToString(dr["ModoConflicto"] != null && dr["ModoConflicto"] != DBNull.Value ? dr["ModoConflicto"].ToString() : ""),
                        LugarConflicto = Convert.ToString(dr["LugarConflicto"] != null && dr["LugarConflicto"] != DBNull.Value ? dr["LugarConflicto"].ToString() : ""),
                        Ocupacion = Convert.ToString(dr["Ocupacion"] != null && dr["Ocupacion"] != DBNull.Value ? dr["Ocupacion"].ToString() : ""),
                        EsCompetenciaCentro = Convert.ToInt16(dr["EsCompetenciaCentro"] != null && dr["EsCompetenciaCentro"] != DBNull.Value ? dr["EsCompetenciaCentro"].ToString() : "0"),
                        SePresentaronAmbos = bool.Parse(dr["SePresentaronAmbos"] != null && dr["SePresentaronAmbos"] != DBNull.Value ? dr["SePresentaronAmbos"].ToString() : "false"),
                        SolicitanteEntregaCitatorio = bool.Parse(dr["SolicitanteEntregaCitatorio"] != null && dr["SolicitanteEntregaCitatorio"] != DBNull.Value ? dr["SolicitanteEntregaCitatorio"].ToString() : "false"),
                        EsCasoExcepcion = bool.Parse(dr["EsCasoExcepcion"] != null && dr["EsCasoExcepcion"] != DBNull.Value ? dr["EsCasoExcepcion"].ToString() : "false"),
                        MotivoNoCompetencia = Convert.ToString(dr["MotivoNoCompetencia"] != null && dr["MotivoNoCompetencia"] != DBNull.Value ? dr["MotivoNoCompetencia"].ToString() : ""),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : ""),
                        FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : ""),
                        FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                        Activo = Convert.ToInt16(dr["Activo"])
                    };

                    try 
                    {
                        S.NumeroIncompetencia = Convert.ToString(dr["NumeroIncompetencia"] != null && dr["NumeroIncompetencia"] != DBNull.Value ? dr["NumeroIncompetencia"].ToString() : "");
                        S.Usuario = new Usuario();
                        S.Usuario.Nombre = Convert.ToString(dr["NombreUsuarioCaptura"] != null && dr["NombreUsuarioCaptura"] != DBNull.Value ? dr["NombreUsuarioCaptura"].ToString() : "");
                        S.Usuario.PrimerApellido = Convert.ToString(dr["PrimerApellidoCaptura"] != null && dr["PrimerApellidoCaptura"] != DBNull.Value ? dr["PrimerApellidoCaptura"].ToString() : "");
                        S.Usuario.SegundoApellido = Convert.ToString(dr["SegundoApellidoCaptura"] != null && dr["SegundoApellidoCaptura"] != DBNull.Value ? dr["SegundoApellidoCaptura"].ToString() : "");
                        S.Usuario.Iniciales = Convert.ToString(dr["InicialesUsuario"] != null && dr["InicialesUsuario"] != DBNull.Value ? dr["InicialesUsuario"].ToString() : "");
                    } catch (Exception ex) { }

                    S.TipoConflicto = new TipoConflicto();
                    S.TipoConflicto.TipoConflictoID = Convert.ToInt16(dr["TipoConflictoID"] != null && dr["TipoConflictoID"] != DBNull.Value ? dr["TipoConflictoID"].ToString() : "0");
                    S.TipoConflicto.Nombre = Convert.ToString(dr["TipoConflicto"] != null && dr["TipoConflicto"] != DBNull.Value ? dr["TipoConflicto"].ToString() : "");

                    S.Excepcion = new Excepcion();
                    S.Excepcion.ExcepcionID = Convert.ToInt16(dr["ExcepcionID"] != null && dr["ExcepcionID"] != DBNull.Value ? dr["ExcepcionID"].ToString() : "0");
                    S.Excepcion.Nombre = Convert.ToString(dr["Excepcion"] != null && dr["Excepcion"] != DBNull.Value ? dr["Excepcion"].ToString() : "");


                    S.EstatusSolicitud = new EstatusSolicitud();
                    S.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"].ToString() : "0");
                    S.EstatusSolicitud.Nombre = Convert.ToString(dr["EstatusSolicitud"] != null && dr["EstatusSolicitud"] != DBNull.Value ? dr["EstatusSolicitud"].ToString() : "");

                    S.SedeOrigen = new Sede();
                    S.SedeOrigen.SedeID = Convert.ToInt16(dr["SedeOrigenID"] != null && dr["SedeOrigenID"] != DBNull.Value ? dr["SedeOrigenID"].ToString() : "0");

                    S.SedeCompetencia = new Sede();
                    S.SedeCompetencia.SedeID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"].ToString() : "0");
                    S.SedeCompetencia.Nombre = dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"].ToString() : "";

                    S.Solicitantes = new List<Solicitante>();
                    Solicitante Soli = new Solicitante();


                    Soli.SolicitanteID = Guid.Parse(dr["SolicitanteID"] != null && dr["SolicitanteID"] != DBNull.Value ? dr["SolicitanteID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    Soli.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");

                    S.Solicitante = Soli.TipoPersonaID == 1 ?
                                    (Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value && !string.IsNullOrEmpty(Convert.ToString(dr["PrimerApellido"])) ? dr["Nombre"].ToString() + " " + Convert.ToString(dr["PrimerApellido"]) +
                                                                                                                                                                            (!string.IsNullOrEmpty(Convert.ToString(dr["SegundoApellido"])) ? " " + Convert.ToString(dr["SegundoApellido"]) : "") : "")) :
                                    Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");

                    Soli.Domicilio = new Domicilio();
                    Soli.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    Soli.Domicilio.CP = Convert.ToString(dr["CPSolicitante"] != null && dr["CPSolicitante"] != DBNull.Value ? dr["CPSolicitante"].ToString() : "");

                    Soli.Persona = new Persona();
                    Soli.Persona.PersonaID = dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? Guid.Parse(dr["PersonaID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000");
                    Soli.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                    Soli.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    Soli.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    Soli.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    Soli.Persona.Correo = Convert.ToString(dr["CorreoPersona"] != null && dr["CorreoPersona"] != DBNull.Value ? dr["CorreoPersona"].ToString() : "");
                    Soli.Persona.Domicilio = new Domicilio();
                    Soli.Persona.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioIDPersona"] != null && dr["DomicilioIDPersona"] != DBNull.Value ? dr["DomicilioIDPersona"].ToString() : "0");
                    Soli.Persona.Domicilio.CP = Convert.ToString(dr["CPPersona"] != null && dr["CPPersona"] != DBNull.Value ? dr["CPPersona"].ToString() : "");
                    Soli.Persona.Domicilio.CPVal = new CP();
                    Soli.Persona.Domicilio.CPVal.CodPos = Convert.ToString(dr["CPPersona"] != null && dr["CPPersona"] != DBNull.Value ? dr["CPPersona"].ToString() : "");
                    Soli.Persona.Domicilio.CPVal.Asenta = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    Soli.Persona.Domicilio.TipoVialidad = new TipoVialidad();
                    Soli.Persona.Domicilio.TipoVialidad.TipoVialidadID = Convert.ToInt32(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "0");

                    Soli.Persona.Buzon = new Buzon();

                    try
                    {
                        if (Soli.TipoPersonaID == (Int16)DBTipoPersona.FISICA)
                        {
                            Soli.Persona.Buzon.Usuario = Convert.ToString(dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"].ToString() : "");
                            Soli.Persona.Buzon.Contrasena = Convert.ToString(dr["Contrasena"] != null && dr["Contrasena"] != DBNull.Value ? dr["Contrasena"].ToString() : "");
                        }
                    }
                    catch (Exception ex) { }


                    Soli.Empresa = new Empresa();
                    Soli.Empresa.EmpresaID = dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? Guid.Parse(dr["EmpresaID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000");
                    Soli.Empresa.NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"].ToString() : "");
                    Soli.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");
                    Soli.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                    Soli.Empresa.Domicilio = new Domicilio();
                    Soli.Empresa.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioIDEmpresa"] != null && dr["DomicilioIDEmpresa"] != DBNull.Value ? dr["DomicilioIDEmpresa"].ToString() : "0");
                    Soli.Empresa.Domicilio.CP = Convert.ToString(dr["CPEmpresa"] != null && dr["CPEmpresa"] != DBNull.Value ? dr["CPEmpresa"].ToString() : "");
                    Soli.Empresa.Domicilio.CPVal = new CP();
                    Soli.Empresa.Domicilio.CPVal.CodPos = Convert.ToString(dr["CPEmpresa"] != null && dr["CPEmpresa"] != DBNull.Value ? dr["CPEmpresa"].ToString() : "");
                    Soli.Empresa.Domicilio.CPVal.Asenta = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    Soli.Empresa.Domicilio.TipoVialidad = new TipoVialidad();
                    Soli.Empresa.Domicilio.TipoVialidad.TipoVialidadID = Convert.ToInt32(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "0");

                    Soli.Empresa.Buzon = new Buzon();

                    try
                    {
                        if (Soli.TipoPersonaID == (Int16)DBTipoPersona.MORAL)
                        {
                            Soli.Empresa.Buzon.Usuario = Convert.ToString(dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"].ToString() : "");
                            Soli.Persona.Buzon.Contrasena = Convert.ToString(dr["Contrasena"] != null && dr["Contrasena"] != DBNull.Value ? dr["Contrasena"].ToString() : "");
                        }
                    }
                    catch (Exception ex)
                    {

                    }


                    S.Solicitantes.Add(Soli);

                    //Obtener Contrapartes
                    S.Contrapartes = new List<Contraparte>();
                    //Obtener el listado de contrapartes después de obtener la solicitud

                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return S;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                try
                {
                    var l = new List<string>();

                    l.Add("----Error detectado -------");
                    l.Add(ex.Message);
                    l.Add(ex.StackTrace);
                    System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                }
                catch { }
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

        public Solicitud GetSolicitudByIDNumExp(string SolicitudID, string NumeroExp)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspSolicitud spS = new ResourceAccess.Procedures.uspSolicitud();

            try
            {
                #region Consultar la Solicitud


                spS.UseTransaction = false;

                spS.Prepare(tipo, Guid.Parse(SolicitudID), NumeroExp.Replace('_', '/'), null, null, null, null);  // CONSULTAR solicitud

                System.Data.DataSet ds = spS.ToDataSet();
                spS.CloseConnection();

                Solicitud S = new Solicitud();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    S = new Solicitud()
                    {
                        SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        FolioSolicitud = Convert.ToString(dr["FolioSolicitud"] != null && dr["FolioSolicitud"] != DBNull.Value ? dr["FolioSolicitud"].ToString() : ""),
                        NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"].ToString() : ""),
                        FechaHoraSolicitud = dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaHoraSolicitud"].ToString()) : DateTime.MinValue,
                        FechaConflicto = dr["FechaConflicto"] != null && dr["FechaConflicto"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaConflicto"].ToString()) : DateTime.MinValue,
                        ModoConflicto = Convert.ToString(dr["ModoConflicto"] != null && dr["ModoConflicto"] != DBNull.Value ? dr["ModoConflicto"].ToString() : ""),
                        LugarConflicto = Convert.ToString(dr["LugarConflicto"] != null && dr["LugarConflicto"] != DBNull.Value ? dr["LugarConflicto"].ToString() : ""),
                        Ocupacion = Convert.ToString(dr["Ocupacion"] != null && dr["Ocupacion"] != DBNull.Value ? dr["Ocupacion"].ToString() : ""),
                        EsCompetenciaCentro = Convert.ToInt16(dr["EsCompetenciaCentro"] != null && dr["EsCompetenciaCentro"] != DBNull.Value ? dr["EsCompetenciaCentro"].ToString() : "0"),
                        SePresentaronAmbos = bool.Parse(dr["SePresentaronAmbos"] != null && dr["SePresentaronAmbos"] != DBNull.Value ? dr["SePresentaronAmbos"].ToString() : "false"),
                        SolicitanteEntregaCitatorio = bool.Parse(dr["SolicitanteEntregaCitatorio"] != null && dr["SolicitanteEntregaCitatorio"] != DBNull.Value ? dr["SolicitanteEntregaCitatorio"].ToString() : "false"),
                        EsCasoExcepcion = bool.Parse(dr["EsCasoExcepcion"] != null && dr["EsCasoExcepcion"] != DBNull.Value ? dr["EsCasoExcepcion"].ToString() : "false"),
                        MotivoNoCompetencia = Convert.ToString(dr["MotivoNoCompetencia"] != null && dr["MotivoNoCompetencia"] != DBNull.Value ? dr["MotivoNoCompetencia"].ToString() : ""),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : ""),
                        FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : ""),
                        FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                        Activo = Convert.ToInt16(dr["Activo"])
                    };

                    S.TipoConflicto = new TipoConflicto();
                    S.TipoConflicto.TipoConflictoID = Convert.ToInt16(dr["TipoConflictoID"] != null && dr["TipoConflictoID"] != DBNull.Value ? dr["TipoConflictoID"].ToString() : "0");
                    S.TipoConflicto.Nombre = Convert.ToString(dr["TipoConflicto"] != null && dr["TipoConflicto"] != DBNull.Value ? dr["TipoConflicto"].ToString() : "");

                    S.Excepcion = new Excepcion();
                    S.Excepcion.ExcepcionID = Convert.ToInt16(dr["ExcepcionID"] != null && dr["ExcepcionID"] != DBNull.Value ? dr["ExcepcionID"].ToString() : "0");
                    S.Excepcion.Nombre = Convert.ToString(dr["Excepcion"] != null && dr["Excepcion"] != DBNull.Value ? dr["Excepcion"].ToString() : "");


                    S.EstatusSolicitud = new EstatusSolicitud();
                    S.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"].ToString() : "0");
                    S.EstatusSolicitud.Nombre = Convert.ToString(dr["EstatusSolicitud"] != null && dr["EstatusSolicitud"] != DBNull.Value ? dr["EstatusSolicitud"].ToString() : "");

                    S.SedeOrigen = new Sede();
                    S.SedeOrigen.SedeID = Convert.ToInt16(dr["SedeOrigenID"] != null && dr["SedeOrigenID"] != DBNull.Value ? dr["SedeOrigenID"].ToString() : "0");

                    S.SedeCompetencia = new Sede();
                    S.SedeCompetencia.SedeID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"].ToString() : "0");
                    S.SedeCompetencia.Nombre = dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"].ToString() : "";

                    S.Solicitantes = new List<Solicitante>();
                    Solicitante Soli = new Solicitante();

                    Soli.SolicitanteID = Guid.Parse(dr["SolicitanteID"] != null && dr["SolicitanteID"] != DBNull.Value ? dr["SolicitanteID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    Soli.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");

                    Soli.Domicilio = new Domicilio();
                    Soli.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    Soli.Domicilio.CP = Convert.ToString(dr["CPSolicitante"] != null && dr["CPSolicitante"] != DBNull.Value ? dr["CPSolicitante"].ToString() : "");

                    Soli.Persona = new Persona();
                    Soli.Persona.PersonaID = dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? Guid.Parse(dr["PersonaID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000");
                    Soli.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                    Soli.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    Soli.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    Soli.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    Soli.Persona.Correo = Convert.ToString(dr["CorreoPersona"] != null && dr["CorreoPersona"] != DBNull.Value ? dr["CorreoPersona"].ToString() : "");
                    Soli.Persona.Domicilio = new Domicilio();
                    Soli.Persona.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioIDPersona"] != null && dr["DomicilioIDPersona"] != DBNull.Value ? dr["DomicilioIDPersona"].ToString() : "0");
                    Soli.Persona.Domicilio.CP = Convert.ToString(dr["CPPersona"] != null && dr["CPPersona"] != DBNull.Value ? dr["CPPersona"].ToString() : "");
                    Soli.Persona.Domicilio.CPVal = new CP();
                    Soli.Persona.Domicilio.CPVal.CodPos = Convert.ToString(dr["CPPersona"] != null && dr["CPPersona"] != DBNull.Value ? dr["CPPersona"].ToString() : "");
                    Soli.Persona.Domicilio.CPVal.Asenta = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    Soli.Persona.Domicilio.TipoVialidad = new TipoVialidad();
                    Soli.Persona.Domicilio.TipoVialidad.TipoVialidadID = Convert.ToInt32(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "0");

                    Soli.Persona.Buzon = new Buzon();

                    try
                    {
                        if (Soli.TipoPersonaID == (Int16)DBTipoPersona.FISICA)
                        {
                            Soli.Persona.Buzon.Usuario = Convert.ToString(dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"].ToString() : "");
                            Soli.Persona.Buzon.Contrasena = Convert.ToString(dr["Contrasena"] != null && dr["Contrasena"] != DBNull.Value ? dr["Contrasena"].ToString() : "");
                        }
                    }
                    catch (Exception ex) { }


                    Soli.Empresa = new Empresa();
                    Soli.Empresa.EmpresaID = dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? Guid.Parse(dr["EmpresaID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000");
                    Soli.Empresa.NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"].ToString() : "");
                    Soli.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");
                    Soli.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                    Soli.Empresa.Domicilio = new Domicilio();
                    Soli.Empresa.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioIDEmpresa"] != null && dr["DomicilioIDEmpresa"] != DBNull.Value ? dr["DomicilioIDEmpresa"].ToString() : "0");
                    Soli.Empresa.Domicilio.CP = Convert.ToString(dr["CPEmpresa"] != null && dr["CPEmpresa"] != DBNull.Value ? dr["CPEmpresa"].ToString() : "");
                    Soli.Empresa.Domicilio.CPVal = new CP();
                    Soli.Empresa.Domicilio.CPVal.CodPos = Convert.ToString(dr["CPEmpresa"] != null && dr["CPEmpresa"] != DBNull.Value ? dr["CPEmpresa"].ToString() : "");
                    Soli.Empresa.Domicilio.CPVal.Asenta = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    Soli.Empresa.Domicilio.TipoVialidad = new TipoVialidad();
                    Soli.Empresa.Domicilio.TipoVialidad.TipoVialidadID = Convert.ToInt32(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "0");

                    Soli.Empresa.Buzon = new Buzon();

                    try
                    {
                        if (Soli.TipoPersonaID == (Int16)DBTipoPersona.MORAL)
                        {
                            Soli.Empresa.Buzon.Usuario = Convert.ToString(dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"].ToString() : "");
                            Soli.Persona.Buzon.Contrasena = Convert.ToString(dr["Contrasena"] != null && dr["Contrasena"] != DBNull.Value ? dr["Contrasena"].ToString() : "");
                        }
                    }
                    catch (Exception ex)
                    {

                    }


                    S.Solicitantes.Add(Soli);

                    //Obtener Contrapartes
                    S.Contrapartes = new List<Contraparte>();
                    //Obtener el listado de contrapartes después de obtener la solicitud

                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return S;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                try
                {
                    var l = new List<string>();

                    l.Add("----Error detectado GetSolicitudByIDNumExp -------");
                    l.Add(ex.Message);
                    l.Add(ex.StackTrace);
                    System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                }
                catch { }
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


        /// <summary>
        /// get solicitud por la clave de solicitud y sedeid
        /// </summary>
        /// <param name="Clave"></param>
        /// <param name="SedeID"></param>
        /// <returns></returns>
        public List<Solicitud> GetSolicitudBySolicitanteSede(string Clave, string SedeID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspSolicitud spS = new ResourceAccess.Procedures.uspSolicitud();

            try
            {
                #region Consultar la Solicitud


                spS.UseTransaction = false;

                spS.Prepare(tipo, Clave, Int16.Parse(SedeID), null, null, 1);  // CONSULTAR solicitudes

                System.Data.DataSet ds = spS.ToDataSet();
                spS.CloseConnection();

                List<Solicitud> ListS = new List<Solicitud>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Solicitud S = new Solicitud()
                    {
                        SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        FolioSolicitud = Convert.ToString(dr["FolioSolicitud"] != null && dr["FolioSolicitud"] != DBNull.Value ? dr["FolioSolicitud"].ToString() : ""),
                        NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"].ToString() : ""),
                        FechaHoraSolicitud = dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaHoraSolicitud"].ToString()) : DateTime.MinValue,
                        FechaConflicto = dr["FechaConflicto"] != null && dr["FechaConflicto"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaConflicto"].ToString()) : DateTime.MinValue,
                        ModoConflicto = Convert.ToString(dr["ModoConflicto"] != null && dr["ModoConflicto"] != DBNull.Value ? dr["ModoConflicto"].ToString() : ""),
                        LugarConflicto = Convert.ToString(dr["LugarConflicto"] != null && dr["LugarConflicto"] != DBNull.Value ? dr["LugarConflicto"].ToString() : ""),
                        Ocupacion = Convert.ToString(dr["Ocupacion"] != null && dr["Ocupacion"] != DBNull.Value ? dr["Ocupacion"].ToString() : ""),
                        EsCompetenciaCentro = Convert.ToInt16(dr["EsCompetenciaCentro"] != null && dr["EsCompetenciaCentro"] != DBNull.Value ? dr["EsCompetenciaCentro"].ToString() : "0"),
                        SePresentaronAmbos = bool.Parse(dr["SePresentaronAmbos"] != null && dr["SePresentaronAmbos"] != DBNull.Value ? dr["SePresentaronAmbos"].ToString() : "false"),
                        SolicitanteEntregaCitatorio = bool.Parse(dr["SolicitanteEntregaCitatorio"] != null && dr["SolicitanteEntregaCitatorio"] != DBNull.Value ? dr["SolicitanteEntregaCitatorio"].ToString() : "false"),
                        EsCasoExcepcion = bool.Parse(dr["EsCasoExcepcion"] != null && dr["EsCasoExcepcion"] != DBNull.Value ? dr["EsCasoExcepcion"].ToString() : "false"),
                        MotivoNoCompetencia = Convert.ToString(dr["MotivoNoCompetencia"] != null && dr["MotivoNoCompetencia"] != DBNull.Value ? dr["MotivoNoCompetencia"].ToString() : ""),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : ""),
                        FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : ""),
                        FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                        Activo = Convert.ToInt16(dr["Activo"])
                    };

                    S.TipoConflicto = new TipoConflicto();
                    S.TipoConflicto.TipoConflictoID = Convert.ToInt16(dr["TipoConflictoID"] != null && dr["TipoConflictoID"] != DBNull.Value ? dr["TipoConflictoID"].ToString() : "0");
                    S.TipoConflicto.Nombre = Convert.ToString(dr["TipoConflicto"] != null && dr["TipoConflicto"] != DBNull.Value ? dr["TipoConflicto"].ToString() : "");

                    S.Excepcion = new Excepcion();
                    S.Excepcion.ExcepcionID = Convert.ToInt16(dr["ExcepcionID"] != null && dr["ExcepcionID"] != DBNull.Value ? dr["ExcepcionID"].ToString() : "0");
                    S.Excepcion.Nombre = Convert.ToString(dr["Excepcion"] != null && dr["Excepcion"] != DBNull.Value ? dr["Excepcion"].ToString() : "");


                    S.EstatusSolicitud = new EstatusSolicitud();
                    S.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"].ToString() : "0");
                    S.EstatusSolicitud.Nombre = Convert.ToString(dr["EstatusSolicitud"] != null && dr["EstatusSolicitud"] != DBNull.Value ? dr["EstatusSolicitud"].ToString() : "");

                    S.SedeOrigen = new Sede();
                    S.SedeOrigen.SedeID = Convert.ToInt16(dr["SedeOrigenID"] != null && dr["SedeOrigenID"] != DBNull.Value ? dr["SedeOrigenID"].ToString() : "0");

                    S.SedeCompetencia = new Sede();
                    S.SedeCompetencia.SedeID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"].ToString() : "0");
                    S.SedeCompetencia.Nombre = dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"].ToString() : "";

                    S.Solicitantes = new List<Solicitante>();
                    Solicitante Soli = new Solicitante();

                    Soli.SolicitanteID = Guid.Parse(dr["SolicitanteID"] != null && dr["SolicitanteID"] != DBNull.Value ? dr["SolicitanteID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    Soli.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");

                    Soli.Domicilio = new Domicilio();
                    Soli.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    Soli.Domicilio.CP = Convert.ToString(dr["CPSolicitante"] != null && dr["CPSolicitante"] != DBNull.Value ? dr["CPSolicitante"].ToString() : "");

                    Soli.Persona = new Persona();
                    Soli.Persona.PersonaID = dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? Guid.Parse(dr["PersonaID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000");
                    Soli.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                    Soli.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    Soli.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    Soli.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    Soli.Persona.Correo = Convert.ToString(dr["CorreoPersona"] != null && dr["CorreoPersona"] != DBNull.Value ? dr["CorreoPersona"].ToString() : "");
                    Soli.Persona.Domicilio = new Domicilio();
                    Soli.Persona.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioIDPersona"] != null && dr["DomicilioIDPersona"] != DBNull.Value ? dr["DomicilioIDPersona"].ToString() : "0");
                    Soli.Persona.Domicilio.CP = Convert.ToString(dr["CPPersona"] != null && dr["CPPersona"] != DBNull.Value ? dr["CPPersona"].ToString() : "");

                    Soli.Empresa = new Empresa();
                    Soli.Empresa.EmpresaID = dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? Guid.Parse(dr["EmpresaID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000");
                    Soli.Empresa.NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"].ToString() : "");
                    Soli.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");
                    Soli.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                    Soli.Empresa.Domicilio = new Domicilio();
                    Soli.Empresa.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioIDEmpresa"] != null && dr["DomicilioIDEmpresa"] != DBNull.Value ? dr["DomicilioIDEmpresa"].ToString() : "0");
                    Soli.Empresa.Domicilio.CP = Convert.ToString(dr["CPEmpresa"] != null && dr["CPEmpresa"] != DBNull.Value ? dr["CPEmpresa"].ToString() : "");

                    S.Solicitantes.Add(Soli);

                    //Obtener Contrapartes
                    S.Contrapartes = new List<Contraparte>();
                    //Obtener el listado de contrapartes después de obtener la solicitud

                    ListS.Add(S);
                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListS;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                try
                {
                    var l = new List<string>();

                    l.Add("----Error detectado -------");
                    l.Add(ex.Message);
                    l.Add(ex.StackTrace);
                    System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                }
                catch { }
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

        //string Clave, string Nombre, string PrimerApellido, string SegundoApellido, string SedeID
        public List<Solicitud> GetSolicitudBySolicitanteNombreSede(string Clave, string Nombre, string PrimerApellido, string SegundoApellido, string SedeID)
        {
            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            CCL.ResourceAccess.Procedures.uspSolicitud spS = new ResourceAccess.Procedures.uspSolicitud();

            try
            {
                #region Consultar la Solicitud

                spS.UseTransaction = false;

                spS.Prepare(tipo, (Clave == "_" ? null : Clave), Int16.Parse(SedeID), null, null,
                    (Nombre == "_" ? null : Nombre), (PrimerApellido == "_" ? null : PrimerApellido),
                    (SegundoApellido == "_" ? null : SegundoApellido), 1);  // CONSULTAR solicitudes

                System.Data.DataSet ds = spS.ToDataSet();
                spS.CloseConnection();

                List<Solicitud> ListS = new List<Solicitud>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Solicitud S = new Solicitud()
                    {
                        SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        FolioSolicitud = Convert.ToString(dr["FolioSolicitud"] != null && dr["FolioSolicitud"] != DBNull.Value ? dr["FolioSolicitud"].ToString() : ""),
                        NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"].ToString() : ""),
                        FechaHoraSolicitud = dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaHoraSolicitud"].ToString()) : DateTime.MinValue,
                        FechaConflicto = dr["FechaConflicto"] != null && dr["FechaConflicto"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaConflicto"].ToString()) : DateTime.MinValue,
                        ModoConflicto = Convert.ToString(dr["ModoConflicto"] != null && dr["ModoConflicto"] != DBNull.Value ? dr["ModoConflicto"].ToString() : ""),
                        LugarConflicto = Convert.ToString(dr["LugarConflicto"] != null && dr["LugarConflicto"] != DBNull.Value ? dr["LugarConflicto"].ToString() : ""),
                        Ocupacion = Convert.ToString(dr["Ocupacion"] != null && dr["Ocupacion"] != DBNull.Value ? dr["Ocupacion"].ToString() : ""),
                        EsCompetenciaCentro = Convert.ToInt16(dr["EsCompetenciaCentro"] != null && dr["EsCompetenciaCentro"] != DBNull.Value ? dr["EsCompetenciaCentro"].ToString() : "0"),
                        SePresentaronAmbos = bool.Parse(dr["SePresentaronAmbos"] != null && dr["SePresentaronAmbos"] != DBNull.Value ? dr["SePresentaronAmbos"].ToString() : "false"),
                        SolicitanteEntregaCitatorio = bool.Parse(dr["SolicitanteEntregaCitatorio"] != null && dr["SolicitanteEntregaCitatorio"] != DBNull.Value ? dr["SolicitanteEntregaCitatorio"].ToString() : "false"),
                        EsCasoExcepcion = bool.Parse(dr["EsCasoExcepcion"] != null && dr["EsCasoExcepcion"] != DBNull.Value ? dr["EsCasoExcepcion"].ToString() : "false"),
                        MotivoNoCompetencia = Convert.ToString(dr["MotivoNoCompetencia"] != null && dr["MotivoNoCompetencia"] != DBNull.Value ? dr["MotivoNoCompetencia"].ToString() : ""),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : ""),
                        FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : ""),
                        FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                        Activo = Convert.ToInt16(dr["Activo"])
                    };

                    S.EstaActivo = bool.Parse(dr["Activo"] != null && dr["Activo"] != DBNull.Value && dr["Activo"].ToString() == "1" ? "true" : "false");

                    S.TipoConflicto = new TipoConflicto();
                    S.TipoConflicto.TipoConflictoID = Convert.ToInt16(dr["TipoConflictoID"] != null && dr["TipoConflictoID"] != DBNull.Value ? dr["TipoConflictoID"].ToString() : "0");
                    S.TipoConflicto.Nombre = Convert.ToString(dr["TipoConflicto"] != null && dr["TipoConflicto"] != DBNull.Value ? dr["TipoConflicto"].ToString() : "");

                    S.Excepcion = new Excepcion();
                    S.Excepcion.ExcepcionID = Convert.ToInt16(dr["ExcepcionID"] != null && dr["ExcepcionID"] != DBNull.Value ? dr["ExcepcionID"].ToString() : "0");
                    S.Excepcion.Nombre = Convert.ToString(dr["Excepcion"] != null && dr["Excepcion"] != DBNull.Value ? dr["Excepcion"].ToString() : "");


                    S.EstatusSolicitud = new EstatusSolicitud();
                    S.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"].ToString() : "0");
                    S.EstatusSolicitud.Nombre = Convert.ToString(dr["EstatusSolicitud"] != null && dr["EstatusSolicitud"] != DBNull.Value ? dr["EstatusSolicitud"].ToString() : "");

                    S.SedeOrigen = new Sede();
                    S.SedeOrigen.SedeID = Convert.ToInt16(dr["SedeOrigenID"] != null && dr["SedeOrigenID"] != DBNull.Value ? dr["SedeOrigenID"].ToString() : "0");

                    S.SedeCompetencia = new Sede();
                    S.SedeCompetencia.SedeID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"].ToString() : "0");
                    S.SedeCompetencia.Nombre = dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"].ToString() : "";

                    try
                    {
                        S.DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"].ToString() : "0");
                    }
                    catch { }


                    S.Solicitantes = new List<Solicitante>();
                    Solicitante Soli = new Solicitante();

                    Soli.SolicitanteID = Guid.Parse(dr["SolicitanteID"] != null && dr["SolicitanteID"] != DBNull.Value ? dr["SolicitanteID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    Soli.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");

                    Soli.Domicilio = new Domicilio();
                    Soli.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    Soli.Domicilio.CP = Convert.ToString(dr["CPSolicitante"] != null && dr["CPSolicitante"] != DBNull.Value ? dr["CPSolicitante"].ToString() : "");

                    Soli.Persona = new Persona();
                    Soli.Persona.PersonaID = dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? Guid.Parse(dr["PersonaID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000");
                    Soli.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                    Soli.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    Soli.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    Soli.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    Soli.Persona.Correo = Convert.ToString(dr["CorreoPersona"] != null && dr["CorreoPersona"] != DBNull.Value ? dr["CorreoPersona"].ToString() : "");
                    Soli.Persona.Domicilio = new Domicilio();
                    Soli.Persona.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioIDPersona"] != null && dr["DomicilioIDPersona"] != DBNull.Value ? dr["DomicilioIDPersona"].ToString() : "0");
                    Soli.Persona.Domicilio.CP = Convert.ToString(dr["CPPersona"] != null && dr["CPPersona"] != DBNull.Value ? dr["CPPersona"].ToString() : "");

                    Soli.Empresa = new Empresa();
                    //Soli.Empresa.EmpresaID = dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? Guid.Parse(dr["EmpresaID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000");
                    //Soli.Empresa.NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"].ToString() : "");
                    //Soli.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");
                    //Soli.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                    //Soli.Empresa.Domicilio = new Domicilio();
                    //Soli.Empresa.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioIDEmpresa"] != null && dr["DomicilioIDEmpresa"] != DBNull.Value ? dr["DomicilioIDEmpresa"].ToString() : "0");
                    //Soli.Empresa.Domicilio.CP = Convert.ToString(dr["CPEmpresa"] != null && dr["CPEmpresa"] != DBNull.Value ? dr["CPEmpresa"].ToString() : "");

                    S.Solicitantes.Add(Soli);

                    //Obtener Contrapartes
                    S.Contrapartes = new List<Contraparte>();
                    //Obtener el listado de contrapartes después de obtener la solicitud

                    ListS.Add(S);
                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListS;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                try
                {
                    var l = new List<string>();

                    l.Add("----Error detectado -------");
                    l.Add(ex.Message);
                    l.Add(ex.StackTrace);
                    System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                }
                catch { }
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

        public Solicitud[] GetSolicitudBuscar(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin, string EstatusSolicitudID, string SedeCompetenciaID, string SalaAudID, string Tipo, string Nombre, string ConciliadorID)
        {
            int tipo = (Int16)DBAction.BUSCAR_SEGUNDA;

            CCL.ResourceAccess.Procedures.uspSolicitud spS = new ResourceAccess.Procedures.uspSolicitud();

            try
            {
                #region Consultar el listado 
                DateTime FechaInicio = new DateTime(Int16.Parse(AnioInicio), Int16.Parse(MesInicio), Int16.Parse(DiaInicio), 0, 0, 1);
                DateTime FechaFin = new DateTime(Int16.Parse(AnioFin), Int16.Parse(MesFin), Int16.Parse(DiaFin), 23, 59, 59);
                EstatusSolicitudID = EstatusSolicitudID != "0" ? EstatusSolicitudID : null;
                SedeCompetenciaID = SedeCompetenciaID != "0" ? SedeCompetenciaID : null;
                SalaAudID = SalaAudID != "0" ? SalaAudID : null;
                ConciliadorID = ConciliadorID != "0" ? ConciliadorID : null;
                Nombre = Nombre != "0" ? Nombre : null;
                spS.UseTransaction = false;
                spS.Prepare(tipo, Convert.ToDateTime(FechaInicio), Convert.ToDateTime(FechaFin), EstatusSolicitudID, SedeCompetenciaID, SalaAudID, Convert.ToInt16(Tipo), Nombre, ConciliadorID, 1);
                System.Data.DataSet ds = spS.ToDataSet();
                spS.CloseConnection();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Solicitud[] ListSol = new Solicitud[ds.Tables[0].Rows.Count];
                    int i = 0;
                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Solicitud S = new Solicitud()
                        {
                            SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            FolioSolicitud = Convert.ToString(dr["FolioSolicitud"] != null && dr["FolioSolicitud"] != DBNull.Value ? dr["FolioSolicitud"] : ""),
                            NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"].ToString() : ""),
                            FechaConflicto = dr["FechaConflicto"] != null && dr["FechaConflicto"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaConflicto"].ToString()) : DateTime.MinValue,
                            ModoConflicto = Convert.ToString(dr["ModoConflicto"] != null && dr["ModoConflicto"] != DBNull.Value ? dr["ModoConflicto"].ToString() : ""),
                            LugarConflicto = Convert.ToString(dr["LugarConflicto"] != null && dr["LugarConflicto"] != DBNull.Value ? dr["LugarConflicto"].ToString() : ""),
                            //TipoConflictoID = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),
                            EsCompetenciaCentro = Convert.ToInt16(dr["EsCompetenciaCentro"] != null && dr["EsCompetenciaCentro"] != DBNull.Value ? dr["EsCompetenciaCentro"] : 0),
                            SePresentaronAmbos = Convert.ToBoolean(dr["SePresentaronAmbos"] != null && dr["SePresentaronAmbos"] != DBNull.Value ? dr["SePresentaronAmbos"] : false),
                            SolicitanteEntregaCitatorio = Convert.ToBoolean(dr["SolicitanteEntregaCitatorio"] != null && dr["SolicitanteEntregaCitatorio"] != DBNull.Value ? dr["SolicitanteEntregaCitatorio"] : false),
                            EsCasoExcepcion = Convert.ToBoolean(dr["EsCasoExcepcion"] != null && dr["EsCasoExcepcion"] != DBNull.Value ? dr["EsCasoExcepcion"] : false),
                            MotivoNoCompetencia = Convert.ToString(dr["MotivoNoCompetencia"] != null && dr["MotivoNoCompetencia"] != DBNull.Value ? dr["MotivoNoCompetencia"].ToString() : ""),
                            //ExcepcionID = Convert.ToInt16(dr["EsCompetenciaCentro"] != null && dr["EsCompetenciaCentro"] != DBNull.Value ? dr["EsCompetenciaCentro"] : 0),
                            Ocupacion = Convert.ToString(dr["Ocupacion"] != null && dr["Ocupacion"] != DBNull.Value ? dr["Ocupacion"].ToString() : ""),
                            //EstatusSolicitudID = Convert.ToInt16(dr["EsCompetenciaCentro"] != null && dr["EsCompetenciaCentro"] != DBNull.Value ? dr["EsCompetenciaCentro"] : 0),
                            FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue),
                            //SedeCompetencia = Convert.ToInt16(dr["EsCompetenciaCentro"] != null && dr["EsCompetenciaCentro"] != DBNull.Value ? dr["EsCompetenciaCentro"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Hombre = Convert.ToInt16(dr["Hombre"] != null && dr["Hombre"] != DBNull.Value ? dr["Hombre"] : 0),
                            Mujer = Convert.ToInt16(dr["Mujer"] != null && dr["Mujer"] != DBNull.Value ? dr["Mujer"] : 0),
                            Otro = Convert.ToInt16(dr["Otro"] != null && dr["Otro"] != DBNull.Value ? dr["Otro"] : 0),
                            Moral = Convert.ToInt16(dr["Moral"] != null && dr["Moral"] != DBNull.Value ? dr["Moral"] : 0),

                            UsrCaptura = Convert.ToString(dr["UsrCaptura"] != null && dr["UsrCaptura"] != DBNull.Value ? dr["UsrCaptura"] : ""),
                            UsrModifico = Convert.ToString(dr["UsrModifico"] != null && dr["UsrModifico"] != DBNull.Value ? dr["UsrModifico"] : ""),
                            Solicitante = Convert.ToString(dr["Solicitante"] != null && dr["Solicitante"] != DBNull.Value ? dr["Solicitante"] : ""),
                            DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"] : ""),
                            TotalSolicitanteEntregaCitatorio = Convert.ToInt16(dr["TotalSolicitanteEntregaCitatorio"] != null && dr["TotalSolicitanteEntregaCitatorio"] != DBNull.Value ? dr["TotalSolicitanteEntregaCitatorio"] : 0),
                            TotalAutoridadEntregaCitatorio = Convert.ToInt16(dr["TotalAutoridadEntregaCitatorio"] != null && dr["TotalAutoridadEntregaCitatorio"] != DBNull.Value ? dr["TotalAutoridadEntregaCitatorio"] : 0),
                            ContraparteSinValidar = Convert.ToString(dr["ContraparteSinValidar"] != null && dr["ContraparteSinValidar"] != DBNull.Value ? dr["ContraparteSinValidar"] : ""),
                            ContraparteValidado = Convert.ToString(dr["ContraparteValidado"] != null && dr["ContraparteValidado"] != DBNull.Value ? dr["ContraparteValidado"] : ""),
                            Procuraduria = Convert.ToBoolean(dr["EsRepProcurador"] != null && dr["EsRepProcurador"] != DBNull.Value ? dr["EsRepProcurador"] : false)

                        };
                        try
                        {
                            S.TipoConflicto = new TipoConflicto();
                            S.TipoConflicto.TipoConflictoID = Convert.ToInt16(dr["TipoConflictoID"] != null && dr["TipoConflictoID"] != DBNull.Value ? dr["TipoConflictoID"] : 0);
                            S.TipoConflicto.Nombre = Convert.ToString(dr["NombreTipoConflicto"] != null && dr["NombreTipoConflicto"] != DBNull.Value ? dr["NombreTipoConflicto"] : "");

                            S.Excepcion = new Excepcion();
                            S.Excepcion.ExcepcionID = Convert.ToInt16(dr["ExcepcionID"] != null && dr["ExcepcionID"] != DBNull.Value ? dr["ExcepcionID"] : 0);
                            S.Excepcion.Nombre = Convert.ToString(dr["NombreExcepcion"] != null && dr["NombreExcepcion"] != DBNull.Value ? dr["NombreExcepcion"] : "");

                            S.EstatusSolicitud = new EstatusSolicitud();
                            S.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"] : 0);
                            S.EstatusSolicitud.Nombre = Convert.ToString(dr["NombreEstatusSolicitud"] != null && dr["NombreEstatusSolicitud"] != DBNull.Value ? dr["NombreEstatusSolicitud"] : "");

                            S.SedeOrigen = new Sede();
                            S.SedeOrigen.SedeID = Convert.ToInt16(dr["SedeOrigenID"] != null && dr["SedeOrigenID"] != DBNull.Value ? dr["SedeOrigenID"] : 0);
                            S.SedeOrigen.Nombre = Convert.ToString(dr["NombreSedeOrigen"] != null && dr["NombreSedeOrigen"] != DBNull.Value ? dr["NombreSedeOrigen"] : "");

                            S.SedeCompetencia = new Sede();
                            S.SedeCompetencia.SedeID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"] : 0);
                            S.SedeCompetencia.Nombre = Convert.ToString(dr["NombreSedeCompetencia"] != null && dr["NombreSedeCompetencia"] != DBNull.Value ? dr["NombreSedeCompetencia"] : "");

                            S.Audiencia = new Audiencia();
                            S.Audiencia.Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0);
                            S.Audiencia.Conciliador = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"] : "");
                            S.Audiencia.UsrCaptura = Convert.ToString(dr["UsrCapturaAudiencia"] != null && dr["UsrCapturaAudiencia"] != DBNull.Value ? dr["UsrCapturaAudiencia"] : "");
                            S.Audiencia.FechaCaptura = Convert.ToDateTime(dr["FechaCapturaAudiencia"] != null && dr["FechaCapturaAudiencia"] != DBNull.Value ? dr["FechaCapturaAudiencia"] : DateTime.MinValue);
                            S.Audiencia.UsrModifico = Convert.ToString(dr["UsrModificoAudiencia"] != null && dr["UsrModificoAudiencia"] != DBNull.Value ? dr["UsrModificoAudiencia"] : "");
                            S.Audiencia.FechaModifico = Convert.ToDateTime(dr["FechaModificoAudiencia"] != null && dr["FechaModificoAudiencia"] != DBNull.Value ? dr["FechaModificoAudiencia"] : DateTime.MinValue);
                            S.Audiencia.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                            S.Audiencia.SalaNombre = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");

                            S.Audiencia.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                            S.Audiencia.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                            S.Audiencia.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");
                            S.Audiencia.DetalleEstatus = Convert.ToString(dr["DetalleEstatus"] != null && dr["DetalleEstatus"] != DBNull.Value ? dr["DetalleEstatus"] : "");

                            S.Audiencia.SalaMan = new Sala();
                            S.Audiencia.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                            S.Audiencia.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");

                            S.Audiencia.EstatusAudiencia = new EstatusAudiencia();
                            S.Audiencia.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);
                            S.Audiencia.EstatusAudiencia.Nombre = Convert.ToString(dr["NombreEstatusAudiencia"] != null && dr["NombreEstatusAudiencia"] != DBNull.Value ? dr["NombreEstatusAudiencia"] : "");

                            S.Audiencia.Convenio = new Convenio();
                            S.Audiencia.Convenio.CantidadAPagar = 0;
                            try
                            {
                                S.Audiencia.Convenio.CantidadAPagar = Convert.ToDecimal(dr["CantidadAPagar"] != null && dr["CantidadAPagar"] != DBNull.Value ? dr["CantidadAPagar"] : "");
                            }
                            catch (Exception ex){

                            }
                            
                            S.Audiencia.AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"] : "");
                            S.Audiencia.AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"] : "");

                        }
                        catch (Exception ex)
                        {
                        }
                        ListSol[i] = S;
                        i += 1;
                    }
                    #endregion
                    return ListSol;
                }
                return null;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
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

        public Solicitud[] GetSolicitudIncompetencia(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin, string SedeCompetenciaID, string Tipo)
        {
            int tipo = (Int16)DBAction.BUSCAR_CUARTA;

            CCL.ResourceAccess.Procedures.uspSolicitud spS = new ResourceAccess.Procedures.uspSolicitud();

            try
            {
                #region Consultar el listado 
                DateTime FechaInicio = new DateTime(Int16.Parse(AnioInicio), Int16.Parse(MesInicio), Int16.Parse(DiaInicio), 0, 0, 1);
                DateTime FechaFin = new DateTime(Int16.Parse(AnioFin), Int16.Parse(MesFin), Int16.Parse(DiaFin), 23, 59, 59);
                SedeCompetenciaID = SedeCompetenciaID != "0" ? SedeCompetenciaID : null; 
                spS.UseTransaction = false;
                spS.Prepare(tipo, Convert.ToDateTime(FechaInicio), Convert.ToDateTime(FechaFin), null, SedeCompetenciaID, null, Convert.ToInt16(Tipo), null, null, 1);
                System.Data.DataSet ds = spS.ToDataSet();
                spS.CloseConnection();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Solicitud[] ListSol = new Solicitud[ds.Tables[0].Rows.Count];
                    int i = 0;
                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Solicitud S = new Solicitud()
                        {
                            SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            FolioSolicitud = Convert.ToString(dr["FolioSolicitud"] != null && dr["FolioSolicitud"] != DBNull.Value ? dr["FolioSolicitud"] : ""),
                            NumeroIncompetencia = Convert.ToString(dr["NumeroIncompetencia"] != null && dr["NumeroIncompetencia"] != DBNull.Value ? dr["NumeroIncompetencia"].ToString() : ""),
                            FechaConflicto = dr["FechaConflicto"] != null && dr["FechaConflicto"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaConflicto"].ToString()) : DateTime.MinValue,
                            ModoConflicto = Convert.ToString(dr["ModoConflicto"] != null && dr["ModoConflicto"] != DBNull.Value ? dr["ModoConflicto"].ToString() : ""),
                            LugarConflicto = Convert.ToString(dr["LugarConflicto"] != null && dr["LugarConflicto"] != DBNull.Value ? dr["LugarConflicto"].ToString() : ""),
                            EsCompetenciaCentro = Convert.ToInt16(dr["EsCompetenciaCentro"] != null && dr["EsCompetenciaCentro"] != DBNull.Value ? dr["EsCompetenciaCentro"] : 0),
                            EsCasoExcepcion = Convert.ToBoolean(dr["EsCasoExcepcion"] != null && dr["EsCasoExcepcion"] != DBNull.Value ? dr["EsCasoExcepcion"] : false),
                            MotivoNoCompetencia = Convert.ToString(dr["MotivoNoCompetencia"] != null && dr["MotivoNoCompetencia"] != DBNull.Value ? dr["MotivoNoCompetencia"].ToString() : ""),
                            Ocupacion = Convert.ToString(dr["Ocupacion"] != null && dr["Ocupacion"] != DBNull.Value ? dr["Ocupacion"].ToString() : ""),
                            FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Hombre = Convert.ToInt16(dr["Hombre"] != null && dr["Hombre"] != DBNull.Value ? dr["Hombre"] : 0),
                            Mujer = Convert.ToInt16(dr["Mujer"] != null && dr["Mujer"] != DBNull.Value ? dr["Mujer"] : 0),
                            Otro = Convert.ToInt16(dr["Otro"] != null && dr["Otro"] != DBNull.Value ? dr["Otro"] : 0),
                            Moral = Convert.ToInt16(dr["Moral"] != null && dr["Moral"] != DBNull.Value ? dr["Moral"] : 0),
                            Solicitante = Convert.ToString(dr["Solicitante"] != null && dr["Solicitante"] != DBNull.Value ? dr["Solicitante"] : ""),
                        };
                        try
                        {
                            S.TipoConflicto = new TipoConflicto();
                            S.TipoConflicto.TipoConflictoID = Convert.ToInt16(dr["TipoConflictoID"] != null && dr["TipoConflictoID"] != DBNull.Value ? dr["TipoConflictoID"] : 0);
                            S.TipoConflicto.Nombre = Convert.ToString(dr["NombreTipoConflicto"] != null && dr["NombreTipoConflicto"] != DBNull.Value ? dr["NombreTipoConflicto"] : "");

                            S.Excepcion = new Excepcion();
                            S.Excepcion.ExcepcionID = Convert.ToInt16(dr["ExcepcionID"] != null && dr["ExcepcionID"] != DBNull.Value ? dr["ExcepcionID"] : 0);
                            S.Excepcion.Nombre = Convert.ToString(dr["NombreExcepcion"] != null && dr["NombreExcepcion"] != DBNull.Value ? dr["NombreExcepcion"] : "");

                            S.SedeOrigen = new Sede();
                            S.SedeOrigen.SedeID = Convert.ToInt16(dr["SedeOrigenID"] != null && dr["SedeOrigenID"] != DBNull.Value ? dr["SedeOrigenID"] : 0);
                            S.SedeOrigen.Nombre = Convert.ToString(dr["NombreSedeOrigen"] != null && dr["NombreSedeOrigen"] != DBNull.Value ? dr["NombreSedeOrigen"] : "");

                            S.SedeCompetencia = new Sede();
                            S.SedeCompetencia.SedeID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"] : 0);
                            S.SedeCompetencia.Nombre = Convert.ToString(dr["NombreSedeCompetencia"] != null && dr["NombreSedeCompetencia"] != DBNull.Value ? dr["NombreSedeCompetencia"] : "");

                            S.EstatusSolicitud = new EstatusSolicitud();
                            S.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"] : 0);
                            S.EstatusSolicitud.Nombre = Convert.ToString(dr["NombreEstatusSolicitud"] != null && dr["NombreEstatusSolicitud"] != DBNull.Value ? dr["NombreEstatusSolicitud"] : "");

                        }
                        catch (Exception ex)
                        {
                        }
                        ListSol[i] = S;
                        i += 1;
                    }
                    #endregion
                    return ListSol;
                }
                return null;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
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
        public Solicitud[] GetSolicitudBuscarSolRat(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin, string EstatusSolicitudID, string SedeCompetenciaID, string SalaAudID, string Tipo, string Nombre, string ConciliadorID)
        {
            int tipo = (Int16)DBAction.BUSCAR_QUINTA;

            CCL.ResourceAccess.Procedures.uspSolicitud spS = new ResourceAccess.Procedures.uspSolicitud();

            try
            {
                #region Consultar el listado 
                DateTime FechaInicio = new DateTime(Int16.Parse(AnioInicio), Int16.Parse(MesInicio), Int16.Parse(DiaInicio), 0, 0, 1);
                DateTime FechaFin = new DateTime(Int16.Parse(AnioFin), Int16.Parse(MesFin), Int16.Parse(DiaFin), 23, 59, 59);
                EstatusSolicitudID = EstatusSolicitudID != "0" ? EstatusSolicitudID : null;
                SedeCompetenciaID = SedeCompetenciaID != "0" ? SedeCompetenciaID : null;
                SalaAudID = SalaAudID != "0" ? SalaAudID : null;
                ConciliadorID = ConciliadorID != "0" ? ConciliadorID : null;
                Nombre = Nombre != "0" ? Nombre : null;
                spS.UseTransaction = false;
                spS.Prepare(tipo, Convert.ToDateTime(FechaInicio), Convert.ToDateTime(FechaFin), EstatusSolicitudID, SedeCompetenciaID, SalaAudID, Convert.ToInt16(Tipo), Nombre, ConciliadorID, 1);
                System.Data.DataSet ds = spS.ToDataSet();
                spS.CloseConnection();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Solicitud[] ListSol = new Solicitud[ds.Tables[0].Rows.Count];
                    int i = 0;
                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Solicitud S = new Solicitud()
                        {
                            SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            FolioSolicitud = Convert.ToString(dr["FolioSolicitud"] != null && dr["FolioSolicitud"] != DBNull.Value ? dr["FolioSolicitud"] : ""),
                            NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"].ToString() : ""),
                            FechaConflicto = dr["FechaConflicto"] != null && dr["FechaConflicto"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaConflicto"].ToString()) : DateTime.MinValue,
                            ModoConflicto = Convert.ToString(dr["ModoConflicto"] != null && dr["ModoConflicto"] != DBNull.Value ? dr["ModoConflicto"].ToString() : ""),
                            LugarConflicto = Convert.ToString(dr["LugarConflicto"] != null && dr["LugarConflicto"] != DBNull.Value ? dr["LugarConflicto"].ToString() : ""),
                            //TipoConflictoID = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : ""),
                            EsCompetenciaCentro = Convert.ToInt16(dr["EsCompetenciaCentro"] != null && dr["EsCompetenciaCentro"] != DBNull.Value ? dr["EsCompetenciaCentro"] : 0),
                            SePresentaronAmbos = Convert.ToBoolean(dr["SePresentaronAmbos"] != null && dr["SePresentaronAmbos"] != DBNull.Value ? dr["SePresentaronAmbos"] : false),
                            SolicitanteEntregaCitatorio = Convert.ToBoolean(dr["SolicitanteEntregaCitatorio"] != null && dr["SolicitanteEntregaCitatorio"] != DBNull.Value ? dr["SolicitanteEntregaCitatorio"] : false),
                            EsCasoExcepcion = Convert.ToBoolean(dr["EsCasoExcepcion"] != null && dr["EsCasoExcepcion"] != DBNull.Value ? dr["EsCasoExcepcion"] : false),
                            MotivoNoCompetencia = Convert.ToString(dr["MotivoNoCompetencia"] != null && dr["MotivoNoCompetencia"] != DBNull.Value ? dr["MotivoNoCompetencia"].ToString() : ""),
                            //ExcepcionID = Convert.ToInt16(dr["EsCompetenciaCentro"] != null && dr["EsCompetenciaCentro"] != DBNull.Value ? dr["EsCompetenciaCentro"] : 0),
                            Ocupacion = Convert.ToString(dr["Ocupacion"] != null && dr["Ocupacion"] != DBNull.Value ? dr["Ocupacion"].ToString() : ""),
                            //EstatusSolicitudID = Convert.ToInt16(dr["EsCompetenciaCentro"] != null && dr["EsCompetenciaCentro"] != DBNull.Value ? dr["EsCompetenciaCentro"] : 0),
                            FechaHoraSolicitud = Convert.ToDateTime(dr["FechaHoraSolicitud"] != null && dr["FechaHoraSolicitud"] != DBNull.Value ? dr["FechaHoraSolicitud"] : DateTime.MinValue),
                            //SedeCompetencia = Convert.ToInt16(dr["EsCompetenciaCentro"] != null && dr["EsCompetenciaCentro"] != DBNull.Value ? dr["EsCompetenciaCentro"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Hombre = Convert.ToInt16(dr["Hombre"] != null && dr["Hombre"] != DBNull.Value ? dr["Hombre"] : 0),
                            Mujer = Convert.ToInt16(dr["Mujer"] != null && dr["Mujer"] != DBNull.Value ? dr["Mujer"] : 0),
                            Otro = Convert.ToInt16(dr["Otro"] != null && dr["Otro"] != DBNull.Value ? dr["Otro"] : 0),
                            Moral = Convert.ToInt16(dr["Moral"] != null && dr["Moral"] != DBNull.Value ? dr["Moral"] : 0),

                            UsrCaptura = Convert.ToString(dr["UsrCaptura"] != null && dr["UsrCaptura"] != DBNull.Value ? dr["UsrCaptura"] : ""),
                            UsrModifico = Convert.ToString(dr["UsrModifico"] != null && dr["UsrModifico"] != DBNull.Value ? dr["UsrModifico"] : ""),
                            Solicitante = Convert.ToString(dr["Solicitante"] != null && dr["Solicitante"] != DBNull.Value ? dr["Solicitante"] : ""),
                            DiasTramite = Convert.ToString(dr["DiasTramite"] != null && dr["DiasTramite"] != DBNull.Value ? dr["DiasTramite"] : ""),
                            TotalSolicitanteEntregaCitatorio = Convert.ToInt16(dr["TotalSolicitanteEntregaCitatorio"] != null && dr["TotalSolicitanteEntregaCitatorio"] != DBNull.Value ? dr["TotalSolicitanteEntregaCitatorio"] : 0),
                            TotalAutoridadEntregaCitatorio = Convert.ToInt16(dr["TotalAutoridadEntregaCitatorio"] != null && dr["TotalAutoridadEntregaCitatorio"] != DBNull.Value ? dr["TotalAutoridadEntregaCitatorio"] : 0),
                            ContraparteSinValidar = Convert.ToString(dr["ContraparteSinValidar"] != null && dr["ContraparteSinValidar"] != DBNull.Value ? dr["ContraparteSinValidar"] : ""),
                            ContraparteValidado = Convert.ToString(dr["ContraparteValidado"] != null && dr["ContraparteValidado"] != DBNull.Value ? dr["ContraparteValidado"] : "")

                        };
                        try
                        {
                            S.TipoConflicto = new TipoConflicto();
                            S.TipoConflicto.TipoConflictoID = Convert.ToInt16(dr["TipoConflictoID"] != null && dr["TipoConflictoID"] != DBNull.Value ? dr["TipoConflictoID"] : 0);
                            S.TipoConflicto.Nombre = Convert.ToString(dr["NombreTipoConflicto"] != null && dr["NombreTipoConflicto"] != DBNull.Value ? dr["NombreTipoConflicto"] : "");

                            S.Excepcion = new Excepcion();
                            S.Excepcion.ExcepcionID = Convert.ToInt16(dr["ExcepcionID"] != null && dr["ExcepcionID"] != DBNull.Value ? dr["ExcepcionID"] : 0);
                            S.Excepcion.Nombre = Convert.ToString(dr["NombreExcepcion"] != null && dr["NombreExcepcion"] != DBNull.Value ? dr["NombreExcepcion"] : "");

                            S.EstatusSolicitud = new EstatusSolicitud();
                            S.EstatusSolicitud.EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"] != null && dr["EstatusSolicitudID"] != DBNull.Value ? dr["EstatusSolicitudID"] : 0);
                            S.EstatusSolicitud.Nombre = Convert.ToString(dr["NombreEstatusSolicitud"] != null && dr["NombreEstatusSolicitud"] != DBNull.Value ? dr["NombreEstatusSolicitud"] : "");

                            S.SedeOrigen = new Sede();
                            S.SedeOrigen.SedeID = Convert.ToInt16(dr["SedeOrigenID"] != null && dr["SedeOrigenID"] != DBNull.Value ? dr["SedeOrigenID"] : 0);
                            S.SedeOrigen.Nombre = Convert.ToString(dr["NombreSedeOrigen"] != null && dr["NombreSedeOrigen"] != DBNull.Value ? dr["NombreSedeOrigen"] : "");

                            S.SedeCompetencia = new Sede();
                            S.SedeCompetencia.SedeID = Convert.ToInt16(dr["SedeCompetenciaID"] != null && dr["SedeCompetenciaID"] != DBNull.Value ? dr["SedeCompetenciaID"] : 0);
                            S.SedeCompetencia.Nombre = Convert.ToString(dr["NombreSedeCompetencia"] != null && dr["NombreSedeCompetencia"] != DBNull.Value ? dr["NombreSedeCompetencia"] : "");

                            S.Audiencia = new Audiencia();
                            S.Audiencia.Consecutivo = Convert.ToInt16(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"] : 0);
                            S.Audiencia.Conciliador = Convert.ToString(dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"] : "");
                            S.Audiencia.UsrCaptura = Convert.ToString(dr["UsrCapturaAudiencia"] != null && dr["UsrCapturaAudiencia"] != DBNull.Value ? dr["UsrCapturaAudiencia"] : "");
                            S.Audiencia.FechaCaptura = Convert.ToDateTime(dr["FechaCapturaAudiencia"] != null && dr["FechaCapturaAudiencia"] != DBNull.Value ? dr["FechaCapturaAudiencia"] : DateTime.MinValue);
                            S.Audiencia.UsrModifico = Convert.ToString(dr["UsrModificoAudiencia"] != null && dr["UsrModificoAudiencia"] != DBNull.Value ? dr["UsrModificoAudiencia"] : "");
                            S.Audiencia.FechaModifico = Convert.ToDateTime(dr["FechaModificoAudiencia"] != null && dr["FechaModificoAudiencia"] != DBNull.Value ? dr["FechaModificoAudiencia"] : DateTime.MinValue);
                            S.Audiencia.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                            S.Audiencia.SalaNombre = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");

                            S.Audiencia.FechaAudManual = dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaAudManual"].ToString()) : DateTime.MinValue;
                            S.Audiencia.SalaAudManual = Convert.ToString(dr["SalaAudManual"] != null && dr["SalaAudManual"] != DBNull.Value ? dr["SalaAudManual"] : "");
                            S.Audiencia.SalaAudID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : "0");
                            S.Audiencia.DetalleEstatus = Convert.ToString(dr["DetalleEstatus"] != null && dr["DetalleEstatus"] != DBNull.Value ? dr["DetalleEstatus"] : "");

                            S.Audiencia.SalaMan = new Sala();
                            S.Audiencia.SalaMan.SalaID = Convert.ToInt16(dr["SalaAudID"] != null && dr["SalaAudID"] != DBNull.Value ? dr["SalaAudID"] : 0);
                            S.Audiencia.SalaMan.Nombre = Convert.ToString(dr["SalaManual"] != null && dr["SalaManual"] != DBNull.Value ? dr["SalaManual"] : "");

                            S.Audiencia.EstatusAudiencia = new EstatusAudiencia();
                            S.Audiencia.EstatusAudiencia.EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"] != null && dr["EstatusAudienciaID"] != DBNull.Value ? dr["EstatusAudienciaID"] : 0);
                            S.Audiencia.EstatusAudiencia.Nombre = Convert.ToString(dr["NombreEstatusAudiencia"] != null && dr["NombreEstatusAudiencia"] != DBNull.Value ? dr["NombreEstatusAudiencia"] : "");

                            S.Audiencia.Convenio = new Convenio();
                            S.Audiencia.Convenio.CantidadAPagar = 0;
                            try
                            {
                                S.Audiencia.Convenio.CantidadAPagar = Convert.ToDecimal(dr["CantidadAPagar"] != null && dr["CantidadAPagar"] != DBNull.Value ? dr["CantidadAPagar"] : "");
                            }
                            catch (Exception ex)
                            {

                            }

                            S.Audiencia.AsistioSolicitante = Convert.ToBoolean(dr["AsistioSolicitante"] != null && dr["AsistioSolicitante"] != DBNull.Value ? dr["AsistioSolicitante"] : "");
                            S.Audiencia.AsistioContraparte = Convert.ToBoolean(dr["AsistioContraparte"] != null && dr["AsistioContraparte"] != DBNull.Value ? dr["AsistioContraparte"] : "");

                        }
                        catch (Exception ex)
                        {
                        }
                        ListSol[i] = S;
                        i += 1;
                    }
                    #endregion
                    return ListSol;
                }
                return null;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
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

        public Inegi[] GetInegi(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin)
        {
            int tipo = (Int16)DBAction.BUSCAR_TERCERA;

            CCL.ResourceAccess.Procedures.uspSolicitud spS = new ResourceAccess.Procedures.uspSolicitud();

            try
            {
                #region Consultar el listado 
                DateTime FechaInicio = new DateTime(Int16.Parse(AnioInicio), Int16.Parse(MesInicio), Int16.Parse(DiaInicio), 0, 0, 1);
                DateTime FechaFin = new DateTime(Int16.Parse(AnioFin), Int16.Parse(MesFin), Int16.Parse(DiaFin), 23, 59, 59);
                spS.UseTransaction = false;
                spS.Prepare(tipo, Convert.ToDateTime(FechaInicio), Convert.ToDateTime(FechaFin), null, null, null, null, null, null, null);
                System.Data.DataSet ds = spS.ToDataSet();
                spS.CloseConnection();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Inegi[] ListSol = new Inegi[ds.Tables[0].Rows.Count];
                    int i = 0;
                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Inegi I = new Inegi();
                        I.NombreSede = Convert.ToString(dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"] : "");
                        I.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"] : "");
                        I.ClaveEstadistica = Convert.ToInt16(dr["ClaveEstadistica"] != null && dr["ClaveEstadistica"] != DBNull.Value ? dr["ClaveEstadistica"] : 0);
                        I.MesRegistro = Convert.ToString(dr["MesRegistro"] != null && dr["MesRegistro"] != DBNull.Value ? dr["MesRegistro"] : "");
                        I.AnioRegistro = Convert.ToInt16(dr["AnioRegistro"] != null && dr["AnioRegistro"] != DBNull.Value ? dr["AnioRegistro"] : 0);
                        I.EntidadRegistro = Convert.ToInt16(dr["EntidadRegistro"] != null && dr["EntidadRegistro"] != DBNull.Value ? dr["EntidadRegistro"] : 0);
                        I.MunicipioRegistro = Convert.ToString(dr["MunicipioRegistro"] != null && dr["MunicipioRegistro"] != DBNull.Value ? dr["MunicipioRegistro"] : "");
                        I.MunicipioUbicacion = Convert.ToString(dr["MunicipioUbicacion"] != null && dr["MunicipioUbicacion"] != DBNull.Value ? dr["MunicipioUbicacion"] : "");
                        I.TotalTrabajador = Convert.ToString(dr["Trabajador"] != null && dr["Trabajador"] != DBNull.Value ? dr["Trabajador"] : "");
                        I.TotalHombre = Convert.ToString(dr["Hombre"] != null && dr["Hombre"] != DBNull.Value ? dr["Hombre"] : "");
                        I.TotalMujer = Convert.ToString(dr["Mujer"] != null && dr["Mujer"] != DBNull.Value ? dr["Mujer"] : "");
                        I.TotalSexoNoEspecificado = Convert.ToString(dr["Otro"] != null && dr["Otro"] != DBNull.Value ? dr["Otro"] : "");
                        I.ActividadEconomica = Convert.ToString(dr["ActividadEconomica"] != null && dr["ActividadEconomica"] != DBNull.Value ? dr["ActividadEconomica"] : "");
                        I.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"] : "");
                        I.MotivoConvenio = Convert.ToInt16(dr["MotivoConvenio"] != null && dr["MotivoConvenio"] != DBNull.Value ? dr["MotivoConvenio"] : 0);
                        I.ModalidadContrato = Convert.ToInt16(dr["ModalidadContrato"] != null && dr["ModalidadContrato"] != DBNull.Value ? dr["ModalidadContrato"] : 0);
                        I.ClaseContrato = Convert.ToInt16(dr["ClaseContrato"] != null && dr["ClaseContrato"] != DBNull.Value ? dr["ClaseContrato"] : 0);
                        I.MontoPago = Convert.ToDouble(dr["MontoPago"] != null && dr["MontoPago"] != DBNull.Value ? dr["MontoPago"] : 0);
                        I.EstatusExpediente = Convert.ToInt16(dr["EstatusExpediente"] != null && dr["EstatusExpediente"] != DBNull.Value ? dr["EstatusExpediente"] : 0);
                        I.FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue);
                        ListSol[i] = I;
                        i += 1;
                    }
                    #endregion
                    return ListSol;
                }
                return null;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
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

        public Guid AddEntity(Solicitud solicitud)
        {

            Guid ResultID = Guid.Parse("00000000-0000-0000-0000-000000000000"); // Guid.NewGuid(); 
            ResourceAccess.Procedures.uspSolicitud spS = new ResourceAccess.Procedures.uspSolicitud();

            if (solicitud != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();


                    spS.UseTransaction = false;
                    //spS.ActiveTransaction = tran;
                    spS.Prepare(action, null, solicitud.FolioSolicitud, solicitud.NumeroExpediente,
                        solicitud.FechaConflicto, solicitud.ModoConflicto, solicitud.LugarConflicto, solicitud.Ocupacion, solicitud.TipoConflicto.TipoConflictoID,
                        solicitud.EsCompetenciaCentro,
                        solicitud.SePresentaronAmbos,
                        solicitud.SolicitanteEntregaCitatorio,
                        solicitud.EsCasoExcepcion,
                        solicitud.MotivoNoCompetencia,
                        solicitud.Excepcion != null ? solicitud.Excepcion.ExcepcionID : 0,
                        solicitud.EstatusSolicitud.EstatusSolicitudID,
                        solicitud.FechaHoraSolicitud, solicitud.SedeOrigen.SedeID, solicitud.SedeCompetencia.SedeID,
                        solicitud.Servicio, solicitud.UsuarioCaptura, solicitud.FechaCaptura,
                        solicitud.UsuarioModifico, solicitud.FechaModifico, solicitud.Activo, solicitud.Pagado);

                    spS.Execute();

                    ResultID = spS.Parameters["ResultID"].Value.ToString() != "" ?
                        Guid.Parse(spS.Parameters["ResultID"].Value.ToString()) : ResultID;

                    spS.CloseConnection();
                    //tran.Commit();

                }
                catch (Exception ex)
                {
                    //if (tran != null)
                    //{
                    //    tran.Rollback();
                    //}

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    try
                    {
                        var l = new List<string>();

                        l.Add("----Error detectado -------");
                        l.Add(ex.Message);
                        l.Add(ex.StackTrace);
                        System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                    }
                    catch { }

                }
                finally
                {
                    //if (tran != null)
                    //{
                    //    tran.Dispose();
                    //    tran = null;
                    //}
                    if (spS != null)
                    {
                        spS.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spS.Dispose();
                    }

                }
            }

            return ResultID;
        }

        /*
        public Usuario GetEntityByID(Int64 EntityID)
        {
            throw new NotImplementedException();
        }

        */

        public bool UpdateEntity(Solicitud solicitud)
        {
            bool result = false;
            ResourceAccess.Procedures.uspSolicitud spS = new ResourceAccess.Procedures.uspSolicitud();

            if (solicitud != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();


                    spS.UseTransaction = false;
                    //spS.ActiveTransaction = tran;
                    spS.Prepare(action, solicitud.SolicitudID, solicitud.FolioSolicitud, solicitud.NumeroExpediente,
                        solicitud.FechaConflicto, solicitud.ModoConflicto, solicitud.LugarConflicto, solicitud.Ocupacion, solicitud.TipoConflicto.TipoConflictoID,
                        solicitud.EsCompetenciaCentro,
                        solicitud.SePresentaronAmbos,
                        solicitud.SolicitanteEntregaCitatorio,
                        solicitud.EsCasoExcepcion,
                        solicitud.MotivoNoCompetencia,
                        solicitud.Excepcion != null ? solicitud.Excepcion.ExcepcionID : 0,
                        solicitud.EstatusSolicitud.EstatusSolicitudID,
                        solicitud.FechaHoraSolicitud, solicitud.SedeOrigen.SedeID, solicitud.SedeCompetencia.SedeID,
                        solicitud.Servicio, solicitud.UsuarioCaptura, solicitud.FechaCaptura,
                        solicitud.UsuarioModifico, solicitud.FechaModifico, solicitud.Activo, solicitud.Pagado);

                    spS.Execute();
                    spS.CloseConnection();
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
                    try
                    {
                        var l = new List<string>();

                        l.Add("----Error detectado -------");
                        l.Add(ex.Message);
                        l.Add(ex.StackTrace);
                        System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                    }
                    catch { }
                    result = false;
                }
                finally
                {
                    //if (tran != null)
                    //{
                    //    tran.Dispose();
                    //    tran = null;
                    //}
                    if (spS != null)
                    {
                        spS.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spS.Dispose();
                    }

                }
            }

            return result;
        }

        public bool UpdateEstatusEntity(Solicitud solicitud)
        {
            bool result = false;
            ResourceAccess.Procedures.uspSolicitud spS = new ResourceAccess.Procedures.uspSolicitud();

            if (solicitud != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();


                    spS.UseTransaction = false;
                    //spS.ActiveTransaction = tran;
                    spS.Prepare_estatus(action, solicitud.SolicitudID,
                        solicitud.EstatusSolicitud.EstatusSolicitudID,
                        solicitud.UsuarioModifico,
                        solicitud.FechaModifico,
                        solicitud.Pagado);

                    spS.Execute();

                    spS.CloseConnection();                    //tran.Commit();
                    result = true;
                }
                catch (Exception ex)
                {
                    ////if (tran != null)
                    ////{
                    ////    tran.Rollback();
                    ////}

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    try
                    {
                        var l = new List<string>();

                        l.Add("----Error detectado -------");
                        l.Add(ex.Message);
                        l.Add(ex.StackTrace);
                        System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                    }
                    catch { }
                    result = false;
                }
                finally
                {
                    //if (tran != null)
                    //{
                    //    tran.Dispose();
                    //    tran = null;
                    //}
                    if (spS != null)
                    {
                        spS.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spS.Dispose();
                    }

                }
            }

            return result;
        }


        public bool DeleteEntity(Solicitud solicitud)
        {
            bool result = false;
            ResourceAccess.Procedures.uspSolicitud spS = new ResourceAccess.Procedures.uspSolicitud();

            if (solicitud != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spS.UseTransaction = false;
                    //spS.ActiveTransaction = tran;
                    spS.Prepare(action, solicitud.SolicitudID);

                    spS.Execute();
                    spS.CloseConnection();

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
                    try
                    {
                        var l = new List<string>();

                        l.Add("----Error detectado -------");
                        l.Add(ex.Message);
                        l.Add(ex.StackTrace);
                        System.IO.File.AppendAllLines("C:\\Bitacoras\\log.txt", l);

                    }
                    catch { }
                    result = false;
                }
                finally
                {
                    //if (tran != null)
                    //{
                    //    tran.Dispose();
                    //    tran = null;
                    //}
                    if (spS != null)
                    {
                        spS.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spS.Dispose();
                    }

                }
            }

            return result;
        }

    }
}
