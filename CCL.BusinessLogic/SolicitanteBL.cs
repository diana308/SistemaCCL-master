using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    //SolicitanteBL
    public class SolicitanteBL : Solicitante
    {
        public List<Solicitante> GetCatalog()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspSolicitante spS = new ResourceAccess.Procedures.uspSolicitante();
            try
            {
                #region Consultar el listado de Solicitante

                spS.UseTransaction = false;

                spS.Prepare(tipo, null, null);  // listar usuarios

                System.Data.DataSet ds = spS.ToDataSet();

                List<Solicitante> ListS = new List<Solicitante>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Solicitante Soli = new Solicitante();
                    Soli = new Solicitante()
                    {
                        SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        SolicitanteID = Guid.Parse(dr["SolicitanteID"] != null && dr["SolicitanteID"] != DBNull.Value ? dr["SolicitanteID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0"),
                        EsEmpleado = Convert.ToInt16(dr["EsEmpleado"] != null && dr["EsEmpleado"] != DBNull.Value ? dr["EsEmpleado"].ToString() : "0"),
                        EsRepProcurador = Convert.ToBoolean(dr["EsRepProcurador"] != null && dr["EsRepProcurador"] != DBNull.Value ? dr["EsRepProcurador"].ToString() : "false"),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"]),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"]),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"]),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"]),
                        Activo = Convert.ToInt16(dr["Activo"])
                    };
                    Soli.Domicilio = new Domicilio();
                    Soli.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    ListS.Add(Soli);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListS;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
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

        public Solicitante[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspSolicitante spS = new ResourceAccess.Procedures.uspSolicitante();
            try
            {
                #region Consultar el listado de Solicitantes

                spS.UseTransaction = false;

                spS.Prepare(tipo, null, null);  // listar Solicitante

                System.Data.DataSet ds = spS.ToDataSet();

                Solicitante[] ListSol = new Solicitante[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {

                    Solicitante Soli = new Solicitante();
                    Soli = new Solicitante()
                    {
                        SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        SolicitanteID = Guid.Parse(dr["SolicitanteID"] != null && dr["SolicitanteID"] != DBNull.Value ? dr["SolicitanteID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0"),
                        EsEmpleado = Convert.ToInt16(dr["EsEmpleado"] != null && dr["EsEmpleado"] != DBNull.Value ? dr["EsEmpleado"].ToString() : "0"),
                        EsRepProcurador = Convert.ToBoolean(dr["EsRepProcurador"] != null && dr["EsRepProcurador"] != DBNull.Value ? dr["EsRepProcurador"].ToString() : "false"),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"]),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"]),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"]),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"]),
                        Activo = Convert.ToInt16(dr["Activo"])
                    };

                    Soli.Domicilio = new Domicilio();
                    Soli.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");

                    ListSol[i] = Soli;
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

        public List<Solicitante> GetSolicitanteBySolID(string SolicitudID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspSolicitante spS = new ResourceAccess.Procedures.uspSolicitante();
            try
            {
                #region Consultar el listado de Solicitante

                spS.UseTransaction = false;
                Guid SolID;
                try
                {
                    SolID = Guid.Parse(SolicitudID);
                }
                catch
                {
                    SolID = new Guid("00000000-0000-0000-0000-000000000000");
                }
                spS.Prepare(tipo, SolID, null);  // listar usuarios

                System.Data.DataSet ds = spS.ToDataSet();

                List<Solicitante> ListS = new List<Solicitante>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Solicitante S = new Solicitante()
                    {
                        SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        SolicitanteID = Guid.Parse(dr["SolicitanteID"] != null && dr["SolicitanteID"] != DBNull.Value ? dr["SolicitanteID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0"),
                        EsEmpleado = Convert.ToInt16(dr["EsEmpleado"] != null && dr["EsEmpleado"] != DBNull.Value ? dr["EsEmpleado"].ToString() : "0"),
                        EsRepProcurador = Convert.ToBoolean(dr["EsRepProcurador"] != null && dr["EsRepProcurador"] != DBNull.Value ? dr["EsRepProcurador"].ToString() : "false"),
                        EsPorRepresentante = Convert.ToBoolean(dr["EsPorRepresentante"] != null && dr["EsPorRepresentante"] != DBNull.Value ? dr["EsPorRepresentante"].ToString() : "false"),
                        Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "0"),
                        CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "0"),
                        Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "0"),
                        NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"].ToString() : "0"),
                        NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"].ToString() : "0"),
                        Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"].ToString() : "0"),
                        Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"].ToString() : "0"),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"]),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"]),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"]),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"]),
                        Activo = Convert.ToInt16(dr["Activo"])
                    };

                    S.Entidad = new Entidad();
                    S.Entidad.EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : "0");
                    S.Entidad.Nombre = Convert.ToString(dr["Entidad"] != null && dr["Entidad"] != DBNull.Value ? dr["Entidad"].ToString() : "");

                    S.Municipio = new Municipio();
                    S.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "0");
                    S.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"].ToString() : "");
                    try
                    {
                        S.Localidad = new Localidad();
                        S.Localidad.LocalidadID = Convert.ToInt64(dr["LocalidadID"] != null && dr["LocalidadID"] != DBNull.Value ? dr["LocalidadID"].ToString() : "0");
                        S.Localidad.NombreLocalidad = Convert.ToString(dr["Localidad"] != null && dr["Localidad"] != DBNull.Value ? dr["Localidad"].ToString() : "");
                    }
                    catch (Exception e) { S.Localidad.LocalidadID = 0; S.Localidad.NombreLocalidad = ""; }
                    try
                    {
                        S.TipoVialidad = new TipoVialidad();
                        S.TipoVialidad.TipoVialidadID = Convert.ToInt32(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "0");
                        S.TipoVialidad.Nombre = Convert.ToString(dr["TipoVialidad"] != null && dr["TipoVialidad"] != DBNull.Value ? dr["TipoVialidad"].ToString() : "");
                    }
                    catch (Exception ex) { S.TipoVialidad.TipoVialidadID = 0; S.TipoVialidad.Nombre = ""; }

                    S.Domicilio = new Domicilio();
                    //Domicilio de la persona que puede cambiar con el tiempo
                    S.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    //Domicilio dado en la solicitud
                    S.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "0");
                    S.Domicilio.Entidad = new Entidad();
                    S.Domicilio.Entidad.EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : "0");
                    S.Domicilio.Entidad.Nombre = Convert.ToString(dr["Entidad"] != null && dr["Entidad"] != DBNull.Value ? dr["Entidad"].ToString() : "");

                    S.Domicilio.Municipio = new Municipio();
                    S.Domicilio.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "0");
                    S.Domicilio.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"].ToString() : "");

                    S.Domicilio.Localidad = new Localidad();
                    S.Domicilio.Localidad.LocalidadID = Convert.ToInt64(dr["LocalidadID"] != null && dr["LocalidadID"] != DBNull.Value ? dr["LocalidadID"].ToString() : "0");
                    S.Domicilio.TipoVialidad = new TipoVialidad();
                    S.Domicilio.TipoVialidad.TipoVialidadID = Convert.ToInt32(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "0");
                    S.Domicilio.TipoVialidad.Nombre = Convert.ToString(dr["TipoVialidad"] != null && dr["TipoVialidad"] != DBNull.Value && dr["TipoVialidad"].ToString() != string.Empty ? dr["TipoVialidad"].ToString() : "0");

                    S.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "0");
                    S.Domicilio.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "0");
                    S.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "0");

                    try
                    {
                        S.Domicilio.EsNuevaColonia = Convert.ToBoolean(dr["EsNuevaColonia"] != null && dr["EsNuevaColonia"] != DBNull.Value ? dr["EsNuevaColonia"].ToString() : "false");
                        S.Domicilio.ColoniaCapturada = "";
                        if (S.Domicilio.EsNuevaColonia)
                        {
                            S.Domicilio.ColoniaCapturada = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "0");
                        }

                    }
                    catch (Exception ex1) { }

                    S.Domicilio.CPVal = new CP();
                    S.Domicilio.CPVal.CodPos = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "0");
                    S.Domicilio.CPVal.Asenta = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "0");

                    S.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"].ToString() : "0");
                    S.Domicilio.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"].ToString() : "0");
                    S.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"].ToString() : "0");
                    S.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"].ToString() : "0");

                    S.Persona = new Persona();

                    S.Persona.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    S.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                    S.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    S.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    S.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    S.Persona.Correo = Convert.ToString(dr["CorreoPersona"] != null && dr["CorreoPersona"] != DBNull.Value ? dr["CorreoPersona"].ToString() : "");
                    S.Persona.TelefonoCel = Convert.ToString(dr["TelefonoPersona"] != null && dr["TelefonoPersona"] != DBNull.Value ? dr["TelefonoPersona"].ToString() : "");
                    S.Persona.FechaNacimiento = UtileriasBL.GetDateValue(dr["FechaNacimiento"] != null && dr["FechaNacimiento"] != DBNull.Value ? dr["FechaNacimiento"].ToString() : DateTime.Now.ToString());
                    S.Persona.EstadoCivil = new EstadoCivil();
                    S.Persona.EstadoCivil.EstadoCivilID = Convert.ToInt16(dr["EstadoCivilID"] != null && dr["EstadoCivilID"] != DBNull.Value ? dr["EstadoCivilID"].ToString() : "0");
                    S.Persona.EstadoCivil.Nombre = Convert.ToString(dr["EstadoCivil"] != null && dr["EstadoCivil"] != DBNull.Value ? dr["EstadoCivil"].ToString() : "0");
                    S.Persona.NombreOcupacion = Convert.ToString(dr["NombreOcupacion"] != null && dr["NombreOcupacion"] != DBNull.Value ? dr["NombreOcupacion"].ToString() : "");
                    S.Persona.Escolaridad = new Escolaridad();
                    S.Persona.Escolaridad.EscolaridadID = Convert.ToInt16(dr["EscolaridadID"] != null && dr["EscolaridadID"] != DBNull.Value ? dr["EscolaridadID"].ToString() : "0");
                    S.Persona.Escolaridad.Nombre = Convert.ToString(dr["Escolaridad"] != null && dr["Escolaridad"] != DBNull.Value ? dr["Escolaridad"].ToString() : "0");

                    S.Persona.Nacionalidad = new Nacionalidad();
                    S.Persona.Nacionalidad.NacionalidadID = Convert.ToInt16(dr["NacionalidadID"] != null && dr["NacionalidadID"] != DBNull.Value ? dr["NacionalidadID"].ToString() : "0");
                    S.Persona.Nacionalidad.Nombre = Convert.ToString(dr["Nacionalidad"] != null && dr["Nacionalidad"] != DBNull.Value ? dr["Nacionalidad"].ToString() : "0");

                    try
                    {

                        S.Persona.TipoIdentificacion = new TipoIdentificacion();
                        S.Persona.TipoIdentificacion.TipoIdentificacionID = Convert.ToInt16(dr["TipoIdentificacionID"] != null && dr["TipoIdentificacionID"] != DBNull.Value ? dr["TipoIdentificacionID"].ToString() : "0");
                        S.Persona.TipoIdentificacion.Nombre = Convert.ToString(dr["TipoIdentificacion"] != null && dr["TipoIdentificacion"] != DBNull.Value ? dr["TipoIdentificacion"].ToString() : "0");

                        S.Persona.NumeroIdentificacion = Convert.ToString(dr["NumeroIdentificacion"] != null && dr["NumeroIdentificacion"] != DBNull.Value ? dr["NumeroIdentificacion"].ToString() : "0");



                        RepresentanteSolicitudBL RBL = new RepresentanteSolicitudBL();
                        RepresentanteSolicitud RS = RBL.GetRepBySolicitudID(S.SolicitudID.ToString(), S.Persona.PersonaID.ToString(), 1);
                        S.Persona.Representante = new Representante();
                        S.Persona.Representante = RS.Representante;
                    }
                    catch (Exception ex)
                    {
                        //S.Persona.Representante = new Representante();
                    }
                    //S.Persona.Buzon = new Buzon();
                    //S.Persona.Buzon.Usuario = Convert.ToString(dr["UsuarioBuzonPersona"] != null && dr["UsuarioBuzonPersona"] != DBNull.Value ? dr["UsuarioBuzonPersona"].ToString() : "");
                    //S.Persona.Buzon.Psw = Convert.ToString(dr["PswBuzonPersona"] != null && dr["PswBuzonPersona"] != DBNull.Value ? dr["PswBuzonPersona"].ToString() : "");

                    S.Empresa = new Empresa();
                    S.Empresa.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    S.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                    S.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");
                    S.Empresa.NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"].ToString() : "");
                    S.Empresa.Correo = Convert.ToString(dr["CorreoEmpresa"] != null && dr["CorreoEmpresa"] != DBNull.Value ? dr["CorreoEmpresa"].ToString() : "");
                    S.Empresa.Telefono = Convert.ToString(dr["TelefonoEmpresa"] != null && dr["TelefonoEmpresa"] != DBNull.Value ? dr["TelefonoEmpresa"].ToString() : "");
                    S.Empresa.RegimenJuridico = new RegimenJuridico();
                    S.Empresa.RamaEmpresa = new RamaEmpresa();
                    S.Empresa.GiroEmpresa = new GiroEmpresa();
                    S.Empresa.RegimenJuridico.RegimenJuridicoID = Convert.ToInt64(dr["RegimenJuridicoID"] != null && dr["RegimenJuridicoID"] != DBNull.Value ? dr["RegimenJuridicoID"].ToString() : "0");
                    S.Empresa.RegimenJuridico.Nombre = Convert.ToString(dr["RegimenJuridico"] != null && dr["RegimenJuridico"] != DBNull.Value ? dr["RegimenJuridico"].ToString() : "");
                    S.Empresa.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"].ToString() : "0");
                    S.Empresa.RamaEmpresa.Nombre = Convert.ToString(dr["RamaEmpresa"] != null && dr["RamaEmpresa"] != DBNull.Value ? dr["RamaEmpresa"].ToString() : "");

                    S.Empresa.GiroEmpresa.GiroEmpresaID = Convert.ToInt16(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"].ToString() : "0");
                    S.Empresa.GiroEmpresa.Nombre = Convert.ToString(dr["GiroEmpresa"] != null && dr["GiroEmpresa"] != DBNull.Value ? dr["GiroEmpresa"].ToString() : "");

                    try
                    {
                        if (S.TipoPersonaID == 1)
                        {
                            S.Persona.Buzon = new Buzon();
                            S.Persona.Buzon.Usuario = Convert.ToString(dr["UsuarioBuzonPersona"] != null && dr["UsuarioBuzonPersona"] != DBNull.Value ? dr["UsuarioBuzonPersona"].ToString() : "");
                            S.Persona.Buzon.Psw = Convert.ToString(dr["PswBuzonPersona"] != null && dr["PswBuzonPersona"] != DBNull.Value ? dr["PswBuzonPersona"].ToString() : "");

                        }
                        else
                        {
                            S.Empresa.Buzon = new Buzon();
                            S.Empresa.Buzon.Usuario = Convert.ToString(dr["UsuarioBuzonEmpresa"] != null && dr["UsuarioBuzonEmpresa"] != DBNull.Value ? dr["UsuarioBuzonEmpresa"].ToString() : "");
                            S.Empresa.Buzon.Psw = Convert.ToString(dr["PswBuzonEmpresa"] != null && dr["PswBuzonEmpresa"] != DBNull.Value ? dr["PswBuzonEmpresa"].ToString() : "");

                            try
                            {
                                RepresentanteSolicitudBL RBL = new RepresentanteSolicitudBL();
                                RepresentanteSolicitud RS = RBL.GetRepBySolicitudID(S.SolicitudID.ToString(), S.Empresa.EmpresaID.ToString(), 1);
                                S.Empresa.Representante = new Representante();
                                S.Empresa.Representante = RS.Representante;
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                    }
                    catch (Exception ex) { }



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


        public bool AddEntity(Solicitante solicitante)
        {
            bool result = false;
            ResourceAccess.Procedures.uspSolicitante spS = new ResourceAccess.Procedures.uspSolicitante();
            if (solicitante != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spS.UseTransaction = true;
                    spS.ActiveTransaction = tran;
                    spS.Prepare(action, solicitante.SolicitudID, solicitante.SolicitanteID, solicitante.TipoPersonaID,
                        solicitante.EsEmpleado, solicitante.EsRepProcurador, solicitante.EsPorRepresentante,
                        solicitante.Domicilio != null ? solicitante.Domicilio.DomicilioID : 0,
                        solicitante.Domicilio != null && solicitante.Domicilio.Entidad != null ? solicitante.Domicilio.Entidad.EntidadID : "0",
                        solicitante.Domicilio != null && solicitante.Domicilio.Municipio != null ? solicitante.Domicilio.Municipio.MunicipioID : "0",
                        solicitante.Domicilio != null && solicitante.Domicilio.Localidad != null ? solicitante.Domicilio.Localidad.LocalidadID : 0,
                        solicitante.Domicilio != null && solicitante.Domicilio.Calle != null ? solicitante.Domicilio.Calle : "",
                        solicitante.Domicilio != null && solicitante.Domicilio.TipoVialidad != null ? solicitante.Domicilio.TipoVialidad.TipoVialidadID : 0,
                        solicitante.Domicilio != null && solicitante.Domicilio.CP != null ? solicitante.Domicilio.CP : "",
                        solicitante.Domicilio != null && solicitante.Domicilio.Colonia != null ? solicitante.Domicilio.Colonia : "",
                        solicitante.Domicilio != null ? solicitante.Domicilio.EsNuevaColonia : false,
                        solicitante.Domicilio != null && solicitante.Domicilio.NumeroExterior != null ? solicitante.Domicilio.NumeroExterior : "",
                        solicitante.Domicilio != null && solicitante.Domicilio.NumeroInterior != null ? solicitante.Domicilio.NumeroInterior : "",
                        solicitante.Domicilio != null && solicitante.Domicilio.ReferenciaCalles != null ? solicitante.Domicilio.ReferenciaCalles : "",
                        solicitante.Domicilio != null && solicitante.Domicilio.Latitud != null ? solicitante.Domicilio.Latitud : "",
                        solicitante.Domicilio != null && solicitante.Domicilio.Longitud != null ? solicitante.Domicilio.Longitud : "",

                        solicitante.UsuarioCaptura, solicitante.FechaCaptura,
                        solicitante.UsuarioModifico, solicitante.FechaModifico, solicitante.Activo);

                    spS.Execute();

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

        /*
        public Usuario GetEntityByID(Int64 EntityID)
        {
            throw new NotImplementedException();
        }

        */

        public bool UpdateEntity(Solicitante solicitante)
        {
            bool result = false;
            ResourceAccess.Procedures.uspSolicitante spS = new ResourceAccess.Procedures.uspSolicitante();
            if (solicitante != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spS.UseTransaction = true;
                    spS.ActiveTransaction = tran;
                    spS.Prepare(action, solicitante.SolicitudID, solicitante.SolicitanteID, solicitante.TipoPersonaID,
                        solicitante.EsEmpleado, solicitante.EsRepProcurador, solicitante.EsPorRepresentante,
                        solicitante.Domicilio != null ? solicitante.Domicilio.DomicilioID : 0,
                        solicitante.Domicilio != null && solicitante.Domicilio.Entidad != null ? solicitante.Domicilio.Entidad.EntidadID : "0",
                        solicitante.Domicilio != null && solicitante.Domicilio.Municipio != null ? solicitante.Domicilio.Municipio.MunicipioID : "0",
                        solicitante.Domicilio != null && solicitante.Domicilio.Localidad != null ? solicitante.Domicilio.Localidad.LocalidadID : 0,
                        solicitante.Domicilio != null && solicitante.Domicilio.Calle != null ? solicitante.Domicilio.Calle : "",
                        solicitante.Domicilio != null && solicitante.Domicilio.TipoVialidad != null ? solicitante.Domicilio.TipoVialidad.TipoVialidadID : 0,
                        solicitante.Domicilio != null && solicitante.Domicilio.CP != null ? solicitante.Domicilio.CP : "",
                        solicitante.Domicilio != null && solicitante.Domicilio.Colonia != null ? solicitante.Domicilio.Colonia : "",
                        solicitante.Domicilio != null ? solicitante.Domicilio.EsNuevaColonia : false,
                        solicitante.Domicilio != null && solicitante.Domicilio.NumeroExterior != null ? solicitante.Domicilio.NumeroExterior : "",
                        solicitante.Domicilio != null && solicitante.Domicilio.NumeroInterior != null ? solicitante.Domicilio.NumeroInterior : "",
                        solicitante.Domicilio != null && solicitante.Domicilio.ReferenciaCalles != null ? solicitante.Domicilio.ReferenciaCalles : "",
                        solicitante.Domicilio != null && solicitante.Domicilio.Latitud != null ? solicitante.Domicilio.Latitud : "",
                        solicitante.Domicilio != null && solicitante.Domicilio.Longitud != null ? solicitante.Domicilio.Longitud : "",

                        null, null,
                        solicitante.UsuarioModifico, solicitante.FechaModifico, solicitante.Activo);


                    spS.Execute();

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

        public bool DeleteEntity(Solicitante solicitante)
        {
            bool result = false;
            ResourceAccess.Procedures.uspSolicitante spS = new ResourceAccess.Procedures.uspSolicitante();
            if (solicitante != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spS.UseTransaction = true;
                    spS.ActiveTransaction = tran;
                    spS.Prepare(action, solicitante.SolicitudID, solicitante.SolicitanteID);

                    spS.Execute();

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
