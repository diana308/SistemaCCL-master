using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class TestigoBL : Testigo
    {
        public List<Testigo> GetCatalog()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspTestigo spPD = new ResourceAccess.Procedures.uspTestigo();

            try
            {
                #region Consultar el listado de Testigo

                
                spPD.UseTransaction = false;

                spPD.Prepare(tipo, null, null);  // listar usuarios

                System.Data.DataSet ds = spPD.ToDataSet();

                List<Testigo> ListTestigo = new List<Testigo>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListTestigo.Add(
                        new Testigo()
                        {
                            TestigoID = Convert.ToInt64(dr["TestigoID"] != null && dr["TestigoID"] != DBNull.Value ? dr["TestigoID"] : 0),
                            RatificacionID = Guid.Parse(dr["PropietarioID"] != null && dr["BuzonID"] != DBNull.Value ? dr["PropietarioID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : 0),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            PrimerApellido = Convert.ToString(dr["PrimerApeliido"] != null && dr["PrimerApeliido"] != DBNull.Value ? dr["PrimerApeliido"] : ""),
                            SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)
                        }
                    );
                }
                //ds.Tables[0].Rows[0].ItemArray
                #endregion
                return ListTestigo;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spPD != null)
                {
                    spPD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spPD.Dispose();
                }
            }
        }

        public List<Testigo> GetCatalogRatificacionID(string ID)
        {
            int tipo = (Int16)DBAction.BUSCAR;

            CCL.ResourceAccess.Procedures.uspTestigo spPD = new ResourceAccess.Procedures.uspTestigo();

            try
            {
                #region Consultar el listado de Testigo

                spPD.UseTransaction = false;

                spPD.Prepare(tipo, null, Guid.Parse(ID));  // listar usuarios

                System.Data.DataSet ds = spPD.ToDataSet();

                List<Testigo> ListTestigo = new List<Testigo>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                        Testigo Test = new Testigo()
                        {
                            TestigoID = Convert.ToInt64(dr["TestigoID"] != null && dr["TestigoID"] != DBNull.Value ? dr["TestigoID"] : 0),
                            RatificacionID = Guid.Parse(dr["RatificacionID"] != null && dr["RatificacionID"] != DBNull.Value ? dr["RatificacionID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : 0),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : ""),
                            SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)
                        };
                    Test.Digitalizacion = new Digitalizacion();
                    Test.Digitalizacion.DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"]: 0);
                   ListTestigo.Add(Test);
                }
                //ds.Tables[0].Rows[0].ItemArray
                #endregion
                return ListTestigo;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spPD != null)
                {
                    spPD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spPD.Dispose();
                }
            }
        }

        public Testigo AddEntity(Testigo testigo)
        {
            Testigo test = new Testigo();
            Int64 TestID = 0;

            ResourceAccess.Procedures.uspTestigo spTS = new ResourceAccess.Procedures.uspTestigo();

            if (testigo != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spTS.UseTransaction = true;
                    spTS.ActiveTransaction = tran;
                    spTS.Prepare(action, null, testigo.RatificacionID, 0,  testigo.Nombre, testigo.PrimerApellido,
                        testigo.SegundoApellido, 1, testigo.UsuarioCaptura, DateTime.Now, testigo.UsuarioModifico, DateTime.Now);
                    spTS.Execute();
                    TestID = spTS.Parameters["TestID"].Value.ToString() != "" ?
                       Convert.ToInt64(spTS.Parameters["TestID"].Value.ToString()) : TestID;
                    test.TestigoID = TestID;
                    tran.Commit();
                }
                catch (Exception ex)
                {
                    if (tran != null)
                    {
                        tran.Rollback();
                    }
                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    //result = false;
                }
                finally
                {
                    if (tran != null)
                    {
                        tran.Dispose();
                        tran = null;
                    }
                    if (spTS != null)
                    {
                        spTS.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTS.Dispose();
                    }
                }
            }
            return test;
        }

        public bool UpdateEntity(Testigo testigo)
        {
            bool result = false;

            ResourceAccess.Procedures.uspTestigo spT = new ResourceAccess.Procedures.uspTestigo();

            if (testigo != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spT.UseTransaction = true;
                    spT.ActiveTransaction = tran;
                    spT.Prepare(action, testigo.TestigoID, testigo.RatificacionID, testigo.Digitalizacion.DigitalizacionID, testigo.Nombre,
                                testigo.PrimerApellido, testigo.SegundoApellido, testigo.UsuarioModifico, DateTime.Now);

                    spT.Execute();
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
                    if (spT != null)
                    {
                        spT.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spT.Dispose();
                    }
                }
            }
            return result;
        }

        public bool DeleteLogicEntity(Testigo testigo)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTestigo spTS = new ResourceAccess.Procedures.uspTestigo();

            if (testigo != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spTS.UseTransaction = true;
                    spTS.ActiveTransaction = tran;
                    spTS.Prepare(action, testigo.TestigoID, testigo.UsuarioModifico, testigo.FechaModifico);
                    spTS.Execute();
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
                    if (spTS != null)
                    {
                        spTS.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTS.Dispose();
                    }
                }
            }
            return result;
        }
    }
}
