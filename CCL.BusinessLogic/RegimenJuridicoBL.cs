using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.ResourceAccess;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class RegimenJuridicoBL : RegimenJuridico
    {
        public List<RegimenJuridico> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspRegimenJuridico spRegimenJuridico = new ResourceAccess.Procedures.uspRegimenJuridico();
            try
            {
                #region Consultar el listado de regimenes


                
                spRegimenJuridico.UseTransaction = false;

                spRegimenJuridico.Prepare(tipo, null);  // listar regimen jurídico

                System.Data.DataSet ds = spRegimenJuridico.ToDataSet();

                List<RegimenJuridico> LstRegimenJuridico = new List<RegimenJuridico>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    LstRegimenJuridico.Add(
                        new RegimenJuridico()
                        {
                            RegimenJuridicoID = Convert.ToInt64(dr["RegimenJuridicoID"]),
                            Nombre = Convert.ToString(dr["Nombre"]),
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

                return LstRegimenJuridico;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spRegimenJuridico != null)
                {
                    spRegimenJuridico.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spRegimenJuridico.Dispose();
                }

            }
        }

        public RegimenJuridico[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspRegimenJuridico spRegimenJuridico = new ResourceAccess.Procedures.uspRegimenJuridico();
            try
            {
                #region Consultar el listado de regimenes


                
                spRegimenJuridico.UseTransaction = false;

                spRegimenJuridico.Prepare(tipo, null);  // listar regimen jurídico

                System.Data.DataSet ds = spRegimenJuridico.ToDataSet();

                RegimenJuridico[] LstRJ = new RegimenJuridico[ds.Tables[0].Rows.Count];
                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    LstRJ[i] =
                        new RegimenJuridico()
                        {
                            RegimenJuridicoID = Convert.ToInt64(dr["RegimenJuridicoID"]),
                            Nombre = Convert.ToString(dr["Nombre"]),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        };
                    i += 1;
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return LstRJ;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spRegimenJuridico != null)
                {
                    spRegimenJuridico.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spRegimenJuridico.Dispose();
                }
            }
        }


        public bool AddEntity(RegimenJuridico regimenJuridico)
        {
            bool result = false;
            ResourceAccess.Procedures.uspRegimenJuridico spRegimenJuridico = new ResourceAccess.Procedures.uspRegimenJuridico();

            if (regimenJuridico != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spRegimenJuridico.UseTransaction = true;
                    spRegimenJuridico.ActiveTransaction = tran;
                    spRegimenJuridico.Prepare(action, null, regimenJuridico.Nombre, regimenJuridico.Activo, regimenJuridico.UsuarioCaptura, DateTime.Now, regimenJuridico.UsuarioModifico, DateTime.Now);
                    spRegimenJuridico.Execute();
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
                    if (spRegimenJuridico != null)
                    {
                        spRegimenJuridico.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spRegimenJuridico.Dispose();
                    }
                }
            }
            return result;
        }
        public bool UpdateEntity(RegimenJuridico regimenJuridico)
        {
            bool result = false;
            ResourceAccess.Procedures.uspRegimenJuridico spRJ = new ResourceAccess.Procedures.uspRegimenJuridico();

            if (regimenJuridico != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spRJ.UseTransaction = true;
                    spRJ.ActiveTransaction = tran;
                    spRJ.Prepare(action, regimenJuridico.RegimenJuridicoID, regimenJuridico.Nombre, regimenJuridico.Activo, regimenJuridico.UsuarioCaptura, DateTime.Now, regimenJuridico.UsuarioModifico, DateTime.Now);
                    spRJ.Execute();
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
                    if (spRJ != null)
                    {
                        spRJ.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spRJ.Dispose();
                    }
                }
            }
            return result;
        }
        public bool DeleteLogicEntity(RegimenJuridico regimenJuridico)
        {
            bool result = false;

            if (regimenJuridico != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                ResourceAccess.Procedures.uspRegimenJuridico spRJ = new ResourceAccess.Procedures.uspRegimenJuridico();

                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spRJ.UseTransaction = true;
                    spRJ.ActiveTransaction = tran;
                    spRJ.Prepare(action, regimenJuridico.RegimenJuridicoID);
                    spRJ.Execute();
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
                    if (spRJ != null)
                    {
                        spRJ.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spRJ.Dispose();
                    }
                }
            }
            return result;
        }
    }
}
