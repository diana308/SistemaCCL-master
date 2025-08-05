using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class TipoIdentificacionBL : TipoIdentificacion
    {
        public List<TipoIdentificacion> GetCatalog()
        {


            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspTipoIdentificacion spTI = new ResourceAccess.Procedures.uspTipoIdentificacion();
            try
            {
                #region Consultar el listado de Tipo de Identificacion

                                
                spTI.UseTransaction = false;

                spTI.Prepare(tipo, null);  // listar 

                System.Data.DataSet ds = spTI.ToDataSet();

                List<TipoIdentificacion> ListTipI = new List<TipoIdentificacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListTipI.Add(
                        new TipoIdentificacion()
                        {
                            Nombre = Convert.ToString(dr["Nombre"]),
                            TipoIdentificacionID = Convert.ToInt16(dr["TipoIdentificacionID"]),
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

                return ListTipI;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spTI != null)
                {
                    spTI.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spTI.Dispose();
                }

            }




        }

        public TipoIdentificacion[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspTipoIdentificacion spTI = new ResourceAccess.Procedures.uspTipoIdentificacion();
            try
            {
                #region Consultar el listado de nombres de Identificacion


                
                spTI.UseTransaction = false;

                spTI.Prepare(tipo, null);  // listar 

                System.Data.DataSet ds = spTI.ToDataSet();

                TipoIdentificacion[] ListId = new TipoIdentificacion[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {

                    ListId[i] =
                        new TipoIdentificacion()
                        {
                            TipoIdentificacionID = Convert.ToInt16(dr["TipoIdentificacionID"]),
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

                return ListId;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spTI != null)
                {
                    spTI.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spTI.Dispose();
                }

            }




        }


        public bool AddEntity(TipoIdentificacion ti)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoIdentificacion spTI = new ResourceAccess.Procedures.uspTipoIdentificacion();

            if (ti != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spTI.UseTransaction = true;
                    spTI.ActiveTransaction = tran;
                    spTI.Prepare(action, null, ti.Nombre, ti.UsuarioCaptura, ti.FechaCaptura,
                        ti.UsuarioModifico, ti.FechaModifico, ti.Activo);

                    spTI.Execute();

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
                    if (spTI != null)
                    {
                        spTI.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTI.Dispose();
                    }
                }
            }

            return result;
        }



        public bool UpdateEntity(TipoIdentificacion ti)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoIdentificacion spTI = new ResourceAccess.Procedures.uspTipoIdentificacion();

            if (ti != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spTI.UseTransaction = true;
                    spTI.ActiveTransaction = tran;
                    spTI.Prepare(action, null, ti.Nombre, ti.UsuarioCaptura, ti.FechaCaptura,
                        ti.UsuarioModifico, ti.FechaModifico, ti.Activo);

                    spTI.Execute();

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
                    if (spTI != null)
                    {
                        spTI.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTI.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteEntity(TipoIdentificacion ti)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoIdentificacion spTI = new ResourceAccess.Procedures.uspTipoIdentificacion();

            if (ti != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spTI.UseTransaction = true;
                    spTI.ActiveTransaction = tran;
                    spTI.Prepare(action, ti.TipoIdentificacionID);

                    spTI.Execute();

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
                    if (spTI != null)
                    {
                        spTI.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTI.Dispose();
                    }
                }
            }

            return result;
        }


    }
}
