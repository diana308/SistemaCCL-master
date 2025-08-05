using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.ResourceAccess;

namespace CCL.BusinessLogic
{
    public class NoLaboraBL : NoLabora
    {

        public List<NoLabora> GetCatalog()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspNoLabora spNL = new ResourceAccess.Procedures.uspNoLabora();
            try
            {
                #region Consultar el listado de usuarios

                spNL.UseTransaction = false;

                spNL.Prepare(tipo, null, null);  // listar usuarios

                System.Data.DataSet ds = spNL.ToDataSet();

                List<NoLabora> ListNoLabora = new List<NoLabora>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    NoLabora N =
                        new NoLabora()
                        {
                            NoLaboraID = Convert.ToInt64(dr["NoLaboraID"]),
                            ConciliadorID = Convert.ToInt16(dr["ConciliadorID"]),
                            Fecha = Convert.ToDateTime(dr["Fecha"]),
                            Motivo = Convert.ToString(dr["Motivo"]),                            
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            Agenda = Convert.ToBoolean(dr["Agenda"] != null && dr["Agenda"] != DBNull.Value ? dr["Agenda"] : "false"),
                            Reagenda = Convert.ToBoolean(dr["Reagenda"] != null && dr["Reagenda"] != DBNull.Value ? dr["Reagenda"] : "false"),
                        };
                    ListNoLabora.Add(N);                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion
                return ListNoLabora;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spNL != null)
                {
                    spNL.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNL.Dispose();
                }
            }
        }

        public List<NoLabora> GetEntityByID(string ConciliadorID)
        {
            CCL.ResourceAccess.Procedures.uspNoLabora spNL = new ResourceAccess.Procedures.uspNoLabora();
            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            try
            {
                #region Consultar el listado de usuarios

                spNL.UseTransaction = false;

                spNL.Prepare(tipo, null, Convert.ToInt16(ConciliadorID));  // listar usuarios

                System.Data.DataSet ds = spNL.ToDataSet();

                List<NoLabora> ListNoLabora = new List<NoLabora>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    NoLabora N =
                        new NoLabora()
                        {
                            NoLaboraID = Convert.ToInt64(dr["NoLaboraID"] != null && dr["NoLaboraID"] != DBNull.Value ? dr["NoLaboraID"] : 0),
                            ConciliadorID = Convert.ToInt16(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"] : 0),
                            Fecha = Convert.ToDateTime(dr["Fecha"] != null && dr["Fecha"] != DBNull.Value ? dr["Fecha"] : DateTime.MinValue),
                            Motivo = Convert.ToString(dr["Motivo"] != null && dr["Motivo"] != DBNull.Value ? dr["Motivo"] : ""),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            Agenda = Convert.ToBoolean(dr["Agenda"] != null && dr["Agenda"] != DBNull.Value ? dr["Agenda"] : "false"),
                            Reagenda = Convert.ToBoolean(dr["Reagenda"] != null && dr["Reagenda"] != DBNull.Value ? dr["Reagenda"] : "false"),
                        };
                    
                    N.Conciliador = new Conciliador();
                    N.Conciliador.ConciliadorID = Convert.ToInt16(dr["ConciliadorID"]);
                    N.Conciliador.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                    N.Conciliador.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                    N.Conciliador.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");

                    //N.Sede = new Sede();
                    //N.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    //N.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");

                    //N.Sala = new Sala();
                    //N.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    //N.Sala.Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : "");

                    ListNoLabora.Add(N);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion
                return ListNoLabora;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spNL != null)
                {
                    spNL.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNL.Dispose();
                }
            }
        }


        public NoLabora GetEntityByConciliadorID(short ConciliadorID,  short yy, Int16 mm, short dd, short Activo)
        {
            CCL.ResourceAccess.Procedures.uspNoLabora spNL = new ResourceAccess.Procedures.uspNoLabora();
            int tipo = (Int16)DBAction.BUSCAR;
            DateTime Fecha = new DateTime();
            try
            {
                #region Consultar el listado de fechas que no labora el conciliador

                spNL.UseTransaction = false;
                Fecha = new DateTime(yy, mm, dd);
                spNL.Prepare(tipo,  Convert.ToInt16(ConciliadorID), Fecha, Activo);  // listar usuarios

                System.Data.DataSet ds = spNL.ToDataSet();

                NoLabora N = new NoLabora();
                
                if (ds != null && ds.Tables != null && ds.Tables.Count>0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count>0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];
                    N =
                        new NoLabora()
                        {
                            NoLaboraID = Convert.ToInt64(dr["NoLaboraID"] != null && dr["NoLaboraID"] != DBNull.Value ? dr["NoLaboraID"] : 0),
                            ConciliadorID = Convert.ToInt16(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"] : 0),
                            Fecha = Convert.ToDateTime(dr["Fecha"] != null && dr["Fecha"] != DBNull.Value ? dr["Fecha"] : DateTime.MinValue),
                            Motivo = Convert.ToString(dr["Motivo"] != null && dr["Motivo"] != DBNull.Value ? dr["Motivo"] : ""),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            Agenda = Convert.ToBoolean(dr["Agenda"] != null && dr["Agenda"] != DBNull.Value ? dr["Agenda"] : "false"),
                            Reagenda = Convert.ToBoolean(dr["Reagenda"] != null && dr["Reagenda"] != DBNull.Value ? dr["Reagenda"] : "false"),
                        };
                    N.Conciliador = new Conciliador();
                    N.Conciliador.ConciliadorID = Convert.ToInt16(dr["ConciliadorID"]);
                    N.Conciliador.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                    N.Conciliador.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                    N.Conciliador.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");

                    N.Sede = new Sede();
                    N.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    N.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : "");

                    N.Sala = new Sala();
                    N.Sala.SalaID = Convert.ToInt16(dr["SalaID"] != null && dr["SalaID"] != DBNull.Value ? dr["SalaID"] : 0);
                    N.Sala.Nombre = Convert.ToString(dr["Sala"] != null && dr["Sala"] != DBNull.Value ? dr["Sala"] : "");

                    
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion
                return N;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spNL != null)
                {
                    spNL.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNL.Dispose();
                }
            }
        }

        public bool AddEntity(NoLabora noLabora)
        {
            bool result = false;
            ResourceAccess.Procedures.uspNoLabora spNL = new ResourceAccess.Procedures.uspNoLabora();

            if (noLabora != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spNL.UseTransaction = true;
                    spNL.ActiveTransaction = tran;
                    spNL.Prepare(action, null, noLabora.ConciliadorID, noLabora.Fecha, noLabora.Motivo,
                        noLabora.UsuarioCaptura, DateTime.Now, noLabora.UsuarioModifico, DateTime.Now, noLabora.Activo, noLabora.Agenda, noLabora.Reagenda);

                    spNL.Execute();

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
                    if (spNL != null)
                    {
                        spNL.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spNL.Dispose();
                    }
                }
            }

            return result;
        }

        public bool UpdateEntity(NoLabora noLabora)
        {
            bool result = false;
            ResourceAccess.Procedures.uspNoLabora spNL = new ResourceAccess.Procedures.uspNoLabora();

            if (noLabora != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spNL.UseTransaction = true;
                    spNL.ActiveTransaction = tran;
                    spNL.Prepare(action, noLabora.ConciliadorID, noLabora.Fecha, noLabora.Motivo, noLabora.UsuarioModifico, DateTime.Now);            

                    spNL.Execute();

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
                    if (spNL != null)
                    {
                        spNL.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spNL.Dispose();
                    }
                }
            }
            return result;
        }

        public bool DeleteLogicEntity(NoLabora noLabora)
        {
            bool result = false;
            ResourceAccess.Procedures.uspNoLabora spNL = new ResourceAccess.Procedures.uspNoLabora();

            if (noLabora != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spNL.UseTransaction = true;
                    spNL.ActiveTransaction = tran;
                    spNL.Prepare(action, noLabora.NoLaboraID, null);

                    spNL.Execute();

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
                    if (spNL != null)
                    {
                        spNL.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spNL.Dispose();
                    }
                }
            }
            return result;
        }
    }
}
