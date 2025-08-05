using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;
using CCL.ResourceAccess;

namespace CCL.BusinessLogic
{
    public class PaisBL
    {
        public List<Pais> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspPais spPa = new ResourceAccess.Procedures.uspPais();

            try
            {
                #region Consultar el listado de Paises


                spPa.UseTransaction = false;

                spPa.Prepare(tipo, null);  // listar grupos vulnerables

                System.Data.DataSet ds = spPa.ToDataSet();

                List<Pais> ListGpo = new List<Pais>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListGpo.Add(
                        new Pais()
                        {
                            PaisID = Convert.ToInt16(dr["PaisID"]),
                            Nombre = Convert.ToString(dr["Nombre"]),
                            ContinenteID = Convert.ToString(dr["ContinenteID"]),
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
                if (spPa != null)
                {
                    spPa.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spPa.Dispose();
                }
            }




        }

        public bool AddEntity(Pais p)
        {
            bool result = false;
            ResourceAccess.Procedures.uspPais spPa = new ResourceAccess.Procedures.uspPais();

            if (p != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spPa.UseTransaction = true;
                    spPa.ActiveTransaction = tran;
                    spPa.Prepare(action, null, p.Nombre, p.ContinenteID, p.UsuarioCaptura, DateTime.Now, p.UsuarioModifico, DateTime.Now, p.Activo);

                    spPa.Execute();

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
                    if (spPa != null)
                    {
                        spPa.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spPa.Dispose();
                    }
                }
            }

            return result;
        }


        public bool UpdateEntity(Pais p)
        {
            bool result = false;
            ResourceAccess.Procedures.uspPais spPa = new ResourceAccess.Procedures.uspPais();

            if (p != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spPa.UseTransaction = true;
                    spPa.ActiveTransaction = tran;
                    spPa.Prepare(action, p.PaisID, p.Nombre, p.ContinenteID, p.UsuarioCaptura, DateTime.Now, p.UsuarioModifico, DateTime.Now, p.Activo);

                    spPa.Execute();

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
                    if (spPa != null)
                    {
                        spPa.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spPa.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(Pais p)
        {
            bool result = false;
            ResourceAccess.Procedures.uspPais spPa = new ResourceAccess.Procedures.uspPais();

            if (p != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spPa.UseTransaction = true;
                    spPa.ActiveTransaction = tran;
                    spPa.Prepare(action, p.PaisID);
                    spPa.Execute();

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
                    if (spPa != null)
                    {
                        spPa.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spPa.Dispose();
                    }
                }
            }

            return result;
        }

    }
}