using System;
using System.Collections.Generic;
using CCL.BusinessEntities;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class EntidadBL : Entidad
    {
        public List<Entidad> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspEntidad spEnt = new ResourceAccess.Procedures.uspEntidad();

            try
            {
                #region Consultar el listado de Entidad

                
                spEnt.UseTransaction = false;

                spEnt.Prepare(tipo, null);  // listar grupos vulnerables

                System.Data.DataSet ds = spEnt.ToDataSet();

                List<Entidad> ListEnt = new List<Entidad>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Entidad E =
                       new Entidad()
                       {
                           EntidadID = Convert.ToString(dr["EntidadID"]),
                           Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : ""),
                           Abreviatura = Convert.ToString(dr["Abreviatura"] != null && dr["Abreviatura"] != DBNull.Value ? dr["Abreviatura"].ToString() : ""),
                           Capital = Convert.ToString(dr["Capital"] != null && dr["Capital"] != DBNull.Value ? dr["Capital"].ToString() : ""),
                           CveCURP = Convert.ToString(dr["CveCURP"] != null && dr["CveCURP"] != DBNull.Value ? dr["CveCURP"].ToString() : ""),                       
                           VersionRegistro = Convert.ToInt32(dr["VersionRegistro"] != null && dr["VersionRegistro"] != DBNull.Value ? dr["VersionRegistro"].ToString() : "0"),
                           EstatusRegistro = Convert.ToBoolean(dr["EstatusRegistro"] != null && dr["EstatusRegistro"] != DBNull.Value ? dr["EstatusRegistro"].ToString() : "false"),
                           UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                           FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                           UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                           FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                           Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),

                       };

                    ListEnt.Add(E);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListEnt;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spEnt != null)
                {
                    spEnt.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spEnt.Dispose();
                }

            }




        }

        public Entidad[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspEntidad spEnt = new ResourceAccess.Procedures.uspEntidad();
            try
            {
                #region Consultar el listado de Entidad

                
                spEnt.UseTransaction = false;

                spEnt.Prepare(tipo, null);  // listar grupos vulnerables

                System.Data.DataSet ds = spEnt.ToDataSet();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    Entidad[] ListEnt = new Entidad[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Entidad E =
                           new Entidad()
                           {
                               EntidadID = Convert.ToString(dr["EntidadID"]),
                               Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : ""),
                               Abreviatura = Convert.ToString(dr["Abreviatura"] != null && dr["Abreviatura"] != DBNull.Value ? dr["Abreviatura"].ToString() : ""),
                               Capital = Convert.ToString(dr["Capital"] != null && dr["Capital"] != DBNull.Value ? dr["Capital"].ToString() : ""),
                               CveCURP = Convert.ToString(dr["CveCURP"] != null && dr["CveCURP"] != DBNull.Value ? dr["CveCURP"].ToString() : ""),
                               VersionRegistro = Convert.ToInt32(dr["VersionRegistro"] != null && dr["VersionRegistro"] != DBNull.Value ? dr["VersionRegistro"].ToString() : "0"),
                               EstatusRegistro = Convert.ToBoolean(dr["EstatusRegistro"] != null && dr["EstatusRegistro"] != DBNull.Value ? dr["EstatusRegistro"].ToString() : "false"),
                               UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                               FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                               UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                               FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                               Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),

                           };

                        ListEnt[i] = E;
                        i += 1;

                    }


                    return ListEnt;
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
                if (spEnt != null)
                {
                    spEnt.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spEnt.Dispose();
                }

            }




        }

        public bool AddEntity(Entidad e)
        {
            bool result = false;
            ResourceAccess.Procedures.uspEntidad spE = new ResourceAccess.Procedures.uspEntidad();

            if (e != null)
            {
               // System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spE.UseTransaction = true;
                    //spE.ActiveTransaction = tran;
                    spE.Prepare(action, e.EntidadID, e.Nombre, e.Abreviatura, e.CapID, e.Capital, e.UsuarioCaptura, DateTime.Now, e.UsuarioModifico, DateTime.Now, e.Activo,
                        e.VersionRegistro, e.EstatusRegistro);

                    spE.Execute();

                   // tran.Commit();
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


        public bool UpdateEntity(Entidad e)
        {
            bool result = false;
            ResourceAccess.Procedures.uspEntidad spE = new ResourceAccess.Procedures.uspEntidad();

            if (e != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spE.UseTransaction = true;
                    //spE.ActiveTransaction = tran;
                    spE.Prepare(action, e.EntidadID, e.Nombre, e.Abreviatura, e.CapID, e.Capital, e.UsuarioCaptura, DateTime.Now, e.UsuarioModifico, DateTime.Now, e.Activo,
                        e.VersionRegistro, e.EstatusRegistro);

                    spE.Execute();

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

        public bool DeleteLogicEntity(Entidad e)
        {
            bool result = false;
            ResourceAccess.Procedures.uspEntidad spM = new ResourceAccess.Procedures.uspEntidad();

            if (e != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spM.UseTransaction = true;
                    spM.ActiveTransaction = tran;
                    spM.Prepare(action, e.EntidadID);
                    spM.Execute();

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
                    if (spM != null)
                    {
                        spM.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spM.Dispose();
                    }
                }
            }

            return result;
        }

    }
}
