using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class NacionalidadBL : Nacionalidad
    {
        public List<Nacionalidad> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspNacionalidad spNa = new ResourceAccess.Procedures.uspNacionalidad();
            try
            {
                #region Consultar el listado de Nacionalidad

                spNa.UseTransaction = false;

                spNa.Prepare(tipo, null);  // listar grupos vulnerables

                System.Data.DataSet ds = spNa.ToDataSet();

                List<Nacionalidad> ListGpo = new List<Nacionalidad>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListGpo.Add(
                        new Nacionalidad()
                        {
                            NacionalidadID = Convert.ToInt16(dr["NacionalidadID"]),
                            Nombre = Convert.ToString(dr["Nombre"]),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),

                        }
                    );
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListGpo;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spNa != null)
                {
                    spNa.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNa.Dispose();
                }

            }




        }

        public Nacionalidad[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspNacionalidad spNac = new ResourceAccess.Procedures.uspNacionalidad();
            try
            {
                #region Consultar el listado de Nacionalidades


                
                spNac.UseTransaction = false;

                spNac.Prepare(tipo, null);  // listar grupos vulnerables

                System.Data.DataSet ds = spNac.ToDataSet();

                if (ds != null && ds.Tables[0] != null && ds.Tables[0].Rows[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    Nacionalidad[] ListN = new Nacionalidad[ds.Tables[0].Rows.Count];

                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        ListN[i] =
                            new Nacionalidad()
                            {
                                NacionalidadID = Convert.ToInt16(dr["NacionalidadID"]),
                                Nombre = Convert.ToString(dr["Nombre"]),
                                UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                                FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                                UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                                FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                                Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),

                            };


                        i += 1;
                    }

                    return ListN;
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
                if (spNac != null)
                {
                    spNac.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNac.Dispose();
                }

            }




        }

        public bool AddEntity(Nacionalidad p)
        {
            bool result = false;
            ResourceAccess.Procedures.uspNacionalidad spNac = new ResourceAccess.Procedures.uspNacionalidad();

            if (p != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spNac.UseTransaction = true;
                    spNac.ActiveTransaction = tran;
                    spNac.Prepare(action, null, p.Nombre, p.UsuarioCaptura, DateTime.Now, p.UsuarioModifico, DateTime.Now, p.Activo);

                    spNac.Execute();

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
                    if (spNac != null)
                    {
                        spNac.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spNac.Dispose();
                    }
                }
            }

            return result;
        }


        public bool UpdateEntity(Nacionalidad p)
        {
            bool result = false;
            ResourceAccess.Procedures.uspNacionalidad spNac = new ResourceAccess.Procedures.uspNacionalidad();

            if (p != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spNac.UseTransaction = true;
                    spNac.ActiveTransaction = tran;
                    spNac.Prepare(action, p.NacionalidadID, p.Nombre, p.UsuarioCaptura, DateTime.Now, p.UsuarioModifico, DateTime.Now, p.Activo);

                    spNac.Execute();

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
                    if (spNac != null)
                    {
                        spNac.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spNac.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(Nacionalidad p)
        {
            bool result = false;
            ResourceAccess.Procedures.uspNacionalidad spNac = new ResourceAccess.Procedures.uspNacionalidad();

            if (p != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spNac.UseTransaction = true;
                    spNac.ActiveTransaction = tran;
                    spNac.Prepare(action, p.NacionalidadID);
                    spNac.Execute();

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
                    if (spNac != null)
                    {
                        spNac.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spNac.Dispose();
                    }
                }
            }

            return result;
        }

    }
}
