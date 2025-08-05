using CCL.BusinessEntities;
using System;
using System.Collections.Generic;

namespace CCL.BusinessLogic
{
    public class ConvenioChequeBL : ConvenioCheque
    {

        public ConvenioCheque GetConvChequeByConvID(string ConvenioID)
        {

            int tipo = (Int16)DBAction.BUSCAR;


            CCL.ResourceAccess.Procedures.uspConvenioCheque spC = new ResourceAccess.Procedures.uspConvenioCheque();
            try
            {
                #region Consultar el listado 

                
                spC.UseTransaction = false;

                spC.Prepare(tipo, ConvenioID, 1);  // listar Convenio

                System.Data.DataSet ds = spC.ToDataSet();
                ConvenioCheque C = new ConvenioCheque();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    C = new ConvenioCheque()
                    {
                        ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0"),
                        BancoCheque = Convert.ToString(dr["BancoCheque"] != null && dr["BancoCheque"] != DBNull.Value ? dr["BancoCheque"] : ""),
                        ConvenioChequeID = Int64.Parse(dr["ConvenioChequeID"] != null && dr["ConvenioChequeID"] != DBNull.Value ? dr["ConvenioChequeID"].ToString() : "0"),
                        CuentaCheque = Convert.ToString(dr["CuentaCheque"] != null && dr["CuentaCheque"] != DBNull.Value ? dr["CuentaCheque"] : ""),
                        NumeroCheque = Convert.ToString(dr["NumeroCheque"] != null && dr["NumeroCheque"] != DBNull.Value ? dr["NumeroCheque"] : ""),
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


        public bool AddEntity(ConvenioCheque conveniocheque)
        {
            //Int64 ResultID = 0; // Int64.Parse("0");
            bool result = false;

            if (conveniocheque != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                ResourceAccess.Procedures.uspConvenioCheque spC = new ResourceAccess.Procedures.uspConvenioCheque();

                try
                {
                    int action = (Int16)DBAction.INSERT;
                    //  tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    

                    spC.UseTransaction = false; // true;
                    //spA.ActiveTransaction = tran;
                    spC.Prepare(action, null,
                        conveniocheque.ConvenioID,
                        conveniocheque.NumeroCheque,
                        conveniocheque.CuentaCheque,
                        conveniocheque.BancoCheque,                       
                        conveniocheque.Activo);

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

        public bool UpdateEntity(ConvenioCheque conveniocheque)
        {
            bool result = false;
            if (conveniocheque != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                ResourceAccess.Procedures.uspConvenioCheque spC = new ResourceAccess.Procedures.uspConvenioCheque();
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    

                    spC.UseTransaction = false; // true;
                    //spA.ActiveTransaction = tran;
                    spC.Prepare(action, conveniocheque.ConvenioChequeID,
                        conveniocheque.ConvenioID,
                        conveniocheque.NumeroCheque,
                        conveniocheque.CuentaCheque,
                        conveniocheque.BancoCheque,
                        conveniocheque.Activo);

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

        public bool DeleteLogicEntity(ConvenioCheque conveniocheque)
        {
            bool result = false;
            if (conveniocheque != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                ResourceAccess.Procedures.uspConvenioCheque spC = new ResourceAccess.Procedures.uspConvenioCheque();

                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spC.UseTransaction = false;   // true;
                    //spA.ActiveTransaction = tran;
                    spC.Prepare(action, conveniocheque.ConvenioChequeID, null,null,null,null, 0);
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
