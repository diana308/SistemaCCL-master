using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class ObjetoConciliacionBL : ObjetoConciliacion 
    {
        public List<ObjetoConciliacion> GetCatalog()
        {
            int tipo = (Int16)DBAction.SELECT;

            CCL.ResourceAccess.Procedures.uspObjetoConciliacion spO = new ResourceAccess.Procedures.uspObjetoConciliacion();

            try
            {
                #region Consultar el listado de objetos de conciliación


                spO.UseTransaction = false;

                spO.Prepare(tipo);  // listar Motivo
                System.Data.DataSet ds = spO.ToDataSet();

                List<ObjetoConciliacion> ListO = new List<ObjetoConciliacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListO.Add(
                        new ObjetoConciliacion()
                        {
                            ObjetoConciliacionID = Convert.ToInt16(dr["ObjetoConciliacionID"]),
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

                return ListO;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spO != null)
                {
                    spO.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spO.Dispose();
                }
            }
        }


        public List<ObjetoConciliacion> GetObjetoConciliacionActivo(string Activo)
        {
            int tipo = (Int16)DBAction.BUSCAR;

            CCL.ResourceAccess.Procedures.uspObjetoConciliacion spO = new ResourceAccess.Procedures.uspObjetoConciliacion();
            try
            {
                #region Consultar el listado de Objetos de la conciliacion


                spO.UseTransaction = false;

                spO.Prepare(tipo, null, null, Int16.Parse(Activo), null, null, null, null);  // listar Motivo
                System.Data.DataSet ds = spO.ToDataSet();

                List<ObjetoConciliacion> ListO = new List<ObjetoConciliacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListO.Add(
                        new ObjetoConciliacion()
                        {
                            ObjetoConciliacionID = Convert.ToInt16(dr["ObjetoConciliacionID"]),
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

                return ListO;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spO != null)
                {
                    spO.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spO.Dispose();
                }
            }
        }

        public ObjetoConciliacion[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;

            CCL.ResourceAccess.Procedures.uspObjetoConciliacion spMN = new ResourceAccess.Procedures.uspObjetoConciliacion();
            try
            {
                #region Consultar el listado de Objetos de la Conciliacion


                spMN.UseTransaction = false;

                spMN.Prepare(tipo);  // listar MotivoAsesoria

                System.Data.DataSet ds = spMN.ToDataSet();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    ObjetoConciliacion[] ListO = new ObjetoConciliacion[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        ObjetoConciliacion O = new ObjetoConciliacion()
                        {
                            ObjetoConciliacionID = Convert.ToInt16(dr["ObjetoConciliacionID"]),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        };

                        ListO[i] = O;
                        i += 1;
                    }

                    return ListO;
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
                if (spMN != null)
                {
                    spMN.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spMN.Dispose();
                }
            }
        }

        public bool AddEntity(ObjetoConciliacion objetocon)
        {
            bool result = false;

            if (objetocon != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    ResourceAccess.Procedures.uspObjetoConciliacion spO = new ResourceAccess.Procedures.uspObjetoConciliacion();
                    spO.UseTransaction = true;
                    spO.ActiveTransaction = tran;
                    spO.Prepare(action, null, objetocon.Nombre, objetocon.Activo, objetocon.UsuarioCaptura, DateTime.Now, objetocon.UsuarioModifico, DateTime.Now);
                    spO.Execute();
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
                }
            }
            return result;
        }

        public bool UpdateEntity(ObjetoConciliacion objetocon)
        {
            bool result = false;
            if (objetocon != null)
            {
                ResourceAccess.Procedures.uspObjetoConciliacion spO = new ResourceAccess.Procedures.uspObjetoConciliacion();
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spO.UseTransaction = false; //true;
                    //spMA.ActiveTransaction = tran;
                    spO.Prepare(action, objetocon.ObjetoConciliacionID, objetocon.Nombre, objetocon.Activo, objetocon.UsuarioCaptura, DateTime.Now, objetocon.UsuarioModifico, DateTime.Now);
                    spO.Execute();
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
                    if (spO != null)
                    {
                        spO.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spO.Dispose();
                    }
                }
            }
            return result;
        }
        public bool DeleteLogicEntity(ObjetoConciliacion objetocon)
        {
            bool result = false;
            if (objetocon != null)
            {
                ResourceAccess.Procedures.uspObjetoConciliacion spO = new ResourceAccess.Procedures.uspObjetoConciliacion();
                // System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spO.UseTransaction = false; //true;
                    //spE.ActiveTransaction = tran;
                    spO.Prepare(action, objetocon.ObjetoConciliacionID, objetocon.Nombre, objetocon.Activo, objetocon.UsuarioCaptura, DateTime.Now, objetocon.UsuarioModifico, DateTime.Now);
                    spO.Execute();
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
                    if (spO != null)
                    {
                        spO.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spO.Dispose();
                    }
                }
            }
            return result;
        }


    }
}
