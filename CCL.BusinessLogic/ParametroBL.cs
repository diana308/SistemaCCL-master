using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class ParametroBL : Parametro
    {

        public List<Parametro> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspParametro spP = new ResourceAccess.Procedures.uspParametro();
            try
            {
                #region Consultar el listado 


                
                spP.UseTransaction = false;

                spP.Prepare(tipo);  // listar 

                System.Data.DataSet ds = spP.ToDataSet();

                List<Parametro> ListP = new List<Parametro>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Parametro P = new Parametro()
                    {
                        CitaSePresentanAmbos = Int16.Parse(dr["CitaSePresentanAmbos"] != null && dr["CitaSePresentanAmbos"] != DBNull.Value ? dr["CitaSePresentanAmbos"].ToString() : "0"),
                        CitaNormal = Int16.Parse(dr["CitaNormal"] != null && dr["CitaNormal"] != DBNull.Value ? dr["CitaNormal"].ToString() : "0"),
                        Multa = Int16.Parse(dr["Multa"] != null && dr["Multa"] != DBNull.Value ? dr["Multa"].ToString() : "0"),
                        HoraInicio = TimeSpan.Parse(dr["HoraInicio"] != null && dr["HoraInicio"] != DBNull.Value ? dr["HoraInicio"].ToString() : "0:0:0"),
                        HoraFin = TimeSpan.Parse(dr["HoraInicio"] != null && dr["HoraInicio"] != DBNull.Value ? dr["HoraInicio"].ToString() : "0:0:0"),
                        HoraInicioReagenda = TimeSpan.Parse(dr["HoraInicioReagenda"] != null && dr["HoraInicioReagenda"] != DBNull.Value ? dr["HoraInicioReagenda"].ToString() : "0:0:0"),
                        HoraFinReagenda = TimeSpan.Parse(dr["HoraFinReagenda"] != null && dr["HoraFinReagenda"] != DBNull.Value ? dr["HoraFinReagenda"].ToString() : "0:0:0"),
                        RangoCita = TimeSpan.Parse(dr["RangoCita"] != null && dr["RangoCita"] != DBNull.Value ? dr["RangoCita"].ToString() : "0:0:0"),
                        RangoConsulta = TimeSpan.Parse(dr["RangoConsulta"] != null && dr["RangoConsulta"] != DBNull.Value ? dr["RangoConsulta"].ToString() : "0:0:0"),
                        SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };


                    ListP.Add(P);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListP;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spP != null)
                {
                    spP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spP.Dispose();
                }

            }
        }


        public Parametro GetParametroSede(string SedeID)
        {
            Parametro P = new Parametro();
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspParametro spP = new CCL.ResourceAccess.Procedures.uspParametro();
            try
            {
                #region Consultar el listado 

                
                spP.UseTransaction = false;

                spP.Prepare(tipo, Int16.Parse(SedeID));  // listar 

                System.Data.DataSet ds = spP.ToDataSet();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    P = new Parametro()
                    {
                        CitaSePresentanAmbos = Int16.Parse(dr["CitaSePresentanAmbos"] != null && dr["CitaSePresentanAmbos"] != DBNull.Value ? dr["CitaSePresentanAmbos"].ToString() : "0"),
                        CitaNormal = Int16.Parse(dr["CitaNormal"] != null && dr["CitaNormal"] != DBNull.Value ? dr["CitaNormal"].ToString() : "0"),
                        Multa = Int16.Parse(dr["Multa"] != null && dr["Multa"] != DBNull.Value ? dr["Multa"].ToString() : "0"),
                        HoraInicio = TimeSpan.Parse(dr["HoraInicio"] != null && dr["HoraInicio"] != DBNull.Value ? dr["HoraInicio"].ToString() : "0:0:0"),
                        HoraFin = TimeSpan.Parse(dr["HoraFin"] != null && dr["HoraFin"] != DBNull.Value ? dr["HoraFin"].ToString() : "0:0:0"),
                        HoraInicioReagenda = TimeSpan.Parse(dr["HoraInicioReagenda"] != null && dr["HoraInicioReagenda"] != DBNull.Value ? dr["HoraInicioReagenda"].ToString() : "0:0:0"),
                        HoraFinReagenda = TimeSpan.Parse(dr["HoraFinReagenda"] != null && dr["HoraFinReagenda"] != DBNull.Value ? dr["HoraFinReagenda"].ToString() : "0:0:0"),
                        RangoCita = TimeSpan.Parse(dr["RangoCita"] != null && dr["RangoCita"] != DBNull.Value ? dr["RangoCita"].ToString() : "0:0:0"),
                        RangoConsulta = TimeSpan.Parse(dr["RangoConsulta"] != null && dr["RangoConsulta"] != DBNull.Value ? dr["RangoConsulta"].ToString() : "0:0:0"),
                        SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        HoraInicioSistema = TimeSpan.Parse(dr["HoraInicioSistema"] != null && dr["HoraInicioSistema"] != DBNull.Value ? dr["HoraInicioSistema"].ToString() : "0:0:0"),
                        HoraFinSistema = TimeSpan.Parse(dr["HoraFinSistema"] != null && dr["HoraFinSistema"] != DBNull.Value ? dr["HoraFinSistema"].ToString() : "0:0:0"),
                        Sabado = Convert.ToInt16(dr["Sabado"] != null && dr["Sabado"] != DBNull.Value ? dr["Sabado"] : 0),
                        Domingo = Convert.ToInt16(dr["Domingo"] != null && dr["Domingo"] != DBNull.Value ? dr["Domingo"] : 0),
                    };

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return P;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spP != null)
                {
                    spP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spP.Dispose();
                }

            }
        }


        public Parametro[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspParametro spP = new ResourceAccess.Procedures.uspParametro();
            try
            {
                #region Consultar el listado 

                
                spP.UseTransaction = false;

                spP.Prepare(tipo);  // listar 

                System.Data.DataSet ds = spP.ToDataSet();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    Parametro[] ListP = new Parametro[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Parametro P = new Parametro()
                        {
                            CitaSePresentanAmbos = Int16.Parse(dr["CitaSePresentanAmbos"] != null && dr["CitaSePresentanAmbos"] != DBNull.Value ? dr["CitaSePresentanAmbos"].ToString() : "0"),
                            CitaNormal = Int16.Parse(dr["CitaNormal"] != null && dr["CitaNormal"] != DBNull.Value ? dr["CitaNormal"].ToString() : "0"),
                            Multa = Int16.Parse(dr["Multa"] != null && dr["Multa"] != DBNull.Value ? dr["Multa"].ToString() : "0"),
                            HoraInicio = TimeSpan.Parse(dr["HoraInicio"] != null && dr["HoraInicio"] != DBNull.Value ? dr["HoraInicio"].ToString() : "0:0:0"),
                            HoraFin = TimeSpan.Parse(dr["HoraInicio"] != null && dr["HoraInicio"] != DBNull.Value ? dr["HoraInicio"].ToString() : "0:0:0"),
                            HoraInicioReagenda = TimeSpan.Parse(dr["HoraInicioReagenda"] != null && dr["HoraInicioReagenda"] != DBNull.Value ? dr["HoraInicioReagenda"].ToString() : "0:0:0"),
                            HoraFinReagenda = TimeSpan.Parse(dr["HoraFinReagenda"] != null && dr["HoraFinReagenda"] != DBNull.Value ? dr["HoraFinReagenda"].ToString() : "0:0:0"),
                            RangoCita = TimeSpan.Parse(dr["RangoCita"] != null && dr["RangoCita"] != DBNull.Value ? dr["RangoCita"].ToString() : "0:0:0"),
                            RangoConsulta = TimeSpan.Parse(dr["RangoConsulta"] != null && dr["RangoConsulta"] != DBNull.Value ? dr["RangoConsulta"].ToString() : "0:0:0"),
                            SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        };

                        ListP[i] = P;

                        i += 1;
                    }

                    return ListP;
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
                if (spP != null)
                {
                    spP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spP.Dispose();
                }

            }
        }

        public Boolean AddEntity(Parametro parametro)
        {
            bool result = false;
            ResourceAccess.Procedures.uspParametro spP = new ResourceAccess.Procedures.uspParametro();

            if (parametro != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    //  tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spP.UseTransaction = false; // true;
                    //spA.ActiveTransaction = tran;
                    spP.Prepare(action, parametro.CitaSePresentanAmbos, parametro.CitaNormal, parametro.Multa,
                        parametro.RangoCita, parametro.HoraInicio, parametro.HoraFin, parametro.SedeID,
                        parametro.UsuarioCaptura, DateTime.Now, parametro.UsuarioModifico, DateTime.Now, parametro.Activo);

                    spP.Execute();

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
                    if (spP != null)
                    {
                        spP.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spP.Dispose();
                    }
                }
            }
            return result;
        }

        public bool UpdateEntity(Parametro parametro)
        {
            bool result = false;
            ResourceAccess.Procedures.uspParametro spP = new ResourceAccess.Procedures.uspParametro();

            if (parametro != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spP.UseTransaction = false; // true;
                                                //spA.ActiveTransaction = tran;
                    spP.Prepare(action, parametro.CitaSePresentanAmbos, parametro.CitaNormal, parametro.Multa,
                        parametro.RangoCita, parametro.HoraInicio, parametro.HoraFin, parametro.SedeID,
                        parametro.UsuarioCaptura, DateTime.Now, parametro.UsuarioModifico, DateTime.Now, parametro.Activo);

                    spP.Execute();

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
                    if (spP != null)
                    {
                        spP.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spP.Dispose();
                    }
                }
            }
            return result;
        }

        public bool DeleteLogicEntity(Parametro parametro)
        {
            bool result = false;
            ResourceAccess.Procedures.uspParametro spP = new ResourceAccess.Procedures.uspParametro();

            if (parametro != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spP.UseTransaction = false;   // true;
                    //spA.ActiveTransaction = tran;
                    spP.Prepare(action, parametro.SedeID);
                    spP.Execute();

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
                    if (spP != null)
                    {
                        spP.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spP.Dispose();
                    }
                }
            }
            return result;
        }


    }
}
