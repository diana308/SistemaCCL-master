using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class BitacoraBuzonBL : BitacoraBuzon
    {
        public List<BitacoraBuzon> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;

            try
            {
                #region Consultar el listado de bitacora buzones


                CCL.ResourceAccess.Procedures.uspBitacoraBuzon spB = new ResourceAccess.Procedures.uspBitacoraBuzon();
                spB.UseTransaction = false;

                spB.Prepare(tipo, null);  // listar bitacora buzones

                System.Data.DataSet ds = spB.ToDataSet();

                List<BitacoraBuzon> ListBuzones = new List<BitacoraBuzon>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    BitacoraBuzon B =
                        new BitacoraBuzon()
                        {
                            BitacoraBuzonID = Int64.Parse(dr["BitacoraBuzonID"] != null && dr["BitacoraBuzonID"] != DBNull.Value ? dr["BitacoraBuzonID"].ToString() : "0"),
                            PaginaVisitada = Convert.ToString(dr["PaginaVisitada"] != null && dr["PaginaVisitada"] != DBNull.Value ? dr["PaginaVisitada"] : ""),
                            FechaIngreso = Convert.ToDateTime(dr["FechaIngreso"] != null && dr["FechaIngreso"] != DBNull.Value ? dr["FechaIngreso"] : DateTime.MinValue),
                            Activo = dr["Activo"] != null && dr["Activo"] != DBNull.Value ?
                                            dr["Activo"].ToString() == "1" ? true : false : false
                        };

                    B.Buzon = new Buzon();
                    B.Buzon.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.Buzon.Usuario = Convert.ToString(dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"] : "");
                    B.Buzon.TipoPersonaID = Int64.Parse(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");

                    B.Notificacion = new Notificacion();
                    B.Notificacion.NotificacionID = Guid.Parse(dr["NotificacionID"] != null && dr["NotificacionID"] != DBNull.Value ? dr["NotificacionID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.Notificacion.Audiencia = new Audiencia();
                    B.Notificacion.Audiencia.AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.Notificacion.Audiencia.AudienciaInicio = Convert.ToDateTime(dr["FechaIngreso"] != null && dr["FechaIngreso"] != DBNull.Value ? dr["FechaIngreso"] : DateTime.MinValue);
                    B.Notificacion.Audiencia.EstatusAudiencia = new EstatusAudiencia();
                    B.Notificacion.Audiencia.EstatusAudiencia.EstatusAudienciaID = Int16.Parse(dr["BitacoraBuzonID"] != null && dr["BitacoraBuzonID"] != DBNull.Value ? dr["BitacoraBuzonID"].ToString() : "0");

                    B.Notificacion.Domicilio = new Domicilio();
                    B.Notificacion.Domicilio.DomicilioID = Int64.Parse(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    B.Notificacion.EstatusNotificacion = new EstatusNotificacion();
                    B.Notificacion.EstatusNotificacion.EstatusNotificacionID = int.Parse(dr["EstatusNotificacionID"] != null && dr["EstatusNotificacionID"] != DBNull.Value ? dr["EstatusNotificacionID"].ToString() : "0");

                    ListBuzones.Add (B);
                    
                }


                spB.CloseConnection();
                System.Data.SqlClient.SqlConnection.ClearAllPools();
                spB.Dispose();

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListBuzones;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {                
                System.Data.SqlClient.SqlConnection.ClearAllPools();             
            }

        }

        /// <summary>
        /// Busca los registros en Bitácora por NotificacionID y activos o no
        /// </summary>
        /// <param name="NotificacionID">Id de notificación que se busca como vista o registrada en Bitácora</param>
        /// <param name="Activo">true or false</param>
        /// <returns></returns>
        public List<BitacoraBuzon> GetCatalogByNotificacion(string NotificacionID, string Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;

            try
            {
                #region Consultar el listado 

                CCL.ResourceAccess.Procedures.uspBitacoraBuzon spB = new ResourceAccess.Procedures.uspBitacoraBuzon();
                spB.UseTransaction = false;

                spB.Prepare(tipo, null, null, Guid.Parse(NotificacionID),  bool.Parse(Activo));  // listar 

                System.Data.DataSet ds = spB.ToDataSet();

                List<BitacoraBuzon> ListBitacora = new List<BitacoraBuzon>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    BitacoraBuzon B = new BitacoraBuzon()
                    {

                        BitacoraBuzonID = Int64.Parse(dr["BitacoraBuzonID"] != null && dr["BitacoraBuzonID"] != DBNull.Value ? dr["BitacoraBuzonID"].ToString() : "0"),
                        FechaIngreso = dr["FechaIngreso"] != null && dr["FechaIngreso"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaIngreso"].ToString()) : DateTime.MinValue,
                        Activo = Convert.ToBoolean(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0"),
                        PaginaVisitada = Convert.ToString(dr["PaginaVisitada"] != null && dr["PaginaVisitada"] != DBNull.Value ? dr["PaginaVisitada"] : ""),
                                 
                    };

                    B.Buzon = new Buzon();
                    B.Buzon.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.Buzon.Usuario = Convert.ToString(dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"] : "");
                    B.Buzon.TipoPersonaID = Int64.Parse(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");

                    B.Notificacion = new Notificacion();
                    B.Notificacion.NotificacionID = Guid.Parse(dr["NotificacionID"] != null && dr["NotificacionID"] != DBNull.Value ? dr["NotificacionID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.Notificacion.Audiencia = new Audiencia();
                    B.Notificacion.Audiencia.AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.Notificacion.Audiencia.AudienciaInicio = Convert.ToDateTime(dr["FechaIngreso"] != null && dr["FechaIngreso"] != DBNull.Value ? dr["FechaIngreso"] : DateTime.MinValue);
                    B.Notificacion.Audiencia.EstatusAudiencia = new EstatusAudiencia();
                    B.Notificacion.Audiencia.EstatusAudiencia.EstatusAudienciaID = Int16.Parse(dr["BitacoraBuzonID"] != null && dr["BitacoraBuzonID"] != DBNull.Value ? dr["BitacoraBuzonID"].ToString() : "0");


                    B.Notificacion.Domicilio = new Domicilio();
                    B.Notificacion.Domicilio.DomicilioID = Int64.Parse(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    B.Notificacion.EstatusNotificacion = new EstatusNotificacion();
                    B.Notificacion.EstatusNotificacion.EstatusNotificacionID = int.Parse(dr["EstatusNotificacionID"] != null && dr["EstatusNotificacionID"] != DBNull.Value ? dr["EstatusNotificacionID"].ToString() : "0");

                    ListBitacora.Add(B);

                }

                spB.CloseConnection();
                System.Data.SqlClient.SqlConnection.ClearAllPools();
                spB.Dispose();
                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListBitacora;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                System.Data.SqlClient.SqlConnection.ClearAllPools();
            }
        }

        public List<BitacoraBuzon> GetCatalogByBuzon(string BuzonID, string Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;

            try
            {
                #region Consultar el listado 

                CCL.ResourceAccess.Procedures.uspBitacoraBuzon spB = new ResourceAccess.Procedures.uspBitacoraBuzon();
                spB.UseTransaction = false;

                spB.Prepare(tipo, Guid.Parse(BuzonID), null, null, Convert.ToBoolean(Activo));  // listar 

                System.Data.DataSet ds = spB.ToDataSet();

                List<BitacoraBuzon> ListBitacora = new List<BitacoraBuzon>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    BitacoraBuzon B = new BitacoraBuzon()
                    {
                        FechaIngreso = dr["FechaIngreso"] != null && dr["FechaIngreso"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaIngreso"].ToString()) : DateTime.MinValue,
                        FechaLectura = dr["FechaLectura"] != null && dr["FechaLectura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaLectura"].ToString()) : DateTime.MinValue,
                    };

                    B.Buzon = new Buzon();
                    B.Buzon.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    B.Notificacion = new Notificacion();
                    B.Notificacion.NotificacionID = Guid.Parse(dr["NotificacionID"] != null && dr["NotificacionID"] != DBNull.Value ? dr["NotificacionID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.Notificacion.Citatorio = Convert.ToString(dr["Citatorio"] != null && dr["Citatorio"] != DBNull.Value ? dr["Citatorio"] : "no hay citatorio");
                    B.Notificacion.Observacion = Convert.ToString(dr["Observacion"] != null && dr["Observacion"] != DBNull.Value ? dr["Observacion"] : "");

                    B.Solicitud = new Solicitud();
                    B.Solicitud.NumeroExpediente = Convert.ToString(dr["NumeroExpediente"] != null && dr["NumeroExpediente"] != DBNull.Value ? dr["NumeroExpediente"].ToString() : "");

                    B.Audiencia = new Audiencia();
                    B.Audiencia.AudienciaInicio = Convert.ToDateTime(dr["AudienciaInicio"] != null && dr["AudienciaInicio"] != DBNull.Value ? dr["AudienciaInicio"] : DateTime.MinValue);
                    B.Audiencia.FechaAudManual = Convert.ToDateTime(dr["FechaAudManual"] != null && dr["FechaAudManual"] != DBNull.Value ? dr["FechaAudManual"] : DateTime.MinValue);
                    B.Audiencia.Consecutivo = Int16.Parse(dr["Consecutivo"] != null && dr["Consecutivo"] != DBNull.Value ? dr["Consecutivo"].ToString() : "0");
                   
                    B.Digitalizacion = new Digitalizacion();
                    B.Digitalizacion.Nombre = Convert.ToString(dr["NombreDigitalizacion"] != null && dr["NombreDigitalizacion"] != DBNull.Value ? dr["NombreDigitalizacion"].ToString() : "");

                    ListBitacora.Add(B);

                }

                spB.CloseConnection();
                System.Data.SqlClient.SqlConnection.ClearAllPools();
                spB.Dispose();
                #endregion

                return ListBitacora;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                System.Data.SqlClient.SqlConnection.ClearAllPools();
            }
        }

        /// <summary>
        /// Busca los registros en Bitácora por Usuario y activos o no
        /// </summary>
        /// <param name="Usuario">Nombre de usuario del buzón</param>
        /// <param name="Activo">true or false</param>
        /// <returns></returns>
        public List<BitacoraBuzon> GetCatalogByUsuario(string Usuario, string Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;

            try
            {
                #region Consultar el listado 

                CCL.ResourceAccess.Procedures.uspBitacoraBuzon spB = new ResourceAccess.Procedures.uspBitacoraBuzon();
                spB.UseTransaction = false;

                spB.Prepare(tipo, null, Usuario, null, bool.Parse(Activo));  // listar 

                System.Data.DataSet ds = spB.ToDataSet();

                List<BitacoraBuzon> ListBitacora = new List<BitacoraBuzon>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    BitacoraBuzon B = new BitacoraBuzon()
                    {

                        BitacoraBuzonID = Int64.Parse(dr["BitacoraBuzonID"] != null && dr["BitacoraBuzonID"] != DBNull.Value ? dr["BitacoraBuzonID"].ToString() : "0"),
                        FechaIngreso = dr["FechaIngreso"] != null && dr["FechaIngreso"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaIngreso"].ToString()) : DateTime.MinValue,
                        Activo = Convert.ToBoolean(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0"),
                        PaginaVisitada = Convert.ToString(dr["PaginaVisitada"] != null && dr["PaginaVisitada"] != DBNull.Value ? dr["PaginaVisitada"] : ""),

                    };

                    B.Buzon = new Buzon();
                    B.Buzon.BuzonID = Guid.Parse(dr["BuzonID"] != null && dr["BuzonID"] != DBNull.Value ? dr["BuzonID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.Buzon.Usuario = Convert.ToString(dr["Usuario"] != null && dr["Usuario"] != DBNull.Value ? dr["Usuario"] : "");
                    B.Buzon.TipoPersonaID = Int64.Parse(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");

                    B.Notificacion = new Notificacion();
                    B.Notificacion.NotificacionID = Guid.Parse(dr["NotificacionID"] != null && dr["NotificacionID"] != DBNull.Value ? dr["NotificacionID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.Notificacion.Audiencia = new Audiencia();
                    B.Notificacion.Audiencia.AudienciaID= Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    B.Notificacion.Domicilio = new Domicilio();
                    B.Notificacion.Domicilio.DomicilioID = Int64.Parse(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    B.Notificacion.EstatusNotificacion = new EstatusNotificacion();
                    B.Notificacion.EstatusNotificacion.EstatusNotificacionID = int.Parse(dr["EstatusNotificacionID"] != null && dr["EstatusNotificacionID"] != DBNull.Value ? dr["EstatusNotificacionID"].ToString() : "0");
                    
                    ListBitacora.Add(B);

                }

                spB.CloseConnection();
                System.Data.SqlClient.SqlConnection.ClearAllPools();
                spB.Dispose();
                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListBitacora;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                System.Data.SqlClient.SqlConnection.ClearAllPools();
            }
        }

        public bool AddEntity(BitacoraBuzon bitacora)
        {
            bool result = false;
            System.Data.SqlClient.SqlTransaction tran = null;
            ResourceAccess.Procedures.uspBitacoraBuzon spB = new ResourceAccess.Procedures.uspBitacoraBuzon();

            if (bitacora != null)
            {
                
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spB.UseTransaction = true;
                    spB.ActiveTransaction = tran;
                    spB.Prepare(action,
                        bitacora.Buzon != null ? bitacora.Buzon.BuzonID : Guid.Parse("00000000-0000-0000-0000-000000000000"), 
                        null, 
                        bitacora.FechaIngreso, 
                        bitacora.PaginaVisitada,
                        bitacora.Notificacion != null ? bitacora.Notificacion.NotificacionID : Guid.Parse("00000000-0000-0000-0000-000000000000"), 
                        bitacora.Activo);

                    spB.Execute();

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
                    spB.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spB.Dispose();
                }
            }

            return result;
        }

        public bool UpdateEntity(BitacoraBuzon bitacora)
        {
            bool result = false;
            System.Data.SqlClient.SqlTransaction tran = null;
            ResourceAccess.Procedures.uspBitacoraBuzon spB = new ResourceAccess.Procedures.uspBitacoraBuzon();

            if (bitacora != null)
            {
                
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spB.UseTransaction = true;
                    spB.ActiveTransaction = tran;
                    spB.Prepare(action,
                        bitacora.Buzon != null ? bitacora.Buzon.BuzonID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                        bitacora.BitacoraBuzonID,
                        bitacora.FechaIngreso,
                        bitacora.PaginaVisitada,
                        bitacora.Notificacion != null ? bitacora.Notificacion.NotificacionID : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                        bitacora.Activo);

                    spB.Execute();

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
                        spB = null;
                    }                    
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(BitacoraBuzon bitacora)
        {
            bool result = false;
            ResourceAccess.Procedures.uspBitacoraBuzon spB = new ResourceAccess.Procedures.uspBitacoraBuzon();

            if (bitacora != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spB.UseTransaction = false;   // true;
                    //spA.ActiveTransaction = tran;
                    spB.Prepare(action, bitacora.BitacoraBuzonID);
                    spB.Execute();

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
                    if (spB != null)
                    {
                        spB = null;
                    }
                    
                }
            }
            return result;
        }


    }
}
