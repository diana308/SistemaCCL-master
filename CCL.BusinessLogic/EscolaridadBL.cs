using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class EscolaridadBL : Escolaridad
    {

        public List<Escolaridad> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspEscolaridad spE = new ResourceAccess.Procedures.uspEscolaridad();
            try
            {
                #region Consultar el listado de estatus


                
                spE.UseTransaction = false;

                spE.Prepare(tipo, null);  // listar Escolaridad

                System.Data.DataSet ds = spE.ToDataSet();

                List<Escolaridad> ListEscolaridad = new List<Escolaridad>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListEscolaridad.Add(
                        new Escolaridad()
                        {
                            EscolaridadID = Convert.ToInt16(dr["EscolaridadID"]),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        }
                    );
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListEscolaridad;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spE != null)
                {
                    spE.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spE.Dispose();
                }

            }
        }

        public Escolaridad[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspEscolaridad spE = new ResourceAccess.Procedures.uspEscolaridad();
            try
            {
                #region Consultar el listado de Escolaridad
                                
                spE.UseTransaction = false;

                spE.Prepare(tipo, null);  // listar Escolaridad

                System.Data.DataSet ds = spE.ToDataSet();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    Escolaridad[] ListEscolaridad = new Escolaridad[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Escolaridad E = new Escolaridad()
                        {
                            EscolaridadID = Convert.ToInt16(dr["EscolaridadID"]),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        };

                        ListEscolaridad[i] = E;
                        i += 1;
                    }

                    return ListEscolaridad;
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
                if (spE != null)
                {
                    spE.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spE.Dispose();
                }

            }
        }

        public bool AddEntity(Escolaridad escolaridad)
        {
            bool result = false;
            ResourceAccess.Procedures.uspEscolaridad spE = new ResourceAccess.Procedures.uspEscolaridad();
            System.Data.SqlClient.SqlTransaction tran = null;

            if (escolaridad != null)
            {
                
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spE.UseTransaction = true;
                    spE.ActiveTransaction = tran;
                    spE.Prepare(action, null, escolaridad.Nombre, escolaridad.Activo, escolaridad.UsuarioCaptura, DateTime.Now, escolaridad.UsuarioModifico, DateTime.Now);
                    spE.Execute();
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
                    if (spE != null)
                    {
                        spE.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spE.Dispose();
                    }
                }
            }
            return result;
        }

        public bool UpdateEntity(Escolaridad escolaridad)
        {
            bool result = false;
            ResourceAccess.Procedures.uspEscolaridad spE = new ResourceAccess.Procedures.uspEscolaridad();
            System.Data.SqlClient.SqlTransaction tran = null;

            if (escolaridad != null)
            {
                
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spE.UseTransaction = true;
                    spE.ActiveTransaction = tran;
                    spE.Prepare(action, escolaridad.EscolaridadID, escolaridad.Nombre, escolaridad.Activo, escolaridad.UsuarioCaptura, DateTime.Now, escolaridad.UsuarioModifico, DateTime.Now);
                    spE.Execute();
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
                    if (spE != null)
                    {
                        spE.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spE.Dispose();
                    }
                }
            }
            return result;
        }
        public bool DeleteLogicEntity(Escolaridad escolaridad)
        {
            bool result = false;
            ResourceAccess.Procedures.uspEscolaridad spE = new ResourceAccess.Procedures.uspEscolaridad();
            System.Data.SqlClient.SqlTransaction tran = null;


            if (escolaridad != null)
            {
                
                try
                {
                    int action = (Int16)DBAction.DELETE;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spE.UseTransaction = true;
                    spE.ActiveTransaction = tran;
                    spE.Prepare(action, escolaridad.EscolaridadID, escolaridad.Nombre, escolaridad.Activo, escolaridad.UsuarioCaptura, DateTime.Now, escolaridad.UsuarioModifico, DateTime.Now);
                    spE.Execute();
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
                    if (spE != null)
                    {
                        spE.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spE.Dispose();
                    }
                }
            }
            return result;
        }
    }
}
