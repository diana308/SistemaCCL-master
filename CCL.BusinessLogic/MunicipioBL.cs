using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class MunicipioBL : Municipio
    {
        public List<Municipio> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspMunicipio spMun = new ResourceAccess.Procedures.uspMunicipio();
            try
            {
                #region Consultar el listado de Muncipios
                                
                spMun.UseTransaction = false;

                spMun.Prepare(tipo, null);  // listar grupos vulnerables

                System.Data.DataSet ds = spMun.ToDataSet();

                List<Municipio> ListMun = new List<Municipio>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Municipio M =
                       new Municipio()
                       {
                           MunicipioID = Convert.ToString(dr["MunicipioID"]),
                           Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : ""),
                           EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : ""),
                           CabID = Convert.ToString(dr["CabID"] != null && dr["CabID"] != DBNull.Value ? dr["CabID"].ToString() : ""),
                           Cabecera = Convert.ToString(dr["Cabecera"] != null && dr["Cabecera"] != DBNull.Value ? dr["Cabecera"].ToString() : ""),
                           PTot = Convert.ToInt32(dr["PTot"] != null && dr["PTot"] != DBNull.Value ? dr["PTot"].ToString() : "0"),
                           PMas = Convert.ToInt32(dr["PMas"] != null && dr["PMas"] != DBNull.Value ? dr["PMas"].ToString() : "0"),
                           PFem = Convert.ToInt32(dr["PFem"] != null && dr["PFem"] != DBNull.Value ? dr["PFem"].ToString() : "0"),
                           VTot = Convert.ToInt32(dr["VTot"] != null && dr["VTot"] != DBNull.Value ? dr["VTot"].ToString() : "0"),
                           VersionRegistro = Convert.ToInt32(dr["VersionRegistro"] != null && dr["VersionRegistro"] != DBNull.Value ? dr["VersionRegistro"].ToString() : "0"),
                           EstatusRegistro = Convert.ToBoolean(dr["EstatusRegistro"] != null && dr["EstatusRegistro"] != DBNull.Value ? dr["EstatusRegistro"].ToString() : "false"),
                           UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                           FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                           UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                           FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                           Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),

                       };

                    M.SedeMunicipio = new SedeMunicipio();
                    M.SedeMunicipio.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");

                    ListMun.Add(M);
                    
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListMun;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spMun != null)
                {
                    spMun.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spMun.Dispose();
                }

            }




        }

        public Municipio[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspMunicipio spMun = new ResourceAccess.Procedures.uspMunicipio();
            try
            {
                #region Consultar el listado de Municipios
                                
                spMun.UseTransaction = false;

                spMun.Prepare(tipo, null);  // listar grupos vulnerables

                System.Data.DataSet ds = spMun.ToDataSet();

                Municipio[] ListM = new Municipio[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    
                  Municipio M =
                        new Municipio()
                        {
                            MunicipioID = Convert.ToString(dr["MunicipioID"]),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : ""),
                            EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : ""),
                            CabID = Convert.ToString(dr["CabID"] != null && dr["CabID"] != DBNull.Value ? dr["CabID"].ToString() : ""),
                            Cabecera = Convert.ToString(dr["Cabecera"] != null && dr["Cabecera"] != DBNull.Value ? dr["Cabecera"].ToString() : ""),
                            PTot = Convert.ToInt32(dr["PTot"] != null && dr["PTot"] != DBNull.Value ? dr["PTot"].ToString() : "0"),
                            PMas = Convert.ToInt32(dr["PMas"] != null && dr["PMas"] != DBNull.Value ? dr["PMas"].ToString() : "0"),
                            PFem = Convert.ToInt32(dr["PFem"] != null && dr["PFem"] != DBNull.Value ? dr["PFem"].ToString() : "0"),
                            VTot = Convert.ToInt32(dr["VTot"] != null && dr["VTot"] != DBNull.Value ? dr["VTot"].ToString() : "0"),
                            VersionRegistro = Convert.ToInt32(dr["VersionRegistro"] != null && dr["VersionRegistro"] != DBNull.Value ? dr["VersionRegistro"].ToString() : "0"),
                            EstatusRegistro = Convert.ToBoolean(dr["EstatusRegistro"] != null && dr["EstatusRegistro"] != DBNull.Value ? dr["EstatusRegistro"].ToString() : "false"),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),

                        };

                    M.SedeMunicipio = new SedeMunicipio();
                    M.SedeMunicipio.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");

                    ListM[i] = M;
                    i += 1;
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListM;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spMun != null)
                {
                    spMun.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spMun.Dispose();
                }

            }




        }


        public Municipio[] GetMunicipioByEntidadCatVal(string EntidadID)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspMunicipio spMun = new ResourceAccess.Procedures.uspMunicipio();
            try
            {
                #region Consultar el listado de Municipios


                
                spMun.UseTransaction = false;

                spMun.Prepare(tipo, EntidadID, null, null);  // listar grupos vulnerables

                System.Data.DataSet ds = spMun.ToDataSet();

                Municipio[] ListM = new Municipio[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {

                    Municipio M =
                          new Municipio()
                          {
                              MunicipioID = Convert.ToString(dr["MunicipioID"]),
                              Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : ""),
                              EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : ""),
                              CabID = Convert.ToString(dr["CabID"] != null && dr["CabID"] != DBNull.Value ? dr["CabID"].ToString() : ""),
                              Cabecera = Convert.ToString(dr["Cabecera"] != null && dr["Cabecera"] != DBNull.Value ? dr["Cabecera"].ToString() : ""),
                              PTot = Convert.ToInt32(dr["PTot"] != null && dr["PTot"] != DBNull.Value ? dr["PTot"].ToString() : "0"),
                              PMas = Convert.ToInt32(dr["PMas"] != null && dr["PMas"] != DBNull.Value ? dr["PMas"].ToString() : "0"),
                              PFem = Convert.ToInt32(dr["PFem"] != null && dr["PFem"] != DBNull.Value ? dr["PFem"].ToString() : "0"),
                              VTot = Convert.ToInt32(dr["VTot"] != null && dr["VTot"] != DBNull.Value ? dr["VTot"].ToString() : "0"),
                              VersionRegistro = Convert.ToInt32(dr["VersionRegistro"] != null && dr["VersionRegistro"] != DBNull.Value ? dr["VersionRegistro"].ToString() : "0"),
                              EstatusRegistro = Convert.ToBoolean(dr["EstatusRegistro"] != null && dr["EstatusRegistro"] != DBNull.Value ? dr["EstatusRegistro"].ToString() : "false"),
                              UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                              FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                              UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                              FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                              Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),

                          };

                    M.SedeMunicipio = new SedeMunicipio();
                    M.SedeMunicipio.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");

                    ListM[i] = M;
                    i += 1;
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListM;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spMun != null)
                {
                    spMun.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spMun.Dispose();
                }

            }




        }

        public Municipio GetMunicipioByID(string MunicipioID)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspMunicipio spMun = new ResourceAccess.Procedures.uspMunicipio();
            try
            {
                #region Consultar el listado de Municipios


               
                spMun.UseTransaction = false;

                spMun.Prepare(tipo, null, MunicipioID, null);  // listar grupos vulnerables

                System.Data.DataSet ds = spMun.ToDataSet();

                Municipio M = new Municipio();


                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {

                    M =
                          new Municipio()
                          {
                              MunicipioID = Convert.ToString(dr["MunicipioID"]),
                              Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : ""),
                              EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : ""),
                              CabID = Convert.ToString(dr["CabID"] != null && dr["CabID"] != DBNull.Value ? dr["CabID"].ToString() : ""),
                              Cabecera = Convert.ToString(dr["Cabecera"] != null && dr["Cabecera"] != DBNull.Value ? dr["Cabecera"].ToString() : ""),
                              PTot = Convert.ToInt32(dr["PTot"] != null && dr["PTot"] != DBNull.Value ? dr["PTot"].ToString() : "0"),
                              PMas = Convert.ToInt32(dr["PMas"] != null && dr["PMas"] != DBNull.Value ? dr["PMas"].ToString() : "0"),
                              PFem = Convert.ToInt32(dr["PFem"] != null && dr["PFem"] != DBNull.Value ? dr["PFem"].ToString() : "0"),
                              VTot = Convert.ToInt32(dr["VTot"] != null && dr["VTot"] != DBNull.Value ? dr["VTot"].ToString() : "0"),
                              VersionRegistro = Convert.ToInt32(dr["VersionRegistro"] != null && dr["VersionRegistro"] != DBNull.Value ? dr["VersionRegistro"].ToString() : "0"),
                              EstatusRegistro = Convert.ToBoolean(dr["EstatusRegistro"] != null && dr["EstatusRegistro"] != DBNull.Value ? dr["EstatusRegistro"].ToString() : "false"),
                              UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                              FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                              UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                              FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                              Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),

                          };

                    M.SedeMunicipio = new SedeMunicipio();
                    M.SedeMunicipio.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");
                                        
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return M;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spMun != null)
                {
                    spMun.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spMun.Dispose();
                }

            }

        }


        public bool AddEntity(Municipio m)
        {
            bool result = false;
            ResourceAccess.Procedures.uspMunicipio spM = new ResourceAccess.Procedures.uspMunicipio();

            if (m != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spM.UseTransaction = true;
                    spM.ActiveTransaction = tran;
                    spM.Prepare(action, m.MunicipioID, m.EntidadID, m.Nombre, m.CabID, m.Cabecera, m.PTot, m.PMas, m.PFem, m.VTot, m.UsuarioCaptura, DateTime.Now, m.UsuarioModifico, DateTime.Now, m.Activo,
                        m.VersionRegistro, m.EstatusRegistro);

                    spM.Execute();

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
                    if (spM != null)
                    {
                        spM.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spM.Dispose();
                    }
                }
            }

            return result;
        }


        public bool UpdateEntity(Municipio m)
        {
            bool result = false;
            ResourceAccess.Procedures.uspMunicipio spM = new ResourceAccess.Procedures.uspMunicipio();

            if (m != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spM.UseTransaction = true;
                    spM.ActiveTransaction = tran;
                    spM.Prepare(action, m.MunicipioID, m.EntidadID, m.Nombre, m.CabID, m.Cabecera, m.PTot, m.PMas, m.PFem, m.VTot, m.UsuarioCaptura, DateTime.Now, m.UsuarioModifico, DateTime.Now, m.Activo,
                        m.VersionRegistro, m.EstatusRegistro);

                    spM.Execute();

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
                    if (spM != null)
                    {
                        spM.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spM.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(Municipio m)
        {
            bool result = false;

            ResourceAccess.Procedures.uspMunicipio spM = new ResourceAccess.Procedures.uspMunicipio();

            if (m != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spM.UseTransaction = true;
                    spM.ActiveTransaction = tran;
                    spM.Prepare(action, m.MunicipioID);
                    spM.Execute();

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
                    if (spM != null)
                    {
                        spM.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spM.Dispose();
                    }
                }
            }

            return result;
        }

    }
}
