using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class TipoAsesoriaBL : TipoAsesoria
    {
        public List<TipoAsesoria> GetCatalog()
        {


            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspTipoAsesoria spT = new ResourceAccess.Procedures.uspTipoAsesoria();

            try
            {
                #region Consultar el listado de estatus


                spT.UseTransaction = false;

                spT.Prepare(tipo);  // listar TipoAsesoria

                System.Data.DataSet ds = spT.ToDataSet();

                List<TipoAsesoria> ListTA = new List<TipoAsesoria>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListTA.Add(
                        new TipoAsesoria()
                        {
                            TipoAsesoriaID = Convert.ToInt16(dr["TipoAsesoriaID"]),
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

                return ListTA;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spT != null)
                {
                    spT.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spT.Dispose();
                }
            }
        }

        public TipoAsesoria[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspTipoAsesoria spTA = new ResourceAccess.Procedures.uspTipoAsesoria();

            try
            {
                #region Consultar el listado de TipoAsesoria


                spTA.UseTransaction = false;

                spTA.Prepare(tipo);  // listar TipoAsesoria

                System.Data.DataSet ds = spTA.ToDataSet();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    TipoAsesoria[] ListTA = new TipoAsesoria[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        TipoAsesoria TA = new TipoAsesoria()
                        {
                            TipoAsesoriaID = Convert.ToInt16(dr["TipoAsesoriaID"]),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        };

                        ListTA[i] = TA;
                        i += 1;
                    }

                    return ListTA;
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
                if (spTA != null)
                {
                    spTA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spTA.Dispose();
                }
            }
        }

        public bool AddEntity(TipoAsesoria tipoasesoria)
        {
            bool result = false; 
            ResourceAccess.Procedures.uspTipoAsesoria spTA = new ResourceAccess.Procedures.uspTipoAsesoria();

            if (tipoasesoria != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spTA.UseTransaction = true;
                    spTA.ActiveTransaction = tran;
                    spTA.Prepare(action, null, tipoasesoria.Nombre, tipoasesoria.Activo, tipoasesoria.UsuarioCaptura, DateTime.Now, tipoasesoria.UsuarioModifico, DateTime.Now);
                    spTA.Execute();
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
                    if (spTA != null)
                    {
                        spTA.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTA.Dispose();
                    }
                }
            }
            return result;
        }

        public bool UpdateEntity(TipoAsesoria tipoasesoria)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoAsesoria spTA = new ResourceAccess.Procedures.uspTipoAsesoria();

            if (tipoasesoria != null)
            {
                //.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spTA.UseTransaction = false;  //true
                    //spTA.ActiveTransaction = tran;
                    spTA.Prepare(action, tipoasesoria.TipoAsesoriaID, tipoasesoria.Nombre, tipoasesoria.Activo, tipoasesoria.UsuarioCaptura, DateTime.Now, tipoasesoria.UsuarioModifico, DateTime.Now);
                    spTA.Execute();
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
                    if (spTA != null)
                    {
                        spTA.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTA.Dispose();
                    }
                }
            }
            return result;
        }
        public bool DeleteLogicEntity(TipoAsesoria tipoasesoria)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoAsesoria spTA = new ResourceAccess.Procedures.uspTipoAsesoria();

            if (tipoasesoria != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spTA.UseTransaction = false; //true;
                    //spTA.ActiveTransaction = tran;
                    spTA.Prepare(action, tipoasesoria.TipoAsesoriaID, tipoasesoria.Nombre, tipoasesoria.Activo, tipoasesoria.UsuarioCaptura, DateTime.Now, tipoasesoria.UsuarioModifico, DateTime.Now);
                    spTA.Execute();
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
                    if (spTA != null)
                    {
                        spTA.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTA.Dispose();
                    }
                }
            }
            return result;
        }


    }
}
