using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.ResourceAccess;

namespace CCL.BusinessLogic
{
    public class ConciliadorBL : Conciliador
    {

        public List<Conciliador> GetCatalog()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspConciliador spC = new ResourceAccess.Procedures.uspConciliador();
            try
            {
                #region Consultar el listado de conciliadors

                spC.UseTransaction = false;

                spC.Prepare(tipo, null, null);  // listar conciliadors

                System.Data.DataSet ds = spC.ToDataSet();

                List<Conciliador> ListConciliadores = new List<Conciliador>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Conciliador C =
                        new Conciliador()
                        {
                            ConciliadorID = Convert.ToInt16(dr["ConciliadorID"]),
                            Nombre = Convert.ToString(dr["Nombre"]),
                            PrimerApellido = Convert.ToString(dr["PrimerApellido"]),
                            SegundoApellido = Convert.ToString(dr["SegundoApellido"]),
                            SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),

                        };
                    C.Sede = new Sede();
                    C.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    C.Sede.Nombre = Convert.ToString(dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"] : "");
                    ListConciliadores.Add(C);
                }
                #endregion

                return ListConciliadores;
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

        public Conciliador[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspConciliador spC = new ResourceAccess.Procedures.uspConciliador();
            try
            {
                #region Consultar el listado de conciliadores

                spC.UseTransaction = false;

                spC.Prepare(tipo, null, null);  // listar conciliadors

                System.Data.DataSet ds = spC.ToDataSet();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    Conciliador[] ListConciliadores = new Conciliador[ds.Tables[0].Rows.Count];
                    int i = 0;
                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Conciliador C =
                        new Conciliador()
                        {
                            ConciliadorID = Convert.ToInt16(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"] : 0),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : ""),
                            SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : ""),
                            SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),

                    };

                        C.Sede = new Sede();
                        C.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                        C.Sede.Nombre = Convert.ToString(dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"] : "");
                        ListConciliadores[i] = C;
                        i += 1;
                    }
                    return ListConciliadores;
                }
                else
                {
                    return null;
                }

                #endregion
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

        public Conciliador[] GetConciliadorArrayBySede(string SedeID)
        {
            CCL.ResourceAccess.Procedures.uspConciliador spC = new ResourceAccess.Procedures.uspConciliador();

            int tipo = (Int16)DBAction.BUSCAR;
            try
            {
                #region Consultar el conciliador buscado por rol

                
                spC.UseTransaction = false;

                spC.Prepare(tipo, null, Int16.Parse(SedeID));  // listar 

                System.Data.DataSet ds = spC.ToDataSet();

                Conciliador[] ListConciliadores = null;

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    ListConciliadores = new Conciliador[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Conciliador C = new Conciliador();
                        C.ConciliadorID = Convert.ToInt16(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"] : 0);
                        C.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        C.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        C.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        C.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                        C.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                        C.FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue);
                        C.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                        C.FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue);
                        C.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0);
                        C.NombreCompleto = Convert.ToString(dr["NombreCompleto"] != null && dr["NombreCompleto"] != DBNull.Value ? dr["NombreCompleto"] : "");

                        C.Sede = new Sede();
                        C.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                        C.Sede.Nombre = Convert.ToString(dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"] : "");

                        ListConciliadores[i] = C;
                        i += 1;
                    }
                }
                //ds.Tables[0].Rows[0].ItemArray
                #endregion
                return ListConciliadores;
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

        public Conciliador[] GetConciliadorArraySinSalaActiva(string SedeID)
        {
            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            CCL.ResourceAccess.Procedures.uspConciliador spC = new ResourceAccess.Procedures.uspConciliador();

            try
            {
                #region Consultar el conciliador buscado por rol
                                
                spC.UseTransaction = false;

                spC.Prepare(tipo, null, Int16.Parse(SedeID), null, 1);  // listar 

                System.Data.DataSet ds = spC.ToDataSet();

                Conciliador[] ListConciliadores = null;

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    ListConciliadores = new Conciliador[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Conciliador C = new Conciliador();
                        C.ConciliadorID = Convert.ToInt16(dr["ConciliadorID"] != null && dr["ConciliadorID"] != DBNull.Value ? dr["ConciliadorID"] : 0);
                        C.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        C.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        C.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                        C.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                        C.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                        C.FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue);
                        C.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                        C.FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue);
                        C.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0);
                        C.NombreCompleto = Convert.ToString(dr["NombreCompleto"] != null && dr["NombreCompleto"] != DBNull.Value ? dr["NombreCompleto"] : "");

                        C.Sede = new Sede();
                        C.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                        C.Sede.Nombre = Convert.ToString(dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"] : "");

                        ListConciliadores[i] = C;
                        i += 1;
                    }
                }
                //ds.Tables[0].Rows[0].ItemArray
                #endregion
                return ListConciliadores;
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

