using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class ExcepcionBL : Excepcion
    {
        public List<Excepcion> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;

            CCL.ResourceAccess.Procedures.uspExcepcion spEx = new ResourceAccess.Procedures.uspExcepcion();
            try
            {
                #region Consultar el listado de Excepciones

                spEx.UseTransaction = false;

                spEx.Prepare(tipo, null);  // listar grupos vulnerables

                System.Data.DataSet ds = spEx.ToDataSet();

                List<Excepcion> ListEx = new List<Excepcion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListEx.Add(
                        new Excepcion()
                        {
                            ExcepcionID = Convert.ToInt16(dr["ExcepcionID"]),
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

                return ListEx;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spEx != null)
                {
                    spEx.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spEx.Dispose();
                }
            }




        }

        public Excepcion[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspExcepcion spEx = new ResourceAccess.Procedures.uspExcepcion();

            try
            {
                #region Consultar el listado de Excepciones

                spEx.UseTransaction = false;

                spEx.Prepare(tipo, null);  // listar Excepciones

                System.Data.DataSet ds = spEx.ToDataSet();

                Excepcion[] ListE = new Excepcion[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListE[i] =
                        new Excepcion()
                        {
                            ExcepcionID = Convert.ToInt16(dr["ExcepcionID"]),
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

                return ListE;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spEx != null)
                {
                    spEx.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spEx.Dispose();
                }
            }




        }

        public bool AddEntity(Excepcion p)
        {
            bool result = false;
            ResourceAccess.Procedures.uspExcepcion spE = new ResourceAccess.Procedures.uspExcepcion();


            if (p != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    spE.UseTransaction = true;
                    spE.ActiveTransaction = tran;
                    spE.Prepare(action, null, p.Nombre, p.UsuarioCaptura, DateTime.Now, p.UsuarioModifico, DateTime.Now, p.Activo);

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


        public bool UpdateEntity(Excepcion e)
        {
            bool result = false;
            ResourceAccess.Procedures.uspExcepcion spE = new ResourceAccess.Procedures.uspExcepcion();

            if (e != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spE.UseTransaction = true;
                    spE.ActiveTransaction = tran;
                    spE.Prepare(action, e.ExcepcionID, e.Nombre, e.UsuarioCaptura, DateTime.Now, e.UsuarioModifico, DateTime.Now, e.Activo);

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

        public bool DeleteLogicEntity(Excepcion e)
        {
            bool result = false;
            ResourceAccess.Procedures.uspExcepcion spE = new ResourceAccess.Procedures.uspExcepcion();

            if (e != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spE.UseTransaction = true;
                    spE.ActiveTransaction = tran;
                    spE.Prepare(action, e.ExcepcionID);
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
