using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class DiaInhabilBL : DiaInhabil
    {
        public List<DiaInhabil> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspDiaInhabil spD = new ResourceAccess.Procedures.uspDiaInhabil();

            try
            {
                #region Consultar el listado 

                spD.UseTransaction = false;

                spD.Prepare(tipo);  // listar grupos vulnerables

                System.Data.DataSet ds = spD.ToDataSet();

                List<DiaInhabil> ListD = new List<DiaInhabil>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    DiaInhabil D = new DiaInhabil()
                    {
                        Fecha = Convert.ToDateTime(dr["Fecha"] != null && dr["Fecha"] != DBNull.Value ? dr["Fecha"] : DateTime.MinValue),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"].ToString() : string.Empty),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        Activo = dr["Activo"] != null && dr["Activo"] != DBNull.Value ?
                                    dr["Activo"].ToString() == "1" ? true : false : false,

                    };
                    try
                    {
                        EsParcialXConciliador = Convert.ToBoolean(dr["EsParcialXConciliador"] != null && dr["EsParcialXConciliador"] != DBNull.Value ? dr["EsParcialXConciliador"] : false);
                    }
                    catch (Exception ex) { }

                    D.Sede = new Sede();
                    D.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");
                    D.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"].ToString() : string.Empty);

                    ListD.Add(D);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListD;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spD != null)
                {
                    spD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spD.Dispose();
                }
            }




        }

        public DiaInhabil[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspDiaInhabil spD = new ResourceAccess.Procedures.uspDiaInhabil();

            try
            {
                #region Consultar el listado 


                spD.UseTransaction = false;

                spD.Prepare(tipo);  // listar Excepciones

                System.Data.DataSet ds = spD.ToDataSet();

                DiaInhabil[] ListD = new DiaInhabil[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    DiaInhabil D = new DiaInhabil()
                    {
                        Fecha = Convert.ToDateTime(dr["Fecha"] != null && dr["Fecha"] != DBNull.Value ? dr["Fecha"] : DateTime.MinValue),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"].ToString() : string.Empty),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        Activo = dr["Activo"] != null && dr["Activo"] != DBNull.Value ?
                                    dr["Activo"].ToString() == "1" ? true : false : false,

                    };
                    try
                    {
                        EsParcialXConciliador = Convert.ToBoolean(dr["EsParcialXConciliador"] != null && dr["EsParcialXConciliador"] != DBNull.Value ? dr["EsParcialXConciliador"] : false);
                    }
                    catch (Exception ex) { }

                    D.Sede = new Sede();
                    D.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");
                    D.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"].ToString() : string.Empty);


                    ListD[i] = D;

                    i += 1;
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListD;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spD != null)
                {
                    spD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spD.Dispose();
                }
            }




        }


        public List<DiaInhabil> GetCatalogBySede(string SedeID)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspDiaInhabil spD = new ResourceAccess.Procedures.uspDiaInhabil();

            try
            {
                #region Consultar el listado 

                spD.UseTransaction = false;

                spD.Prepare(tipo, Int16.Parse(SedeID), null, null, null);  // listar DÍAS INHABILES POR SEDE

                System.Data.DataSet ds = spD.ToDataSet();

                List<DiaInhabil> ListD = new List<DiaInhabil>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    DiaInhabil D = new DiaInhabil()
                    {
                        Fecha = Convert.ToDateTime(dr["Fecha"] != null && dr["Fecha"] != DBNull.Value ? dr["Fecha"] : DateTime.MinValue),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"].ToString() : string.Empty),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        Activo = dr["Activo"] != null && dr["Activo"] != DBNull.Value ?
                                    dr["Activo"].ToString() == "1" ? true : false : false,

                    };
                    try
                    {
                        EsParcialXConciliador = Convert.ToBoolean(dr["EsParcialXConciliador"] != null && dr["EsParcialXConciliador"] != DBNull.Value ? dr["EsParcialXConciliador"] : false);
                    }
                    catch (Exception ex) { }

                    D.Sede = new Sede();
                    D.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");
                    D.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"].ToString() : string.Empty);

                    ListD.Add(D);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListD;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spD != null)
                {
                    spD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spD.Dispose();
                }
            }

        }

        public List<DiaInhabil> GetCatalogBySedeAnio(string SedeID, string Anio)
        {

            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            CCL.ResourceAccess.Procedures.uspDiaInhabil spD = new ResourceAccess.Procedures.uspDiaInhabil();

            try
            {
                #region Consultar el listado 

                spD.UseTransaction = false;

                spD.Prepare(tipo, Int16.Parse(SedeID), Int32.Parse(Anio));  // listar DÍAS INHABILES POR SEDE

                System.Data.DataSet ds = spD.ToDataSet();

                List<DiaInhabil> ListD = new List<DiaInhabil>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    DiaInhabil D = new DiaInhabil()
                    {
                        Fecha = Convert.ToDateTime(dr["Fecha"] != null && dr["Fecha"] != DBNull.Value ? dr["Fecha"] : DateTime.MinValue),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"].ToString() : string.Empty),                     
                        
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        Activo = dr["Activo"] != null && dr["Activo"] != DBNull.Value ?
                                    dr["Activo"].ToString() == "1" ? true : false : false,

                    };
                    try
                    {
                        EsParcialXConciliador = Convert.ToBoolean(dr["EsParcialXConciliador"] != null && dr["EsParcialXConciliador"] != DBNull.Value ? dr["EsParcialXConciliador"] : false);
                    }
                    catch (Exception ex) { }

                    D.Sede = new Sede();
                    D.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");
                    D.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"].ToString() : string.Empty);

                    ListD.Add(D);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListD;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spD != null)
                {
                    spD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spD.Dispose();
                }
            }




        }


        public DiaInhabil GetCatalogBySedeFecha(string SedeID, string anio, string mes, string dia)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspDiaInhabil spD = new ResourceAccess.Procedures.uspDiaInhabil();

            try
            {
                #region Consultar el listado 

                spD.UseTransaction = false;

                DateTime Fecha = new DateTime(Int16.Parse(anio), Int16.Parse(mes), Int16.Parse(dia));
                spD.Prepare(tipo, Int16.Parse(SedeID), Fecha, 1);  // listar DÍAS INHABILES POR SEDE

                System.Data.DataSet ds = spD.ToDataSet();

                DiaInhabil D = new DiaInhabil();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    D = new DiaInhabil()
                    {
                        Fecha = Convert.ToDateTime(dr["Fecha"] != null && dr["Fecha"] != DBNull.Value ? dr["Fecha"] : DateTime.MinValue),
                        Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"].ToString() : string.Empty),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),                        
                        Activo = dr["Activo"] != null && dr["Activo"] != DBNull.Value ?
                                    dr["Activo"].ToString() == "1" ? true : false : false,

                    };
                    try
                    {
                        EsParcialXConciliador = Convert.ToBoolean(dr["EsParcialXConciliador"] != null && dr["EsParcialXConciliador"] != DBNull.Value ? dr["EsParcialXConciliador"] : false);
                    }
                    catch (Exception ex) { }

                    D.Sede = new Sede();
                    D.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");
                    D.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"].ToString() : string.Empty);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return D;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return new DiaInhabil();

            }
            finally
            {
                if (spD != null)
                {
                    spD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spD.Dispose();
                }
            }




        }

        public bool AddEntity(DiaInhabil D)
        {
            bool result = false;
            ResourceAccess.Procedures.uspDiaInhabil spD = new ResourceAccess.Procedures.uspDiaInhabil();

            if (D != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spD.UseTransaction = false; //true;
                    //spD.ActiveTransaction = tran;
                    spD.Prepare(action,
                                D.Sede != null ? D.Sede.SedeID : 0,
                                D.Fecha, D.Observaciones,
                                D.Activo ? 1 : 0,
                                D.UsuarioCaptura, DateTime.Now, D.UsuarioModifico, DateTime.Now, D.EsParcialXConciliador);

                    spD.Execute();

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
                    if (spD != null)
                    {
                        spD.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spD.Dispose();
                    }
                }
            }

            return result;
        }


        public bool UpdateEntity(DiaInhabil D)
        {
            bool result = false;
            ResourceAccess.Procedures.uspDiaInhabil spD = new ResourceAccess.Procedures.uspDiaInhabil();

            if (D != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                                        
                    spD.UseTransaction = false; //true;
                    //spD.ActiveTransaction = tran;
                    spD.Prepare(action,
                        D.Sede != null ? D.Sede.SedeID : 0,
                        D.Fecha, D.Observaciones,
                        D.Activo ? 1 : 0,
                        D.UsuarioCaptura, DateTime.Now, D.UsuarioModifico, DateTime.Now, D.EsParcialXConciliador);

                    spD.Execute();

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
                    if (spD != null)
                    {
                        spD.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spD.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(DiaInhabil D)
        {
            bool result = false;
            ResourceAccess.Procedures.uspDiaInhabil spD = new ResourceAccess.Procedures.uspDiaInhabil();

            if (D != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spD.UseTransaction = false; //true;
                    //spD.ActiveTransaction = tran;
                    spD.Prepare(action, D.Sede != null ? D.Sede.SedeID : 0, D.Fecha, D.UsuarioModifico, D.FechaModifico);
                    spD.Execute();

                    tran.Commit();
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
                    if (spD != null)
                    {
                        spD.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spD.Dispose();
                    }
                }
            }

            return result;
        }

    }
}