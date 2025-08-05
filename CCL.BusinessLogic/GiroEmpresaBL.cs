using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.ResourceAccess;

namespace CCL.BusinessLogic
{
    public class GiroEmpresaBL : GiroEmpresa
    {

        public List<GiroEmpresa> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspGiroEmpresa spGE = new ResourceAccess.Procedures.uspGiroEmpresa();
            try
            {
                #region Consultar el listado de GiroEmpresa


                
                spGE.UseTransaction = false;

                spGE.Prepare(tipo, null);  // listar GiroEmpresa

                System.Data.DataSet ds = spGE.ToDataSet();

                List<GiroEmpresa> ListGiroEmpresa = new List<GiroEmpresa>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListGiroEmpresa.Add(
                        new GiroEmpresa()
                        {
                            GiroEmpresaID = Convert.ToInt32(dr["GiroEmpresaID"]),
                            RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"]),
                            Nombre = Convert.ToString(dr["Nombre"]),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            EsCompetenciaLocal = dr["EsCompetenciaLocal"] != null && dr["EsCompetenciaLocal"] != DBNull.Value ? Boolean.Parse(dr["EsCompetenciaLocal"].ToString()) : false,
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            RamaNombre = Convert.ToString(dr["RamaNombre"]),
                        }
                    );
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListGiroEmpresa;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spGE != null)
                {
                    spGE.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spGE.Dispose();
                }

            }




        }


        public GiroEmpresa[] GetCatValueByRama(string RamaID)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspGiroEmpresa spGE = new ResourceAccess.Procedures.uspGiroEmpresa();
            try
            {
                #region Consultar el listado de GiroEmpresa

                
                spGE.UseTransaction = false;

                spGE.Prepare(tipo, null, RamaID);  // listar GiroEmpresa

                System.Data.DataSet ds = spGE.ToDataSet();

                GiroEmpresa[] ListGiroEmpresa = new GiroEmpresa[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListGiroEmpresa[i] =
                        new GiroEmpresa()
                        {
                            GiroEmpresaID = Convert.ToInt32(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"].ToString() : "0"),
                            RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"].ToString() : "0"),
                            Nombre = Convert.ToString(dr["Nombre"]),
                            EsCompetenciaLocal = dr["EsCompetenciaLocal"] != null && dr["EsCompetenciaLocal"] != DBNull.Value ? Boolean.Parse(dr["EsCompetenciaLocal"].ToString()) : false,
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)

                        };

                    i += 1;
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListGiroEmpresa;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spGE != null)
                {
                    spGE.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spGE.Dispose();
                }

            }




        }

        public GiroEmpresa GetCatValueByRamaGiro(string RamaID, string GiroID)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspGiroEmpresa spGE = new ResourceAccess.Procedures.uspGiroEmpresa();

            try
            {
                #region Consultar el listado de GiroEmpresa

                
                spGE.UseTransaction = false;

                spGE.Prepare(tipo, GiroID, RamaID);  // listar GiroEmpresa

                System.Data.DataSet ds = spGE.ToDataSet();

                GiroEmpresa Giro = new GiroEmpresa();

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Giro =
                        new GiroEmpresa()
                        {
                            GiroEmpresaID = Convert.ToInt32(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"].ToString() : "0"),
                            RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"].ToString() : "0"),
                            Nombre = Convert.ToString(dr["Nombre"]),
                            EsCompetenciaLocal = dr["EsCompetenciaLocal"] != null && dr["EsCompetenciaLocal"] != DBNull.Value ? Boolean.Parse(dr["EsCompetenciaLocal"].ToString()) : false,
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)

                        };

                    i += 1;
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return Giro;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spGE != null)
                {
                    spGE.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spGE.Dispose();
                }

            }




        }

        public bool AddEntity(GiroEmpresa giroEmpresa)
        {
            bool result = false;
            ResourceAccess.Procedures.uspGiroEmpresa spGE = new ResourceAccess.Procedures.uspGiroEmpresa();

            if (giroEmpresa != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spGE.UseTransaction = true;
                    spGE.ActiveTransaction = tran;
                    spGE.Prepare(action, null, giroEmpresa.RamaEmpresaID, giroEmpresa.Nombre, giroEmpresa.EsCompetenciaLocal,
                        giroEmpresa.Activo, giroEmpresa.UsuarioCaptura, DateTime.Now, giroEmpresa.UsuarioModifico, DateTime.Now);


                    spGE.Execute();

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
                    if (spGE != null)
                    {
                        spGE.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spGE.Dispose();
                    }
                }
            }

            return result;
        }


        public bool UpdateEntity(GiroEmpresa giroEmpresa)
        {
            bool result = false;
            ResourceAccess.Procedures.uspGiroEmpresa spGE = new ResourceAccess.Procedures.uspGiroEmpresa();
            if (giroEmpresa != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spGE.UseTransaction = true;
                    spGE.ActiveTransaction = tran;
                    spGE.Prepare(action, giroEmpresa.GiroEmpresaID, giroEmpresa.RamaEmpresaID, giroEmpresa.Activo,  giroEmpresa.Nombre,
                        giroEmpresa.EsCompetenciaLocal, giroEmpresa.UsuarioModifico, DateTime.Now);

                    spGE.Execute();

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
                    if (spGE != null)
                    {
                        spGE.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spGE.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(GiroEmpresa giroEmpresa)
        {
            bool result = false;
            ResourceAccess.Procedures.uspGiroEmpresa spGE = new ResourceAccess.Procedures.uspGiroEmpresa();

            if (giroEmpresa != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spGE.UseTransaction = true;
                    spGE.ActiveTransaction = tran;
                    spGE.Prepare(action, giroEmpresa.GiroEmpresaID, giroEmpresa.UsuarioModifico, DateTime.Now);

                    spGE.Execute();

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
                    if (spGE != null)
                    {
                        spGE.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spGE.Dispose();
                    }
                }
            }

            return result;
        }

        //public GiroEmpresa GetEntityByNamePsw(string Usr, string Password)
        //{

        //    int tipo = (Int16)DBAction.BUSCAR;

        //    try
        //    {
        //        #region Consultar el usuario buscado

        //        CCL.ResourceAccess.Procedures.uspUsuario spUsu = new ResourceAccess.Procedures.uspUsuario();
        //        spUsu.UseTransaction = false;

        //        spUsu.Prepare(tipo, null, null, Usr, Password, null, 1);  // listar usuarios

        //        System.Data.DataSet ds = spUsu.ToDataSet();

        //        Usuario U = null;

        //        if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
        //        {
        //            U = new Usuario();
        //            System.Data.DataRow dr;

        //            dr = ds.Tables[0].Rows[0];

        //            U.UsuarioID = Convert.ToInt64(dr["UsuarioID"]);
        //            U.Correo = Convert.ToString(dr["Correo"]);
        //            U.Usr = Convert.ToString(dr["Usr"]);
        //            U.Password = Convert.ToString(dr["Psw"]);
        //            U.CentroID = Convert.ToInt32(dr["CentroID"]);
        //            U.RolID = Convert.ToInt32(dr["RolID"]);
        //            U.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"]);
        //            U.FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"]);
        //            U.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"]);
        //            U.FechaModifico = Convert.ToDateTime(dr["FechaModifico"]);
        //            U.Activo = Convert.ToInt16(dr["Activo"]);
        //        }


        //        //ds.Tables[0].Rows[0].ItemArray
        //        #endregion

        //        return U;
        //    }
        //    catch (Exception ex)
        //    {

        //        //Bitacora de errores XML
        //        //System.Common.Log.LogAnException(ex);
        //        return null;

        //    }
        //    finally
        //    {

        //    }


        //}


    }
}
