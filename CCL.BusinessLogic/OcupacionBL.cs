using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class OcupacionBL : Ocupacion
    {
        public List<Ocupacion> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspOcupacion spO = new ResourceAccess.Procedures.uspOcupacion();

            try
            {
                #region Consultar el listado de ocupacion


                spO.UseTransaction = false;

                spO.Prepare(tipo, null);  // listar Escolaridad

                System.Data.DataSet ds = spO.ToDataSet();

                List<Ocupacion> ListOcupacion = new List<Ocupacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListOcupacion.Add(
                        new Ocupacion()
                        {
                            OcupacionID = Convert.ToInt16(dr["OcupacionID"]),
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

                return ListOcupacion;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spO != null)
                {
                    spO.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spO.Dispose();
                }
            }
        }

        public Ocupacion[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspOcupacion spO = new ResourceAccess.Procedures.uspOcupacion();

            try
            {
                #region Consultar el listado de Escolaridad


                spO.UseTransaction = false;

                spO.Prepare(tipo, null);  // listar Escolaridad

                System.Data.DataSet ds = spO.ToDataSet();

                Ocupacion[] ListOcupacion = new Ocupacion[ds.Tables[0].Rows.Count];
                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Ocupacion O =
                        new Ocupacion()
                        {
                            OcupacionID = Convert.ToInt16(dr["OcupacionID"]),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        };

                    ListOcupacion[i] = O;
                        i += 1;
                 }

                 return ListOcupacion;
                
                //ds.Tables[0].Rows[0].ItemArray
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
                if (spO != null)
                {
                    spO.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spO.Dispose();
                }
            }
        }

        public bool AddEntity(Ocupacion ocupacion)
        {
            bool result = false;
            System.Data.SqlClient.SqlTransaction tran = null;
            ResourceAccess.Procedures.uspOcupacion spO = new ResourceAccess.Procedures.uspOcupacion();

            if (ocupacion != null)
            {
                
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    
                    spO.UseTransaction = false;
                    //spO.ActiveTransaction = tran;
                    spO.Prepare(action, ocupacion.OcupacionID, ocupacion.Nombre, ocupacion.Activo, ocupacion.UsuarioCaptura, DateTime.Now, ocupacion.UsuarioModifico, DateTime.Now);
                    spO.Execute();
                    //tran.Commit();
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
                    if (spO != null)
                    {
                        spO.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spO.Dispose();
                    }
                }
            }
            return result;
        }

        public bool UpdateEntity(Ocupacion ocupacion)
        {
            bool result = false;
            ResourceAccess.Procedures.uspOcupacion spO = new ResourceAccess.Procedures.uspOcupacion();

            if (ocupacion != null)
            {
                
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    
                    spO.UseTransaction = false;
                    //spO.ActiveTransaction = tran;
                    spO.Prepare(action, ocupacion.OcupacionID, ocupacion.Nombre, ocupacion.Activo, ocupacion.UsuarioCaptura, DateTime.Now, ocupacion.UsuarioModifico, DateTime.Now);
                    spO.Execute();
                    //tran.Commit();
                    result = true;
                }
                catch (Exception ex)
                {
                    
                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    result = false;
                }
                finally
                {
                    if (spO != null)
                    {
                        spO.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spO.Dispose();
                    }
                }
            }
            return result;
        }
        public bool DeleteLogicEntity(Ocupacion ocupacion)
        {
            bool result = false;
            ResourceAccess.Procedures.uspOcupacion spO = new ResourceAccess.Procedures.uspOcupacion();

            if (ocupacion != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spO.UseTransaction = false;
                    //spO.ActiveTransaction = tran;
                    spO.Prepare(action, ocupacion.OcupacionID, ocupacion.Activo);
                    spO.Execute();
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
                    if (spO != null)
                    {
                        spO.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spO.Dispose();
                    }
                }
            }
            return result;
        }
    }
}
