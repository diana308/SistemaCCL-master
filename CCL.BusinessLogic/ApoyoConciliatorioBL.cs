using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class ApoyoConciliatorioBL : ApoyoConciliatorio
    {
        public List<ApoyoConciliatorio> GetCatalog()
        {
            int tipo = (Int16)DBAction.SELECT;
            try
            {
                #region Consultar el listado 
                CCL.ResourceAccess.Procedures.uspApoyoConciliatorio spAC = new ResourceAccess.Procedures.uspApoyoConciliatorio();
                spAC.UseTransaction = false;
                spAC.Prepare(tipo, null, null, null, null, null, null, null, null, null, null, null, null, null, null);  // listar ApoyoConciliatorio
                System.Data.DataSet ds = spAC.ToDataSet();
                List<ApoyoConciliatorio> ListAC = new List<ApoyoConciliatorio>();
                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ApoyoConciliatorio AC = new ApoyoConciliatorio()
                    {
                        ApoyoConciliatorioID = Int64.Parse(dr["ApoyoConciliatorioID"] != null && dr["ApoyoConciliatorioID"] != DBNull.Value ? dr["ApoyoConciliatorioID"].ToString() : "0"),
                        OrganismoSolicitante = dr["OrganismoSolicitante"] != null && dr["OrganismoSolicitante"] != DBNull.Value ? dr["OrganismoSolicitante"].ToString() : "",
                        FechaInicio = dr["FechaInicio"] != null && dr["FechaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaInicio"].ToString()) : DateTime.MinValue,
                        FechaFin = dr["FechaFin"] != null && dr["FechaFin"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaFin"].ToString()) : DateTime.MinValue,
                        Lugar = dr["Lugar"] != null && dr["Lugar"] != DBNull.Value ? dr["Lugar"].ToString() : "",
                        Conciliador = dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"].ToString() : "",
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        HuboAcuerdo = Convert.ToBoolean(dr["HuboAcuerdo"] != null && dr["HuboAcuerdo"] != DBNull.Value ? dr["HuboAcuerdo"] : 0),
                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };
                    AC.Sede = new Sede();
                    AC.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    AC.Sede.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                    ListAC.Add(AC);
                }
                //ds.Tables[0].Rows[0].ItemArray
                #endregion
                return ListAC;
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
        public ApoyoConciliatorio GetApoyoConciliatorioPorID(string ApoyoConciliatorioID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            try
            {
                #region Consultar el listado 
                CCL.ResourceAccess.Procedures.uspApoyoConciliatorio spAC = new ResourceAccess.Procedures.uspApoyoConciliatorio();
                spAC.UseTransaction = false;
                spAC.Prepare(tipo, Int64.Parse(ApoyoConciliatorioID), null, null, null, null, null, null, null, null, null, null, null, null, null );  // listar ApoyoConciliatorios por Tipo ID
                System.Data.DataSet ds = spAC.ToDataSet();
                ApoyoConciliatorio AC = new ApoyoConciliatorio();
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];
                    AC = new ApoyoConciliatorio()
                    {
                        ApoyoConciliatorioID = Int64.Parse(dr["ApoyoConciliatorioID"] != null && dr["ApoyoConciliatorioID"] != DBNull.Value ? dr["ApoyoConciliatorioID"].ToString() : "0"),
                        OrganismoSolicitante = dr["OrganismoSolicitante"] != null && dr["OrganismoSolicitante"] != DBNull.Value ? dr["OrganismoSolicitante"].ToString() : "",
                        FechaInicio = dr["FechaInicio"] != null && dr["FechaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaInicio"].ToString()) : DateTime.MinValue,
                        FechaFin = dr["FechaFin"] != null && dr["FechaFin"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaFin"].ToString()) : DateTime.MinValue,
                        Lugar = dr["Lugar"] != null && dr["Lugar"] != DBNull.Value ? dr["Lugar"].ToString() : "",
                        Conciliador = dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"].ToString() : "",
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        HuboAcuerdo = Convert.ToBoolean(dr["HuboAcuerdo"] != null && dr["HuboAcuerdo"] != DBNull.Value ? dr["HuboAcuerdo"] : 0),
                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                };
                    AC.Sede = new Sede();
                    AC.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    AC.Sede.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                }
                //ds.Tables[0].Rows[0].ItemArray
                #endregion
                return AC;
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
        public List<ApoyoConciliatorio> GetApoyoConciliatorioPorUsuCap(string Usuario)
        {
            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            try
            {
                #region Consultar el listado 
                CCL.ResourceAccess.Procedures.uspApoyoConciliatorio spAC = new ResourceAccess.Procedures.uspApoyoConciliatorio();
                spAC.UseTransaction = false;
                spAC.Prepare(tipo, null, null, null, null, null, null, null, null, null, null, Usuario, null, null, null);  // listar ApoyoConciliatorio
                System.Data.DataSet ds = spAC.ToDataSet();
                List<ApoyoConciliatorio> ListAC = new List<ApoyoConciliatorio>();
                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ApoyoConciliatorio AC = new ApoyoConciliatorio()
                    {
                        ApoyoConciliatorioID = Int64.Parse(dr["ApoyoConciliatorioID"] != null && dr["ApoyoConciliatorioID"] != DBNull.Value ? dr["ApoyoConciliatorioID"].ToString() : "0"),
                        OrganismoSolicitante = dr["OrganismoSolicitante"] != null && dr["OrganismoSolicitante"] != DBNull.Value ? dr["OrganismoSolicitante"].ToString() : "",
                        FechaInicio = dr["FechaInicio"] != null && dr["FechaInicio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaInicio"].ToString()) : DateTime.MinValue,
                        FechaFin = dr["FechaFin"] != null && dr["FechaFin"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaFin"].ToString()) : DateTime.MinValue,
                        Lugar = dr["Lugar"] != null && dr["Lugar"] != DBNull.Value ? dr["Lugar"].ToString() : "",
                        Conciliador = dr["Conciliador"] != null && dr["Conciliador"] != DBNull.Value ? dr["Conciliador"].ToString() : "",
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        HuboAcuerdo = Convert.ToBoolean(dr["HuboAcuerdo"] != null && dr["HuboAcuerdo"] != DBNull.Value ? dr["HuboAcuerdo"] : 0),
                        Acuerdo = Convert.ToString(dr["Acuerdo"] != null && dr["Acuerdo"] != DBNull.Value ? dr["Acuerdo"] : ""),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };
                    AC.Sede = new Sede();
                    AC.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    AC.Sede.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                    AC.Sede.Abreviatura = Convert.ToString(dr["Abreviatura"] != null && dr["Abreviatura"] != DBNull.Value ? dr["Abreviatura"] : "");
                    ListAC.Add(AC);
                }
                //ds.Tables[0].Rows[0].ItemArray
                #endregion
                return ListAC;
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
        public Int64 AddEntity(ApoyoConciliatorio apoyoConciliatorio)
        {
            //bool result = false;
            Int64 ResultID = 0; // Int64.Parse("0");
            if (apoyoConciliatorio != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    ResourceAccess.Procedures.uspApoyoConciliatorio spAC = new ResourceAccess.Procedures.uspApoyoConciliatorio();
                    //spAC.UseTransaction = true;
                    //spAC.ActiveTransaction = tran;

                    spAC.Prepare(action,
                        null,
                        apoyoConciliatorio.OrganismoSolicitante != null ? apoyoConciliatorio.OrganismoSolicitante : "",
                        apoyoConciliatorio.FechaInicio,
                        apoyoConciliatorio.FechaFin,
                        apoyoConciliatorio.Lugar != null ? apoyoConciliatorio.Lugar : "",
                        apoyoConciliatorio.Sede.SedeID != null ? apoyoConciliatorio.Sede.SedeID : 0,                   
                        apoyoConciliatorio.Conciliador != null ? apoyoConciliatorio.Conciliador : "",
                        Convert.ToBoolean(apoyoConciliatorio.HuboAcuerdo),
                        apoyoConciliatorio.Acuerdo,
                        null,
                        apoyoConciliatorio.UsuarioCaptura,
                        DateTime.Now,
                        apoyoConciliatorio.UsuarioModifico,
                        DateTime.Now);
                    spAC.Execute();
                    ResultID = Int64.Parse(spAC.Parameters["ResultID"].Value.ToString());
                    //tran.Commit();
                    //result = true;
                }
                catch (Exception ex)
                {
                    //if (tran != null)
                    //{
                    //    tran.Rollback();
                    //}
                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    //result = false;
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
            return ResultID;
        }
        public bool UpdateEntity(ApoyoConciliatorio ApoyoConciliatorio)
        {
            bool result = false;
            if (ApoyoConciliatorio != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    ResourceAccess.Procedures.uspApoyoConciliatorio spAC = new ResourceAccess.Procedures.uspApoyoConciliatorio();
                    spAC.UseTransaction = false; // true;
                    spAC.Prepare(action,
                                ApoyoConciliatorio.ApoyoConciliatorioID,
                                ApoyoConciliatorio.OrganismoSolicitante != null ? ApoyoConciliatorio.OrganismoSolicitante : "",
                                ApoyoConciliatorio.FechaInicio,
                                ApoyoConciliatorio.FechaFin,
                                ApoyoConciliatorio.Lugar,
                                ApoyoConciliatorio.Sede.SedeID,// != null ? ApoyoConciliatorio.Sede.SedeID : 0,
                                ApoyoConciliatorio.Conciliador,
                                ApoyoConciliatorio.HuboAcuerdo,
                                ApoyoConciliatorio.Acuerdo,
                                null,
                                null,
                                null,
                                ApoyoConciliatorio.UsuarioModifico,
                                DateTime.Now
                   );
                    spAC.Execute();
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
        public bool DeleteLogicEntity(ApoyoConciliatorio ApoyoConciliatorio)
        {
            bool result = false;
            if (ApoyoConciliatorio != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    ResourceAccess.Procedures.uspApoyoConciliatorio spAC = new ResourceAccess.Procedures.uspApoyoConciliatorio();
                    spAC.UseTransaction = false;   // true;
                    //spA.ActiveTransaction = tran;
                    spAC.Prepare(action, ApoyoConciliatorio.ApoyoConciliatorioID, ApoyoConciliatorio.UsuarioModifico, DateTime.Now, 0);
                    spAC.Execute();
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
