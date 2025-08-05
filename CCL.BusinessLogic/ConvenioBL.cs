using CCL.BusinessEntities;
using System;
using System.Collections.Generic;

namespace CCL.BusinessLogic
{
    public class ConvenioBL : Convenio
    {
        public List<Convenio> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspConvenio spC = new ResourceAccess.Procedures.uspConvenio();

            try
            {
                #region Consultar el listado 
                                
                spC.UseTransaction = false;

                spC.Prepare(tipo);  // listar Convenio

                System.Data.DataSet ds = spC.ToDataSet();

                List<Convenio> ListC = new List<Convenio>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Convenio C = new Convenio()
                    {
                        ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0"),                        
                        SalarioDiario = Decimal.Parse(dr["SalarioDiario"] != null && dr["SalarioDiario"] != DBNull.Value ? dr["SalarioDiario"].ToString() : "0"),
                        CantidadAPagar = Decimal.Parse(dr["CantidadAPagar"] != null && dr["CantidadAPagar"] != DBNull.Value ? dr["CantidadAPagar"].ToString() : "0"),
                        Antiguedad = Double.Parse(dr["Antiguedad"] != null && dr["Antiguedad"] != DBNull.Value ? dr["Antiguedad"].ToString() : "0"),
                        AntiguedadMeses = Int16.Parse(dr["AntiguedadMeses"] != null && dr["AntiguedadMeses"] != DBNull.Value ? dr["AntiguedadMeses"].ToString() : "0"),
                        FechaConvenio = dr["FechaConvenio"] != null && dr["FechaConvenio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaConvenio"].ToString()) : DateTime.MinValue,
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };

                    C.TipoConvenio = new TipoConvenio();
                    C.TipoConvenio.TipoConvenioID = Int16.Parse(dr["TipoConvenioID"] != null && dr["TipoConvenioID"] != DBNull.Value ? dr["TipoConvenioID"].ToString() : "0");
                    C.TipoConvenio.Nombre = Convert.ToString(dr["TipoConvenio"] != null && dr["TipoConvenio"] != DBNull.Value ? dr["TipoConvenio"] : "");

                    C.ConvenioCheque = new ConvenioCheque();
                    C.ConvenioCheque.BancoCheque = Convert.ToString(dr["BancoCheque"] != null && dr["BancoCheque"] != DBNull.Value ? dr["BancoCheque"] : "");
                    C.ConvenioCheque.ConvenioChequeID = Int64.Parse(dr["ConvenioChequeID"] != null && dr["ConvenioChequeID"] != DBNull.Value ? dr["ConvenioChequeID"].ToString() : "0");
                    C.ConvenioCheque.ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0");
                    C.ConvenioCheque.CuentaCheque = Convert.ToString(dr["CuentaCheque"] != null && dr["CuentaCheque"] != DBNull.Value ? dr["CuentaCheque"] : "");
                    C.ConvenioCheque.NumeroCheque = Convert.ToString(dr["NumeroCheque"] != null && dr["NumeroCheque"] != DBNull.Value ? dr["NumeroCheque"] : "");
                    C.ConvenioCheque.Activo = Convert.ToInt16(dr["ActivoCheque"] != null && dr["ActivoCheque"] != DBNull.Value ? dr["ActivoCheque"] : 0);

                    C.ConvenioDiferido = new ConvenioDiferido();
                    C.ConvenioDiferido.Activo  = Convert.ToInt16(dr["ActivoDiferido"] != null && dr["ActivoDiferido"] != DBNull.Value ? dr["ActivoDiferido"] : 0);
                    C.ConvenioDiferido.CantidadPago  = decimal.Parse(dr["CantidadPago"] != null && dr["CantidadPago"] != DBNull.Value ? dr["CantidadPago"].ToString() : "0");
                    C.ConvenioDiferido.CantidadXIncumplimiento  = decimal.Parse(dr["CantidadXIncumplimiento"] != null && dr["CantidadXIncumplimiento"] != DBNull.Value ? dr["CantidadXIncumplimiento"].ToString() : "0");
                    C.ConvenioDiferido.ConvenioDiferidoID  = Int64.Parse(dr["ConvenioDiferidoID"] != null && dr["ConvenioDiferidoID"] != DBNull.Value ? dr["ConvenioDiferidoID"].ToString() : "0");

                    C.ConvenioDiferido.ConvenioID  = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0");
                    C.ConvenioDiferido.FechaPago = Convert.ToDateTime(dr["FechaPago"] != null && dr["FechaPago"] != DBNull.Value ? dr["FechaPago"] : DateTime.MinValue);

