using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class TipoConvenioBL :TipoConvenio
    {
        public List<TipoConvenio> GetCatalog()
        {


            int tipo = (Int16)DBAction.SELECT;

            CCL.ResourceAccess.Procedures.uspTipoConvenio spC = new ResourceAccess.Procedures.uspTipoConvenio();

            try
            {
                #region Consultar el listado de TipoConvenio


                spC.UseTransaction = false;

                spC.Prepare(tipo, null);  // listar TipoConflicto

                System.Data.DataSet ds = spC.ToDataSet();

                List<TipoConvenio> ListTipoConv = new List<TipoConvenio>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListTipoConv.Add(
                        new TipoConvenio()
                        {
                            TipoConvenioID = Convert.ToInt16(dr["TipoConvenioID"]),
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

                return ListTipoConv;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spC != null)
                {
                    spC.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spC.Dispose();
                }
            }
        }


        public TipoConvenio[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspTipoConvenio spTC = new ResourceAccess.Procedures.uspTipoConvenio();

            try
            {
                #region Consultar el listado de TipoConvenio


                spTC.UseTransaction = false;

                spTC.Prepare(tipo, null);  // Listar TipoConflicto

                System.Data.DataSet ds = spTC.ToDataSet();

                TipoConvenio[] ListTipoConv = new TipoConvenio[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    TipoConvenio TC =
                    new TipoConvenio()
                    {
                        TipoConvenioID = Convert.ToInt16(dr["TipoConvenioID"]),
                        Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };

                    ListTipoConv[i] = TC;

                    i += 1;
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListTipoConv;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spTC != null)
                {
                    spTC.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spTC.Dispose();
                }
            }
        }

        public bool AddEntity(TipoConvenio tipoConvenio)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoConvenio spC = new ResourceAccess.Procedures.uspTipoConvenio();

            if (tipoConvenio != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spC.UseTransaction = true;
                    spC.ActiveTransaction = tran;
                    spC.Prepare(action, null, tipoConvenio.Nombre, tipoConvenio.Activo, tipoConvenio.UsuarioCaptura, DateTime.Now, tipoConvenio.UsuarioModifico, DateTime.Now);
                    spC.Execute();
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
                    if (spC != null)
                    {
                        spC.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spC.Dispose();
                    }
                }
            }
            return result;
        }

        public bool UpdateEntity(TipoConvenio tipoConvenio)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoConvenio spC = new ResourceAccess.Procedures.uspTipoConvenio();
            if (tipoConvenio != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spC.UseTransaction = true;
                    spC.ActiveTransaction = tran;
                    spC.Prepare(action, tipoConvenio.TipoConvenioID, tipoConvenio.Nombre, tipoConvenio.Activo, tipoConvenio.UsuarioCaptura, DateTime.Now, tipoConvenio.UsuarioModifico, DateTime.Now);
                    spC.Execute();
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
                    if (spC != null)
                    {
                        spC.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spC.Dispose();
                    }
                }
            }
            return result;
        }
        public bool DeleteLogicEntity(TipoConvenio tipoConvenio)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoConvenio spC = new ResourceAccess.Procedures.uspTipoConvenio();

            if (tipoConvenio != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spC.UseTransaction = true;
                    spC.ActiveTransaction = tran;
                    spC.Prepare(action, tipoConvenio.TipoConvenioID, tipoConvenio.Nombre, tipoConvenio.Activo, tipoConvenio.UsuarioCaptura, DateTime.Now, tipoConvenio.UsuarioModifico, DateTime.Now);
                    spC.Execute();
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
                    if (spC != null)
                    {
                        spC.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spC.Dispose();
                    }
                }
            }
            return result;
        }
    }
}
