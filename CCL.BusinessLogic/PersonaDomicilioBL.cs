using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class PersonaDomicilioBL : PersonaDomicilio
    {
        public List<PersonaDomicilio> GetCatalog()
        {


            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspPersonaDomicilio spPD = new ResourceAccess.Procedures.uspPersonaDomicilio();
            try
            {
                #region Consultar el listado de Persona Domicilios activos
                                
                spPD.UseTransaction = false;

                spPD.Prepare(tipo, null, null);  // listar domicilios

                System.Data.DataSet ds = spPD.ToDataSet();

                List<PersonaDomicilio> ListPD = new List<PersonaDomicilio>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    PersonaDomicilio PD = new PersonaDomicilio();

                    PD.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    PD.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    PD.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    PD.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    PD.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    PD.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    PD.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");


                    ListPD.Add(PD);

                }

                #endregion

                return ListPD;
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

        public PersonaDomicilio[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspPersonaDomicilio spPD = new ResourceAccess.Procedures.uspPersonaDomicilio();
            try
            {
                #region Consultar el listado de Personas  Domicilios
                                
                spPD.UseTransaction = false;

                spPD.Prepare(tipo, null, null);  // listar domicilios

                System.Data.DataSet ds = spPD.ToDataSet();

                PersonaDomicilio[] ListPD = new PersonaDomicilio[ds.Tables[0].Rows.Count];


                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {

                    PersonaDomicilio PD = new PersonaDomicilio();

                    PD.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    PD.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");

                    PD.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    PD.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    PD.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    PD.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    PD.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");

                    ListPD[i] = PD;

                    i += 1;

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListPD;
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

        public bool AddEntity(PersonaDomicilio personaDom)
        {
            bool result = false;
            ResourceAccess.Procedures.uspPersonaDomicilio spPD = new ResourceAccess.Procedures.uspPersonaDomicilio();

            if (personaDom != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spPD.UseTransaction = true;
                    spPD.ActiveTransaction = tran;
                    spPD.Prepare(action, personaDom.PersonaID, personaDom.DomicilioID,
                        personaDom.UsuarioCaptura, personaDom.FechaCaptura, personaDom.UsuarioModifico,
                        personaDom.FechaModifico, personaDom.Activo);

                    spPD.Execute();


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
                    if (spPD != null)
                    {
                        spPD.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spPD.Dispose();
                    }

                }
            }

            return result;
        }


        public bool UpdateEntity(PersonaDomicilio personaDom)
        {
            bool result = false;
            ResourceAccess.Procedures.uspPersonaDomicilio spPD = new ResourceAccess.Procedures.uspPersonaDomicilio();
            if (personaDom != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spPD.UseTransaction = true;
                    spPD.ActiveTransaction = tran;
                    spPD.Prepare(action, personaDom.PersonaID, personaDom.DomicilioID,
                        personaDom.UsuarioModifico,
                        personaDom.FechaModifico, personaDom.Activo);

                    spPD.Execute();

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
                    if (spPD != null)
                    {
                        spPD.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spPD.Dispose();
                    }

                }
            }

            return result;
        }

        public bool DeleteLogicEntity(PersonaDomicilio personaDom)
        {
            bool result = false;
            ResourceAccess.Procedures.uspPersonaDomicilio spPD = new ResourceAccess.Procedures.uspPersonaDomicilio();
            if (personaDom != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spPD.UseTransaction = true;
                    spPD.ActiveTransaction = tran;
                    spPD.Prepare(action, personaDom.PersonaID, personaDom.DomicilioID,
                        personaDom.UsuarioModifico,
                        personaDom.FechaModifico, personaDom.Activo);

                    spPD.Execute();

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
                    if (spPD != null)
                    {
                        spPD.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spPD.Dispose();
                    }

                }
            }

            return result;
        }
    }
}
