using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class TipoDocumentoBL : TipoDocumento
    {
        public List<TipoDocumento> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspTipoDocumento spTS = new ResourceAccess.Procedures.uspTipoDocumento();

            try
            {
                #region Consultar el listado de Tipo de Documentos


                spTS.UseTransaction = false;

                spTS.Prepare(tipo, null);  // listar usuarios

                System.Data.DataSet ds = spTS.ToDataSet();

                List<TipoDocumento> ListTipS = new List<TipoDocumento>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListTipS.Add(
                        new TipoDocumento()
                        {
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : String.Empty),
                            TipoDocumentoID = Convert.ToInt16(dr["TipoDocumentoID"]),
                            Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : String.Empty),
                            Abreviatura = Convert.ToString(dr["Abreviatura"] != null && dr["Abreviatura"] != DBNull.Value ? dr["Abreviatura"] : String.Empty),
                            GeneradoSistema = Convert.ToBoolean(dr["GeneradoSistema"] != null && dr["GeneradoSistema"] != DBNull.Value ?
                                        (dr["GeneradoSistema"].ToString() == "1" ? "true" : "false") :
                                        "false"),
                            SCL = Convert.ToBoolean(dr["SCL"] != null && dr["SCL"] != DBNull.Value ?
                                        (dr["SCL"].ToString() == "1" ? "true" : "false") :
                                        "false"),
                            CompartirPJ = Convert.ToBoolean(dr["CompartirPJ"] != null && dr["CompartirPJ"] != DBNull.Value ?
                                        (dr["CompartirPJ"].ToString() == "1" ? "true" : "false") :
                                        "false"),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : String.Empty),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue.ToString()),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : String.Empty),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue.ToString()),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : "0")
                        }
                    );
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListTipS;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spTS != null)
                {
                    spTS.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spTS.Dispose();
                }
            }




        }

        public TipoDocumento[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;

            CCL.ResourceAccess.Procedures.uspTipoDocumento spTD = new ResourceAccess.Procedures.uspTipoDocumento();

            try
            {
                #region Consultar el listado de nombres de Documentos


                spTD.UseTransaction = false;

                spTD.Prepare(tipo, null);  // listar usuarios

                System.Data.DataSet ds = spTD.ToDataSet();

                TipoDocumento[] ListDoc = new TipoDocumento[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    TipoDocumento TD = new TipoDocumento()
                    {
                        Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : String.Empty),
                        TipoDocumentoID = Convert.ToInt16(dr["TipoDocumentoID"]),
                        Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : String.Empty),
                        Abreviatura = Convert.ToString(dr["Abreviatura"] != null && dr["Abreviatura"] != DBNull.Value ? dr["Abreviatura"] : String.Empty),
                        GeneradoSistema = Convert.ToBoolean(dr["GeneradoSistema"] != null && dr["GeneradoSistema"] != DBNull.Value ?
                                        (dr["GeneradoSistema"].ToString() == "1" ? "true" : "false") :
                                        "false"),
                        SCL = Convert.ToBoolean(dr["SCL"] != null && dr["SCL"] != DBNull.Value ?
                                        (dr["SCL"].ToString() == "1" ? "true" : "false") :
                                        "false"),
                        CompartirPJ = Convert.ToBoolean(dr["CompartirPJ"] != null && dr["CompartirPJ"] != DBNull.Value ?
                                        (dr["CompartirPJ"].ToString() == "1" ? "true" : "false") :
                                        "false"),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : String.Empty),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue.ToString()),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : String.Empty),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue.ToString()),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : "0")
                    };

                    ListDoc[i] = TD;

                    i += 1;

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListDoc;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spTD != null)
                {
                    spTD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spTD.Dispose();
                }
            }




        }

        public TipoDocumento GetTipoDocumentoByID(string TipoDocumentoID)
        {

            int tipo = (Int16)DBAction.BUSCAR;

            CCL.ResourceAccess.Procedures.uspTipoDocumento spTD = new ResourceAccess.Procedures.uspTipoDocumento();

            try
            {
                #region Consultar el tipo de documento


                spTD.UseTransaction = false;

                spTD.Prepare(tipo, Int16.Parse(TipoDocumentoID), null);  // listar 

                System.Data.DataSet ds = spTD.ToDataSet();

                TipoDocumento Doc = new TipoDocumento();

                int i = 0;

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    Doc = new TipoDocumento()
                    {
                        Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : String.Empty),
                        TipoDocumentoID = Convert.ToInt16(dr["TipoDocumentoID"]),
                        Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : String.Empty),
                        Abreviatura = Convert.ToString(dr["Abreviatura"] != null && dr["Abreviatura"] != DBNull.Value ? dr["Abreviatura"] : String.Empty),
                        GeneradoSistema = Convert.ToBoolean(dr["GeneradoSistema"] != null && dr["GeneradoSistema"] != DBNull.Value ?
                                        (dr["GeneradoSistema"].ToString() == "1" ? "true" : "false") :
                                        "false"),
                        SCL = Convert.ToBoolean(dr["SCL"] != null && dr["SCL"] != DBNull.Value ?
                                        (dr["SCL"].ToString() == "1" ? "true" : "false") :
                                        "false"),
                        CompartirPJ = Convert.ToBoolean(dr["CompartirPJ"] != null && dr["CompartirPJ"] != DBNull.Value ?
                                        (dr["CompartirPJ"].ToString() == "1" ? "true" : "false") :
                                        "false"),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : String.Empty),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue.ToString()),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : String.Empty),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue.ToString()),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : "0")
                    };



                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return Doc;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spTD != null)
                {
                    spTD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spTD.Dispose();
                }
            }




        }

        public List<TipoDocumento> GetTipoDocumentoBySCL(string SCL, string Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspTipoDocumento spTD = new ResourceAccess.Procedures.uspTipoDocumento();

            try
            {
                #region Consultar el tipo de documento


                spTD.UseTransaction = false;

                spTD.Prepare(tipo, null, Int16.Parse(SCL), Int16.Parse(Activo));  // listar 

                System.Data.DataSet ds = spTD.ToDataSet();

                List<TipoDocumento> ListTipD = new List<TipoDocumento>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListTipD.Add(
                        new TipoDocumento()
                        {
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : String.Empty),
                            TipoDocumentoID = Convert.ToInt16(dr["TipoDocumentoID"]),
                            Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : String.Empty),
                            Abreviatura = Convert.ToString(dr["Abreviatura"] != null && dr["Abreviatura"] != DBNull.Value ? dr["Abreviatura"] : String.Empty),
                            GeneradoSistema = Convert.ToBoolean(dr["GeneradoSistema"] != null && dr["GeneradoSistema"] != DBNull.Value ?
                                        (dr["GeneradoSistema"].ToString() == "1" ? "true" : "false") :
                                        "false"),
                            SCL = Convert.ToBoolean(dr["SCL"] != null && dr["SCL"] != DBNull.Value ?
                                        (dr["SCL"].ToString() == "1" ? "true" : "false") :
                                        "false"),
                            CompartirPJ = Convert.ToBoolean(dr["CompartirPJ"] != null && dr["CompartirPJ"] != DBNull.Value ?
                                        (dr["CompartirPJ"].ToString() == "1" ? "true" : "false") :
                                        "false"),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : String.Empty),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue.ToString()),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : String.Empty),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue.ToString()),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : "0")
                        });



                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListTipD;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spTD != null)
                {
                    spTD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spTD.Dispose();
                }
            }




        }


        public List<TipoDocumento> GetTipoDocumentoByINC(bool INC, Int16 Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspTipoDocumento spTD = new ResourceAccess.Procedures.uspTipoDocumento();

            try
            {
                #region Consultar el tipo de documento


                spTD.UseTransaction = false;

                spTD.Prepare(tipo, null, INC,null, null, Activo);  // listar 

                System.Data.DataSet ds = spTD.ToDataSet();

                List<TipoDocumento> ListTipD = new List<TipoDocumento>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListTipD.Add(
                        new TipoDocumento()
                        {
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : String.Empty),
                            TipoDocumentoID = Convert.ToInt16(dr["TipoDocumentoID"]),
                            Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : String.Empty),
                            Abreviatura = Convert.ToString(dr["Abreviatura"] != null && dr["Abreviatura"] != DBNull.Value ? dr["Abreviatura"] : String.Empty),
                            GeneradoSistema = Convert.ToBoolean(dr["GeneradoSistema"] != null && dr["GeneradoSistema"] != DBNull.Value ?
                                        (dr["GeneradoSistema"].ToString() == "1" ? "true" : "false") :
                                        "false"),
                            SCL = Convert.ToBoolean(dr["SCL"] != null && dr["SCL"] != DBNull.Value ?
                                        (dr["SCL"].ToString() == "1" ? "true" : "false") :
                                        "false"),
                            CompartirPJ = Convert.ToBoolean(dr["CompartirPJ"] != null && dr["CompartirPJ"] != DBNull.Value ?
                                        (dr["CompartirPJ"].ToString() == "1" ? "true" : "false") :
                                        "false"),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : String.Empty),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue.ToString()),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : String.Empty),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue.ToString()),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : "0")
                        });



                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListTipD;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spTD != null)
                {
                    spTD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spTD.Dispose();
                }
            }




        }

        public TipoDocumento GetTipoDocumentoByAbreviatura(string Abreviatura)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspTipoDocumento spTD = new ResourceAccess.Procedures.uspTipoDocumento();

            try
            {
                #region Consultar el tipo de documento

                spTD.UseTransaction = false;

                spTD.Prepare(tipo, null, Abreviatura);  // listar 

                System.Data.DataSet ds = spTD.ToDataSet();

                TipoDocumento Doc = new TipoDocumento();

                int i = 0;

                if (ds != null && ds.Tables != null && ds.Tables.Count >0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count >0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    Doc = new TipoDocumento()
                    {
                        Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : String.Empty),
                        TipoDocumentoID = Convert.ToInt16(dr["TipoDocumentoID"]),
                        Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : String.Empty),
                        Abreviatura = Convert.ToString(dr["Abreviatura"] != null && dr["Abreviatura"] != DBNull.Value ? dr["Abreviatura"] : String.Empty),
                        GeneradoSistema = Convert.ToBoolean(dr["GeneradoSistema"] != null && dr["GeneradoSistema"] != DBNull.Value ? 
                                        (dr["GeneradoSistema"].ToString() == "1" ? "true" : "false") : 
                                        "false"),
                        SCL = Convert.ToBoolean(dr["SCL"] != null && dr["SCL"] != DBNull.Value ?
                                        (dr["SCL"].ToString() == "1" ? "true" : "false") :
                                        "false"),
                        CompartirPJ = Convert.ToBoolean(dr["CompartirPJ"] != null && dr["CompartirPJ"] != DBNull.Value ?
                                        (dr["CompartirPJ"].ToString() == "1" ? "true" : "false") :
                                        "false"),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : String.Empty),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue.ToString()),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : String.Empty),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue.ToString()),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : "0")
                    };

                    

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return Doc;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spTD != null)
                {
                    spTD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spTD.Dispose();
                }
            }




        }


        public bool AddEntity(TipoDocumento tipodocumento)
        {
            bool result = false;

            if (tipodocumento != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;

                ResourceAccess.Procedures.uspTipoDocumento spTD = new ResourceAccess.Procedures.uspTipoDocumento();
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spTD.UseTransaction = true;
                    spTD.ActiveTransaction = tran;
                    spTD.Prepare(action, null, tipodocumento.Nombre, 
                        tipodocumento.Abreviatura, 
                        tipodocumento.Observacion, 
                        (tipodocumento.GeneradoSistema ? 1 : 0), 
                        (tipodocumento.SCL? 1:0),
                        (tipodocumento.CompartirPJ ? 1:0), 
                        tipodocumento.UsuarioCaptura,
                        tipodocumento.FechaCaptura,
                        tipodocumento.UsuarioModifico, tipodocumento.FechaModifico, tipodocumento.Activo);

                    spTD.Execute();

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
                    if (spTD != null)
                    {
                        spTD.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTD.Dispose();
                    }
                }
            }

            return result;
        }

        /*
        public Usuario GetEntityByID(Int64 EntityID)
        {
            throw new NotImplementedException();
        }

        */

        public bool UpdateEntity(TipoDocumento tipodocumento)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoDocumento spTD = new ResourceAccess.Procedures.uspTipoDocumento();

            if (tipodocumento != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spTD.UseTransaction = true;
                    spTD.ActiveTransaction = tran;
                    spTD.Prepare(action, tipodocumento.TipoDocumentoID, tipodocumento.Nombre, 
                        tipodocumento.Abreviatura,
                        tipodocumento.Observacion, 
                        (tipodocumento.GeneradoSistema?1:0), 
                        (tipodocumento.SCL ? 1 :0),
                        (tipodocumento.CompartirPJ?1:0), 
                        tipodocumento.UsuarioCaptura, 
                        tipodocumento.FechaCaptura,
                        tipodocumento.UsuarioModifico, tipodocumento.FechaModifico, tipodocumento.Activo);

                    spTD.Execute();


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
                    if (spTD != null)
                    {
                        spTD.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTD.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteEntity(TipoDocumento tipodocumento)
        {
            bool result = false;
            ResourceAccess.Procedures.uspTipoDocumento spTD = new ResourceAccess.Procedures.uspTipoDocumento();

            if (tipodocumento != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spTD.UseTransaction = true;
                    spTD.ActiveTransaction = tran;
                    spTD.Prepare(action, tipodocumento.TipoDocumentoID, tipodocumento.UsuarioModifico,
                        tipodocumento.FechaModifico);

                    spTD.Execute();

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
                    if (spTD != null)
                    {
                        spTD.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spTD.Dispose();
                    }
                }
            }

            return result;
        }

    }
}
