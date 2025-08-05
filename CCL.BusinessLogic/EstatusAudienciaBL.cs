using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class EstatusAudienciaBL : EstatusAudiencia
    {
        public List<EstatusAudiencia> GetCatalog()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspEstatusAudiencia spEA = new ResourceAccess.Procedures.uspEstatusAudiencia();
            try
            {
                #region Consultar el listado de estatus


                
                spEA.UseTransaction = false;

                spEA.Prepare(tipo, null);  // listar estatus

                System.Data.DataSet ds = spEA.ToDataSet();

                List<EstatusAudiencia> ListEstatusAudiencia = new List<EstatusAudiencia>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListEstatusAudiencia.Add(
                        new EstatusAudiencia()
                        {
                            EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"]),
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

                return ListEstatusAudiencia;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spEA != null)
                {
                    spEA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spEA.Dispose();
                }

            }




        }

        public EstatusAudiencia[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspEstatusAudiencia spEA = new ResourceAccess.Procedures.uspEstatusAudiencia();
            try
            {
                #region Consultar el listado de Estatus


                
                spEA.UseTransaction = false;

                spEA.Prepare(tipo, null);  // listar Estatus

                System.Data.DataSet ds = spEA.ToDataSet();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    EstatusAudiencia[] ListEstatusAud = new EstatusAudiencia[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        EstatusAudiencia EA = new EstatusAudiencia()
                        {
                            EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"]),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            Listar = bool.Parse(dr["Listar"] != null && dr["Listar"] != DBNull.Value ? dr["Listar"].ToString() : "false"),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        };

                        ListEstatusAud[i] = EA;
                        i += 1;
                    }

                    return ListEstatusAud;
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
                if (spEA != null)
                {
                    spEA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spEA.Dispose();
                }

            }
        }

        public EstatusAudiencia[] GetCatValuePorListar(bool Listar)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspEstatusAudiencia spEA = new ResourceAccess.Procedures.uspEstatusAudiencia();
            try
            {
                #region Consultar el listado de Estatus


                
                spEA.UseTransaction = false;

                spEA.Prepare(tipo, null,Listar);  // listar Estatus

                System.Data.DataSet ds = spEA.ToDataSet();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    EstatusAudiencia[] ListEstatusAud = new EstatusAudiencia[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        EstatusAudiencia EA = new EstatusAudiencia()
                        {
                            EstatusAudienciaID = Convert.ToInt16(dr["EstatusAudienciaID"]),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            Listar = bool.Parse(dr["Listar"] != null && dr["Listar"] != DBNull.Value ? dr["Listar"].ToString() : "false"),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        };

                        ListEstatusAud[i] = EA;
                        i += 1;
                    }

                    return ListEstatusAud;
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
                if (spEA != null)
                {
                    spEA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spEA.Dispose();
                }

            }
        }

    }
}
