using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class EstatusSolicitudBL : EstatusSolicitud
    {
        public List<EstatusSolicitud> GetCatalog()
        {


            CCL.ResourceAccess.Procedures.uspEstatusSolicitud spES = new ResourceAccess.Procedures.uspEstatusSolicitud();
            int tipo = (Int16)DBAction.SELECT;

            try
            {
                #region Consultar el listado de estatus

                spES.UseTransaction = false;

                spES.Prepare(tipo, null);  // listar estatus

                System.Data.DataSet ds = spES.ToDataSet();

                List<EstatusSolicitud> ListEstatusSolicitud = new List<EstatusSolicitud>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListEstatusSolicitud.Add(
                        new EstatusSolicitud()
                        {
                            EstatusSolicitudID = Convert.ToInt16(dr["EstatusSolicitudID"]),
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

                return ListEstatusSolicitud;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spES != null)
                {
                    spES.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spES.Dispose();
                }
            }




        }

        public bool AddEntity(EstatusSolicitud estatusSolicitud)
        {
            bool result = false;

            ResourceAccess.Procedures.uspEstatusSolicitud spES = new ResourceAccess.Procedures.uspEstatusSolicitud();

            if (estatusSolicitud != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spES.UseTransaction = true;
                    spES.ActiveTransaction = tran;
                    spES.Prepare(action, null, estatusSolicitud.Nombre, estatusSolicitud.Activo, estatusSolicitud.UsuarioCaptura, DateTime.Now, estatusSolicitud.UsuarioModifico, DateTime.Now);


                    spES.Execute();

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
                    if (spES != null)
                    {
                        spES.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spES.Dispose();
                    }
                }
            }

            return result;
        }

        public bool UpdateEntity(EstatusSolicitud estatusSolicitud)
        {
            bool result = false;
            ResourceAccess.Procedures.uspEstatusSolicitud spES = new ResourceAccess.Procedures.uspEstatusSolicitud();
            if (estatusSolicitud != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spES.UseTransaction = true;
                    spES.ActiveTransaction = tran;
                    spES.Prepare(action, estatusSolicitud.EstatusSolicitudID, estatusSolicitud.Nombre, estatusSolicitud.Activo, estatusSolicitud.UsuarioCaptura, DateTime.Now, estatusSolicitud.UsuarioModifico, DateTime.Now);
                    spES.Execute();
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
                    if (spES != null)
                    {
                        spES.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spES.Dispose();
                    }
                }
            }
            return result;
        }
        public bool DeleteLogicEntity(EstatusSolicitud estatusSolicitud)
        {
            bool result = false;
            ResourceAccess.Procedures.uspEstatusSolicitud spES = new ResourceAccess.Procedures.uspEstatusSolicitud();
            if (estatusSolicitud != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.DELETE;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spES.UseTransaction = true;
                    spES.ActiveTransaction = tran;
                    spES.Prepare(action, estatusSolicitud.EstatusSolicitudID, null, null, null, null, estatusSolicitud.UsuarioModifico, null);
                    spES.Execute();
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
                    if (spES != null)
                    {
                        spES.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spES.Dispose();
                    }
                }
            }
            return result;
        }
    
    }
}
