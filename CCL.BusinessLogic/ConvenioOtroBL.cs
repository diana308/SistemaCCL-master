using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class ConvenioOtroBL : ConvenioOtro
    {
        public List<ConvenioOtro> GetConvOtroByConvID(string ConvenioID)
        {

            int tipo = (Int16)DBAction.BUSCAR;

            try
            {
                #region Consultar el listado 

                CCL.ResourceAccess.Procedures.uspConvenioOtro spC = new ResourceAccess.Procedures.uspConvenioOtro();
                spC.UseTransaction = false;

                spC.Prepare(tipo, ConvenioID, 1);  // listar Convenio

                System.Data.DataSet ds = spC.ToDataSet();
                List<ConvenioOtro> ListC = new List<ConvenioOtro>();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        ConvenioOtro C = new ConvenioOtro()
                        {
                            ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0"),
                            Descripcion = Convert.ToString(dr["Descripcion"] != null && dr["Descripcion"] != DBNull.Value ? dr["Descripcion"].ToString() : ""),
                            ConvenioOtroID = Int64.Parse(dr["ConvenioOtroID"] != null && dr["ConvenioOtroID"] != DBNull.Value ? dr["ConvenioOtroID"].ToString() : "0"),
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

            }
        }

        public ConvenioOtro[] GetConvOtroArrayByConvID(string ConvenioID)
        {

            int tipo = (Int16)DBAction.BUSCAR;

            try
            {
                #region Consultar el listado 

                CCL.ResourceAccess.Procedures.uspConvenioOtro spC = new ResourceAccess.Procedures.uspConvenioOtro();
                spC.UseTransaction = false;

                spC.Prepare(tipo, ConvenioID, 1);  // listar Convenio

                System.Data.DataSet ds = spC.ToDataSet();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    ConvenioOtro[] ListC = new ConvenioOtro[ds.Tables[0].Rows.Count];
                    int i = 0;


                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        ConvenioOtro C = new ConvenioOtro()
                        {
                            ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0"),
                            Descripcion = Convert.ToString(dr["Descripcion"] != null && dr["Descripcion"] != DBNull.Value ? dr["Descripcion"].ToString() : ""),
                            ConvenioOtroID = Int64.Parse(dr["ConvenioOtroID"] != null && dr["ConvenioOtroID"] != DBNull.Value ? dr["ConvenioOtroID"].ToString() : "0"),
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

            }
        }

        public ConvenioOtro GetConvOtroByOtroID(string ConvenioOtroID)
        {

            int tipo = (Int16)DBAction.BUSCAR;

            try
            {
                #region Consultar el listado 

                CCL.ResourceAccess.Procedures.uspConvenioOtro spC = new ResourceAccess.Procedures.uspConvenioOtro();
                spC.UseTransaction = false;

                spC.Prepare(tipo, ConvenioOtroID, null, null, null, null, null);  // listar Convenio

                System.Data.DataSet ds = spC.ToDataSet();
                ConvenioOtro C = new ConvenioOtro();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    C = new ConvenioOtro()
                    {
                        ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0"),
                        Descripcion = Convert.ToString(dr["Descripcion"] != null && dr["Descripcion"] != DBNull.Value ? dr["Descripcion"].ToString() : ""),
                        ConvenioOtroID = Int64.Parse(dr["ConvenioOtroID"] != null && dr["ConvenioOtroID"] != DBNull.Value ? dr["ConvenioOtroID"].ToString() : "0"),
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

            }
        }

        public bool AddEntity(ConvenioOtro conveniootro)
        {
            //Int64 ResultID = 0; // Int64.Parse("0");
            bool result = false;

            if (conveniootro != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    //  tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    ResourceAccess.Procedures.uspConvenioOtro spC = new ResourceAccess.Procedures.uspConvenioOtro();

                    spC.UseTransaction = false; // true;
                    //spA.ActiveTransaction = tran;
                    spC.Prepare(action, null,
                        conveniootro.ConvenioID,
                        conveniootro.CantidadXIncumplimiento,
                        conveniootro.Descripcion,
                        conveniootro.FechaPago,
                        conveniootro.Activo);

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

                }
            }
            return result;
        }

        public bool UpdateEntity(ConvenioOtro conveniootro)
        {
            bool result = false;
            if (conveniootro != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    ResourceAccess.Procedures.uspConvenioOtro spC = new ResourceAccess.Procedures.uspConvenioOtro();

                    //spA.ActiveTransaction = tran;
                    spC.UseTransaction = false;

                    spC.Prepare(action, conveniootro.ConvenioOtroID,
                        conveniootro.ConvenioID,
                        conveniootro.CantidadXIncumplimiento,
                        conveniootro.Descripcion,
                        conveniootro.FechaPago,
                        conveniootro.Activo);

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
                    //if (tran != null)
                    //{
                    //    tran.Dispose();
                    //    tran = null;
                    //}
                }
            }
            return result;
        }

        public bool DeleteLogicEntity(ConvenioOtro conveniootro)
        {
            bool result = false;
            if (conveniootro != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    ResourceAccess.Procedures.uspConvenioOtro spC = new ResourceAccess.Procedures.uspConvenioOtro();
                    spC.UseTransaction = false;   // true;
                    //spA.ActiveTransaction = tran;
                    spC.Prepare(action, conveniootro.ConvenioOtroID, null, null, null, null, 0);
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
                    //if (tran != null)
                    //{
                    //    tran.Dispose();
                    //    tran = null;
                    //}
                }
            }
            return result;
        }
    
    }
}
