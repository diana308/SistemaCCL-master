using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class RamaEmpresaBL : RamaEmpresa
    {

        public List<RamaEmpresa> GetCatalog()
        {


            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspRamaEmpresa spR = new ResourceAccess.Procedures.uspRamaEmpresa();

            try
            {
                #region Consultar el listado de RamaEmpresa
                                
                spR.UseTransaction = false;

                spR.Prepare(tipo, null);  // listar RamaEmpresa

                System.Data.DataSet ds = spR.ToDataSet();

                List<RamaEmpresa> ListRamaEmpresa = new List<RamaEmpresa>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListRamaEmpresa.Add(
                        new RamaEmpresa()
                        {
                            RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"]),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        }
                    );
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListRamaEmpresa;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spR != null)
                {
                    spR.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spR.Dispose();
                }

            }
        }


        public RamaEmpresa GetRamaEmpresaByID(string RamaEmpresaID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspRamaEmpresa spR = new ResourceAccess.Procedures.uspRamaEmpresa();
            try
            {
                #region Consultar el listado de RamaEmpresa
                                
                spR.UseTransaction = false;

                spR.Prepare(tipo, RamaEmpresaID);  // listar RamaEmpresa

                System.Data.DataSet ds = spR.ToDataSet();

                RamaEmpresa RamaEmpresa = new RamaEmpresa();

                if (ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    RamaEmpresa = new RamaEmpresa()
                    {
                        RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"].ToString() : "0"),
                        Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                        EsCompetenciaLocal = dr["EsCompetenciaLocal"] != null && dr["EsCompetenciaLocal"] != DBNull.Value ? Boolean.Parse(dr["EsCompetenciaLocal"].ToString()) : false,
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return RamaEmpresa;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spR != null)
                {
                    spR.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spR.Dispose();
                }

            }
        }


        public bool AddEntity(RamaEmpresa ramaEmpresa)
        {
            bool result = false;

            ResourceAccess.Procedures.uspRamaEmpresa spR = new ResourceAccess.Procedures.uspRamaEmpresa();
            if (ramaEmpresa != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spR.UseTransaction = true;
                    spR.ActiveTransaction = tran;
                    spR.Prepare(action, null, ramaEmpresa.Nombre, ramaEmpresa.Activo, ramaEmpresa.UsuarioCaptura, DateTime.Now, ramaEmpresa.UsuarioModifico, DateTime.Now);
                    spR.Execute();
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
                    if (spR != null)
                    {
                        spR.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spR.Dispose();
                    }
                }
            }
            return result;
        }

        public bool UpdateEntity(RamaEmpresa ramaEmpresa)
        {
            bool result = false;
            ResourceAccess.Procedures.uspRamaEmpresa spR = new ResourceAccess.Procedures.uspRamaEmpresa();
            if (ramaEmpresa != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spR.UseTransaction = true;
                    spR.ActiveTransaction = tran;
                    spR.Prepare(action, ramaEmpresa.RamaEmpresaID, ramaEmpresa.Nombre, ramaEmpresa.Activo, ramaEmpresa.UsuarioCaptura, DateTime.Now, ramaEmpresa.UsuarioModifico, DateTime.Now);
                    spR.Execute();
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
                    if (spR != null)
                    {
                        spR.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spR.Dispose();
                    }
                }
            }
            return result;
        }
        public bool DeleteLogicEntity(RamaEmpresa ramaEmpresa)
        {
            bool result = false;
            ResourceAccess.Procedures.uspRamaEmpresa spR = new ResourceAccess.Procedures.uspRamaEmpresa();
            if (ramaEmpresa != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spR.UseTransaction = true;
                    spR.ActiveTransaction = tran;
                    spR.Prepare(action, ramaEmpresa.RamaEmpresaID, ramaEmpresa.Nombre, ramaEmpresa.Activo, ramaEmpresa.UsuarioCaptura, DateTime.Now, ramaEmpresa.UsuarioModifico, DateTime.Now);
                    spR.Execute();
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
                    if (spR != null)
                    {
                        spR.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spR.Dispose();
                    }
                }
            }
            return result;
        }

        public RamaEmpresa[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspRamaEmpresa spRE = new ResourceAccess.Procedures.uspRamaEmpresa();

            try
            {
                #region Consultar el listado de nombres de Rama Empresa

                spRE.UseTransaction = false;

                spRE.Prepare(tipo, null);  // listar Rama empresa

                System.Data.DataSet ds = spRE.ToDataSet();

                RamaEmpresa[] ListRE = new RamaEmpresa[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {

                    ListRE[i] =
                        new RamaEmpresa()
                        {
                            RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"]),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        };
                    i += 1;

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListRE;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spRE != null)
                {
                    spRE.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spRE.Dispose();
                }
            }

        }
    }
}
