using CCL.BusinessEntities;
using System;
using System.Collections.Generic;

namespace CCL.BusinessLogic
{
    public class ContraparteConvenioBL : ContraparteConvenio
    {
        public List<ContraparteConvenio> GetCatalog()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspContraparteConvenio spC = new ResourceAccess.Procedures.uspContraparteConvenio();

            try
            {
                #region Consultar el listado de Contraparte Convenio
                                
                spC.UseTransaction = false;

                spC.Prepare(tipo, null, null);  // listar 

                System.Data.DataSet ds = spC.ToDataSet();

                List<ContraparteConvenio> ListC = new List<ContraparteConvenio>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ContraparteConvenio c = new ContraparteConvenio();
                    
                    c.ContraparteConvenioID = Int64.Parse(dr["ContraparteConvenioID"] != null && dr["ContraparteConvenioID"] != DBNull.Value ? dr["ContraparteConvenioID"].ToString() : "0");
                    c.ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0");
                    c.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                    c.ContraparteValidadoID = Guid.Parse(dr["ContraparteValidadoID"] != null && dr["ContraparteValidadoID"] != DBNull.Value && dr["ContraparteValidadoID"].ToString() != string.Empty ? dr["ContraparteValidadoID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    c.Activo = Int16.Parse(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");

                    c.Persona = new Persona();
                    c.Persona.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value && dr["PersonaID"].ToString() != string.Empty ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    c.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                    c.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    c.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    c.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    //c.Persona.NombreCompleto = Convert.ToString(dr["NombreCompleto"] != null && dr["NombreCompleto"] != DBNull.Value ? dr["NombreCompleto"].ToString() : "");

                    c.Empresa = new Empresa();
                    c.Empresa.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value && dr["EmpresaID"].ToString() != string.Empty ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    c.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                    c.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");
                    c.Empresa.NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"].ToString() : "");
                    
                   
                  
                    ListC.Add(c);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListC;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spC != null)
                {
                    spC.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spC.Dispose();
                }
            }




        }

