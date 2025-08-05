using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.ResourceAccess;

namespace CCL.BusinessLogic
{
    public class TipoPagoBL : TipoPago
    {
        public List<TipoPago> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspTipoPago spTP = new ResourceAccess.Procedures.uspTipoPago();

            try
            {
                #region Consultar el listado de TipoPago


                spTP.UseTransaction = false;

                spTP.Prepare(tipo, null);  // listar buzones

                System.Data.DataSet ds = spTP.ToDataSet();

                List<TipoPago> ListTipoPago = new List<TipoPago>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListTipoPago.Add(
                        new TipoPago()
                        {
                            TipoPagoID = Convert.ToInt16(dr["TipoPagoID"] != null && dr["TipoPagoID"] != DBNull.Value ? dr["TipoPagoID"] : 0),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)
                        }
                    );
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListTipoPago;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spTP != null)
                {
                    spTP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spTP.Dispose();
                }
            }




        }

        public bool AddEntity(TipoPago tipoPago)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoPago spTP = new ResourceAccess.Procedures.uspTipoPago();

            if (tipoPago != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spTP.UseTransaction = true;
                    spTP.ActiveTransaction = tran;
                    spTP.Prepare(action, tipoPago.TipoPagoID, tipoPago.Nombre, tipoPago.Activo, tipoPago.UsuarioCaptura, DateTime.Now);
                    spTP.Execute();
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
                    if (spTP != null)
                    {
                        spTP.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTP.Dispose();
                    }
                }
            }

            return result;
        }

        public bool UpdateEntity(TipoPago tipoPago)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoPago spTP = new ResourceAccess.Procedures.uspTipoPago();

            if (tipoPago != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                   
                    spTP.UseTransaction = true;
                    spTP.ActiveTransaction = tran;
                    spTP.Prepare(action, tipoPago.TipoPagoID, tipoPago.Nombre, tipoPago.UsuarioModifico, DateTime.Now);
                    spTP.Execute();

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
                    if (spTP != null)
                    {
                        spTP.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTP.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(TipoPago tipoPago)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoPago spTP = new ResourceAccess.Procedures.uspTipoPago();

            if (tipoPago != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spTP.UseTransaction = true;
                    spTP.ActiveTransaction = tran;
                    spTP.Prepare(action, tipoPago.TipoPagoID, UsuarioModifico, DateTime.Now);

                    spTP.Execute();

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
                    if (spTP != null)
                    {
                        spTP.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTP.Dispose();
                    }
                }
            }

            return result;
        }
    }
}