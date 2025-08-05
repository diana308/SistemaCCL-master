using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class TipoConflictoBL : TipoConflicto
    {

        public List<TipoConflicto> GetCatalog()
        {


            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspTipoConflicto spE = new ResourceAccess.Procedures.uspTipoConflicto();
            try
            {
                #region Consultar el listado de TipoConflicto


                
                spE.UseTransaction = false;

                spE.Prepare(tipo, null);  // listar TipoConflicto

                System.Data.DataSet ds = spE.ToDataSet();

                List<TipoConflicto> ListTipoConflicto = new List<TipoConflicto>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListTipoConflicto.Add(
                        new TipoConflicto()
                        {
                            TipoConflictoID = Convert.ToInt16(dr["TipoConflictoID"]),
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

                return ListTipoConflicto;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spE != null)
                {
                    spE.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spE.Dispose();
                }

            }
        }


        public TipoConflicto[] GetCatValue()
        {


            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspTipoConflicto spE = new ResourceAccess.Procedures.uspTipoConflicto();
            try
            {
                #region Consultar el listado de TipoConflicto


                
                spE.UseTransaction = false;

                spE.Prepare(tipo, null);  // Listar TipoConflicto

                System.Data.DataSet ds = spE.ToDataSet();

                TipoConflicto[] ListTipoConflicto = new TipoConflicto[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    TipoConflicto TC =
                    new TipoConflicto()
                    {
                        TipoConflictoID = Convert.ToInt16(dr["TipoConflictoID"]),
                        Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };

                    ListTipoConflicto[i] = TC;

                    i += 1;
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListTipoConflicto;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spE != null)
                {
                    spE.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spE.Dispose();
                }

            }
        }

        public TipoConflicto[] GetCatValueActivos(Int16 Activo)
        {


            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspTipoConflicto spE = new ResourceAccess.Procedures.uspTipoConflicto();
            try
            {
                #region Consultar el listado de TipoConflicto



                spE.UseTransaction = false;

                spE.Prepare(tipo, null, Activo);  // Listar TipoConflicto

                System.Data.DataSet ds = spE.ToDataSet();

                TipoConflicto[] ListTipoConflicto = new TipoConflicto[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    TipoConflicto TC =
                    new TipoConflicto()
                    {
                        TipoConflictoID = Convert.ToInt16(dr["TipoConflictoID"]),
                        Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };

                    ListTipoConflicto[i] = TC;

                    i += 1;
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListTipoConflicto;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spE != null)
                {
                    spE.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spE.Dispose();
                }

            }
        }


        public bool AddEntity(TipoConflicto tipoConflicto)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoConflicto spE = new ResourceAccess.Procedures.uspTipoConflicto();

            if (tipoConflicto != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spE.UseTransaction = true;
                    spE.ActiveTransaction = tran;
                    spE.Prepare(action, null, tipoConflicto.Nombre, tipoConflicto.Activo, tipoConflicto.UsuarioCaptura, DateTime.Now, tipoConflicto.UsuarioModifico, DateTime.Now);
                    spE.Execute();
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
                    if (spE != null)
                    {
                        spE.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spE.Dispose();
                    }
                }
            }
            return result;
        }

        public bool UpdateEntity(TipoConflicto tipoConflicto)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoConflicto spE = new ResourceAccess.Procedures.uspTipoConflicto();

            if (tipoConflicto != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spE.UseTransaction = true;
                    spE.ActiveTransaction = tran;
                    spE.Prepare(action, tipoConflicto.TipoConflictoID, tipoConflicto.Nombre, tipoConflicto.Activo, tipoConflicto.UsuarioCaptura, DateTime.Now, tipoConflicto.UsuarioModifico, DateTime.Now);
                    spE.Execute();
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
                    if (spE != null)
                    {
                        spE.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spE.Dispose();
                    }
                }
            }
            return result;
        }
        public bool DeleteLogicEntity(TipoConflicto tipoConflicto)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoConflicto spE = new ResourceAccess.Procedures.uspTipoConflicto();
            if (tipoConflicto != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spE.UseTransaction = true;
                    spE.ActiveTransaction = tran;
                    spE.Prepare(action, tipoConflicto.TipoConflictoID, tipoConflicto.Nombre, tipoConflicto.Activo, tipoConflicto.UsuarioCaptura, DateTime.Now, tipoConflicto.UsuarioModifico, DateTime.Now);
                    spE.Execute();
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
                    if (spE != null)
                    {
                        spE.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spE.Dispose();
                    }
                }
            }
            return result;
        }
    }
}
