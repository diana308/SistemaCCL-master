using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;
using CCL.ResourceAccess;

namespace CCL.BusinessLogic
{
    public class SolicitudTemporalBL: SolicitudTemporal
    {
        public List<SolicitudTemporal> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspSolicitudTemporal spST = new ResourceAccess.Procedures.uspSolicitudTemporal();

            try
            {
                #region Consultar el listado de SolicitudTemporal


                spST.UseTransaction = false;

                spST.Prepare(tipo, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null);  // listar grupos vulnerables

                System.Data.DataSet ds = spST.ToDataSet();

                List<SolicitudTemporal> ListST = new List<SolicitudTemporal>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    SolicitudTemporal ST = new SolicitudTemporal()
                    {
                            SolicitudTemporalID = Convert.ToInt64(dr["SolicitudTemporalID"] != null && dr["SolicitudTemporalID"] != DBNull.Value ? dr["SolicitudTemporalID"] : 0),
                            ClaveSolicitante = Convert.ToString(dr["ClaveSolicitante"] != null && dr["ClaveSolicitante"] != DBNull.Value ? dr["ClaveSolicitante"] : ""),
                            RazonSocialSolicitante = Convert.ToString(dr["RazonSocialSolicitante"] != null && dr["RazonSocialSolicitante"] != DBNull.Value ? dr["RazonSocialSolicitante"] : ""),
                            NombreSolicitante = Convert.ToString(dr["NombreSolicitante"] != null && dr["NombreSolicitante"] != DBNull.Value ? dr["NombreSolicitante"] : ""),
                            PrimerApellidoSolicitante = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : ""),
                            SegundoApellidoSolicitante = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : ""),
                            Genero = Convert.ToString(dr["Genero"] != null && dr["Genero"] != DBNull.Value ? dr["Genero"] : ""),
                            Telefono = Convert.ToString(dr["Telefono"] != null && dr["Telefono"] != DBNull.Value ? dr["Telefono"] : ""),
                            Correo = Convert.ToString(dr["Correo"] != null && dr["Correo"] != DBNull.Value ? dr["Correo"] : ""),
                        //CPSolicitante = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"] : ""),
                            //LocalidadSolicitante = Convert.ToString(dr["LocalidadSolicitante"] != null && dr["LocalidadSolicitante"] != DBNull.Value ? dr["LocalidadSolicitante"] : ""),
                            ColoniaSolicitante = Convert.ToString(dr["ColoniaSolicitante"] != null && dr["ColoniaSolicitante"] != DBNull.Value ? dr["ColoniaSolicitante"] : ""),
                            CalleSolicitante = Convert.ToString(dr["CalleSolicitante"] != null && dr["CalleSolicitante"] != DBNull.Value ? dr["CalleSolicitante"] : ""),
                            NumeroExteriorSolicitante = Convert.ToString(dr["NumeroExteriorSolicitante"] != null && dr["NumeroExteriorSolicitante"] != DBNull.Value ? dr["NumeroExteriorSolicitante"] : ""),
                            NumeroInteriorSolicitante = Convert.ToString(dr["NumeroInteriorSolicitante"] != null && dr["NumeroInteriorSolicitante"] != DBNull.Value ? dr["NumeroInteriorSolicitante"] : ""),
                            ClaveContraparte = Convert.ToString(dr["ClaveContraparte"] != null && dr["ClaveContraparte"] != DBNull.Value ? dr["ClaveContraparte"] : ""),
                            RazonSocialContraparte = Convert.ToString(dr["RazonSocialContraparte"] != null && dr["RazonSocialContraparte"] != DBNull.Value ? dr["RazonSocialContraparte"] : ""),

