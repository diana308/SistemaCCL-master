using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.ResourceAccess;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class SedeBL : Sede
    {
        public List<Sede> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspSede spSe = new ResourceAccess.Procedures.uspSede();

            try
            {
                #region Consultar el listado de sedes


                spSe.UseTransaction = false;

                spSe.Prepare(tipo, null);  // listar sedes

                System.Data.DataSet ds = spSe.ToDataSet();

                List<Sede> LstSede = new List<Sede>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    LstSede.Add(
                        new Sede()
                        {
                            SedeID = Convert.ToInt16(dr["SedeID"]),
                            Nombre = Convert.ToString(dr["Nombre"]),
                            Abreviatura = Convert.ToString(dr["Abreviatura"]),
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

                return LstSede;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spSe != null)
                {
                    spSe.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spSe.Dispose();
                }
            }




        }

        public Sede[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspSede spSe = new ResourceAccess.Procedures.uspSede();

            try
            {
                #region Consultar el listado de sedes


                spSe.UseTransaction = false;

                spSe.Prepare(tipo, null);  // listar sedes

                System.Data.DataSet ds = spSe.ToDataSet();


                Sede[] LstS = new Sede[ds.Tables[0].Rows.Count];
                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    LstS[i] =
                        new Sede()
                        {
                            SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : "0"),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            Abreviatura = Convert.ToString(dr["Abreviatura"] != null && dr["Abreviatura"] != DBNull.Value ? dr["Abreviatura"] : ""),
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

                return LstS;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spSe != null)
                {
                    spSe.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spSe.Dispose();
                }
            }


        }

        
        public List<Sede> GetSedeByAct(Int16 Activo)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspSede spSe = new ResourceAccess.Procedures.uspSede();

            try
            {
                #region Consultar la sede


                spSe.UseTransaction = false;

                spSe.Prepare(tipo, null, Activo);  //Int16.Parse() 

                System.Data.DataSet ds = spSe.ToDataSet();

                List<Sede> LstSede = new List<Sede>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Sede S =
                        new Sede(){
                        SedeID = Convert.ToInt16(dr["SedeID"]),
                        Nombre = Convert.ToString(dr["Nombre"]),
                        Abreviatura = Convert.ToString(dr["Abreviatura"]),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),

                    };

                    S.Domicilio = new Domicilio();
                    S.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"] : 0);
                    S.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"] : "");
                    S.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"] : "");
                    S.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"] : "");
                    S.Domicilio.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"] : "");
                    S.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    S.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");

                    S.Domicilio.Municipio = new Municipio();
                    S.Domicilio.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"] : "");

                    LstSede.Add(S);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return LstSede;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spSe != null)
                {
                    spSe.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spSe.Dispose();
                }
            }

        }


        public Sede GetSedeByID (Int16 SedeID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspSede spSe = new ResourceAccess.Procedures.uspSede();


            try
            {
                #region Consultar la sede

                spSe.UseTransaction = false;

                spSe.Prepare(tipo, SedeID);  //Int16.Parse() 

                System.Data.DataSet ds = spSe.ToDataSet();

                Sede Sede = new Sede ();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0  && ds.Tables[0].Rows!= null && ds.Tables[0].Rows.Count >0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];
                    Sede = new Sede()
                    {
                        SedeID = Convert.ToInt16(dr["SedeID"]),
                        Nombre = Convert.ToString(dr["Nombre"]),
                        Abreviatura = Convert.ToString(dr["Abreviatura"]),                        
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),

                    };

                    Sede.Domicilio = new Domicilio();
                    Sede.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"] : 0);
                    Sede.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"] : "");
                    Sede.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"] : "");
                    Sede.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"] : "");
                    Sede.Domicilio.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"] : "");
                    Sede.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    Sede.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");

                    Sede.Domicilio.Municipio = new Municipio();
                    Sede.Domicilio.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"] : "");
                    
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return Sede;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spSe != null)
                {
                    spSe.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spSe.Dispose();
                }
            }

        }

        

        public Sede GetSedeByAbreviatura(string Abreviatura)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspSede spSe = new ResourceAccess.Procedures.uspSede();

            try
            {
                #region Consultar la sede


                spSe.UseTransaction = false;

                spSe.Prepare(tipo,null,null,Abreviatura, null,null,null,null,null);  //Int16.Parse() 

                System.Data.DataSet ds = spSe.ToDataSet();

                Sede Sede = new Sede();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];
                    Sede = new Sede()
                    {
                        SedeID = Convert.ToInt16(dr["SedeID"]),
                        Nombre = Convert.ToString(dr["Nombre"]),
                        Abreviatura = Convert.ToString(dr["Abreviatura"]),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),

                    };

                    Sede.Domicilio = new Domicilio();
                    Sede.Domicilio.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"] : 0);
                    Sede.Domicilio.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"] : "");
                    Sede.Domicilio.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"] : "");
                    Sede.Domicilio.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"] : "");
                    Sede.Domicilio.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"] : "");
                    Sede.Domicilio.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    Sede.Domicilio.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");

                    Sede.Domicilio.Municipio = new Municipio();
                    Sede.Domicilio.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"] : "");

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return Sede;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spSe != null)
                {
                    spSe.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spSe.Dispose();
                }
            }

        }


        public bool AddEntity(Sede sede)
        {
            bool result = false;
            ResourceAccess.Procedures.uspSede spSe = new ResourceAccess.Procedures.uspSede();

            if (sede != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spSe.UseTransaction = true;
                    spSe.ActiveTransaction = tran;
                    spSe.Prepare(action, null, sede.Nombre, sede.Abreviatura, sede.UsuarioCaptura, DateTime.Now, sede.UsuarioModifico, DateTime.Now, sede.Activo);


                    spSe.Execute();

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
                    if (spSe != null)
                    {
                        spSe.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spSe.Dispose();
                    }
                }
            }

            return result;
        }


        public bool UpdateEntity(Sede sede)
        {
            bool result = false;
            ResourceAccess.Procedures.uspSede spSe = new ResourceAccess.Procedures.uspSede();

            if (sede != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spSe.UseTransaction = true;
                    spSe.ActiveTransaction = tran;
                    spSe.Prepare(action, sede.SedeID, sede.Nombre, sede.Abreviatura, sede.UsuarioCaptura, DateTime.Now, sede.UsuarioModifico, DateTime.Now, sede.Activo);


                    spSe.Execute();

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
                    if (spSe != null)
                    {
                        spSe.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spSe.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(Sede sede)
        {
            bool result = false;
            ResourceAccess.Procedures.uspSede spS = new ResourceAccess.Procedures.uspSede();

            if (sede != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spS.UseTransaction = true;
                    spS.ActiveTransaction = tran;
                    spS.Prepare(action, sede.SedeID);

                    spS.Execute();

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
                    if (spS != null)
                    {
                        spS.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spS.Dispose();
                    }
                }
            }

            return result;
        }

    }
}
