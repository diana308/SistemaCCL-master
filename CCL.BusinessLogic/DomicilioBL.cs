using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class DomicilioBL : Domicilio
    {
        public List<Domicilio> GetCatalog()
        {
            CCL.ResourceAccess.Procedures.uspDomicilio spDom = new ResourceAccess.Procedures.uspDomicilio();

            int tipo = (Int16)DBAction.SELECT;

            try
            {
                #region Consultar el listado de Domicilios activos


                
                spDom.UseTransaction = false;

                spDom.Prepare(tipo, null);  // listar domicilios

                System.Data.DataSet ds = spDom.ToDataSet();

                List<Domicilio> ListDoms = new List<Domicilio>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Domicilio d = new Domicilio();

                    d.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    d.Entidad = new Entidad();
                    d.Entidad.EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : "0");
                    d.Entidad.Nombre = Convert.ToString(dr["Entidad"] != null && dr["Entidad"] != DBNull.Value ? dr["Entidad"].ToString() : "");
                    d.Municipio = new Municipio();
                    d.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "0");
                    d.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"].ToString() : "");
                    d.Localidad = new Localidad();
                    d.Localidad.LocalidadID = Convert.ToInt64(dr["LocalidadID"] != null && dr["LocalidadID"] != DBNull.Value ? dr["LocalidadID"].ToString() : "0");
                    d.Localidad.NombreLocalidad = Convert.ToString(dr["NombreLocalidad"] != null && dr["NombreLocalidad"] != DBNull.Value ? dr["NombreLocalidad"].ToString() : "0");
                    d.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "");
                    d.TipoVialidad = new TipoVialidad();
                    d.TipoVialidad.TipoVialidadID = Convert.ToInt16(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "0");
                    d.TipoVialidad.Nombre = Convert.ToString(dr["TipoVialidad"] != null && dr["TipoVialidad"] != DBNull.Value ? dr["TipoVialidad"].ToString() : "");
                    d.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");
                    d.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    d.EsNuevaColonia = Boolean.Parse(dr["EsNuevaColonia"] != null && dr["EsNuevaColonia"] != DBNull.Value ? dr["EsNuevaColonia"].ToString() : "false");
                    d.NumeroExterior = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "");
                    d.NumeroInterior = Convert.ToString(dr["NumeroIdentificacion"]);
                    d.ReferenciaCalles = Convert.ToString(dr["TelefonoCel"] != null && dr["TelefonoCel"] != DBNull.Value ? dr["TelefonoCel"] : "");
                    d.Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : "");
                    d.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    d.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");
                    //d.Coordenadas = Convert.ToString(dr["Coordenadas"] != null && dr["Coordenadas"] != DBNull.Value ? dr["Coordenadas"] : "");
                    d.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    d.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    d.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    d.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    d.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");


                    ListDoms.Add(d);

                }

                #endregion

                return ListDoms;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spDom != null)
                {
                    spDom.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spDom.Dispose();
                }

            }




        }

        public Domicilio[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspDomicilio spDom = new ResourceAccess.Procedures.uspDomicilio();
            try
            {
                #region Consultar el listado de nombres de Domicilios
                                
                spDom.UseTransaction = false;

                spDom.Prepare(tipo, null);  // listar usuarios

                System.Data.DataSet ds = spDom.ToDataSet();

                Domicilio[] ListDom = new Domicilio[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Domicilio d = new Domicilio();

                    d.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    d.Entidad = new Entidad();
                    d.Entidad.EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : "0");
                    d.Entidad.Nombre = Convert.ToString(dr["Entidad"] != null && dr["Entidad"] != DBNull.Value ? dr["Entidad"].ToString() : "");
                    d.Municipio = new Municipio();
                    d.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "0");
                    d.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"].ToString() : "");
                    d.Localidad = new Localidad();
                    d.Localidad.LocalidadID = Convert.ToInt64(dr["LocalidadID"] != null && dr["LocalidadID"] != DBNull.Value ? dr["LocalidadID"].ToString() : "0");
                    d.Localidad.NombreLocalidad = Convert.ToString(dr["NombreLocalidad"] != null && dr["NombreLocalidad"] != DBNull.Value ? dr["NombreLocalidad"].ToString() : "0");
                    d.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "");
                    d.TipoVialidad = new TipoVialidad();
                    d.TipoVialidad.TipoVialidadID = Convert.ToInt16(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "0");
                    d.TipoVialidad.Nombre = Convert.ToString(dr["TipoVialidad"] != null && dr["TipoVialidad"] != DBNull.Value ? dr["TipoVialidad"].ToString() : "");
                    d.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");
                    d.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    d.EsNuevaColonia = Boolean.Parse(dr["EsNuevaColonia"] != null && dr["EsNuevaColonia"] != DBNull.Value ? dr["EsNuevaColonia"].ToString() : "false");
                    d.NumeroExterior = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "");
                    d.NumeroInterior = Convert.ToString(dr["NumeroIdentificacion"]);
                    d.ReferenciaCalles = Convert.ToString(dr["TelefonoCel"] != null && dr["TelefonoCel"] != DBNull.Value ? dr["TelefonoCel"] : "");
                    d.Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : "");
                    d.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    d.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");
                    //d.Coordenadas = Convert.ToString(dr["Coordenadas"] != null && dr["Coordenadas"] != DBNull.Value ? dr["Coordenadas"] : "");
                    d.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    d.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    d.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    d.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    d.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");


                    ListDom[i] = d;

                    i += 1;

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListDom;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spDom != null)
                {
                    spDom.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spDom.Dispose();
                }

            }




        }

        public Domicilio GetDomicilioByCP(Int64 DomicilioID, string CP)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspDomicilio spDom = new ResourceAccess.Procedures.uspDomicilio();

            try
            {
                #region Consultar un domicilio por id y por cp
                                
                spDom.UseTransaction = false;

                spDom.Prepare(tipo, DomicilioID, CP);  // listar 

                System.Data.DataSet ds = spDom.ToDataSet();

                Domicilio d = new Domicilio();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    d = new Domicilio();

                    d.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    d.Entidad = new Entidad();
                    d.Entidad.EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : "0");
                    d.Entidad.Nombre = Convert.ToString(dr["Entidad"] != null && dr["Entidad"] != DBNull.Value ? dr["Entidad"].ToString() : "");
                    d.Municipio = new Municipio();
                    d.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "0");
                    d.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"].ToString() : "");
                    d.Localidad = new Localidad();
                    d.Localidad.LocalidadID = Convert.ToInt64(dr["LocalidadID"] != null && dr["LocalidadID"] != DBNull.Value ? dr["LocalidadID"].ToString() : "0");
                    d.Localidad.NombreLocalidad = Convert.ToString(dr["NombreLocalidad"] != null && dr["NombreLocalidad"] != DBNull.Value ? dr["NombreLocalidad"].ToString() : "0");

                    d.CPVal = new CP();
                    d.CPVal.Asenta = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    d.CPVal.CodPos = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");

                    d.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "");
                    d.TipoVialidad = new TipoVialidad();
                    d.TipoVialidad.TipoVialidadID = Convert.ToInt16(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "0");
                    d.TipoVialidad.Nombre = Convert.ToString(dr["TipoVialidad"] != null && dr["TipoVialidad"] != DBNull.Value ? dr["TipoVialidad"].ToString() : "");
                    d.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");
                    d.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    d.EsNuevaColonia = Boolean.Parse(dr["EsNuevaColonia"] != null && dr["EsNuevaColonia"] != DBNull.Value ? dr["EsNuevaColonia"].ToString() : "false");
                    d.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"].ToString() : "");
                    d.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"].ToString() : "");
                    d.ReferenciaCalles = Convert.ToString(dr["ReferenciaCalles"] != null && dr["ReferenciaCalles"] != DBNull.Value ? dr["ReferenciaCalles"] : "");
                    d.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    d.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");
                    d.Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : "");
                    //d.Coordenadas = Convert.ToString(dr["Coordenadas"] != null && dr["Coordenadas"] != DBNull.Value ? dr["Coordenadas"] : "");
                    d.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    d.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    d.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    d.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    d.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");



                }

                #endregion

                return d;

            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spDom != null)
                {
                    spDom.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spDom.Dispose();
                }

            }

        }


        //
        public Domicilio GetDomicilioByAll(string LocalidadID, Int64 TipoVialidadID, string CP, string Calle, string Colonia, string NumExt, string NumInt)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspDomicilio spDom = new ResourceAccess.Procedures.uspDomicilio();

            try
            {
                #region Consultar un domicilio por dirección completa
                                
                spDom.UseTransaction = false;

                spDom.Prepare(tipo, LocalidadID,Calle, TipoVialidadID, CP, Colonia.Replace("_", ""), NumExt, NumInt.Replace("_",""),null,1);  // listar 
                System.Data.DataSet ds = spDom.ToDataSet();

                Domicilio d = null;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    d = new Domicilio();

                    d.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    d.Entidad = new Entidad();
                    d.Entidad.EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : "0");
                    d.Entidad.Nombre = Convert.ToString(dr["Entidad"] != null && dr["Entidad"] != DBNull.Value ? dr["Entidad"].ToString() : "");
                    d.Municipio = new Municipio();
                    d.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "0");
                    d.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"].ToString() : "");
                    d.Localidad = new Localidad();
                    d.Localidad.LocalidadID = Convert.ToInt64(dr["LocalidadID"] != null && dr["LocalidadID"] != DBNull.Value ? dr["LocalidadID"].ToString() : "0");
                    d.Localidad.NombreLocalidad = Convert.ToString(dr["NombreLocalidad"] != null && dr["NombreLocalidad"] != DBNull.Value ? dr["NombreLocalidad"].ToString() : "0");

                    d.CPVal = new CP();
                    d.CPVal.Asenta = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    d.CPVal.CodPos = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");

                    d.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "");
                    d.TipoVialidad = new TipoVialidad();
                    d.TipoVialidad.TipoVialidadID = Convert.ToInt16(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "0");
                    d.TipoVialidad.Nombre = Convert.ToString(dr["TipoVialidad"] != null && dr["TipoVialidad"] != DBNull.Value ? dr["TipoVialidad"].ToString() : "");
                    d.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");
                    d.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    d.EsNuevaColonia = Boolean.Parse(dr["EsNuevaColonia"] != null && dr["EsNuevaColonia"] != DBNull.Value ? dr["EsNuevaColonia"].ToString() : "false");
                    d.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"].ToString() : "");
                    d.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"].ToString() : "");
                    d.ReferenciaCalles = Convert.ToString(dr["ReferenciaCalles"] != null && dr["ReferenciaCalles"] != DBNull.Value ? dr["ReferenciaCalles"] : "");
                    d.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    d.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");
                    d.Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : "");
                    //d.Coordenadas = Convert.ToString(dr["Coordenadas"] != null && dr["Coordenadas"] != DBNull.Value ? dr["Coordenadas"] : "");
                    d.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    d.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    d.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    d.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    d.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");



                }

                #endregion

                return d;

            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spDom != null)
                {
                    spDom.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spDom.Dispose();
                }

            }


        }

        public Domicilio GetDomicilioByID(Int64 DomicilioID)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspDomicilio spDom = new ResourceAccess.Procedures.uspDomicilio();

            try
            {
                #region Consultar un domicilio por id 
                                
                spDom.UseTransaction = false;

                spDom.Prepare(tipo, DomicilioID, null);  // listar 

                System.Data.DataSet ds = spDom.ToDataSet();

                Domicilio d = new Domicilio();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    d = new Domicilio();

                    d.DomicilioID = Convert.ToInt64(dr["DomicilioID"] != null && dr["DomicilioID"] != DBNull.Value ? dr["DomicilioID"].ToString() : "0");
                    d.Entidad = new Entidad();
                    d.Entidad.EntidadID = Convert.ToString(dr["EntidadID"] != null && dr["EntidadID"] != DBNull.Value ? dr["EntidadID"].ToString() : "0");
                    d.Entidad.Nombre = Convert.ToString(dr["Entidad"] != null && dr["Entidad"] != DBNull.Value ? dr["Entidad"].ToString() : "");
                    d.Municipio = new Municipio();
                    d.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "0");
                    d.Municipio.Nombre = Convert.ToString(dr["Municipio"] != null && dr["Municipio"] != DBNull.Value ? dr["Municipio"].ToString() : "");
                    d.Localidad = new Localidad();
                    d.Localidad.LocalidadID = Convert.ToInt64(dr["LocalidadID"] != null && dr["LocalidadID"] != DBNull.Value ? dr["LocalidadID"].ToString() : "0");
                    d.Localidad.NombreLocalidad = Convert.ToString(dr["NombreLocalidad"] != null && dr["NombreLocalidad"] != DBNull.Value ? dr["NombreLocalidad"].ToString() : "0");

                    d.CPVal = new CP();
                    d.CPVal.Asenta = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    d.CPVal.CodPos = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");

                    d.Calle = Convert.ToString(dr["Calle"] != null && dr["Calle"] != DBNull.Value ? dr["Calle"].ToString() : "");
                    d.TipoVialidad = new TipoVialidad();
                    d.TipoVialidad.TipoVialidadID = Convert.ToInt16(dr["TipoVialidadID"] != null && dr["TipoVialidadID"] != DBNull.Value ? dr["TipoVialidadID"].ToString() : "0");
                    d.TipoVialidad.Nombre = Convert.ToString(dr["TipoVialidad"] != null && dr["TipoVialidad"] != DBNull.Value ? dr["TipoVialidad"].ToString() : "");
                    d.CP = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : "");
                    d.Colonia = Convert.ToString(dr["Colonia"] != null && dr["Colonia"] != DBNull.Value ? dr["Colonia"].ToString() : "");
                    d.EsNuevaColonia = Boolean.Parse(dr["EsNuevaColonia"] != null && dr["EsNuevaColonia"] != DBNull.Value ? dr["EsNuevaColonia"].ToString() : "false");
                    d.NumeroExterior = Convert.ToString(dr["NumeroExterior"] != null && dr["NumeroExterior"] != DBNull.Value ? dr["NumeroExterior"].ToString() : "");
                    d.NumeroInterior = Convert.ToString(dr["NumeroInterior"] != null && dr["NumeroInterior"] != DBNull.Value ? dr["NumeroInterior"].ToString() : "");
                    d.ReferenciaCalles = Convert.ToString(dr["ReferenciaCalles"] != null && dr["ReferenciaCalles"] != DBNull.Value ? dr["ReferenciaCalles"] : "");
                    d.Latitud = Convert.ToString(dr["Latitud"] != null && dr["Latitud"] != DBNull.Value ? dr["Latitud"] : "");
                    d.Longitud = Convert.ToString(dr["Longitud"] != null && dr["Longitud"] != DBNull.Value ? dr["Longitud"] : "");
                    d.Observaciones = Convert.ToString(dr["Observaciones"] != null && dr["Observaciones"] != DBNull.Value ? dr["Observaciones"] : "");
                    //d.Coordenadas = Convert.ToString(dr["Coordenadas"] != null && dr["Coordenadas"] != DBNull.Value ? dr["Coordenadas"] : "");
                    d.UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : "");
                    d.FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue;
                    d.UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : "");
                    d.FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue;
                    d.Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0");



                }

                #endregion

                return d;

            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spDom != null)
                {
                    spDom.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spDom.Dispose();
                }

            }

        }


        public Int64 AddEntity(Domicilio domicilio)
        {
            bool result = false;
            Int64 domID = 0;
            ResourceAccess.Procedures.uspDomicilio spDom = new ResourceAccess.Procedures.uspDomicilio();

            if (domicilio != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;

                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spDom.UseTransaction = false;
                    //spDom.ActiveTransaction = tran;
                    spDom.Prepare(action, domicilio.DomicilioID,
                        domicilio.Entidad != null ? domicilio.Entidad.EntidadID : "",
                        domicilio.Municipio != null ? domicilio.Municipio.MunicipioID : "",
                        domicilio.Localidad != null ? domicilio.Localidad.LocalidadID : 0,
                        domicilio.Calle,
                        domicilio.TipoVialidad != null ? domicilio.TipoVialidad.TipoVialidadID : 0,
                        domicilio.CP,
                        domicilio.Colonia, domicilio.EsNuevaColonia,
                        domicilio.NumeroExterior, domicilio.NumeroInterior, domicilio.ReferenciaCalles, domicilio.Observaciones, 
                        domicilio.Latitud, domicilio.Longitud,//domicilio.Coordenadas,
                        domicilio.UsuarioCaptura, domicilio.FechaCaptura, domicilio.UsuarioModifico, domicilio.FechaModifico, domicilio.Activo);

                    spDom.Execute();

                    domID = Int64.Parse(spDom.Parameters["ResultID"].Value.ToString());

                    //tran.Commit();
                    result = true;
                }
                catch (Exception ex)
                {
                    ////if (tran != null)
                    ////{
                    ////    tran.Rollback();
                    ////}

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
                    if (spDom != null)
                    {
                        spDom.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spDom.Dispose();
                    }

                }
            }

            return domID;
        }


        public bool UpdateEntity(Domicilio domicilio)
        {
            bool result = false;
            ResourceAccess.Procedures.uspDomicilio spDom = new ResourceAccess.Procedures.uspDomicilio();
            if (domicilio != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.UPDATE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    
                    spDom.UseTransaction = true;
                    spDom.ActiveTransaction = tran;
                    spDom.Prepare(action, domicilio.DomicilioID,
                       domicilio.Entidad != null ? domicilio.Entidad.EntidadID : "",
                       domicilio.Municipio != null ? domicilio.Municipio.MunicipioID : "",
                       domicilio.Localidad != null ? domicilio.Localidad.LocalidadID : 0,
                       domicilio.Calle,
                       domicilio.TipoVialidad != null ? domicilio.TipoVialidad.TipoVialidadID : 0,
                       domicilio.CP,
                       domicilio.Colonia, 
                       domicilio.EsNuevaColonia,
                       domicilio.NumeroExterior, domicilio.NumeroInterior, domicilio.ReferenciaCalles, domicilio.Observaciones,
                       domicilio.Latitud, domicilio.Longitud,//domicilio.Coordenadas,
                       domicilio.UsuarioCaptura, 
                       null, 
                       domicilio.UsuarioModifico, domicilio.FechaModifico, domicilio.Activo);

                    spDom.Execute();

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
                    if (spDom != null)
                    {
                        spDom.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spDom.Dispose();
                    }

                }
            }

            return result;
        }

        public bool DeleteLogicEntity(Domicilio domicilio)
        {
            bool result = false;
            ResourceAccess.Procedures.uspDomicilio spDom = new ResourceAccess.Procedures.uspDomicilio();

            if (domicilio != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();
                                        
                    spDom.UseTransaction = true;
                    spDom.ActiveTransaction = tran;
                    spDom.Prepare(action, domicilio.DomicilioID);

                    spDom.Execute();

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
                    if (spDom != null)
                    {
                        spDom.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spDom.Dispose();
                    }

                }
            }

            return result;
        }
    }
}
