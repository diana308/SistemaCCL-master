using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class ConvenioDiferidoBL : ConvenioDiferido
    {
        public List<ConvenioDiferido> GetConvDiferidoByConvID(string ConvenioID)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspConvenioDiferido spC = new ResourceAccess.Procedures.uspConvenioDiferido();
            try
            {
                #region Consultar el listado 

                
                spC.UseTransaction = false;

                spC.Prepare(tipo, ConvenioID, 1);  // listar Convenio

                System.Data.DataSet ds = spC.ToDataSet();
                List<ConvenioDiferido> ListC = new List<ConvenioDiferido>();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    
                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        ConvenioDiferido C = new ConvenioDiferido()
                        {
                            ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0"),
                            CantidadPago = Decimal.Parse(dr["CantidadPago"] != null && dr["CantidadPago"] != DBNull.Value ? dr["CantidadPago"].ToString() : "0.0"),
                            ConvenioDiferidoID = Int64.Parse(dr["ConvenioDiferidoID"] != null && dr["ConvenioDiferidoID"] != DBNull.Value ? dr["ConvenioDiferidoID"].ToString() : "0"),
                            CantidadXIncumplimiento = Decimal.Parse(dr["CantidadXIncumplimiento"] != null && dr["CantidadXIncumplimiento"] != DBNull.Value ? dr["CantidadXIncumplimiento"].ToString() : "0.0"),
                            FechaPago = UtileriasBL.GetDateValue(dr["FechaPago"] != null && dr["FechaPago"] != DBNull.Value ? dr["FechaPago"].ToString() : DateTime.MinValue.ToString()),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0)
                        };

                        ListC.Add(C);

                    }
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListC;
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

        public ConvenioDiferido[] GetConvDiferidoArrayByConvID(string ConvenioID)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspConvenioDiferido spC = new ResourceAccess.Procedures.uspConvenioDiferido();
            try
            {
                #region Consultar el listado 

                
                spC.UseTransaction = false;

                spC.Prepare(tipo, ConvenioID, 1);  // listar Convenio

                System.Data.DataSet ds = spC.ToDataSet();
                
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    ConvenioDiferido[] ListC = new ConvenioDiferido[ds.Tables[0].Rows.Count];
                    int i = 0;


                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        ConvenioDiferido C = new ConvenioDiferido()
                        {
                            ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0"),
                            CantidadPago = Decimal.Parse(dr["CantidadPago"] != null && dr["CantidadPago"] != DBNull.Value ? dr["CantidadPago"].ToString() : "0.0"),
                            ConvenioDiferidoID = Int64.Parse(dr["ConvenioDiferidoID"] != null && dr["ConvenioDiferidoID"] != DBNull.Value ? dr["ConvenioDiferidoID"].ToString() : "0"),
                            CantidadXIncumplimiento = Decimal.Parse(dr["CantidadXIncumplimiento"] != null && dr["CantidadXIncumplimiento"] != DBNull.Value ? dr["CantidadXIncumplimiento"].ToString() : "0.0"),
                            FechaPago = UtileriasBL.GetDateValue(dr["FechaPago"] != null && dr["FechaPago"] != DBNull.Value ? dr["FechaPago"].ToString() : DateTime.MinValue.ToString()),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0)
                        };

                        ListC[i] = C;
                        i += 1;

                    }


                    return ListC;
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
                if (spC != null)
                {
                    spC.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spC.Dispose();
                }
            }
        }

        public ConvenioDiferido GetConvDiferidoByDifID(string ConvenioDiferidoID  )
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspConvenioDiferido spC = new ResourceAccess.Procedures.uspConvenioDiferido();

            try
            {
                #region Consultar el listado 

                
                spC.UseTransaction = false;

                spC.Prepare(tipo, ConvenioDiferidoID, null,null,null,null,null);  // listar Convenio

                System.Data.DataSet ds = spC.ToDataSet();
                ConvenioDiferido C = new ConvenioDiferido();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    C = new ConvenioDiferido()
                    {
                        ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0"),
                        CantidadPago = Decimal.Parse(dr["CantidadPago"] != null && dr["CantidadPago"] != DBNull.Value ? dr["CantidadPago"].ToString() : "0.0"),
                        ConvenioDiferidoID = Int64.Parse(dr["ConvenioDiferidoID"] != null && dr["ConvenioDiferidoID"] != DBNull.Value ? dr["ConvenioDiferidoID"].ToString() : "0"),
                        CantidadXIncumplimiento = Decimal.Parse(dr["CantidadXIncumplimiento"] != null && dr["CantidadXIncumplimiento"] != DBNull.Value ? dr["CantidadXIncumplimiento"].ToString() : "0.0"),
                        FechaPago = UtileriasBL.GetDateValue(dr["FechaPago"] != null && dr["FechaPago"] != DBNull.Value ? dr["FechaPago"].ToString() : DateTime.MinValue.ToString()),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0)

                    };
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return C;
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

        public bool AddEntity(ConvenioDiferido conveniodiferido)
        {
            //Int64 ResultID = 0; // Int64.Parse("0");
            bool result = false;

            if (conveniodiferido != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                ResourceAccess.Procedures.uspConvenioDiferido spC = new ResourceAccess.Procedures.uspConvenioDiferido();

                try
                {
                    int action = (Int16)DBAction.INSERT;
                    //  tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spC.UseTransaction = false; // true;
                    //spA.ActiveTransaction = tran;
                    spC.Prepare(action, null,
                        conveniodiferido.ConvenioID,
                        conveniodiferido.CantidadXIncumplimiento,
                        conveniodiferido.FechaPago,
                        conveniodiferido.CantidadPago,
                        conveniodiferido.Activo);

                    spC.Execute();

                    result = true;

                    //tran.Commit();

                }
                catch (Exception ex)
                {

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    return false;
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
            return result;
        }

        public bool UpdateEntity(ConvenioDiferido conveniodiferido)
        {
            bool result = false;
            if (conveniodiferido != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                ResourceAccess.Procedures.uspConvenioDiferido spC = new ResourceAccess.Procedures.uspConvenioDiferido();
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();                    

                    spC.UseTransaction = false; // true;
                    //spA.ActiveTransaction = tran;
                    spC.Prepare(action, conveniodiferido.ConvenioDiferidoID ,
                        conveniodiferido.ConvenioID,
                        conveniodiferido.CantidadXIncumplimiento,
                        conveniodiferido.FechaPago,
                        conveniodiferido.CantidadPago,
                        conveniodiferido.Activo);

                    spC.Execute();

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

        public bool DeleteLogicEntity(ConvenioDiferido conveniodiferido)
        {
            bool result = false;
            if (conveniodiferido != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                ResourceAccess.Procedures.uspConvenioDiferido spC = new ResourceAccess.Procedures.uspConvenioDiferido();

                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spC.UseTransaction = false;   // true;
                    //spA.ActiveTransaction = tran;
                    spC.Prepare(action, conveniodiferido.ConvenioDiferidoID, null, null, null, null, 0);
                    spC.Execute();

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