                        //CPContraparte = Convert.ToString(dr["CPContraparte"] != null && dr["CPContraparte"] != DBNull.Value ? dr["CPContraparte"] : ""),
                            //LocalidadContraparte = Convert.ToString(dr["LocalidadContraparte"] != null && dr["LocalidadContraparte"] != DBNull.Value ? dr["LocalidadContraparte"] : ""),
                            ColoniaContraparte = Convert.ToString(dr["ColoniaContraparte"] != null && dr["ColoniaContraparte"] != DBNull.Value ? dr["ColoniaContraparte"] : ""),
                            CalleContraparte = Convert.ToString(dr["CalleContraparte"] != null && dr["CalleContraparte"] != DBNull.Value ? dr["CalleContraparte"] : ""),
                            NumeroExteriorContraparte = Convert.ToString(dr["NumeroExteriorContraparte"] != null && dr["NumeroExteriorContraparte"] != DBNull.Value ? dr["NumeroExteriorContraparte"] : ""),
                            NumeroInteriorContraparte = Convert.ToString(dr["NumeroInteriorContraparte"] != null && dr["NumeroInteriorContraparte"] != DBNull.Value ? dr["NumeroInteriorContraparte"] : ""),

                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0)
                };
                    ST.Escolaridad = new Escolaridad();
                    ST.Escolaridad.EscolaridadID = Convert.ToInt16(dr["EscolaridadID"] != null && dr["EscolaridadID"] != DBNull.Value ? dr["EscolaridadID"] : 0);
                    ST.Escolaridad.Nombre = Convert.ToString(dr["NombreEscolaridad"] != null && dr["NombreEscolaridad"] != DBNull.Value ? dr["NombreEscolaridad"] : 0);

                    ST.Nacionalidad = new Nacionalidad();
                    //ST.Nacionalidad.NacionalidadID = Convert.ToInt32(dr["NacionalidadID"] != null && dr["NacionalidadID"] != DBNull.Value ? dr["NacionalidadID"] : 0);
                    ST.Nacionalidad.Nombre = Convert.ToString(dr["NombreNacionalidad"] != null && dr["NombreNacionalidad"] != DBNull.Value ? dr["NombreNacionalidad"] : "");

                    ST.GrupoVulnerable = new GrupoVulnerable();
                    ST.GrupoVulnerable.GrupoVulnerableID = Convert.ToInt16(dr["GrupoVulnerableID"] != null && dr["GrupoVulnerableID"] != DBNull.Value ? dr["GrupoVulnerableID"] : 0);
                    ST.GrupoVulnerable.Nombre = Convert.ToString(dr["NombreGrupoVulnerable"] != null && dr["NombreGrupoVulnerable"] != DBNull.Value ? dr["NombreGrupoVulnerable"] : "");

                    ST.Ocupacion = new Ocupacion();
                    ST.Ocupacion.OcupacionID = Convert.ToInt16(dr["OcupacionID"] != null && dr["OcupacionID"] != DBNull.Value ? dr["OcupacionID"] : 0);
                    ST.Ocupacion.Nombre = Convert.ToString(dr["NombreOcupacion"] != null && dr["NombreOcupacion"] != DBNull.Value ? dr["NombreOcupacion"] : "");
                    
                    ST.CPSolicitante = new CP();
                    ST.CPSolicitante.Codigo = Convert.ToString(dr["CodigoSolicitante"] != null && dr["CodigoSolicitante"] != DBNull.Value ? dr["CodigoSolicitante"] : "");
                    
                    ST.MunicipioSolicitante = new Municipio();
                    ST.MunicipioSolicitante.MunicipioID = Convert.ToString(dr["MunicipioSolicitante"] != null && dr["MunicipioSolicitante"] != DBNull.Value ? dr["MunicipioSolicitante"] : "");
                    ST.MunicipioSolicitante.Nombre = Convert.ToString(dr["NombreMunicipioSolicitante"] != null && dr["NombreMunicipioSolicitante"] != DBNull.Value ? dr["NombreMunicipioSolicitante"] : "");

                    ST.LocalidadSolicitante = new Localidad();
                    ST.LocalidadSolicitante.LocalidadID = Convert.ToInt64(dr["LocalidadSolicitanteID"] != null && dr["LocalidadSolicitanteID"] != DBNull.Value ? dr["LocalidadSolicitanteID"] : 0);
                    ST.LocalidadSolicitante.NombreLocalidad = Convert.ToString(dr["NombreLocalidadSolicitante"] != null && dr["NombreLocalidadSolicitante"] != DBNull.Value ? dr["NombreLocalidadSolicitante"] : "");

                    ST.TipoVialidadSolicitante = new TipoVialidad();
                    //ST.TipoVialidadSolicitante.TipoVialidadSolicitanteID = Convert.ToInt32(dr["TipoVialidadSolicitanteID"] != null && dr["TipoVialidadSolicitanteID"] != DBNull.Value ? dr["TipoVialidadSolicitanteID"] : 0);
                    ST.TipoVialidadSolicitante.Nombre = Convert.ToString(dr["NombreTipoVialidadSolicitante"] != null && dr["NombreTipoVialidadSolicitante"] != DBNull.Value ? dr["NombreTipoVialidadSolicitante"] : 0);

                    ST.CPContraparte = new CP();
                    ST.CPContraparte.Codigo = Convert.ToString(dr["CodigoContraparte"] != null && dr["CodigoContraparte"] != DBNull.Value ? dr["CodigoContraparte"] : "");

                    ST.MunicipioContraparte = new Municipio();
                    ST.MunicipioContraparte.MunicipioID = Convert.ToString(dr["MunicipioContraparte"] != null && dr["MunicipioContraparte"] != DBNull.Value ? dr["MunicipioContraparte"] : "");
                    ST.MunicipioContraparte.Nombre = Convert.ToString(dr["NombreMunicipioContraparte"] != null && dr["NombreMunicipioContraparte"] != DBNull.Value ? dr["NombreMunicipioContraparte"] : "");

                    //ST.LocalidadContraparte = new Localidad();
                    //ST.LocalidadContraparte.LocalidadID = Convert.ToInt64(dr["LocalidadIDContraparte"] != null && dr["LocalidadIDContraparte"] != DBNull.Value ? dr["LocalidadIDContraparte"] : 0);
                    //ST.LocalidadContraparte.NombreLocalidad = Convert.ToString(dr["NombreLocalidadContraparte"] != null && dr["NombreLocalidadContraparte"] != DBNull.Value ? dr["NombreLocalidadContraparte"] : "");

                    ST.TipoVialidadContraparte = new TipoVialidad();
                   //ST.TipoVialidadContraparte.TipoVialidadIDContraparte = Convert.ToInt16(dr["TipoVialidadIDContraparte"] != null && dr["TipoVialidadIDContraparte"] != DBNull.Value ? dr["TipoVialidadIDContraparte"] : 0);
                    ST.TipoVialidadContraparte.Nombre = Convert.ToString(dr["NombreTipoVialidadContraparte"] != null && dr["NombreTipoVialidadContraparte"] != DBNull.Value ? dr["NombreTipoVialidadContraparte"] : 0);

                    ST.RamaEmpresa = new RamaEmpresa();
                    ST.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"] : 0);
                    ST.RamaEmpresa.Nombre = Convert.ToString(dr["NombreRamaEmpresa"] != null && dr["NombreRamaEmpresa"] != DBNull.Value ? dr["NombreRamaEmpresa"] : 0);

                    ST.GiroEmpresa = new GiroEmpresa();
                    ST.GiroEmpresa.GiroEmpresaID = Convert.ToInt32(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"] : 0);
                    ST.GiroEmpresa.Nombre = Convert.ToString(dr["NombreGiroEmpresa"] != null && dr["NombreGiroEmpresa"] != DBNull.Value ? dr["NombreGiroEmpresa"] : 0);


                    ListST.Add(ST);
            }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListST;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spST != null)
                {
                    spST.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spST.Dispose();
                }
            }
        }

        public Int64 AddEntity(SolicitudTemporal solicitudTemporal)
        {
            Int64 ResultID = 0;
            ResourceAccess.Procedures.uspSolicitudTemporal spST = new ResourceAccess.Procedures.uspSolicitudTemporal();

            if (solicitudTemporal != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spST.UseTransaction = false;
                    spST.ActiveTransaction = tran;
                    spST.Prepare(
                                  action,
                                  null,
                                  solicitudTemporal.ClaveSolicitante,
                                  solicitudTemporal.NombreSolicitante,
                                  solicitudTemporal.PrimerApellidoSolicitante,
                                  solicitudTemporal.SegundoApellidoSolicitante,
                                  solicitudTemporal.RazonSocialSolicitante,
                                  solicitudTemporal.NombreComercialSolicitante,
                                  solicitudTemporal.Genero,
                                  solicitudTemporal.Telefono,
                                  solicitudTemporal.Correo,
                                  solicitudTemporal.Escolaridad != null ? solicitudTemporal.Escolaridad.EscolaridadID : 0,
                                  solicitudTemporal.Nacionalidad != null ? solicitudTemporal.Nacionalidad.NacionalidadID : 0,
                                  solicitudTemporal.GrupoVulnerable != null ? solicitudTemporal.GrupoVulnerable.GrupoVulnerableID : 0,
                                  solicitudTemporal.Ocupacion != null ? solicitudTemporal.Ocupacion.OcupacionID : 0,
                                  solicitudTemporal.EntidadSolicitante != null ? solicitudTemporal.EntidadSolicitante.EntidadID : "",
                                  solicitudTemporal.MunicipioSolicitante != null ? solicitudTemporal.MunicipioSolicitante.MunicipioID : "",
                                  solicitudTemporal.LocalidadSolicitante != null ? solicitudTemporal.LocalidadSolicitante.LocalidadID : 0,  
                                  solicitudTemporal.CPSol,
                                  solicitudTemporal.ColoniaSolicitante,
                                  solicitudTemporal.TipoVialidadSolicitante != null ? solicitudTemporal.TipoVialidadSolicitante.TipoVialidadID : 0,
                                  solicitudTemporal.CalleSolicitante,
                                  solicitudTemporal.NumeroExteriorSolicitante,
                                  solicitudTemporal.NumeroInteriorSolicitante,
                                  solicitudTemporal.ReferenciaSolicitante,
                                  solicitudTemporal.ModoConflicto,
                                  solicitudTemporal.FechaConflicto,
                                  solicitudTemporal.LugarConflicto,
                                  solicitudTemporal.ClaveContraparte,
                                  solicitudTemporal.RazonSocialContraparte,
                                  solicitudTemporal.NombreComercialContraparte,
                                  solicitudTemporal.NombreContraparte,
                                  solicitudTemporal.PrimerApellidoContraparte,
                                  solicitudTemporal.SegundoApellidoContraparte,
                                  solicitudTemporal.Rama != null ? solicitudTemporal.Rama.RamaEmpresaID : 0,
                                  solicitudTemporal.Giro != null ? solicitudTemporal.Giro.GiroEmpresaID : 0,
                                  solicitudTemporal.EntidadContraparte != null ? solicitudTemporal.EntidadContraparte.EntidadID : "",
                                  solicitudTemporal.MunicipioContraparte != null ? solicitudTemporal.MunicipioContraparte.MunicipioID : "",
                                  solicitudTemporal.LocalidadContraparte != null ? solicitudTemporal.LocalidadContraparte.LocalidadID : 0,
                                  solicitudTemporal.CPContra,
                                  solicitudTemporal.ColoniaContraparte,
                                  solicitudTemporal.TipoVialidadContraparte != null ? solicitudTemporal.TipoVialidadContraparte.TipoVialidadID : 0,
                                  solicitudTemporal.CalleContraparte,
                                  solicitudTemporal.NumeroExteriorContraparte,
                                  solicitudTemporal.NumeroInteriorContraparte,
                                  solicitudTemporal.ReferenciaContraparte,
                                  solicitudTemporal.UsuarioCaptura,
                                  DateTime.Now,
                                  solicitudTemporal.UsuarioCaptura,
                                  DateTime.Now,
                                  Activo,
                                  SedeID
                                  );
                    spST.Execute();
                    ResultID = Int64.Parse(spST.Parameters["ResultID"].Value.ToString());
                    //tran.Commit();
                    //result = true;
                }
                catch (Exception ex)
                {
                    //if (tran != null)
                    //{
                    //    tran.Rollback();
                    //}

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                }
                finally
                {
                    //if (tran != null)
                    //{
                    //    tran.Dispose();
                    //    tran = null;
                    //}
                    if (spST != null)
                    {
                        spST.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spST.Dispose();
                    }
                }
            }

            return ResultID;
        }


        public bool UpdateEntity(SolicitudTemporal solicitudTemporal)
        {
            bool result = false;

            ResourceAccess.Procedures.uspSolicitudTemporal spST = new ResourceAccess.Procedures.uspSolicitudTemporal();

            if (solicitudTemporal != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spST.UseTransaction = true;
                    spST.ActiveTransaction = tran;
                    spST.Prepare(
                                  action,
                                  solicitudTemporal.SolicitudTemporalID,
                                  solicitudTemporal.ClaveSolicitante,
                                  solicitudTemporal.NombreSolicitante,
                                  solicitudTemporal.PrimerApellidoSolicitante,
                                  solicitudTemporal.SegundoApellidoSolicitante,
                                  solicitudTemporal.RazonSocialSolicitante,
                                  solicitudTemporal.NombreComercialSolicitante,
                                   solicitudTemporal.Genero,
                                  solicitudTemporal.Telefono,
                                  solicitudTemporal.Correo,
                                  solicitudTemporal.Escolaridad.EscolaridadID,
                                  solicitudTemporal.Nacionalidad.NacionalidadID,
                                  solicitudTemporal.GrupoVulnerable.GrupoVulnerableID,
                                  solicitudTemporal.Ocupacion.OcupacionID,
                                  solicitudTemporal.EntidadSolicitante,
                                  solicitudTemporal.MunicipioSolicitante.MunicipioID,
                                  solicitudTemporal.LocalidadSolicitante,
                                  solicitudTemporal.CPSol,
                                  solicitudTemporal.ColoniaSolicitante,
                                  solicitudTemporal.TipoVialidadSolicitante.TipoVialidadID,
                                  solicitudTemporal.CalleSolicitante,
                                  solicitudTemporal.NumeroExteriorSolicitante,
                                  solicitudTemporal.NumeroInteriorSolicitante,
                                  solicitudTemporal.ReferenciaSolicitante,
                                  solicitudTemporal.ModoConflicto,
                                  solicitudTemporal.FechaConflicto,
                                  solicitudTemporal.LugarConflicto,
                                  solicitudTemporal.ClaveContraparte,
                                  solicitudTemporal.RazonSocialContraparte,
                                  solicitudTemporal.RamaEmpresa.RamaEmpresaID,
                                  solicitudTemporal.NombreContraparte,
                                  solicitudTemporal.PrimerApellidoContraparte,
                                  solicitudTemporal.SegundoApellidoContraparte,
                                  solicitudTemporal.Rama != null ? solicitudTemporal.Rama.RamaEmpresaID : 0,
                                  solicitudTemporal.GiroEmpresa.GiroEmpresaID,
                                  solicitudTemporal.EntidadContraparte,
                                  solicitudTemporal.MunicipioContraparte.MunicipioID,
                                  solicitudTemporal.LocalidadContraparte,
                                  solicitudTemporal.CPContra,
                                  solicitudTemporal.ColoniaContraparte,
                                  solicitudTemporal.TipoVialidadContraparte.TipoVialidadID,
                                  solicitudTemporal.CalleContraparte,
                                  solicitudTemporal.NumeroExteriorContraparte,
                                  solicitudTemporal.NumeroInteriorContraparte,
                                  solicitudTemporal.ReferenciaContraparte,
                                  null,
                                  null,
                                  solicitudTemporal.UsuarioModifico,
                                  DateTime.Now,
                                  null,
                                  solicitudTemporal.SedeID
                        );
                    spST.Execute();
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
                    if (spST != null)
                    {
                        spST.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spST.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(SolicitudTemporal solicitudTemporal)
        {
            bool result = false;
            ResourceAccess.Procedures.uspSolicitudTemporal spST = new ResourceAccess.Procedures.uspSolicitudTemporal();

            if (solicitudTemporal != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;
                    
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spST.UseTransaction = true;
                    spST.ActiveTransaction = tran;
                    spST.Prepare(action, solicitudTemporal.SolicitudTemporalID, solicitudTemporal.UsuarioModifico, DateTime.Now);
                    spST.Execute();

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
                    if (spST != null)
                    {
                        spST.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spST.Dispose();
                    }
                }
            }

            return result;
        }

    }
}