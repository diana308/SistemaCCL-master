using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class ConvenioEspecieBL : ConvenioEspecie
    {
        public List<ConvenioEspecie> GetConvEspecieByConvID(string ConvenioID)
        {

            int tipo = (Int16)DBAction.BUSCAR;

            try
            {
                #region Consultar el listado 

                CCL.ResourceAccess.Procedures.uspConvenioEspecie spC = new ResourceAccess.Procedures.uspConvenioEspecie();
                spC.UseTransaction = false;

                spC.Prepare(tipo, ConvenioID, 1);  // listar Convenio

                System.Data.DataSet ds = spC.ToDataSet();
                List<ConvenioEspecie> ListC = new List<ConvenioEspecie>();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        ConvenioEspecie C = new ConvenioEspecie()
                        {
                            ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0"),
                            Cantidad = Decimal.Parse(dr["Cantidad"] != null && dr["Cantidad"] != DBNull.Value ? dr["Cantidad"].ToString() : "0.0"),
                            Descripcion = Convert.ToString(dr["Descripcion"] != null && dr["Descripcion"] != DBNull.Value ? dr["Descripcion"].ToString() : ""),
                            ConvenioEspecieID = Int64.Parse(dr["ConvenioEspecieID"] != null && dr["ConvenioEspecieID"] != DBNull.Value ? dr["ConvenioEspecieID"].ToString() : "0"),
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

        public ConvenioEspecie[] GetConvEspecieArrayByConvID(string ConvenioID)
        {

            int tipo = (Int16)DBAction.BUSCAR;

            try
            {
                #region Consultar el listado 

                CCL.ResourceAccess.Procedures.uspConvenioEspecie spC = new ResourceAccess.Procedures.uspConvenioEspecie();
                spC.UseTransaction = false;

                spC.Prepare(tipo, ConvenioID, 1);  // listar Convenio

                System.Data.DataSet ds = spC.ToDataSet();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    ConvenioEspecie[] ListC = new ConvenioEspecie[ds.Tables[0].Rows.Count];
                    int i = 0;


                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        ConvenioEspecie C = new ConvenioEspecie()
                        {
                            ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0"),
                            Cantidad = Decimal.Parse(dr["Cantidad"] != null && dr["Cantidad"] != DBNull.Value ? dr["Cantidad"].ToString() : "0.0"),
                            Descripcion = Convert.ToString(dr["Descripcion"] != null && dr["Descripcion"] != DBNull.Value ? dr["Descripcion"].ToString() : ""),
                            ConvenioEspecieID = Int64.Parse(dr["ConvenioEspecieID"] != null && dr["ConvenioEspecieID"] != DBNull.Value ? dr["ConvenioEspecieID"].ToString() : "0"),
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

        public ConvenioEspecie GetConvEspecieByEspID(string ConvenioEspecieID)
        {

            int tipo = (Int16)DBAction.BUSCAR;

            try
            {
                #region Consultar el listado 

                CCL.ResourceAccess.Procedures.uspConvenioEspecie spC = new ResourceAccess.Procedures.uspConvenioEspecie();
                spC.UseTransaction = false;

                spC.Prepare(tipo, ConvenioEspecieID,null, null, null, null, null, null);  // listar Convenio

                System.Data.DataSet ds = spC.ToDataSet();
                ConvenioEspecie C = new ConvenioEspecie();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    C = new ConvenioEspecie()
                    {
                        ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0"),
                        Cantidad = Decimal.Parse(dr["Cantidad"] != null && dr["Cantidad"] != DBNull.Value ? dr["Cantidad"].ToString() : "0.0"),
                        Descripcion = Convert.ToString(dr["Descripcion"] != null && dr["Descripcion"] != DBNull.Value ? dr["Descripcion"].ToString() : ""),
                        ConvenioEspecieID = Int64.Parse(dr["ConvenioEspecieID"] != null && dr["ConvenioEspecieID"] != DBNull.Value ? dr["ConvenioEspecieID"].ToString() : "0"),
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

        public bool AddEntity(ConvenioEspecie convenioespecie)
        {
            //Int64 ResultID = 0; // Int64.Parse("0");
            bool result = false;

            if (convenioespecie != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    //  tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    ResourceAccess.Procedures.uspConvenioEspecie spC = new ResourceAccess.Procedures.uspConvenioEspecie();

                    spC.UseTransaction = false; // true;
                    //spA.ActiveTransaction = tran;
                    spC.Prepare(action, null,
                        convenioespecie.ConvenioID,
                        convenioespecie.CantidadXIncumplimiento,
                        convenioespecie.Descripcion,
                        convenioespecie.FechaPago,
                        convenioespecie.Cantidad,
                        convenioespecie.Activo);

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

        public bool UpdateEntity(ConvenioEspecie convenioespecie)
        {
            bool result = false;
            if (convenioespecie != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    ResourceAccess.Procedures.uspConvenioEspecie spC = new ResourceAccess.Procedures.uspConvenioEspecie();

                    spC.UseTransaction = false; // true;
                                                //spA.ActiveTransaction = tran;
                    spC.Prepare(action, convenioespecie.ConvenioEspecieID ,
                       convenioespecie.ConvenioID,
                       convenioespecie.CantidadXIncumplimiento,
                       convenioespecie.Descripcion,
                       convenioespecie.FechaPago,
                       convenioespecie.Cantidad,
                       convenioespecie.Activo);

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

        public bool DeleteLogicEntity(ConvenioEspecie convenioespecie)
        {
            bool result = false;
            if (convenioespecie != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    ResourceAccess.Procedures.uspConvenioEspecie spC = new ResourceAccess.Procedures.uspConvenioEspecie();
                    spC.UseTransaction = false;   // true;
                    //spA.ActiveTransaction = tran;
                    spC.Prepare(action, convenioespecie.ConvenioEspecieID,null, null, null, null, null, 0);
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
