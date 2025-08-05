using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class EmpresaDomicilioBL : EmpresaDomicilio
    {
        public List<EmpresaDomicilio> GetCatalog()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspEmpresaDomicilio spED = new ResourceAccess.Procedures.uspEmpresaDomicilio();
            try
            {
                #region Consultar el listado de Empresa Domicilios activos
                                
                spED.UseTransaction = false;

                spED.Prepare(tipo, null, null);  // listar domicilios

                System.Data.DataSet ds = spED.ToDataSet();

                List<EmpresaDomicilio> ListED = new List<EmpresaDomicilio>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    EmpresaDomicilio ED = new EmpresaDomicilio();

                    ED.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    ED.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    ED.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    ED.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    ED.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    ED.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    ED.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");


                    ListED.Add(ED);

                }

                #endregion

                return ListED;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spED != null)
                {
                    spED.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spED.Dispose();
                }

            }




        }

        public EmpresaDomicilio GetEmpDomicilio(string EmpID, string DomID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspEmpresaDomicilio spED = new ResourceAccess.Procedures.uspEmpresaDomicilio();
            try
            {
                #region Consultar el listado de Empresa Domicilios activos
                                
                spED.UseTransaction = false;

                spED.Prepare(tipo, Guid.Parse(EmpID) , Guid.Parse(DomID));  // listar domicilios

                System.Data.DataSet ds = spED.ToDataSet();

                List<EmpresaDomicilio> ListED = new List<EmpresaDomicilio>();
                EmpresaDomicilio ED = new EmpresaDomicilio();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    ED = new EmpresaDomicilio();

                    ED.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    ED.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    ED.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    ED.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    ED.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    ED.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    ED.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");

                }

                #endregion

                return ED;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spED != null)
                {
                    spED.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spED.Dispose();
                }

            }

        }

        public EmpresaDomicilio[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspEmpresaDomicilio spPD = new ResourceAccess.Procedures.uspEmpresaDomicilio();
            try
            {
                #region Consultar el listado de Empresas  Domicilios
                                
                spPD.UseTransaction = false;

                spPD.Prepare(tipo, null, null);  // listar domicilios

                System.Data.DataSet ds = spPD.ToDataSet();

                EmpresaDomicilio[] ListED = new EmpresaDomicilio[ds.Tables[0].Rows.Count];


                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {

                    EmpresaDomicilio ED = new EmpresaDomicilio();

                    ED.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    ED.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    ED.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    ED.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    ED.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    ED.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    ED.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");


                    ListED[i] = ED;

                    i += 1;

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListED;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spPD != null)
                {
                    spPD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spPD.Dispose();
                }

            }




        }

        public bool AddEntity(EmpresaDomicilio empresaDom)
        {
            bool result = false;
            ResourceAccess.Procedures.uspEmpresaDomicilio spED = new ResourceAccess.Procedures.uspEmpresaDomicilio();

            if (empresaDom != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spED.UseTransaction = true;
                    spED.ActiveTransaction = tran;
                    spED.Prepare(action, empresaDom.EmpresaID, empresaDom.DomicilioID,
                        empresaDom.UsuarioCaptura, empresaDom.FechaCaptura, empresaDom.UsuarioModifico,
                        empresaDom.FechaModifico, empresaDom.Activo);

                    spED.Execute();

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
                    if (spED != null)
                    {
                        spED.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spED.Dispose();
                    }

                }
            }

            return result;
        }


        public bool UpdateEntity(EmpresaDomicilio empresaDom)
        {
            bool result = false;
            ResourceAccess.Procedures.uspEmpresaDomicilio spED = new ResourceAccess.Procedures.uspEmpresaDomicilio();
            if (empresaDom != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spED.UseTransaction = true;
                    spED.ActiveTransaction = tran;
                    spED.Prepare(action, empresaDom.EmpresaID, empresaDom.DomicilioID,
                        empresaDom.UsuarioModifico,
                        empresaDom.FechaModifico, empresaDom.Activo);

                    spED.Execute();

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
                    if (spED != null)
                    {
                        spED.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spED.Dispose();
                    }

                }
            }

            return result;
        }

        public bool DeleteLogicEntity(EmpresaDomicilio empresaDom)
        {
            bool result = false;
            ResourceAccess.Procedures.uspEmpresaDomicilio spED = new ResourceAccess.Procedures.uspEmpresaDomicilio();
            if (empresaDom != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spED.UseTransaction = true;
                    spED.ActiveTransaction = tran;
                    spED.Prepare(action, empresaDom.EmpresaID, empresaDom.DomicilioID,
                        empresaDom.UsuarioModifico,
                        empresaDom.FechaModifico, empresaDom.Activo);

                    spED.Execute();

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
                    if (spED != null)
                    {
                        spED.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spED.Dispose();
                    }

                }
            }

            return result;
        }

    }
}