                    C.ConvenioEspecie = new ConvenioEspecie();
                    C.ConvenioEspecie.Activo = Convert.ToInt16(dr["ActivoEspecie"] != null && dr["ActivoEspecie"] != DBNull.Value ? dr["ActivoEspecie"] : 0);
                    C.ConvenioEspecie.Cantidad = decimal.Parse(dr["CantidadEspecie"] != null && dr["CantidadEspecie"] != DBNull.Value ? dr["CantidadEspecie"].ToString() : "0");
                    C.ConvenioEspecie.CantidadXIncumplimiento = decimal.Parse(dr["CantidadXIncumplimientoEspecie"] != null && dr["CantidadXIncumplimientoEspecie"] != DBNull.Value ? dr["CantidadXIncumplimientoEspecie"].ToString() : "0");
                    C.ConvenioEspecie.ConvenioEspecieID = Int64.Parse(dr["ConvenioEspecieID"] != null && dr["ConvenioEspecieID"] != DBNull.Value ? dr["ConvenioEspecieID"].ToString() : "0");

                    C.ConvenioEspecie.ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0");
                    C.ConvenioEspecie.FechaPago = Convert.ToDateTime(dr["FechaPagoEspecie"] != null && dr["FechaPagoEspecie"] != DBNull.Value ? dr["FechaPagoEspecie"] : DateTime.MinValue);

                    C.LstContraparteConvenio = new List<ContraparteConvenio>();           

                    ListC.Add(C);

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

