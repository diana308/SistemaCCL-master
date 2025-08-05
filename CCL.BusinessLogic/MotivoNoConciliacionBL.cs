using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class MotivoNoConciliacionBL : MotivoNoConciliacion
    {
        public List<MotivoNoConciliacion> GetCatalog()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspMotivoNoConciliacion spMN = new ResourceAccess.Procedures.uspMotivoNoConciliacion();

            try
            {
                #region Consultar el listado de motivos


                spMN.UseTransaction = false;

                spMN.Prepare(tipo);  // listar Motivo
                System.Data.DataSet ds = spMN.ToDataSet();

                List<MotivoNoConciliacion> ListMN = new List<MotivoNoConciliacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListMN.Add(
                        new MotivoNoConciliacion()
                        {
                            MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"]),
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

                return ListMN;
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

        
        public List<MotivoNoConciliacion> GetMotivoNoConciliacionActivo(string Activo)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspMotivoNoConciliacion spMN = new ResourceAccess.Procedures.uspMotivoNoConciliacion();

            try
            {
                #region Consultar el listado de motivos

                spMN.UseTransaction = false;

                spMN.Prepare(tipo, null,null,Int16.Parse(Activo),null,null,null,null);  // listar Motivo
                System.Data.DataSet ds = spMN.ToDataSet();

                List<MotivoNoConciliacion> ListMN = new List<MotivoNoConciliacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListMN.Add(
                        new MotivoNoConciliacion()
                        {
                            MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"]),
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

                return ListMN;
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

        public MotivoNoConciliacion[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspMotivoNoConciliacion spMN = new ResourceAccess.Procedures.uspMotivoNoConciliacion();

            try
            {
                #region Consultar el listado de MotivoNoConciliacion


                spMN.UseTransaction = false;

                spMN.Prepare(tipo);  // listar MotivoAsesoria

                System.Data.DataSet ds = spMN.ToDataSet();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    MotivoNoConciliacion[] ListMN = new MotivoNoConciliacion[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        MotivoNoConciliacion M = new MotivoNoConciliacion()
                        {
                            MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"]),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        };

                        ListMN[i] = M;
                        i += 1;
                    }

                    return ListMN;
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

        public bool AddEntity(MotivoNoConciliacion motivo)
        {
            bool result = false;
            ResourceAccess.Procedures.uspMotivoNoConciliacion spMN = new ResourceAccess.Procedures.uspMotivoNoConciliacion();

            if (motivo != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spMN.UseTransaction = true;
                    spMN.ActiveTransaction = tran;
                    spMN.Prepare(action, null, motivo.Nombre, motivo.Activo, motivo.UsuarioCaptura, DateTime.Now, motivo.UsuarioModifico, DateTime.Now);
                    spMN.Execute();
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
                    if (spMN != null)
                    {
                        spMN.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spMN.Dispose();
                    }
                }
            }
            return result;
        }

        public bool UpdateEntity(MotivoNoConciliacion motivo)
        {
            bool result = false;
            ResourceAccess.Procedures.uspMotivoNoConciliacion spMN = new ResourceAccess.Procedures.uspMotivoNoConciliacion();

            if (motivo != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spMN.UseTransaction = false; //true;
                    //spMA.ActiveTransaction = tran;
                    spMN.Prepare(action, motivo.MotivoNoConciliacionID, motivo.Nombre, motivo.Activo, motivo.UsuarioCaptura, DateTime.Now, motivo.UsuarioModifico, DateTime.Now);
                    spMN.Execute();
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
                    if (spMN != null)
                    {
                        spMN.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spMN.Dispose();
                    }
                }
            }
            return result;
        }
        public bool DeleteLogicEntity(MotivoNoConciliacion motivo)
        {
            bool result = false;
            ResourceAccess.Procedures.uspMotivoNoConciliacion spMN = new ResourceAccess.Procedures.uspMotivoNoConciliacion();
            if (motivo != null)
            {
                // System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spMN.UseTransaction = false; //true;
                    //spE.ActiveTransaction = tran;
                    spMN.Prepare(action, motivo.MotivoNoConciliacionID, motivo.Nombre, motivo.Activo, motivo.UsuarioCaptura, DateTime.Now, motivo.UsuarioModifico, DateTime.Now);
                    spMN.Execute();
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
                    if (spMN != null)
                    {
                        spMN.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spMN.Dispose();
                    }
                }
            }
            return result;
        }

    }
}
