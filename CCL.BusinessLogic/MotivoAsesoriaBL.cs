using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class MotivoAsesoriaBL : MotivoAsesoria
    {
        public List<MotivoAsesoria> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspMotivoAsesoria spMA = new ResourceAccess.Procedures.uspMotivoAsesoria();

            try
            {
                #region Consultar el listado de motivos

                spMA.UseTransaction = false;

                spMA.Prepare(tipo);  // listar Motivo
                System.Data.DataSet ds = spMA.ToDataSet();

                List<MotivoAsesoria> ListMA = new List<MotivoAsesoria>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListMA.Add(
                        new MotivoAsesoria()
                        {
                            MotivoAsesoriaID = Convert.ToInt16(dr["MotivoAsesoriaID"]),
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

                return ListMA;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spMA != null)
                {
                    spMA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spMA.Dispose();
                }
            }
        }

        public MotivoAsesoria[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspMotivoAsesoria spMA = new ResourceAccess.Procedures.uspMotivoAsesoria();

            try
            {
                #region Consultar el listado de MotivoAsesoria

                spMA.UseTransaction = false;

                spMA.Prepare(tipo);  // listar MotivoAsesoria

                System.Data.DataSet ds = spMA.ToDataSet();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    MotivoAsesoria[] ListMA = new MotivoAsesoria[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        MotivoAsesoria E = new MotivoAsesoria()
                        {
                            MotivoAsesoriaID = Convert.ToInt16(dr["MotivoAsesoriaID"]),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        };

                        ListMA[i] = E;
                        i += 1;
                    }

                    return ListMA;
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
                if (spMA != null)
                {
                    spMA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spMA.Dispose();
                }
            }
        }

        public bool AddEntity(MotivoAsesoria motivo)
        {
            bool result = false;
            ResourceAccess.Procedures.uspMotivoAsesoria spMA = new ResourceAccess.Procedures.uspMotivoAsesoria();

            if (motivo != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spMA.UseTransaction = true;
                    spMA.ActiveTransaction = tran;
                    spMA.Prepare(action, null, motivo.Nombre, motivo.Activo, motivo.UsuarioCaptura, DateTime.Now, motivo.UsuarioModifico, DateTime.Now);
                    spMA.Execute();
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
                    if (spMA != null)
                    {
                        spMA.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spMA.Dispose();
                    }
                }
            }
            return result;
        }

        public bool UpdateEntity(MotivoAsesoria motivo)
        {
            bool result = false;
            ResourceAccess.Procedures.uspMotivoAsesoria spMA = new ResourceAccess.Procedures.uspMotivoAsesoria();
            if (motivo != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spMA.UseTransaction = false; //true;
                    //spMA.ActiveTransaction = tran;
                    spMA.Prepare(action, motivo.MotivoAsesoriaID, motivo.Nombre, motivo.Activo, motivo.UsuarioCaptura, DateTime.Now, motivo.UsuarioModifico, DateTime.Now);
                    spMA.Execute();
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
                    if (spMA != null)
                    {
                        spMA.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spMA.Dispose();
                    }
                }
            }
            return result;
        }
        public bool DeleteLogicEntity(MotivoAsesoria motivo)
        {
            bool result = false;
            ResourceAccess.Procedures.uspMotivoAsesoria spMA = new ResourceAccess.Procedures.uspMotivoAsesoria();

            if (motivo != null)
            {
               // System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spMA.UseTransaction = false; //true;
                    //spE.ActiveTransaction = tran;
                    spMA.Prepare(action, motivo.MotivoAsesoriaID, motivo.Nombre, motivo.Activo, motivo.UsuarioCaptura, DateTime.Now, motivo.UsuarioModifico, DateTime.Now);
                    spMA.Execute();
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
                    if (spMA != null)
                    {
                        spMA.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spMA.Dispose();
                    }
                }
            }
            return result;
        }


    }
}
