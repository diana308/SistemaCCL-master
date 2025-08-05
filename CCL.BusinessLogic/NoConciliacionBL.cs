using CCL.BusinessEntities;
using System;
using System.Collections.Generic;

namespace CCL.BusinessLogic
{
    public class NoConciliacionBL : NoConciliacion
    {
        public NoConciliacion GetNoConciliacionPorAudID(string AudienciaID)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspNoConciliacion spNC = new ResourceAccess.Procedures.uspNoConciliacion();

            try
            {
                #region Consultar el listado 

                spNC.UseTransaction = false;

                spNC.Prepare(tipo, Guid.Parse(AudienciaID));  // listar Asesorias por Tipo ID

                System.Data.DataSet ds = spNC.ToDataSet();
                spNC.CloseConnection();
                NoConciliacion ncon = new NoConciliacion();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    ncon = new NoConciliacion()
                    {
                        NoConciliacionID = Int64.Parse(dr["NoConciliacionID"] != null && dr["NoConciliacionID"] != DBNull.Value ? dr["NoConciliacionID"].ToString() : "0"),
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        FechaConflicto = dr["FechaConflicto"] != null && dr["FechaConflicto"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaConflicto"].ToString()) : DateTime.MinValue,
                        FechaHora = dr["FechaHora"] != null && dr["FechaHora"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaHora"].ToString()) : DateTime.MinValue,
                        NumeroCitados = Int16.Parse(dr["NumeroCitados"] != null && dr["NumeroCitados"] != DBNull.Value ? dr["NumeroCitados"].ToString() : "0"),
                        
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };

                    ncon.Asistencia = new Asistencia();
                    ncon.Asistencia.AsistenciaID = Convert.ToInt16(dr["AsistenciaID"] != null && dr["AsistenciaID"] != DBNull.Value ? dr["AsistenciaID"] : 0);
                    //ncon.Asistencia.Nombre = Convert.ToString(dr["Asistencia"] != null && dr["Asistencia"] != DBNull.Value ? dr["Asistencia"] : 0);

                    ncon.MotivoNoConciliacion  = new MotivoNoConciliacion();
                    ncon.MotivoNoConciliacion.MotivoNoConciliacionID = Convert.ToInt16(dr["MotivoNoConciliacionID"] != null && dr["MotivoNoConciliacionID"] != DBNull.Value ? dr["MotivoNoConciliacionID"] : 0);
                    ncon.MotivoNoConciliacion.Nombre = Convert.ToString(dr["MotivoNoConciliacion"] != null && dr["MotivoNoConciliacion"] != DBNull.Value ? dr["MotivoNoConciliacion"] : 0);

                    ncon.ObjetoConciliacion  = new ObjetoConciliacion();
                    ncon.ObjetoConciliacion.ObjetoConciliacionID = Convert.ToInt16(dr["ObjetoConciliacionID"] != null && dr["ObjetoConciliacionID"] != DBNull.Value ? dr["ObjetoConciliacionID"] : 0);
                    //ncon.ObjetoConciliacion.Nombre = Convert.ToString(dr["ObjetoConciliacion"] != null && dr["ObjetoConciliacion"] != DBNull.Value ? dr["ObjetoConciliacion"] : 0);

                    ncon.Prescripcion  = new Prescripcion();
                    ncon.Prescripcion.PrescripcionID = Convert.ToInt16(dr["PrescripcionID"] != null && dr["PrescripcionID"] != DBNull.Value ? dr["PrescripcionID"] : 0);
                    //ncon.Prescripcion.Nombre = Convert.ToString(dr["Prescripcion"] != null && dr["Prescripcion"] != DBNull.Value ? dr["Prescripcion"] : 0);

                    ncon.TipoMotivacion  = new TipoMotivacion();
                    ncon.TipoMotivacion.TipoMotivacionID = Convert.ToInt16(dr["TipoMotivacionID"] != null && dr["TipoMotivacionID"] != DBNull.Value ? dr["TipoMotivacionID"] : 0);
                    //ncon.TipoMotivacion.Nombre = Convert.ToString(dr["TipoMotivacion"] != null && dr["TipoMotivacion"] != DBNull.Value ? dr["TipoMotivacion"] : 0);

                    ncon.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : 0);
                    ncon.UsuarioModifico  = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : 0);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ncon;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spNC != null)
                {
                    spNC.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNC.Dispose();
                }

            }
        }


        public Int64 AddEntity(NoConciliacion noconciliacion)
        {
            Int64 ResultID = 0; // Int64.Parse("0");
            ResourceAccess.Procedures.uspNoConciliacion spNC = new ResourceAccess.Procedures.uspNoConciliacion();

            if (noconciliacion != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    //  tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spNC.UseTransaction = false; // true;
                    //spA.ActiveTransaction = tran;
                    spNC.Prepare(action, noconciliacion.AudienciaID,
                        null,
                        noconciliacion.NumeroCitados,
                        noconciliacion.FechaHora,
                        noconciliacion.FechaConflicto,
                        noconciliacion.MotivoNoConciliacion != null ? noconciliacion.MotivoNoConciliacion.MotivoNoConciliacionID :0,
                        noconciliacion.Asistencia != null ? noconciliacion.Asistencia.AsistenciaID  :0,
                        noconciliacion.ObjetoConciliacion != null ? noconciliacion.ObjetoConciliacion.ObjetoConciliacionID : 0,
                        noconciliacion.Prescripcion != null ? noconciliacion.Prescripcion.PrescripcionID : 0,
                        noconciliacion.TipoMotivacion != null ? noconciliacion.TipoMotivacion.TipoMotivacionID : 0,
                        noconciliacion.UsuarioCaptura,
                        noconciliacion.FechaCaptura,
                        noconciliacion.UsuarioModifico, noconciliacion.FechaModifico, noconciliacion.Activo);

                    spNC.Execute();

                    ResultID = Int64.Parse(spNC.Parameters["ResultID"].Value.ToString());

                    //tran.Commit();

                }
                catch (Exception ex)
                {

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);
                    return 0;
                }
                finally
                {
                    if (spNC != null)
                    {
                        spNC.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spNC.Dispose();
                    }
                }
            }
            return ResultID;
        }



        public bool UpdateEntity(NoConciliacion noconciliacion)
        {
            bool result = false;
            ResourceAccess.Procedures.uspNoConciliacion spNC = new ResourceAccess.Procedures.uspNoConciliacion();

            if (noconciliacion != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                   
                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spNC.UseTransaction = true;
                    spNC.ActiveTransaction = tran;
                    spNC.Prepare(action,noconciliacion.AudienciaID, noconciliacion.NoConciliacionID, 
                        noconciliacion.NumeroCitados,
                        noconciliacion.FechaHora, noconciliacion.FechaConflicto, 
                        (noconciliacion.MotivoNoConciliacion != null ? noconciliacion.MotivoNoConciliacion.MotivoNoConciliacionID : 0), 
                        (noconciliacion.Asistencia != null ? noconciliacion.Asistencia.AsistenciaID : 0),
                        (noconciliacion.ObjetoConciliacion != null ? noconciliacion.ObjetoConciliacion.ObjetoConciliacionID : 0),
                        (noconciliacion.Prescripcion != null ? noconciliacion.Prescripcion.PrescripcionID :0),
                        (noconciliacion.TipoMotivacion != null ? noconciliacion.TipoMotivacion.TipoMotivacionID : 0),
                        null, null,
                        noconciliacion.UsuarioModifico, noconciliacion.FechaModifico, noconciliacion.Activo);

                    spNC.Execute();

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
                    if (spNC != null)
                    {
                        spNC.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spNC.Dispose();
                    }

                }
            }

            return result;
        }

    }
}
