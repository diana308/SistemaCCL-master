using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;
using CCL.ResourceAccess;

namespace CCL.BusinessLogic
{
    public class GrupoVulnerableBL : GrupoVulnerable
    {
        public List<GrupoVulnerable> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspGrupoVulnerable spGpo = new ResourceAccess.Procedures.uspGrupoVulnerable();
            try
            {
                #region Consultar el listado de Grupo Vulnerable

                               
                spGpo.UseTransaction = false;

                spGpo.Prepare(tipo, null);  // listar grupos vulnerables

                System.Data.DataSet ds = spGpo.ToDataSet();

                List<GrupoVulnerable> ListGpo = new List<GrupoVulnerable>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListGpo.Add(
                        new GrupoVulnerable()
                        {
                            GrupoVulnerableID = Convert.ToInt16(dr["GrupoVulnerableID"]),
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
                if (spGpo != null)
                {
                    spGpo.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spGpo.Dispose();
                }

            }




        }

        public GrupoVulnerable[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspGrupoVulnerable spGpo = new ResourceAccess.Procedures.uspGrupoVulnerable();
            try
            {
                #region Consultar el listado de nombres de Grupo Vulnerable


                
                spGpo.UseTransaction = false;

                spGpo.Prepare(tipo, null);  // listar grupos vulnerables

                System.Data.DataSet ds = spGpo.ToDataSet();

                GrupoVulnerable[] ListGpo = new GrupoVulnerable[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {

                    ListGpo[i] =
                        new GrupoVulnerable()
                        {
                            GrupoVulnerableID = Convert.ToInt16(dr["GrupoVulnerableID"]),
                            Nombre = Convert.ToString(dr["Nombre"]),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),

                        };
                    i += 1;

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
                if (spGpo != null)
                {
                    spGpo.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spGpo.Dispose();
                }

            }




        }

        public bool AddEntity(GrupoVulnerable gpo)
        {
            bool result = false;
            ResourceAccess.Procedures.uspGrupoVulnerable spGpo = new ResourceAccess.Procedures.uspGrupoVulnerable();

            if (gpo != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spGpo.UseTransaction = true;
                    spGpo.ActiveTransaction = tran;
                    spGpo.Prepare(action, null, gpo.Nombre, gpo.UsuarioCaptura, DateTime.Now, gpo.UsuarioModifico, DateTime.Now, gpo.Activo);

                    spGpo.Execute();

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
                    if (spGpo != null)
                    {
                        spGpo.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spGpo.Dispose();
                    }
                }
            }

            return result;
        }


        public bool UpdateEntity(GrupoVulnerable gpo)
        {
            bool result = false;
            ResourceAccess.Procedures.uspGrupoVulnerable spGpo = new ResourceAccess.Procedures.uspGrupoVulnerable();

            if (gpo != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spGpo.UseTransaction = true;
                    spGpo.ActiveTransaction = tran;
                    spGpo.Prepare(action, gpo.GrupoVulnerableID, gpo.Nombre, gpo.UsuarioCaptura, DateTime.Now, gpo.UsuarioModifico, DateTime.Now, gpo.Activo);

                    spGpo.Execute();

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
                    if (spGpo != null)
                    {
                        spGpo.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spGpo.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(GrupoVulnerable gpo)
        {
            bool result = false;
            ResourceAccess.Procedures.uspGrupoVulnerable spGpo = new ResourceAccess.Procedures.uspGrupoVulnerable();

            if (gpo != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spGpo.UseTransaction = true;
                    spGpo.ActiveTransaction = tran;
                    spGpo.Prepare(action, gpo.GrupoVulnerableID);
                    spGpo.Execute();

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
                    if (spGpo != null)
                    {
                        spGpo.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spGpo.Dispose();
                    }
                }
            }

            return result;
        }

    }
}
