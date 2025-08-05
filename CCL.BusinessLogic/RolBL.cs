using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.ResourceAccess;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class RolBL : Rol
    {
        public List<Rol> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspRol spRol = new ResourceAccess.Procedures.uspRol();

            try
            {
                #region Consultar el listado de roles


                spRol.UseTransaction = false;

                spRol.Prepare(tipo, null);  // listar usuarios

                System.Data.DataSet ds = spRol.ToDataSet();

                List<Rol> LstRol = new List<Rol>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    LstRol.Add(
                        new Rol()
                        {
                            RolID = Convert.ToInt32(dr["RolID"]),
                            Nombre = Convert.ToString(dr["Nombre"]),
                            Nivel = Convert.ToInt32(dr["Nivel"]),                            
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

                return LstRol;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spRol != null)
                {
                    spRol.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spRol.Dispose();
                }
            }




        }

        public Rol[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspRol spRol = new ResourceAccess.Procedures.uspRol(); 

            try
            {
                #region Consultar el listado de roles


                spRol.UseTransaction = false;

                spRol.Prepare(tipo, null);  // listar usuarios

                System.Data.DataSet ds = spRol.ToDataSet();

                Rol[] LstRol = new Rol[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    LstRol[i] =
                        new Rol()
                        {
                            RolID = Convert.ToInt32(dr["RolID"]),
                            Nombre = Convert.ToString(dr["Nombre"]),
                            Nivel = Convert.ToInt32(dr["Nivel"]),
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

                return LstRol;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spRol != null)
                {
                    spRol.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spRol.Dispose();
                }
            }




        }



        public bool AddEntity(Rol rol)
        {
            bool result = false;
            ResourceAccess.Procedures.uspRol spRol = new ResourceAccess.Procedures.uspRol();

            if (rol != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spRol.UseTransaction = true;
                    spRol.ActiveTransaction = tran;
                    spRol.Prepare(action, null, rol.Nombre, rol.Activo, rol.Nivel, rol.UsuarioCaptura, DateTime.Now, rol.UsuarioModifico, DateTime.Now);


                    spRol.Execute();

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
                    if (spRol != null)
                    {
                        spRol.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spRol.Dispose();
                    }
                }
            }

            return result;
        }

       

        public bool UpdateEntity(Rol rol)
        {
            bool result = false;

            ResourceAccess.Procedures.uspRol spR = new ResourceAccess.Procedures.uspRol();

            if (rol != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spR.UseTransaction = true;
                    spR.ActiveTransaction = tran;
                    spR.Prepare(action, rol.RolID, rol.Nombre, rol.Activo, rol.Nivel, rol.UsuarioCaptura, DateTime.Now, rol.UsuarioModifico, DateTime.Now);

                    spR.Execute();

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
                    if (spR != null)
                    {
                        spR.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spR.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(Rol rol)
        {
            bool result = false;
            ResourceAccess.Procedures.uspRol spR = new ResourceAccess.Procedures.uspRol();

            if (rol != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spR.UseTransaction = true;
                    spR.ActiveTransaction = tran;
                    spR.Prepare(action, rol.RolID);

                    spR.Execute();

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
                    if (spR != null)
                    {
                        spR.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spR.Dispose();
                    }
                }
            }

            return result;
        }


    }
}
