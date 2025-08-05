using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class TipoSujetoBL : TipoSujeto
    {
        public List<TipoSujeto> GetCatalog()
        {


            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspTipoSujeto spTS = new ResourceAccess.Procedures.uspTipoSujeto();

            try
            {
                #region Consultar el listado de Tipo de Sujetos


                
                spTS.UseTransaction = false;

                spTS.Prepare(tipo, null);  // listar usuarios

                System.Data.DataSet ds = spTS.ToDataSet();

                List<TipoSujeto> ListTipS = new List<TipoSujeto>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListTipS.Add(
                        new TipoSujeto()
                        {
                            Nombre = Convert.ToString(dr["Nombre"]),
                            TipoSujetoID = Convert.ToInt16(dr["TipoSujetoID"]),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"]),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"]),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"]),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"]),
                            Activo = Convert.ToInt16(dr["Activo"])
                        }
                    );
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListTipS;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spTS != null)
                {
                    spTS.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spTS.Dispose();
                }

            }




        }


        public TipoSujeto[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspTipoSujeto spTS = new ResourceAccess.Procedures.uspTipoSujeto();
            try
            {
                #region Consultar el listado de nombres de Sujetos

                
                spTS.UseTransaction = false;

                spTS.Prepare(tipo, null);  // listar usuarios

                System.Data.DataSet ds = spTS.ToDataSet();

                TipoSujeto[] ListSuj = new TipoSujeto[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {

                    ListSuj[i] =
                        new TipoSujeto()
                        {
                            TipoSujetoID = Convert.ToInt16(dr["TipoSujetoID"]),
                            Nombre = Convert.ToString(dr["Nombre"]),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),

                        };
                    i += 1;

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListSuj;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spTS != null)
                {
                    spTS.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spTS.Dispose();
                }


            }




        }


        public TipoSujeto GetTipoSujetoByID(string TipoSujetoID)
        {
            TipoSujeto TipS = null;
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspTipoSujeto spTS = new ResourceAccess.Procedures.uspTipoSujeto();
            try
            {
                #region Consultar el Tipo de Sujeto


                
                spTS.UseTransaction = false;

                spTS.Prepare(tipo, Int16.Parse( TipoSujetoID));  // listar 

                System.Data.DataSet ds = spTS.ToDataSet();

                TipS = new TipoSujeto();

                if(ds != null && ds.Tables != null && ds.Tables.Count >0 && ds.Tables[0] != null && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count >0 && ds.Tables[0].Rows[0] != null)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];
                    TipS =
                        new TipoSujeto()
                        {
                            Nombre = Convert.ToString(dr["Nombre"]),
                            TipoSujetoID = Convert.ToInt16(dr["TipoSujetoID"]),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"]),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"]),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"]),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"]),
                            Activo = Convert.ToInt16(dr["Activo"])
                        };
                    
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                
            }
            catch (Exception ex)
            {

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    string msg = ex.Message;
               // return null;

            }
            finally
            {
                if (spTS != null)
                {
                    spTS.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spTS.Dispose();
                }


            }


            return TipS;


        }

        public bool AddEntity(TipoSujeto tiposujeto)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoSujeto spTS = new ResourceAccess.Procedures.uspTipoSujeto();

            if (tiposujeto != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spTS.UseTransaction = true;
                    spTS.ActiveTransaction = tran;
                    spTS.Prepare(action, null,tiposujeto.Nombre, tiposujeto.UsuarioCaptura, tiposujeto.FechaCaptura,
                        tiposujeto.UsuarioModifico, tiposujeto.FechaModifico, tiposujeto.Activo);

                    spTS.Execute();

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
                    if (spTS != null)
                    {
                        spTS.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTS.Dispose();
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

        public bool UpdateEntity(TipoSujeto tiposujeto)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoSujeto spTS = new ResourceAccess.Procedures.uspTipoSujeto();

            if (tiposujeto != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spTS.UseTransaction = true;
                    spTS.ActiveTransaction = tran;
                    spTS.Prepare(action, tiposujeto.TipoSujetoID, tiposujeto.Nombre, tiposujeto.UsuarioCaptura, tiposujeto.FechaCaptura,
                        tiposujeto.UsuarioModifico, tiposujeto.FechaModifico, tiposujeto.Activo);

                    spTS.Execute();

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
                    if (spTS != null)
                    {
                        spTS.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTS.Dispose();
                    }

                }
            }

            return result;
        }

        public bool DeleteEntity(TipoSujeto tiposujeto)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoSujeto spTS = new ResourceAccess.Procedures.uspTipoSujeto();
            if (tiposujeto != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spTS.UseTransaction = true;
                    spTS.ActiveTransaction = tran;
                    spTS.Prepare(action, tiposujeto.TipoSujetoID);

                    spTS.Execute();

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
                    if (spTS != null)
                    {
                        spTS.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTS.Dispose();
                    }

                }
            }

            return result;
        }


    }
}
