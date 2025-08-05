using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class EstadoCivilBL
    {

        public List<EstadoCivil> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspEstadoCivil spE = new ResourceAccess.Procedures.uspEstadoCivil();
            try
            {
                #region Consultar el listado de estados civiles


                
                spE.UseTransaction = false;

                spE.Prepare(tipo, null);  // listar estado civil

                System.Data.DataSet ds = spE.ToDataSet();

                List<EstadoCivil> ListEstadoCivil = new List<EstadoCivil>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ListEstadoCivil.Add(
                        new EstadoCivil()
                        {
                            EstadoCivilID = Convert.ToInt16(dr["EstadoCivilID"]),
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

                return ListEstadoCivil;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spE != null)
                {
                    spE.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spE.Dispose();
                }

            }
        }

        public EstadoCivil[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspEstadoCivil spE = new ResourceAccess.Procedures.uspEstadoCivil();
            try
            {
                #region Consultar el listado de Estado Civil

                
                spE.UseTransaction = false;

                spE.Prepare(tipo, null);  // listar Estado Civil

                System.Data.DataSet ds = spE.ToDataSet();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    EstadoCivil[] ListEstadoCivil = new EstadoCivil[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        EstadoCivil E = new EstadoCivil()
                        {
                            EstadoCivilID = Convert.ToInt16(dr["EstadoCivilID"]),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        };

                        ListEstadoCivil[i] = E;
                        i += 1;
                    }

                    return ListEstadoCivil;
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
                if (spE != null)
                {
                    spE.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spE.Dispose();
                }

            }
        }

    }
}
