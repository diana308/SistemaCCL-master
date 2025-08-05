using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class PagoDiferidoBL : PagoDiferido
    {
        public List<PagoDiferido> GetCatalog()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspPagoDiferido spPD = new ResourceAccess.Procedures.uspPagoDiferido();

            try
            {
                #region Consultar el listado de PagoDiferido

                spPD.UseTransaction = false;

                spPD.Prepare(tipo, null, null);  // listar usuarios

                System.Data.DataSet ds = spPD.ToDataSet();

                List<PagoDiferido> ListPagoD = new List<PagoDiferido>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListPagoD.Add(
                        new PagoDiferido()
                        {
                            PagoDiferidoID      =   Convert.ToInt64(dr["PagoDiferidoID"] != null && dr["PagoDiferidoID"] != DBNull.Value ? dr["PagoDiferidoID"] : 0),
                            RatificacionID  =   Guid.Parse(dr["PropietarioID"] != null && dr["BuzonID"] != DBNull.Value ? dr["PropietarioID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            Numero          =   Convert.ToInt16(dr["Numero"] != null && dr["Numero"] != DBNull.Value ? dr["Numero"] : 0),
                            Activo          =   Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura  =   Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura    =   Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico =   Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico   =   Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)
                       
                        }
                    );
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListPagoD;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spPD != null)
                {
                    spPD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spPD.Dispose();
                }
            }
        }
        
            public List<PagoDiferido> GetCatalogRatificacionID(string ID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspPagoDiferido spPD = new ResourceAccess.Procedures.uspPagoDiferido();

            try
            {
                #region Consultar el listado de PagoDiferido

                spPD.UseTransaction = false;

                spPD.Prepare(tipo, null, Guid.Parse(ID));  // listar usuarios

                System.Data.DataSet ds = spPD.ToDataSet();

                List<PagoDiferido> ListPagoD = new List<PagoDiferido>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListPagoD.Add(
                        new PagoDiferido()
                        {
                            PagoDiferidoID = Convert.ToInt64(dr["PagoDiferidoID"] != null && dr["PagoDiferidoID"] != DBNull.Value ? dr["PagoDiferidoID"] : 0),
                            RatificacionID = Guid.Parse(dr["RatificacionID"] != null && dr["RatificacionID"] != DBNull.Value ? dr["RatificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            Numero = Convert.ToInt16(dr["Numero"] != null && dr["Numero"] != DBNull.Value ? dr["Numero"] : 0),
                            Monto = Convert.ToDouble(dr["Monto"] != null && dr["Monto"] != DBNull.Value ? dr["Monto"] : 0),
                            FechaPago = Convert.ToDateTime(dr["FechaPago"] != null && dr["FechaPago"] != DBNull.Value ? dr["FechaPago"] : DateTime.MinValue),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Detalle = Convert.ToString(dr["Detalle"] != null && dr["Detalle"] != DBNull.Value ? dr["Detalle"] : ""),

                        }
                    );
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListPagoD;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spPD != null)
                {
                    spPD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spPD.Dispose();
                }
            }
        }
        public bool AddEntity(PagoDiferido pagoDiferido)
        {
            bool result = false;
            ResourceAccess.Procedures.uspPagoDiferido spPD = new ResourceAccess.Procedures.uspPagoDiferido();
            if (pagoDiferido != null)
            {
                
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spPD.UseTransaction = true;
                    spPD.ActiveTransaction = tran;
                    spPD.Prepare(action, null, pagoDiferido.RatificacionID, pagoDiferido.Numero, pagoDiferido.FechaPago,
                        pagoDiferido.Monto, 1, pagoDiferido.UsuarioCaptura, DateTime.Now, pagoDiferido.UsuarioModifico, DateTime.Now, pagoDiferido.Detalle);

                    spPD.Execute();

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
                    if (spPD != null)
                    {
                        spPD.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spPD.Dispose();
                    }
                }
            }
            return result;
        }

        public bool UpdateEntity(PagoDiferido pagoDiferido)
        {
            bool result = false;
            System.Data.SqlClient.SqlTransaction tran = null;
            ResourceAccess.Procedures.uspPagoDiferido spPD = new ResourceAccess.Procedures.uspPagoDiferido();

            if (pagoDiferido != null)
            {
                
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spPD.UseTransaction = true;
                    spPD.ActiveTransaction = tran;
                    spPD.Prepare(action, pagoDiferido.RatificacionID, pagoDiferido.Numero,
                                pagoDiferido.FechaPago, pagoDiferido.Monto, pagoDiferido.UsuarioModifico, pagoDiferido.FechaModifico);

                    spPD.Execute();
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
                    if (spPD != null)
                    {
                        spPD.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spPD.Dispose();
                    }
                }
            }
            return result;
        }

        public bool DeleteLogicEntity(PagoDiferido pagoDiferido)
        {
            bool result = false;
            System.Data.SqlClient.SqlTransaction tran = null;
            ResourceAccess.Procedures.uspPagoDiferido spPD = new ResourceAccess.Procedures.uspPagoDiferido();

            if (pagoDiferido != null)
            {
                
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spPD.UseTransaction = true;
                    spPD.ActiveTransaction = tran;
                    spPD.Prepare(action, pagoDiferido.PagoDiferidoID, pagoDiferido.UsuarioModifico, pagoDiferido.FechaModifico);
                    spPD.Execute();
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
                    if (spPD != null)
                    {
                        spPD.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spPD.Dispose();
                    }
                }
            }
            return result;
        }
    }
}