        public Conciliador GetEntityByID(string ConciliadorID)
        {
            CCL.ResourceAccess.Procedures.uspConciliador spC = new ResourceAccess.Procedures.uspConciliador();

            int tipo = (Int16)DBAction.BUSCAR;
            try
            {
                #region Consultar el conciliador buscado por id

                
                spC.UseTransaction = false;

                spC.Prepare(tipo, Int16.Parse(ConciliadorID), null);  // listar 

                System.Data.DataSet ds = spC.ToDataSet();

                Conciliador C = new Conciliador();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    //Conciliador C = new Conciliador();
                    C.ConciliadorID = Convert.ToInt16(dr["ConciliadorID"]);
                    C.Nombre = Convert.ToString(dr["Nombre"]);
                    C.PrimerApellido = Convert.ToString(dr["PrimerApellido"]);
                    C.SegundoApellido = Convert.ToString(dr["SegundoApellido"]);
                    C.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    C.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    C.FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue);
                    C.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    C.FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue);
                    C.UsuarioID= Convert.ToInt16(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"] : 0);
                    C.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0);
                            
                    C.Sede = new Sede();
                    C.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    C.Sede.Nombre = Convert.ToString(dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"] : "");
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

        public Conciliador GetEntityByUsuario(string UsuarioID)
        {
            CCL.ResourceAccess.Procedures.uspConciliador spC = new ResourceAccess.Procedures.uspConciliador();
            int tipo = (Int16)DBAction.BUSCAR;
            try
            {
                #region Consultar el conciliador buscado por id

                
                spC.UseTransaction = false;

                spC.Prepare(tipo, null, null, Int64.Parse(UsuarioID), null);  // listar 

                System.Data.DataSet ds = spC.ToDataSet();

                Conciliador C = new Conciliador();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    //Conciliador C = new Conciliador();
                    C.ConciliadorID = Convert.ToInt16(dr["ConciliadorID"]);
                    C.Nombre = Convert.ToString(dr["Nombre"]);
                    C.PrimerApellido = Convert.ToString(dr["PrimerApellido"]);
                    C.SegundoApellido = Convert.ToString(dr["SegundoApellido"]);
                    C.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    C.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    C.FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue);
                    C.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    C.FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue);
                    C.UsuarioID = Convert.ToInt16(dr["UsuarioID"] != null && dr["UsuarioID"] != DBNull.Value ? dr["UsuarioID"] : 0);
                    C.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0);

                    C.Sede = new Sede();
                    C.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    C.Sede.Nombre = Convert.ToString(dr["NombreSede"] != null && dr["NombreSede"] != DBNull.Value ? dr["NombreSede"] : "");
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
        public bool AddEntity(Conciliador conciliador)
        {
            bool result = false;
            ResourceAccess.Procedures.uspConciliador spC = new ResourceAccess.Procedures.uspConciliador();
            System.Data.SqlClient.SqlTransaction tran = null;

            if (conciliador != null)
            {
                
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spC.UseTransaction = true;
                    spC.ActiveTransaction = tran;
                    spC.Prepare(action, null, conciliador.Nombre, conciliador.PrimerApellido, conciliador.SegundoApellido,
                        conciliador.SedeID, conciliador.UsuarioCaptura, DateTime.Now, conciliador.UsuarioModifico, DateTime.Now, conciliador.Activo);
                    spC.Execute();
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

        public bool UpdateEntity(Conciliador conciliador)
        {
            bool result = false;
            ResourceAccess.Procedures.uspConciliador spC = new ResourceAccess.Procedures.uspConciliador();
            System.Data.SqlClient.SqlTransaction tran = null;

            if (conciliador != null)
            {
                
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spC.UseTransaction = true;
                    spC.ActiveTransaction = tran;
                    spC.Prepare(action, conciliador.ConciliadorID, conciliador.Nombre, conciliador.PrimerApellido, conciliador.SegundoApellido,
                                 conciliador.SedeID, conciliador.UsuarioModifico, DateTime.Now, conciliador.Activo);

                    spC.Execute();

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

        public bool DeleteLogicEntity(Conciliador conciliador)
        {
            bool result = false;
            ResourceAccess.Procedures.uspConciliador spC = new ResourceAccess.Procedures.uspConciliador();
            System.Data.SqlClient.SqlTransaction tran = null;

            if (conciliador != null)
            {                
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spC.UseTransaction = true;
                    spC.ActiveTransaction = tran;
                    spC.Prepare(action, conciliador.ConciliadorID, null);
                    spC.Execute();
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
                }
            }
            return result;
        }
    }
}