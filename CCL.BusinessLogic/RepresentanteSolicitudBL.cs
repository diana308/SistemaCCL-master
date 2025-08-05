using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class RepresentanteSolicitudBL : RepresentanteSolicitud
    {
        public List<RepresentanteSolicitud> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspRepresentanteSolicitud spRS = new ResourceAccess.Procedures.uspRepresentanteSolicitud();

            try
            {
                #region Consultar el listado 

                spRS.UseTransaction = false;

                spRS.Prepare(tipo,null);  // listar 

                System.Data.DataSet ds = spRS.ToDataSet();

                List<RepresentanteSolicitud> ListRS = new List<RepresentanteSolicitud>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    RepresentanteSolicitud RS = new RepresentanteSolicitud()
                    {
                        RepresentanteSolicitudID = Int64.Parse(dr["RepresentanteSolicitudID"] != null && dr["RepresentanteSolicitudID"] != DBNull.Value ? dr["RepresentanteSolicitudID"].ToString() : "0"),
                        SolicitudID = dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? Guid.Parse(dr["SolicitudID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000") ,
                        EmpresaID = dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? Guid.Parse(dr["EmpresaID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000"),                        
                        EsSolicitante = Boolean.Parse( dr["EsSolicitante"] != null && dr["EsSolicitante"] != DBNull.Value ? dr["EsSolicitante"].ToString() : "false"),
                        TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"] : 0),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)
                    };

                    RS.Representante = new Representante();
                    RS.Representante.RepresentanteID = Int64.Parse(dr["RepresentanteID"] != null && dr["RepresentanteID"] != DBNull.Value ? dr["RepresentanteID"].ToString() : "0");
                    RS.Representante.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                    RS.Representante.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                    RS.Representante.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");

                    ListRS.Add(RS);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListRS;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spRS != null)
                {
                    spRS.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spRS.Dispose();
                }
            }
        }

        public RepresentanteSolicitud GetRepBySolicitudID(string SolicitudID, string PerEmpID, Int16 Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspRepresentanteSolicitud spRS = new ResourceAccess.Procedures.uspRepresentanteSolicitud();

            try
            {
                #region Consultar el listado 


                spRS.UseTransaction = false;

                spRS.Prepare(tipo, Guid.Parse( SolicitudID), Guid.Parse(PerEmpID), Activo);  // listar Representante por Sol ID

                System.Data.DataSet ds = spRS.ToDataSet();

                RepresentanteSolicitud RS = new RepresentanteSolicitud();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];
                    RS = new RepresentanteSolicitud()
                    {
                        RepresentanteSolicitudID = Int64.Parse(dr["RepresentanteSolicitudID"] != null && dr["RepresentanteSolicitudID"] != DBNull.Value ? dr["RepresentanteSolicitudID"].ToString() : "0"),
                        SolicitudID = dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? Guid.Parse(dr["SolicitudID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                        EmpresaID = dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? Guid.Parse(dr["EmpresaID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                        TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"] : 0),
                        EsSolicitante = Boolean.Parse(dr["EsSolicitante"] != null && dr["EsSolicitante"] != DBNull.Value ? dr["EsSolicitante"].ToString() : "false"),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };

                    RS.Representante = new Representante();
                    RS.Representante.RepresentanteID = Int64.Parse(dr["RepresentanteID"] != null && dr["RepresentanteID"] != DBNull.Value ? dr["RepresentanteID"].ToString() : "0");
                    RS.Representante.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                    RS.Representante.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                    RS.Representante.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                    RS.Representante.NombreCompleto = RS.Representante.Nombre + " " + RS.Representante.PrimerApellido + " " + RS.Representante.SegundoApellido;

                    RS.Representante.Personalidad = new Personalidad();
                    RS.Representante.Personalidad.PersonalidadID = Int16.Parse(dr["PersonalidadID"] != null && dr["PersonalidadID"] != DBNull.Value ? dr["PersonalidadID"].ToString() : "0");
                    RS.Representante.Personalidad.Nombre = dr["Personalidad"] != null && dr["Personalidad"] != DBNull.Value ? dr["Personalidad"].ToString() : "";

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return RS;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spRS != null)
                {
                    spRS.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spRS.Dispose();
                }
            }
        }


        public RepresentanteSolicitud[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspRepresentanteSolicitud spRS = new ResourceAccess.Procedures.uspRepresentanteSolicitud();

            try
            {
                #region Consultar el listado 

                spRS.UseTransaction = false;

                spRS.Prepare(tipo, null);  // listar 

                System.Data.DataSet ds = spRS.ToDataSet();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    RepresentanteSolicitud[] ListRS = new RepresentanteSolicitud[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        RepresentanteSolicitud RS = new RepresentanteSolicitud()
                        {
                            RepresentanteSolicitudID = Int64.Parse(dr["RepresentanteSolicitudID"] != null && dr["RepresentanteSolicitudID"] != DBNull.Value ? dr["RepresentanteSolicitudID"].ToString() : "0"),
                            SolicitudID = dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? Guid.Parse(dr["SolicitudID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                            EmpresaID = dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value ? Guid.Parse(dr["EmpresaID"].ToString()) : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                            TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"] : 0),
                            EsSolicitante = Boolean.Parse(dr["EsSolicitante"] != null && dr["EsSolicitante"] != DBNull.Value ? dr["EsSolicitante"].ToString() : "false"),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue)
                        };

                        RS.Representante = new Representante();
                        RS.Representante.RepresentanteID = Int64.Parse(dr["RepresentanteID"] != null && dr["RepresentanteID"] != DBNull.Value ? dr["RepresentanteID"].ToString() : "0");
                        RS.Representante.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : "");
                        RS.Representante.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : "");
                        RS.Representante.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : "");
                                                
                        ListRS[i] = RS;

                        i += 1;
                    }

                    return ListRS;
                }
                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return null;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spRS != null)
                {
                    spRS.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spRS.Dispose();
                }
            }
        }

        public Int64 AddEntity(RepresentanteSolicitud repsolicitud)
        {
            bool result = false;
            ResourceAccess.Procedures.uspRepresentanteSolicitud spRS = new ResourceAccess.Procedures.uspRepresentanteSolicitud();

            Int64 ResultID = 0; // Int64.Parse("0");

            if (repsolicitud != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    //  tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                   
                    spRS.UseTransaction = false; // true;
                    
                    spRS.Prepare(action, null,
                        repsolicitud.Representante != null ? repsolicitud.Representante.RepresentanteID : 0,
                        repsolicitud.SolicitudID ,
                        repsolicitud.EmpresaID,
                        repsolicitud.TipoPersonaID,
                        repsolicitud.EsSolicitante,
                        repsolicitud.Activo,
                        repsolicitud.UsuarioCaptura,
                        DateTime.Now, repsolicitud.UsuarioModifico, DateTime.Now);

                    spRS.Execute();

                    ResultID = Int64.Parse(spRS.Parameters["ResultID"].Value.ToString());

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
                    if (spRS != null)
                    {
                        spRS.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spRS.Dispose();
                    }
                }
            }
            return ResultID;
        }


        public bool UpdateEntity(RepresentanteSolicitud repsolicitud)
        {
            bool result = false;
            ResourceAccess.Procedures.uspRepresentanteSolicitud spRS = new ResourceAccess.Procedures.uspRepresentanteSolicitud();

            if (repsolicitud != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();


                    spRS.UseTransaction = false; // true;
                                               
                    spRS.Prepare(action, repsolicitud.RepresentanteSolicitudID,
                       repsolicitud.Representante != null ? repsolicitud.Representante.RepresentanteID : 0,
                       repsolicitud.SolicitudID,
                       repsolicitud.EmpresaID,
                       repsolicitud.TipoPersonaID,
                       repsolicitud.EsSolicitante,
                       repsolicitud.Activo,
                       repsolicitud.UsuarioCaptura,
                       DateTime.Now, repsolicitud.UsuarioModifico, DateTime.Now);

                    spRS.Execute();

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
                    if (spRS != null)
                    {
                        spRS.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spRS.Dispose();
                    }
                }
            }
            return result;
        }

        public bool DeleteLogicEntity(RepresentanteSolicitud repsolicitud)
        {
            bool result = false;
            ResourceAccess.Procedures.uspRepresentanteSolicitud spRS = new ResourceAccess.Procedures.uspRepresentanteSolicitud();

            if (repsolicitud != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spRS.UseTransaction = false;   // true;
                    //spA.ActiveTransaction = tran;
                    spRS.Prepare(action, repsolicitud.RepresentanteSolicitudID, repsolicitud.UsuarioModifico, DateTime.Now, 0);
                    spRS.Execute();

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
                    if (spRS != null)
                    {
                        spRS.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spRS.Dispose();
                    }
                }
            }
            return result;
        }

    }
}
