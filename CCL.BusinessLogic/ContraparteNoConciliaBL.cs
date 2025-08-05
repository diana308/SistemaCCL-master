using System;
using System.Collections.Generic;
using CCL.BusinessEntities;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class ContraparteNoConciliaBL : ContraparteNoConcilia
    {
        public List<ContraparteNoConcilia> GetCatalog()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspContraparteNoConcilia spNC = new ResourceAccess.Procedures.uspContraparteNoConcilia();

            try
            {
                #region Consultar el listado de Contraparte NoConcilia

                spNC.UseTransaction = false;

                spNC.Prepare(tipo, null);  // listar 

                System.Data.DataSet ds = spNC.ToDataSet();

                List<ContraparteNoConcilia> ListNC = new List<ContraparteNoConcilia>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ContraparteNoConcilia nc = new ContraparteNoConcilia();

                    nc.ContraparteNoConciliaID = Int64.Parse(dr["ContraparteNoConciliaID"] != null && dr["ContraparteNoConciliaID"] != DBNull.Value ? dr["ContraparteNoConciliaID"].ToString() : "0");
                    nc.NoConciliacionID = Int64.Parse(dr["NoConciliacionID"] != null && dr["NoConciliacionID"] != DBNull.Value ? dr["NoConciliacionID"].ToString() : "0");
                    nc.AceptaNoConcilia = Convert.ToBoolean(dr["AceptaNoConcilia"] != null && dr["AceptaNoConcilia"] != DBNull.Value ? dr["AceptaNoConcilia"].ToString() : "false");
                    nc.ContraparteID = Int64.Parse (dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value && dr["ContraparteID"].ToString() != string.Empty ? dr["ContraparteID"].ToString() : "0");
                    nc.Activo = Int16.Parse(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");
                                        
                    nc.NombreRep = Convert.ToString(dr["NombreRep"] != null && dr["NombreRep"] != DBNull.Value && dr["NombreRep"].ToString() != string.Empty ? dr["NombreRep"].ToString() : "");
                    nc.PrimerApeRep = Convert.ToString(dr["PrimerApeRep"] != null && dr["PrimerApeRep"] != DBNull.Value ? dr["PrimerApeRep"].ToString() : "");
                    nc.SegundoApeRep = Convert.ToString(dr["SegundoApeRep"] != null && dr["SegundoApeRep"] != DBNull.Value ? dr["SegundoApeRep"].ToString() : "");
                    nc.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    nc.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    nc.FechaCaptura = UtileriasBL.GetDateValue(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"].ToString() : DateTime.MinValue.ToString());
                    nc.FechaModifico = UtileriasBL.GetDateValue(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"].ToString() : DateTime.MinValue.ToString());

                    //c.Persona.NombreCompleto = Convert.ToString(dr["NombreCompleto"] != null && dr["NombreCompleto"] != DBNull.Value ? dr["NombreCompleto"].ToString() : "");

                    ListNC.Add(nc);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListNC;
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

        public ContraparteNoConcilia[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspContraparteNoConcilia spNC = new ResourceAccess.Procedures.uspContraparteNoConcilia();

            try
            {
                #region Consultar el listado de Contraparte

                spNC.UseTransaction = false;

                spNC.Prepare(tipo, null);  // listar 

                System.Data.DataSet ds = spNC.ToDataSet();


                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    ContraparteNoConcilia[] ListCont = new ContraparteNoConcilia[ds.Tables[0].Rows.Count];

                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {

                        ContraparteNoConcilia nc = new ContraparteNoConcilia();

                        nc.ContraparteNoConciliaID = Int64.Parse(dr["ContraparteNoConciliaID"] != null && dr["ContraparteNoConciliaID"] != DBNull.Value ? dr["ContraparteNoConciliaID"].ToString() : "0");
                        nc.NoConciliacionID = Int64.Parse(dr["NoConciliacionID"] != null && dr["NoConciliacionID"] != DBNull.Value ? dr["NoConciliacionID"].ToString() : "0");
                        nc.AceptaNoConcilia = Convert.ToBoolean(dr["AceptaNoConcilia"] != null && dr["AceptaNoConcilia"] != DBNull.Value ? dr["AceptaNoConcilia"].ToString() : "false");
                        nc.ContraparteID = Int64.Parse(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value && dr["ContraparteID"].ToString() != string.Empty ? dr["ContraparteID"].ToString() : "0");
                        nc.Activo = Int16.Parse(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");

                        nc.NombreRep = Convert.ToString(dr["NombreRep"] != null && dr["NombreRep"] != DBNull.Value && dr["NombreRep"].ToString() != string.Empty ? dr["NombreRep"].ToString() : "");
                        nc.PrimerApeRep = Convert.ToString(dr["PrimerApeRep"] != null && dr["PrimerApeRep"] != DBNull.Value ? dr["PrimerApeRep"].ToString() : "");
                        nc.SegundoApeRep = Convert.ToString(dr["SegundoApeRep"] != null && dr["SegundoApeRep"] != DBNull.Value ? dr["SegundoApeRep"].ToString() : "");
                        nc.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                        nc.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                        nc.FechaCaptura = UtileriasBL.GetDateValue(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"].ToString() : DateTime.MinValue.ToString());
                        nc.FechaModifico = UtileriasBL.GetDateValue(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"].ToString() : DateTime.MinValue.ToString());


                        ListCont[i] = nc;
                        i += 1;

                    }
                    return ListCont;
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
                if (spNC != null)
                {
                    spNC.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spNC.Dispose();
                }
            }




        }

        public List<ContraparteNoConcilia> GetContraNoConByNConcID(Int64 NoConciliacionID, Int16 Activo)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspContraparteNoConcilia spNC = new ResourceAccess.Procedures.uspContraparteNoConcilia();

            try
            {
                #region Consultar el listado de Contraparte No Concilia

                spNC.UseTransaction = false;

                spNC.Prepare(tipo, NoConciliacionID, null, Activo);  // listar 

                System.Data.DataSet ds = spNC.ToDataSet();

                List<ContraparteNoConcilia> ListNC = new List<ContraparteNoConcilia>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ContraparteNoConcilia nc = new ContraparteNoConcilia();

                    nc.ContraparteNoConciliaID = Int64.Parse(dr["ContraparteNoConciliaID"] != null && dr["ContraparteNoConciliaID"] != DBNull.Value ? dr["ContraparteNoConciliaID"].ToString() : "0");
                    nc.NoConciliacionID = Int64.Parse(dr["NoConciliacionID"] != null && dr["NoConciliacionID"] != DBNull.Value ? dr["NoConciliacionID"].ToString() : "0");
                    nc.Asiste = Convert.ToBoolean(dr["Asiste"] != null && dr["Asiste"] != DBNull.Value ? dr["Asiste"].ToString() : "false");
                    nc.AsisteRepresentante = Convert.ToBoolean(dr["AsisteRepresentante"] != null && dr["AsisteRepresentante"] != DBNull.Value ? dr["AsisteRepresentante"].ToString() : "false");
                    nc.AceptaNoConcilia = Convert.ToBoolean(dr["AceptaNoConcilia"] != null && dr["AceptaNoConcilia"] != DBNull.Value ? dr["AceptaNoConcilia"].ToString() : "false");
                    nc.ContraparteID = Int64.Parse(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value && dr["ContraparteID"].ToString() != string.Empty ? dr["ContraparteID"].ToString() : "0");
                    nc.Activo = Int16.Parse(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");
                    nc.PersonalidadID = Int16.Parse(dr["PersonalidadID"] != null && dr["PersonalidadID"] != DBNull.Value ? dr["PersonalidadID"].ToString() : "0");

                    nc.NombreRep = Convert.ToString(dr["NombreRep"] != null && dr["NombreRep"] != DBNull.Value && dr["NombreRep"].ToString() != string.Empty ? dr["NombreRep"].ToString() : "");
                    nc.PrimerApeRep = Convert.ToString(dr["PrimerApeRep"] != null && dr["PrimerApeRep"] != DBNull.Value ? dr["PrimerApeRep"].ToString() : "");
                    nc.SegundoApeRep = Convert.ToString(dr["SegundoApeRep"] != null && dr["SegundoApeRep"] != DBNull.Value ? dr["SegundoApeRep"].ToString() : "");
                    nc.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    nc.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    nc.FechaCaptura = UtileriasBL.GetDateValue(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"].ToString() : DateTime.MinValue.ToString());
                    nc.FechaModifico = UtileriasBL.GetDateValue(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"].ToString() : DateTime.MinValue.ToString());

                    //c.Persona.NombreCompleto = Convert.ToString(dr["NombreCompleto"] != null && dr["NombreCompleto"] != DBNull.Value ? dr["NombreCompleto"].ToString() : "");

                    ListNC.Add(nc);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListNC;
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

        public ContraparteNoConcilia GetContraNoConByNConcIDCont(string NoConciliacionID, string ContraID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspContraparteNoConcilia spNC = new ResourceAccess.Procedures.uspContraparteNoConcilia();


            try
            {
                #region Consultar el listado de Contraparte No Conciliacion

                spNC.UseTransaction = false;

                spNC.Prepare(tipo, null,  Int64.Parse(NoConciliacionID), Guid.Parse(NoConciliacionID), null, null);  // listar 

                System.Data.DataSet ds = spNC.ToDataSet();
                ContraparteNoConcilia nc = new ContraparteNoConcilia();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    nc = new ContraparteNoConcilia();

                    nc.ContraparteNoConciliaID = Int64.Parse(dr["ContraparteNoConciliaID"] != null && dr["ContraparteNoConciliaID"] != DBNull.Value ? dr["ContraparteNoConciliaID"].ToString() : "0");
                    nc.NoConciliacionID = Int64.Parse(dr["NoConciliacionID"] != null && dr["NoConciliacionID"] != DBNull.Value ? dr["NoConciliacionID"].ToString() : "0");
                    nc.Asiste = Convert.ToBoolean(dr["Asiste"] != null && dr["Asiste"] != DBNull.Value ? dr["Asiste"].ToString() : "false");
                    nc.AsisteRepresentante = Convert.ToBoolean(dr["AsisteRepresentante"] != null && dr["AsisteRepresentante"] != DBNull.Value ? dr["AsisteRepresentante"].ToString() : "false");
                    nc.AceptaNoConcilia = Convert.ToBoolean(dr["AceptaNoConcilia"] != null && dr["AceptaNoConcilia"] != DBNull.Value ? dr["AceptaNoConcilia"].ToString() : "false");
                    nc.ContraparteID = Int64.Parse(dr["ContraparteID"] != null && dr["ContraparteID"] != DBNull.Value && dr["ContraparteID"].ToString() != string.Empty ? dr["ContraparteID"].ToString() : "0");
                    nc.Activo = Int16.Parse(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");
                    nc.PersonalidadID = Int16.Parse(dr["PersonalidadID"] != null && dr["PersonalidadID"] != DBNull.Value ? dr["PersonalidadID"].ToString() : "0");


                    nc.NombreRep = Convert.ToString(dr["NombreRep"] != null && dr["NombreRep"] != DBNull.Value && dr["NombreRep"].ToString() != string.Empty ? dr["NombreRep"].ToString() : "");
                    nc.PrimerApeRep = Convert.ToString(dr["PrimerApeRep"] != null && dr["PrimerApeRep"] != DBNull.Value ? dr["PrimerApeRep"].ToString() : "");
                    nc.SegundoApeRep = Convert.ToString(dr["SegundoApeRep"] != null && dr["SegundoApeRep"] != DBNull.Value ? dr["SegundoApeRep"].ToString() : "");
                    nc.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"].ToString() : "");
                    nc.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"].ToString() : "");
                    nc.FechaCaptura = UtileriasBL.GetDateValue(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"].ToString() : DateTime.MinValue.ToString());
                    nc.FechaModifico = UtileriasBL.GetDateValue(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"].ToString() : DateTime.MinValue.ToString());

                }


                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return nc;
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

        public bool AddEntity(ContraparteNoConcilia contrapartenoconcilia)
        {

            bool Result = false;
            ResourceAccess.Procedures.uspContraparteNoConcilia spNC = new ResourceAccess.Procedures.uspContraparteNoConcilia();

            if (contrapartenoconcilia != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spNC.UseTransaction = false;
                    //spC.ActiveTransaction = tran;
                    spNC.Prepare(action, null, contrapartenoconcilia.NoConciliacionID, contrapartenoconcilia.ContraparteID,
                        contrapartenoconcilia.AceptaNoConcilia, contrapartenoconcilia.Asiste, contrapartenoconcilia.AsisteRepresentante,
                        contrapartenoconcilia.NombreRep, contrapartenoconcilia.PrimerApeRep, contrapartenoconcilia.SegundoApeRep,
                        contrapartenoconcilia.PersonalidadID,
                        contrapartenoconcilia.UsuarioCaptura, contrapartenoconcilia.FechaCaptura, contrapartenoconcilia.UsuarioModifico,
                        contrapartenoconcilia.FechaModifico, contrapartenoconcilia.Activo, contrapartenoconcilia.Notificado);

                    spNC.Execute();

                    Result = true;

                    // tran.Commit();

                }
                catch (Exception ex)
                {
                    Result = false;
                    //if (tran != null)
                    //{
                    //    tran.Rollback();
                    //}

                    //Bitacora de errores XML
                    //System.Common.Log.LogAnException(ex);

                }
                finally
                {
                    //if (tran != null)
                    //{
                    //    tran.Dispose();
                    //    tran = null;
                    //}
                    if (spNC != null)
                    {
                        spNC.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spNC.Dispose();
                    }
                }
            }

            return Result;
        }

        public bool UpdateEntity(ContraparteNoConcilia contrapartenoconcilia)
        {
            bool result = false;
            ResourceAccess.Procedures.uspContraparteNoConcilia spNC = new ResourceAccess.Procedures.uspContraparteNoConcilia();

            if (contrapartenoconcilia != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spNC.UseTransaction = false;
                    //spC.ActiveTransaction = tran;
                    spNC.Prepare(action, contrapartenoconcilia.ContraparteNoConciliaID, contrapartenoconcilia.NoConciliacionID, contrapartenoconcilia.ContraparteID,
                        contrapartenoconcilia.AceptaNoConcilia, contrapartenoconcilia.Asiste, contrapartenoconcilia.AsisteRepresentante,
                        contrapartenoconcilia.NombreRep, contrapartenoconcilia.PrimerApeRep,
                        contrapartenoconcilia.PersonalidadID, contrapartenoconcilia.SegundoApeRep,
                        null, null, contrapartenoconcilia.UsuarioModifico,
                        contrapartenoconcilia.FechaModifico, contrapartenoconcilia.Activo, null);

                    spNC.Execute();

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

        public bool DeleteLogicEntity(ContraparteNoConcilia contrapartenoconcilia)
        {
            bool result = false;
            ResourceAccess.Procedures.uspContraparteNoConcilia spNC = new ResourceAccess.Procedures.uspContraparteNoConcilia();

            if (contrapartenoconcilia != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spNC.UseTransaction = false;
                    //spC.ActiveTransaction = tran;
                    spNC.Prepare(action, contrapartenoconcilia.ContraparteNoConciliaID, contrapartenoconcilia.NoConciliacionID, contrapartenoconcilia.UsuarioModifico, contrapartenoconcilia.FechaModifico, 0);

                    spNC.Execute();

                    tran.Commit();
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
