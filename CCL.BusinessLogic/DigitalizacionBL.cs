using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.ResourceAccess;
namespace CCL.BusinessLogic
{
    public class DigitalizacionBL : Digitalizacion
    {
        public List<Digitalizacion> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspDigitalizacion spDo = new ResourceAccess.Procedures.uspDigitalizacion();
            try
            {
                #region Consultar el listado de documentacion

                
                spDo.UseTransaction = false;

                spDo.Prepare(tipo, null);  // listar buzones

                System.Data.DataSet ds = spDo.ToDataSet();

                List<Digitalizacion> ListDigitalizacion = new List<Digitalizacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Digitalizacion Digi = new Digitalizacion()
                    {
                        DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : 0),

                        SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"].ToString() : ""),
                        Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)
                    };

                    Digi.TipoDocumento = new TipoDocumento();
                    Digi.TipoDocumento.TipoDocumentoID = Int16.Parse(dr["TipoDocumentoID"] != null && dr["TipoDocumentoID"] != DBNull.Value ? dr["TipoDocumentoID"].ToString() : "0");
                    Digi.TipoDocumento.Nombre = Convert.ToString(dr["TipoDocumento"] != null && dr["TipoDocumento"] != DBNull.Value ? dr["TipoDocumento"].ToString() : "");