        public ContraparteConvenio[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspContraparteConvenio spC = new ResourceAccess.Procedures.uspContraparteConvenio();
            
            try
            {
                #region Consultar el listado de Contraparte

                spC.UseTransaction = false;

                spC.Prepare(tipo, null, null);  // listar 

                System.Data.DataSet ds = spC.ToDataSet();

                if (ds != null && ds.Tables != null && ds.Tables.Count >0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    ContraparteConvenio[] ListCont = new ContraparteConvenio[ds.Tables[0].Rows.Count];

                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {

                        ContraparteConvenio c = new ContraparteConvenio();

                        c.ContraparteConvenioID = Int64.Parse(dr["ContraparteConvenioID"] != null && dr["ContraparteConvenioID"] != DBNull.Value ? dr["ContraparteConvenioID"].ToString() : "0");
                        c.ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0");
                        c.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                        c.ContraparteValidadoID = Guid.Parse(dr["ContraparteValidadoID"] != null && dr["ContraparteValidadoID"] != DBNull.Value && dr["ContraparteValidadoID"].ToString() != string.Empty ? dr["ContraparteValidadoID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        c.Activo = Int16.Parse(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");

                        c.Persona = new Persona();
                        c.Persona.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value && dr["PersonaID"].ToString() != string.Empty ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        c.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                        c.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                        c.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                        c.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                        //c.Persona.NombreCompleto = Convert.ToString(dr["NombreCompleto"] != null && dr["NombreCompleto"] != DBNull.Value ? dr["NombreCompleto"].ToString() : "");

                        c.Empresa = new Empresa();
                        c.Empresa.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value && dr["EmpresaID"].ToString() != string.Empty ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                        c.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                        c.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");
                        c.Empresa.NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"].ToString() : "");


                        ListCont[i] = c;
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
                if (spC != null)
                {
                    spC.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spC.Dispose();
                }
            }




        }

        
        public List<ContraparteConvenio> GetContraConvByConvID(string ConvenioID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspContraparteConvenio spC = new ResourceAccess.Procedures.uspContraparteConvenio();

            try
            {
                #region Consultar el listado de Contraparte Convenio

                spC.UseTransaction = false;

                spC.Prepare(tipo, Int64.Parse( ConvenioID), null);  // listar 

                System.Data.DataSet ds = spC.ToDataSet();

                List<ContraparteConvenio> ListC = new List<ContraparteConvenio>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    ContraparteConvenio c = new ContraparteConvenio();

                    c.ContraparteConvenioID = Int64.Parse(dr["ContraparteConvenioID"] != null && dr["ContraparteConvenioID"] != DBNull.Value ? dr["ContraparteConvenioID"].ToString() : "0");
                    c.ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0");
                    c.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                    c.ContraparteValidadoID = Guid.Parse(dr["ContraparteValidadoID"] != null && dr["ContraparteValidadoID"] != DBNull.Value && dr["ContraparteValidadoID"].ToString() != string.Empty ? dr["ContraparteValidadoID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    c.Activo = Int16.Parse(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");

                    c.Persona = new Persona();
                    c.Persona.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value && dr["PersonaID"].ToString() != string.Empty ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    c.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                    c.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    c.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    c.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    //c.Persona.NombreCompleto = Convert.ToString(dr["NombreCompleto"] != null && dr["NombreCompleto"] != DBNull.Value ? dr["NombreCompleto"].ToString() : "");

                    c.Empresa = new Empresa();
                    c.Empresa.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value && dr["EmpresaID"].ToString() != string.Empty ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    c.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                    c.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");
                    c.Empresa.NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"].ToString() : "");



                    ListC.Add(c);
                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListC;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spC != null)
                {
                    spC.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spC.Dispose();
                }
            }




        }

        

        public ContraparteConvenio GetContraConvByConvIDConVal(string ConvenioID, string ContraValidadoID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspContraparteConvenio spC = new ResourceAccess.Procedures.uspContraparteConvenio();

            try
            {
                #region Consultar el listado de Contraparte Convenio

                spC.UseTransaction = false;

                spC.Prepare(tipo,null, Int64.Parse(ConvenioID), Guid.Parse( ContraValidadoID) , null, null);  // listar 

                System.Data.DataSet ds = spC.ToDataSet();
                ContraparteConvenio c = new ContraparteConvenio();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    c = new ContraparteConvenio();

                    c.ContraparteConvenioID = Int64.Parse(dr["ContraparteConvenioID"] != null && dr["ContraparteConvenioID"] != DBNull.Value ? dr["ContraparteConvenioID"].ToString() : "0");
                    c.ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0");
                    c.TipoPersonaID = Convert.ToInt16(dr["TipoPersonaID"] != null && dr["TipoPersonaID"] != DBNull.Value ? dr["TipoPersonaID"].ToString() : "0");
                    c.ContraparteValidadoID = Guid.Parse(dr["ContraparteValidadoID"] != null && dr["ContraparteValidadoID"] != DBNull.Value && dr["ContraparteValidadoID"].ToString() != string.Empty ? dr["ContraparteValidadoID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    c.Activo = Int16.Parse(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");

                    c.Persona = new Persona();
                    c.Persona.PersonaID = Guid.Parse(dr["PersonaID"] != null && dr["PersonaID"] != DBNull.Value && dr["PersonaID"].ToString() != string.Empty ? dr["PersonaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    c.Persona.CURP = Convert.ToString(dr["CURP"] != null && dr["CURP"] != DBNull.Value ? dr["CURP"].ToString() : "");
                    c.Persona.Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "");
                    c.Persona.PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "");
                    c.Persona.SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "");
                    //c.Persona.NombreCompleto = Convert.ToString(dr["NombreCompleto"] != null && dr["NombreCompleto"] != DBNull.Value ? dr["NombreCompleto"].ToString() : "");

                    c.Empresa = new Empresa();
                    c.Empresa.EmpresaID = Guid.Parse(dr["EmpresaID"] != null && dr["EmpresaID"] != DBNull.Value && dr["EmpresaID"].ToString() != string.Empty ? dr["EmpresaID"].ToString() : "00000000-0000-0000-0000-000000000000");
                    c.Empresa.RFC = Convert.ToString(dr["RFC"] != null && dr["RFC"] != DBNull.Value ? dr["RFC"].ToString() : "");
                    c.Empresa.RazonSocial = Convert.ToString(dr["RazonSocial"] != null && dr["RazonSocial"] != DBNull.Value ? dr["RazonSocial"].ToString() : "");
                    c.Empresa.NombreComercial = Convert.ToString(dr["NombreComercial"] != null && dr["NombreComercial"] != DBNull.Value ? dr["NombreComercial"].ToString() : "");


                }

                                
                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return c;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spC != null)
                {
                    spC.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spC.Dispose();
                }
            }




        }

        public bool AddEntity(ContraparteConvenio contraparteconvenio)
        {

            bool Result = false;
            ResourceAccess.Procedures.uspContraparteConvenio spC = new ResourceAccess.Procedures.uspContraparteConvenio();

            if (contraparteconvenio != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spC.UseTransaction = false;
                    //spC.ActiveTransaction = tran;
                    spC.Prepare(action, null, contraparteconvenio.ConvenioID, contraparteconvenio.ContraparteValidadoID,
                        contraparteconvenio.TipoPersonaID, contraparteconvenio.Activo);

                    spC.Execute();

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
                    if (spC != null)
                    {
                        spC.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spC.Dispose();
                    }
                }
            }

            return Result;
        }

        public bool UpdateEntity(ContraparteConvenio contraparteconvenio)
        {
            bool result = false;
            ResourceAccess.Procedures.uspContraparteConvenio spC = new ResourceAccess.Procedures.uspContraparteConvenio();

            if (contraparteconvenio != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spC.UseTransaction = false;
                    //spC.ActiveTransaction = tran;
                    spC.Prepare(action, contraparteconvenio.ContraparteConvenioID, contraparteconvenio.ConvenioID, contraparteconvenio.ContraparteValidadoID,
                       contraparteconvenio.TipoPersonaID, contraparteconvenio.Activo);


                    spC.Execute();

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
                    if (spC != null)
                    {
                        spC.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spC.Dispose();
                    }
                }
            }

            return result;
        }

        public bool DeleteLogicEntity(ContraparteConvenio contraparteconvenio)
        {
            bool result = false;
            ResourceAccess.Procedures.uspContraparteConvenio spC = new ResourceAccess.Procedures.uspContraparteConvenio();

            if (contraparteconvenio != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spC.UseTransaction = false;
                    //spC.ActiveTransaction = tran;
                    spC.Prepare(action, contraparteconvenio.ContraparteConvenioID, 0);

                    spC.Execute();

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
                    if (spC != null)
                    {
                        spC.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spC.Dispose();
                    }
                }
            }

            return result;
        }


    }
}