        public Convenio[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspConvenio spC = new ResourceAccess.Procedures.uspConvenio();

            try
            {
                #region Consultar el listado 

                spC.UseTransaction = false;

                spC.Prepare(tipo);  // listar Convenio

                System.Data.DataSet ds = spC.ToDataSet();


                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    Convenio[] ListC = new Convenio[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Convenio C = new Convenio()
                        {
                            ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0"),                            
                            SalarioDiario = Decimal.Parse(dr["SalarioDiario"] != null && dr["SalarioDiario"] != DBNull.Value ? dr["SalarioDiario"].ToString() : "0"),
                            CantidadAPagar = Decimal.Parse(dr["CantidadAPagar"] != null && dr["CantidadAPagar"] != DBNull.Value ? dr["CantidadAPagar"].ToString() : "0"),
                            Antiguedad = Double.Parse(dr["Antiguedad"] != null && dr["Antiguedad"] != DBNull.Value ? dr["Antiguedad"].ToString() : "0"),
                            AntiguedadMeses = Int16.Parse(dr["AntiguedadMeses"] != null && dr["AntiguedadMeses"] != DBNull.Value ? dr["AntiguedadMeses"].ToString() : "0"),
                            FechaConvenio = dr["FechaConvenio"] != null && dr["FechaConvenio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaConvenio"].ToString()) : DateTime.MinValue,
                            AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        };

                        C.TipoConvenio = new TipoConvenio();
                        C.TipoConvenio.TipoConvenioID = Int16.Parse(dr["TipoConvenioID"] != null && dr["TipoConvenioID"] != DBNull.Value ? dr["TipoConvenioID"].ToString() : "0");
                        C.TipoConvenio.Nombre = Convert.ToString(dr["TipoConvenio"] != null && dr["TipoConvenio"] != DBNull.Value ? dr["TipoConvenio"] : "");

                        C.ConvenioCheque = new ConvenioCheque();
                        C.ConvenioCheque.BancoCheque = Convert.ToString(dr["BancoCheque"] != null && dr["BancoCheque"] != DBNull.Value ? dr["BancoCheque"] : "");
                        C.ConvenioCheque.ConvenioChequeID = Int64.Parse(dr["ConvenioChequeID"] != null && dr["ConvenioChequeID"] != DBNull.Value ? dr["ConvenioChequeID"].ToString() : "0");
                        C.ConvenioCheque.ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0");
                        C.ConvenioCheque.CuentaCheque = Convert.ToString(dr["CuentaCheque"] != null && dr["CuentaCheque"] != DBNull.Value ? dr["CuentaCheque"] : "");
                        C.ConvenioCheque.NumeroCheque = Convert.ToString(dr["NumeroCheque"] != null && dr["NumeroCheque"] != DBNull.Value ? dr["NumeroCheque"] : "");
                        C.ConvenioCheque.Activo = Convert.ToInt16(dr["ActivoCheque"] != null && dr["ActivoCheque"] != DBNull.Value ? dr["ActivoCheque"] : 0);

                        C.ConvenioDiferido = new ConvenioDiferido();
                        C.ConvenioDiferido.Activo = Convert.ToInt16(dr["ActivoDiferido"] != null && dr["ActivoDiferido"] != DBNull.Value ? dr["ActivoDiferido"] : 0);
                        C.ConvenioDiferido.CantidadPago = decimal.Parse(dr["CantidadPago"] != null && dr["CantidadPago"] != DBNull.Value ? dr["CantidadPago"].ToString() : "0");
                        C.ConvenioDiferido.CantidadXIncumplimiento = decimal.Parse(dr["CantidadXIncumplimiento"] != null && dr["CantidadXIncumplimiento"] != DBNull.Value ? dr["CantidadXIncumplimiento"].ToString() : "0");
                        C.ConvenioDiferido.ConvenioDiferidoID = Int64.Parse(dr["ConvenioDiferidoID"] != null && dr["ConvenioDiferidoID"] != DBNull.Value ? dr["ConvenioDiferidoID"].ToString() : "0");

                        C.ConvenioDiferido.ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0");
                        C.ConvenioDiferido.FechaPago = Convert.ToDateTime(dr["FechaPago"] != null && dr["FechaPago"] != DBNull.Value ? dr["FechaPago"] : DateTime.MinValue);

                        C.LstContraparteConvenio = new List<ContraparteConvenio>();

                        ListC[i] = C;

                        i += 1;
                    }

                    return ListC;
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


        public Convenio GetConvenioBySolID(string SolicitudID)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspConvenio spC = new ResourceAccess.Procedures.uspConvenio();

            try
            {
                #region Consultar el listado 
                                
                spC.UseTransaction = false;

                spC.Prepare(tipo, Guid.Parse(SolicitudID), 1);  // listar Convenio

                System.Data.DataSet ds = spC.ToDataSet();
                Convenio C = new Convenio();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    C = new Convenio()
                    {
                        ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0"),
                        SalarioDiario = Decimal.Parse(dr["SalarioDiario"] != null && dr["SalarioDiario"] != DBNull.Value ? dr["SalarioDiario"].ToString() : "0"),
                        CantidadAPagar = Decimal.Parse(dr["CantidadAPagar"] != null && dr["CantidadAPagar"] != DBNull.Value ? dr["CantidadAPagar"].ToString() : "0"),
                        Antiguedad = Double.Parse(dr["Antiguedad"] != null && dr["Antiguedad"] != DBNull.Value ? dr["Antiguedad"].ToString() : "0"),
                        AntiguedadMeses = Int16.Parse(dr["AntiguedadMeses"] != null && dr["AntiguedadMeses"] != DBNull.Value ? dr["AntiguedadMeses"].ToString() : "0"),
                        FechaConvenio = dr["FechaConvenio"] != null && dr["FechaConvenio"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaConvenio"].ToString()) : DateTime.MinValue,
                        AudienciaID = Guid.Parse(dr["AudienciaID"] != null && dr["AudienciaID"] != DBNull.Value ? dr["AudienciaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        SolicitudID = Guid.Parse(dr["SolicitudID"] != null && dr["SolicitudID"] != DBNull.Value ? dr["SolicitudID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };

                    C.TipoConvenio = new TipoConvenio();
                    C.TipoConvenio.TipoConvenioID = Int16.Parse(dr["TipoConvenioID"] != null && dr["TipoConvenioID"] != DBNull.Value ? dr["TipoConvenioID"].ToString() : "0");
                    C.TipoConvenio.Nombre = Convert.ToString(dr["TipoConvenio"] != null && dr["TipoConvenio"] != DBNull.Value ? dr["TipoConvenio"] : "");

                    C.ConvenioCheque = new ConvenioCheque();
                    C.ConvenioCheque.BancoCheque = Convert.ToString(dr["BancoCheque"] != null && dr["BancoCheque"] != DBNull.Value ? dr["BancoCheque"] : "");
                    C.ConvenioCheque.ConvenioChequeID = Int64.Parse(dr["ConvenioChequeID"] != null && dr["ConvenioChequeID"] != DBNull.Value ? dr["ConvenioChequeID"].ToString() : "0");
                    C.ConvenioCheque.ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0");
                    C.ConvenioCheque.CuentaCheque = Convert.ToString(dr["CuentaCheque"] != null && dr["CuentaCheque"] != DBNull.Value ? dr["CuentaCheque"] : "");
                    C.ConvenioCheque.NumeroCheque = Convert.ToString(dr["NumeroCheque"] != null && dr["NumeroCheque"] != DBNull.Value ? dr["NumeroCheque"] : "");
                    C.ConvenioCheque.Activo = Convert.ToInt16(dr["ActivoCheque"] != null && dr["ActivoCheque"] != DBNull.Value ? dr["ActivoCheque"] : 0);

                    C.ConvenioDiferido = new ConvenioDiferido();
                    C.ConvenioDiferido.Activo = Convert.ToInt16(dr["ActivoDiferido"] != null && dr["ActivoDiferido"] != DBNull.Value ? dr["ActivoDiferido"] : 0);
                    C.ConvenioDiferido.CantidadPago = decimal.Parse(dr["CantidadPago"] != null && dr["CantidadPago"] != DBNull.Value ? dr["CantidadPago"].ToString() : "0");
                    C.ConvenioDiferido.CantidadXIncumplimiento = decimal.Parse(dr["CantidadXIncumplimiento"] != null && dr["CantidadXIncumplimiento"] != DBNull.Value ? dr["CantidadXIncumplimiento"].ToString() : "0");
                    C.ConvenioDiferido.ConvenioDiferidoID = Int64.Parse(dr["ConvenioDiferidoID"] != null && dr["ConvenioDiferidoID"] != DBNull.Value ? dr["ConvenioDiferidoID"].ToString() : "0");

                    C.ConvenioDiferido.ConvenioID = Int64.Parse(dr["ConvenioID"] != null && dr["ConvenioID"] != DBNull.Value ? dr["ConvenioID"].ToString() : "0");
                    C.ConvenioDiferido.FechaPago = Convert.ToDateTime(dr["FechaPago"] != null && dr["FechaPago"] != DBNull.Value ? dr["FechaPago"] : DateTime.MinValue);

                    C.TipoIdentificacion = new TipoIdentificacion();
                    C.TipoIdentificacion.TipoIdentificacionID = Int32.Parse(dr["TipoIdentificacionID"] != null && dr["TipoIdentificacionID"] != DBNull.Value ? dr["TipoIdentificacionID"].ToString() : "0");
                    C.NumeroIdentificacion = Convert.ToString(dr["NumeroIdentificacion"] != null && dr["NumeroIdentificacion"] != DBNull.Value ? dr["NumeroIdentificacion"] : "");

                    C.LstContraparteConvenio = new List<ContraparteConvenio>();



                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return C;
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

        public Int64 AddEntity(Convenio convenio)
        {
            Int64 ResultID = 0; // Int64.Parse("0");
            ResourceAccess.Procedures.uspConvenio spC = new ResourceAccess.Procedures.uspConvenio();

            if (convenio != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    //  tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                    
                    spC.UseTransaction = false; // true;
                    //spA.ActiveTransaction = tran;
                    spC.Prepare(action, null,
                        convenio.TipoConvenio != null ? convenio.TipoConvenio.TipoConvenioID  : 0,
                        convenio.SalarioDiario,
                        convenio.CantidadAPagar,
                        convenio.Antiguedad,
                        convenio.AntiguedadMeses, 
                        convenio.FechaConvenio,
                        convenio.AudienciaID,
                        convenio.SolicitudID,
                        convenio.TipoIdentificacion != null ? convenio.TipoIdentificacion.TipoIdentificacionID : 0,
                        convenio.NumeroIdentificacion,
                        convenio.UsuarioCaptura,                        
                        DateTime.Now, 
                        convenio.UsuarioModifico, DateTime.Now, convenio.Activo);

                    spC.Execute();

                    ResultID = Int64.Parse(spC.Parameters["ResultID"].Value.ToString());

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
                    if (spC != null)
                    {
                        spC.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spC.Dispose();
                    }
                }
            }
            return ResultID;
        }

        public bool UpdateEntity(Convenio convenio)
        {
            bool result = false;
            ResourceAccess.Procedures.uspConvenio spC = new ResourceAccess.Procedures.uspConvenio();

            if (convenio != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();


                    spC.UseTransaction = false; // true;
                    //spA.ActiveTransaction = tran;
                    spC.Prepare(action, convenio.ConvenioID,
                        convenio.TipoConvenio != null ? convenio.TipoConvenio.TipoConvenioID : 0,
                        convenio.SalarioDiario,
                        convenio.CantidadAPagar,
                        convenio.Antiguedad,
                        convenio.AntiguedadMeses ,
                        convenio.FechaConvenio,
                        convenio.AudienciaID,
                        convenio.SolicitudID,
                        convenio.TipoIdentificacion != null ? convenio.TipoIdentificacion.TipoIdentificacionID : 0,
                        convenio.NumeroIdentificacion,
                        null,
                        null,
                        convenio.UsuarioModifico, DateTime.Now, convenio.Activo);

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

        public bool DeleteLogicEntity(Convenio convenio)
        {
            bool result = false;
            ResourceAccess.Procedures.uspConvenio spC = new ResourceAccess.Procedures.uspConvenio();

            if (convenio != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spC.UseTransaction = false;   // true;
                    //spA.ActiveTransaction = tran;
                    spC.Prepare(action, convenio.ConvenioID, convenio.UsuarioModifico, DateTime.Now,0);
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

    }
}
