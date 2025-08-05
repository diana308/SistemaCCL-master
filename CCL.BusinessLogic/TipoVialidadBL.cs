using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class TipoVialidadBL : TipoVialidad
    {
        public List<TipoVialidad> GetCatalog()
        {


            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspTipoVialidad spTS = new ResourceAccess.Procedures.uspTipoVialidad();
            try
            {
                #region Consultar el listado de Tipo de Vialidad
                                
                spTS.UseTransaction = false;

                spTS.Prepare(tipo, null);  // listar usuarios

                System.Data.DataSet ds = spTS.ToDataSet();

                List<TipoVialidad> ListTipV = new List<TipoVialidad>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListTipV.Add(
                        new TipoVialidad()
                        {
                            Nombre = Convert.ToString(dr["Nombre"]),
                            TipoVialidadID = Convert.ToInt32(dr["TipoVialidadID"]),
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

                return ListTipV;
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

        public TipoVialidad[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspTipoVialidad spTV = new ResourceAccess.Procedures.uspTipoVialidad();
            try
            {
                #region Consultar el listado de nombres de vialidades


                
                spTV.UseTransaction = false;

                spTV.Prepare(tipo, null);  // listar usuarios

                System.Data.DataSet ds = spTV.ToDataSet();

                TipoVialidad[] ListTV = new TipoVialidad[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {

                    ListTV[i] =
                        new TipoVialidad()
                        {
                            TipoVialidadID = Convert.ToInt32(dr["TipoVialidadID"]),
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

                return ListTV;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spTV != null)
                {
                    spTV.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spTV.Dispose();
                }

            }



        }


        
        public TipoVialidad GetTipoVialidadByNombre(string TipoVialidad)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspTipoVialidad spTV = new ResourceAccess.Procedures.uspTipoVialidad();
            try
            {
                #region Consultar el listado de Tipo de Vialidad


                
                spTV.UseTransaction = false;

                spTV.Prepare(tipo, null,TipoVialidad);  // listar 

                System.Data.DataSet ds = spTV.ToDataSet();

                TipoVialidad TipV = new TipoVialidad();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    TipV =
                        new TipoVialidad()
                        {                            
                            Nombre = Convert.ToString(dr["Nombre"]),
                            TipoVialidadID = Convert.ToInt32(dr["TipoVialidadID"]),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"]),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"]),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"]),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"]),
                            Activo = Convert.ToInt16(dr["Activo"])
                        };
                    
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return TipV;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spTV != null)
                {
                    spTV.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spTV.Dispose();
                }

            }




        }


        public bool AddEntity(TipoVialidad tipovialidad)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoVialidad spTV = new ResourceAccess.Procedures.uspTipoVialidad();

            if (tipovialidad != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                   
                    spTV.UseTransaction = true;
                    spTV.ActiveTransaction = tran;
                    spTV.Prepare(action, null, tipovialidad.Nombre, tipovialidad.UsuarioCaptura, tipovialidad.FechaCaptura,
                        tipovialidad.UsuarioModifico, tipovialidad.FechaModifico, tipovialidad.Activo);

                    spTV.Execute();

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
                    if (spTV != null)
                    {
                        spTV.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTV.Dispose();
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

        public bool UpdateEntity(TipoVialidad tipovialidad)
        {
            bool result = false;

            ResourceAccess.Procedures.uspTipoVialidad spTV = new ResourceAccess.Procedures.uspTipoVialidad();

            if (tipovialidad != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spTV.UseTransaction = true;
                    spTV.ActiveTransaction = tran;
                    spTV.Prepare(action, tipovialidad.TipoVialidadID, tipovialidad.Nombre, tipovialidad.UsuarioCaptura, tipovialidad.FechaCaptura,
                        tipovialidad.UsuarioModifico, tipovialidad.FechaModifico, tipovialidad.Activo);

                    spTV.Execute();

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
                    if (spTV != null)
                    {
                        spTV.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTV.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(TipoVialidad tipovialidad)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoVialidad spTV = new ResourceAccess.Procedures.uspTipoVialidad();

            if (tipovialidad != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spTV.UseTransaction = true;
                    spTV.ActiveTransaction = tran;
                    spTV.Prepare(action, tipovialidad.TipoVialidadID);

                    spTV.Execute();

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
                    if (spTV != null)
                    {
                        spTV.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTV.Dispose();
                    }
                }
            }

            return result;
        }

    }
}