                    ListDigitalizacion.Add(Digi);
                }
                //ds.Tables[0].Rows[0].ItemArray
                #endregion
                return ListDigitalizacion;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spDo != null)
                {
                    spDo.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spDo.Dispose();
                }

            }
        }

        /// <summary>
        /// Get By GetCatalogByRatificacíonID
        /// </summary>
        /// <param name="SolicitudID"></param>
        /// <returns></returns>
        public List<Digitalizacion> GetDigitalizacionByRatificacionID(string SolicitudID)
        {
            int tipo = (Int16)DBAction.BUSCAR_PRIMERA;
            CCL.ResourceAccess.Procedures.uspDigitalizacion spDo = new ResourceAccess.Procedures.uspDigitalizacion();
            try
            {
                #region Consultar el listado de documentacion
                                
                spDo.UseTransaction = false;

                spDo.Prepare(tipo, Guid.Parse(SolicitudID), 1);  // listar buzones

                System.Data.DataSet ds = spDo.ToDataSet();

                List<Digitalizacion> ListDigitalizacion = new List<Digitalizacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Digitalizacion Digi = new Digitalizacion()
                    {
                        DigitalizacionID = Convert.ToInt64(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"] : 0),
                        Orden = Convert.ToInt16(dr["Orden"] != null && dr["Orden"] != DBNull.Value ? dr["Orden"] : 0),
                        TipoDocumentoID = Int16.Parse(dr["TipoDocumentoID"] != null && dr["TipoDocumentoID"] != DBNull.Value ? dr["TipoDocumentoID"].ToString() : "0"),
                        SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"].ToString() : ""),
                        Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)
                    };

                    Digi.TipoDocumento = new TipoDocumento();
                    Digi.TipoDocumento.TipoDocumentoID = Int16.Parse(dr["TipoDocumentoID"] != null && dr["TipoDocumentoID"] != DBNull.Value ? dr["TipoDocumentoID"].ToString() : "0");
                    Digi.TipoDocumento.Nombre = Convert.ToString(dr["TipoDocumento"] != null && dr["TipoDocumento"] != DBNull.Value ? dr["TipoDocumento"].ToString() : "");

                    ListDigitalizacion.Add(Digi);

                }
                //ds.Tables[0].Rows[0].ItemArray
                #endregion
                return ListDigitalizacion;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spDo != null)
                {
                    spDo.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spDo.Dispose();
                }

            }


        }

        public Digitalizacion GetDigitalizacionBySolTipoDoc(string SolicitudID, string TipoDocumentoID, Int16 Activo)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspDigitalizacion spD = new ResourceAccess.Procedures.uspDigitalizacion();

            try
            {
                #region Consultar la Digitalizacion

                
                spD.UseTransaction = false;

                spD.Prepare(tipo, Guid.Parse(SolicitudID), Int16.Parse(TipoDocumentoID), Activo);  // CONSULTAR 

                System.Data.DataSet ds = spD.ToDataSet();

                Digitalizacion Digi = new Digitalizacion();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    Digi.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    Digi.DigitalizacionID = Int64.Parse(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"].ToString() : "0");

                    Digi.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");

                    Digi.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    Digi.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    Digi.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    Digi.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    Digi.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : "0");

                    Digi.TipoDocumento = new TipoDocumento();
                    Digi.TipoDocumento.TipoDocumentoID = Int16.Parse(dr["TipoDocumentoID"] != null && dr["TipoDocumentoID"] != DBNull.Value ? dr["TipoDocumentoID"].ToString() : "0");
                    Digi.TipoDocumento.Nombre = Convert.ToString(dr["TipoDocumento"] != null && dr["TipoDocumento"] != DBNull.Value ? dr["TipoDocumento"].ToString() : "");

                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return Digi;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spD != null)
                {
                    spD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spD.Dispose();
                }

            }


        }

        public List<Digitalizacion> GetListDigitalizacionBySolTipoDoc(string SolicitudID, string TipoDocumentoID, Int16 Activo)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspDigitalizacion spD = new ResourceAccess.Procedures.uspDigitalizacion();
            try
            {
                #region Consultar la Digitalizacion

                spD.UseTransaction = false;

                spD.Prepare(tipo, Guid.Parse(SolicitudID), Int16.Parse(TipoDocumentoID), Activo);  // CONSULTAR 

                System.Data.DataSet ds = spD.ToDataSet();

                List<Digitalizacion> ListDigitalizacion = new List<Digitalizacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Digitalizacion Digi = new Digitalizacion();                    
                    
                        Digi.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");

                        Digi.DigitalizacionID = Int64.Parse(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"].ToString() : "0");

                        Digi.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");

                        Digi.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                        Digi.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                        Digi.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                        Digi.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                        Digi.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : "0");

                        Digi.TipoDocumento = new TipoDocumento();
                        Digi.TipoDocumento.TipoDocumentoID = Int16.Parse(dr["TipoDocumentoID"] != null && dr["TipoDocumentoID"] != DBNull.Value ? dr["TipoDocumentoID"].ToString() : "0");
                        Digi.TipoDocumento.Nombre = Convert.ToString(dr["TipoDocumento"] != null && dr["TipoDocumento"] != DBNull.Value ? dr["TipoDocumento"].ToString() : "");

                    ListDigitalizacion.Add(Digi);

                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListDigitalizacion;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spD != null)
                {
                    spD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spD.Dispose();
                }

            }


        }


        
        public List<Digitalizacion> GetListDigitalizacionBySolIDActaNot(string SolicitudID, DateTime FechaAudiencia, Int16 Activo)
        {
            int tipo = (Int16)DBAction.BUSCAR_CUARTA;
            CCL.ResourceAccess.Procedures.uspDigitalizacion spD = new ResourceAccess.Procedures.uspDigitalizacion();
            try
            {
                #region Consultar la Digitalizacion

                spD.UseTransaction = false;

                spD.Prepare(tipo, Guid.Parse(SolicitudID), null,FechaAudiencia, Activo);  // CONSULTAR 

                System.Data.DataSet ds = spD.ToDataSet();

                List<Digitalizacion> ListDigitalizacion = new List<Digitalizacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Digitalizacion Digi = new Digitalizacion();

                    Digi.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    Digi.DigitalizacionID = Int64.Parse(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"].ToString() : "0");

                    Digi.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");

                    Digi.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    Digi.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    Digi.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    Digi.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    Digi.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : "0");

                    Digi.TipoDocumento = new TipoDocumento();
                    Digi.TipoDocumento.TipoDocumentoID = Int16.Parse(dr["TipoDocumentoID"] != null && dr["TipoDocumentoID"] != DBNull.Value ? dr["TipoDocumentoID"].ToString() : "0");
                    Digi.TipoDocumento.Nombre = Convert.ToString(dr["TipoDocumento"] != null && dr["TipoDocumento"] != DBNull.Value ? dr["TipoDocumento"].ToString() : "");

                    ListDigitalizacion.Add(Digi);

                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListDigitalizacion;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spD != null)
                {
                    spD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spD.Dispose();
                }

            }


        }

        public Digitalizacion GetDigitalizacionBySolTipoDocNom(string SolicitudID, string TipoDocumentoID, string nombre, Int16 Activo)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspDigitalizacion spD = new ResourceAccess.Procedures.uspDigitalizacion();
            try
            {
                #region Consultar la Digitalizacion
                                
                spD.UseTransaction = false;

                spD.Prepare(tipo, Guid.Parse(SolicitudID),  Int16.Parse(TipoDocumentoID), nombre.Replace("$", ".").Replace(";","&"), Activo, null);  // CONSULTAR 

                System.Data.DataSet ds = spD.ToDataSet();

                Digitalizacion Digi = new Digitalizacion();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    Digi.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    Digi.DigitalizacionID = Int64.Parse(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"].ToString() : "0");

                    Digi.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");

                    Digi.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    Digi.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    Digi.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    Digi.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    Digi.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : "0");

                    Digi.TipoDocumento = new TipoDocumento();
                    Digi.TipoDocumento.TipoDocumentoID = Int16.Parse(dr["TipoDocumentoID"] != null && dr["TipoDocumentoID"] != DBNull.Value ? dr["TipoDocumentoID"].ToString() : "0");
                    Digi.TipoDocumento.Nombre = Convert.ToString(dr["TipoDocumento"] != null && dr["TipoDocumento"] != DBNull.Value ? dr["TipoDocumento"].ToString() : "");

                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return Digi;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spD != null)
                {
                    spD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spD.Dispose();
                }

            }


        }


        public List<Digitalizacion> GetDigitListBySolTipoDoc(string SolicitudID, string TipoDocumentoID, Int16 Activo)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspDigitalizacion spD = new ResourceAccess.Procedures.uspDigitalizacion();
            try
            {
                #region Consultar la Digitalizacion
                                
                spD.UseTransaction = false;

                spD.Prepare(tipo, Guid.Parse(SolicitudID), Int16.Parse(TipoDocumentoID), Activo);  // CONSULTAR 

                System.Data.DataSet ds = spD.ToDataSet();

                List<Digitalizacion> ListDigitalizacion = new List<Digitalizacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Digitalizacion Digi = new Digitalizacion();


                    Digi.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    Digi.DigitalizacionID = Int64.Parse(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"].ToString() : "0");

                    Digi.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");

                    Digi.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    Digi.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    Digi.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    Digi.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    Digi.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : "0");

                    Digi.TipoDocumento = new TipoDocumento();
                    Digi.TipoDocumento.TipoDocumentoID = Int16.Parse(dr["TipoDocumentoID"] != null && dr["TipoDocumentoID"] != DBNull.Value ? dr["TipoDocumentoID"].ToString() : "0");
                    Digi.TipoDocumento.Nombre = Convert.ToString(dr["TipoDocumento"] != null && dr["TipoDocumento"] != DBNull.Value ? dr["TipoDocumento"].ToString() : "");

                    ListDigitalizacion.Add(Digi);
                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListDigitalizacion;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spD != null)
                {
                    spD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spD.Dispose();
                }

            }


        }

        public List<Digitalizacion> GetDigitalizacionBySol(string SolicitudID, string Activo)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspDigitalizacion spD = new ResourceAccess.Procedures.uspDigitalizacion();
            try
            {
                #region Consultar la Digitalizacion

                
                spD.UseTransaction = false;

                spD.Prepare(tipo, Guid.Parse(SolicitudID), Int16.Parse(Activo));  // CONSULTAR 

                System.Data.DataSet ds = spD.ToDataSet();

                List<Digitalizacion> ListDigitalizacion = new List<Digitalizacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Digitalizacion Digi = new Digitalizacion();

                    Digi.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    Digi.DigitalizacionID = Int64.Parse(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"].ToString() : "0");

                    Digi.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    Digi.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    Digi.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    Digi.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    Digi.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    Digi.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : "0");

                    Digi.TipoDocumento = new TipoDocumento();
                    Digi.TipoDocumento.TipoDocumentoID = Int16.Parse(dr["TipoDocumentoID"] != null && dr["TipoDocumentoID"] != DBNull.Value ? dr["TipoDocumentoID"].ToString() : "0");
                    Digi.TipoDocumento.Nombre = Convert.ToString(dr["TipoDocumento"] != null && dr["TipoDocumento"] != DBNull.Value ? dr["TipoDocumento"].ToString() : "");
                    Digi.TipoDocumento.Abreviatura = Convert.ToString(dr["Abreviatura"] != null && dr["Abreviatura"] != DBNull.Value ? dr["Abreviatura"].ToString() : "");
                    ListDigitalizacion.Add(Digi);
                }



                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListDigitalizacion;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spD != null)
                {
                    spD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spD.Dispose();
                }

            }


        }

        
        public List<Digitalizacion> GetDigitalizacionBySolComPJ(string SolicitudID, Int16 CompartirPJ, string Activo)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspDigitalizacion spD = new ResourceAccess.Procedures.uspDigitalizacion();
            try
            {
                #region Consultar la Digitalizacion
                                
                spD.UseTransaction = false;

                spD.Prepare(tipo, Guid.Parse(SolicitudID),null,CompartirPJ,null, null, Int16.Parse(Activo));  // CONSULTAR 

                System.Data.DataSet ds = spD.ToDataSet();

                List<Digitalizacion> ListDigitalizacion = new List<Digitalizacion>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Digitalizacion Digi = new Digitalizacion();

                    Digi.SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    Digi.DigitalizacionID = Int64.Parse(dr["DigitalizacionID"] != null && dr["DigitalizacionID"] != DBNull.Value ? dr["DigitalizacionID"].ToString() : "0");

                    Digi.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    Digi.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    Digi.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    Digi.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    Digi.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    Digi.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : "0");

                    Digi.TipoDocumento = new TipoDocumento();
                    Digi.TipoDocumento.TipoDocumentoID = Int16.Parse(dr["TipoDocumentoID"] != null && dr["TipoDocumentoID"] != DBNull.Value ? dr["TipoDocumentoID"].ToString() : "0");
                    Digi.TipoDocumento.Nombre = Convert.ToString(dr["TipoDocumento"] != null && dr["TipoDocumento"] != DBNull.Value ? dr["TipoDocumento"].ToString() : "");
                    Digi.TipoDocumento.Abreviatura = Convert.ToString(dr["Abreviatura"] != null && dr["Abreviatura"] != DBNull.Value ? dr["Abreviatura"].ToString() : "");
                    ListDigitalizacion.Add(Digi);
                }



                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListDigitalizacion;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spD != null)
                {
                    spD.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spD.Dispose();
                }

            }


        }


        public Int64 AddEntity(Digitalizacion digitalizacion)
        {
            Int64 ResultID = 0;
            ResourceAccess.Procedures.uspDigitalizacion spD = new ResourceAccess.Procedures.uspDigitalizacion();
            if (digitalizacion != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spD.UseTransaction = true;
                    spD.ActiveTransaction = tran;
                    spD.Prepare(action, digitalizacion.DigitalizacionID,
                        (digitalizacion.TipoDocumento != null ? digitalizacion.TipoDocumento.TipoDocumentoID : 0),
                        digitalizacion.SolicitudID,
                        digitalizacion.NumeroExpediente, digitalizacion.Nombre, digitalizacion.Activo,
                        digitalizacion.UsuarioCaptura, DateTime.Now, digitalizacion.UsuarioModifico, DateTime.Now);
                    spD.Execute();
                    ResultID = Int64.Parse(spD.Parameters["ResultID"].Value.ToString());
                    tran.Commit();
                    //result = true;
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
                    if (spD != null)
                    {
                        spD.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spD.Dispose();
                    }

                }
            }

            return ResultID;
        }
        public bool UpdateEntity(Digitalizacion digitalizacion)
        {
            bool result = false;
            ResourceAccess.Procedures.uspDigitalizacion spD = new ResourceAccess.Procedures.uspDigitalizacion();
            if (digitalizacion != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spD.UseTransaction = true;
                    spD.ActiveTransaction = tran;
                    spD.Prepare(action,
                        digitalizacion.DigitalizacionID,
                        digitalizacion.Orden,
                        (digitalizacion.TipoDocumento != null ? digitalizacion.TipoDocumento.TipoDocumentoID : 0),
                        digitalizacion.SolicitudID,
                        digitalizacion.NumeroExpediente,
                        digitalizacion.Nombre,
                        digitalizacion.UsuarioModifico,
                        DateTime.Now);

                    spD.Execute();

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
                    if (spD != null)
                    {
                        spD.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spD.Dispose();
                    }

                }
            }

            return result;
        }

        public Int64 UpdateEntity2(Digitalizacion digitalizacion)
        {
            Int64 ResultID = 0;
            ResourceAccess.Procedures.uspDigitalizacion spD = new ResourceAccess.Procedures.uspDigitalizacion();
            if (digitalizacion != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE_PRIMERA;
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spD.UseTransaction = true;
                    spD.ActiveTransaction = tran;
                    spD.Prepare(action,
                        digitalizacion.DigitalizacionID,
                        digitalizacion.Orden,
                        (digitalizacion.TipoDocumento != null ? digitalizacion.TipoDocumento.TipoDocumentoID : 0),
                        digitalizacion.SolicitudID,
                        digitalizacion.NumeroExpediente,
                        digitalizacion.Nombre,
                        digitalizacion.UsuarioModifico,
                        DateTime.Now);

                    spD.Execute();
                    ResultID = Int64.Parse(spD.Parameters["ResultID"].Value.ToString());
                    tran.Commit();
                    //result = true;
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
                    if (spD != null)
                    {
                        spD.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spD.Dispose();
                    }

                }
            }

            return ResultID;
        }
        public bool DeleteLogicEntity(Digitalizacion digitalizacion)
        {
            bool result = false;
            ResourceAccess.Procedures.uspDigitalizacion spD = new ResourceAccess.Procedures.uspDigitalizacion();

            if (digitalizacion != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spD.UseTransaction = true;
                    spD.ActiveTransaction = tran;
                    spD.PrepareD(action, digitalizacion.DigitalizacionID, digitalizacion.Activo, digitalizacion.UsuarioModifico, DateTime.Now);

                    spD.Execute();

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
                    if (spD != null)
                    {
                        spD.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spD.Dispose();
                    }

                }
            }

            return result;
        }
    
    }
}
