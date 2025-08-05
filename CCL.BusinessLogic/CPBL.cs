using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CCL.BusinessEntities;

namespace CCL.BusinessLogic
{
    public class CPBL : CP
    {
        public List<CP> GetCatalog()
        {


            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspCP spCP = new ResourceAccess.Procedures.uspCP();

            try
            {
                #region Consultar el listado de cp activos

                spCP.UseTransaction = false;

                spCP.Prepare(tipo, null,null,null);  // listar CP

                System.Data.DataSet ds = spCP.ToDataSet();

                List<CP> ListCP = new List<CP>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    CP C =
                        new CP()
                        {
                            Asenta = Convert.ToString(dr["Asenta"] != null && dr["Asenta"] != DBNull.Value ? dr["Asenta"].ToString() : ""),
                            Ciudad = Convert.ToString(dr["Ciudad"] != null && dr["Ciudad"] != DBNull.Value ? dr["Ciudad"].ToString() : ""),
                            Codigo = Convert.ToString(dr["Codigo"] != null && dr["Codigo"] != DBNull.Value ? dr["Codigo"].ToString() : ""),
                            CodPos = Convert.ToString(dr["CodPos"] != null && dr["CodPos"] != DBNull.Value ? dr["CodPos"].ToString() : ""),
                            CveCiudad = Convert.ToString(dr["CveCiudad"] != null && dr["CveCiudad"] != DBNull.Value ? dr["CveCiudad"].ToString() : ""),
                            CveEstado = Convert.ToString(dr["CveEstado"] != null && dr["CveEstado"] != DBNull.Value ? dr["CveEstado"].ToString() : ""),
                            CveMnpio = Convert.ToString(dr["CveMnpio"] != null && dr["CveMnpio"] != DBNull.Value ? dr["CveMnpio"].ToString() : ""),
                            CveTipoAsenta = Convert.ToString(dr["CveTipoAsenta"] != null && dr["CveTipoAsenta"] != DBNull.Value ? dr["CveTipoAsenta"].ToString() : ""),
                            DescEstado = Convert.ToString(dr["DescEstado"] != null && dr["DescEstado"] != DBNull.Value ? dr["DescEstado"].ToString() : ""),
                            DescMnpio = Convert.ToString(dr["DescMnpio"] != null && dr["DescMnpio"] != DBNull.Value ? dr["DescMnpio"].ToString() : ""),
                            DescTipoAsenta = Convert.ToString(dr["DescTipoAsenta"] != null && dr["DescTipoAsenta"] != DBNull.Value ? dr["DescTipoAsenta"].ToString() : ""),
                            
                            Oficina = Convert.ToString(dr["Oficina"] != null && dr["Oficina"] != DBNull.Value ? dr["Oficina"].ToString() : ""),
                            TipoAs = Convert.ToInt32(dr["TipoAs"] != null && dr["TipoAs"] != DBNull.Value ? dr["TipoAs"].ToString() : "0"),
                            idAsentaCPcons = Convert.ToString(dr["idAsentaCPcons"] != null && dr["idAsentaCPcons"] != DBNull.Value ? dr["idAsentaCPcons"].ToString() : ""),
                            Zona = Convert.ToString(dr["Zona"] != null && dr["Zona"] != DBNull.Value ? dr["Zona"].ToString() : "")

                            //UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            //FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? Utilerias.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                            //UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            //FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? Utilerias.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                            //Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0"),
                        };

                    C.Municipio = new Municipio();
                    C.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "");
                    C.Municipio.SedeMunicipio = new SedeMunicipio();
                    C.Municipio.SedeMunicipio.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");


                    ListCP.Add(C);
                }

                #endregion

                return ListCP;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spCP != null)
                {
                    spCP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spCP.Dispose();
                }
            }




        }

        public CP[] GetCatValue()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspCP spCP = new ResourceAccess.Procedures.uspCP();

            try
            {
                #region Consultar el listado de nombres de cp


                spCP.UseTransaction = false;

                spCP.Prepare(tipo, null,null,null);  // listar CP

                System.Data.DataSet ds = spCP.ToDataSet();

                CP[] ListCP = new CP[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    
                        CP C =
                        new CP()
                        {
                            Asenta = Convert.ToString(dr["Asenta"] != null && dr["Asenta"] != DBNull.Value ? dr["Asenta"].ToString() : ""),
                            Ciudad = Convert.ToString(dr["Ciudad"] != null && dr["Ciudad"] != DBNull.Value ? dr["Ciudad"].ToString() : ""),
                            Codigo = Convert.ToString(dr["Codigo"] != null && dr["Codigo"] != DBNull.Value ? dr["Codigo"].ToString() : ""),
                            CodPos = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : ""),
                            CveCiudad = Convert.ToString(dr["CveCiudad"] != null && dr["CveCiudad"] != DBNull.Value ? dr["CveCiudad"].ToString() : ""),
                            CveEstado = Convert.ToString(dr["CveEstado"] != null && dr["CveEstado"] != DBNull.Value ? dr["CveEstado"].ToString() : ""),
                            CveMnpio = Convert.ToString(dr["CveMnpio"] != null && dr["CveMnpio"] != DBNull.Value ? dr["CveMnpio"].ToString() : ""),
                            CveTipoAsenta = Convert.ToString(dr["CveTipoAsenta"] != null && dr["CveTipoAsenta"] != DBNull.Value ? dr["CveTipoAsenta"].ToString() : ""),
                            DescEstado = Convert.ToString(dr["DescEstado"] != null && dr["DescEstado"] != DBNull.Value ? dr["DescEstado"].ToString() : ""),
                            DescMnpio = Convert.ToString(dr["DescMnpio"] != null && dr["DescMnpio"] != DBNull.Value ? dr["DescMnpio"].ToString() : ""),
                            DescTipoAsenta = Convert.ToString(dr["DescTipoAsenta"] != null && dr["DescTipoAsenta"] != DBNull.Value ? dr["DescTipoAsenta"].ToString() : ""),                            
                            Oficina = Convert.ToString(dr["Oficina"] != null && dr["Oficina"] != DBNull.Value ? dr["Oficina"].ToString() : ""),
                            TipoAs = Convert.ToInt32(dr["TipoAs"] != null && dr["TipoAs"] != DBNull.Value ? dr["TipoAs"].ToString() : "0"),
                            idAsentaCPcons = Convert.ToString(dr["idAsentaCPcons"] != null && dr["idAsentaCPcons"] != DBNull.Value ? dr["idAsentaCPcons"].ToString() : ""),
                            Zona = Convert.ToString(dr["Zona"] != null && dr["Zona"] != DBNull.Value ? dr["Zona"].ToString() : "")

                            //UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            //FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? Utilerias.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                            //UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            //FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? Utilerias.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                            //Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0"),
                        };

                    C.Municipio = new Municipio();
                    C.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "");
                    C.Municipio.SedeMunicipio = new SedeMunicipio();
                    C.Municipio.SedeMunicipio.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");

                    ListCP[i] = C;

                    i += 1;

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListCP;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spCP != null)
                {
                    spCP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spCP.Dispose();
                }
            }




        }


        public List<CP> GetColoniasByEdoMpio(string cveEstado, string cveMunicipio)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspCP spCP = new ResourceAccess.Procedures.uspCP();

            try
            {
                #region Consultar el listado de cp activos

                spCP.UseTransaction = false;

                spCP.Prepare(tipo, cveEstado, cveMunicipio, null, null);  // listar CP

                System.Data.DataSet ds = spCP.ToDataSet();

                List<CP> ListCP = new List<CP>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    CP C =
                    new CP()
                    {
                        Asenta = Convert.ToString(dr["Asenta"] != null && dr["Asenta"] != DBNull.Value ? dr["Asenta"].ToString() : ""),
                        //Ciudad = Convert.ToString(dr["Ciudad"] != null && dr["Ciudad"] != DBNull.Value ? dr["Ciudad"].ToString() : ""),
                        Codigo = Convert.ToString(dr["Codigo"] != null && dr["Codigo"] != DBNull.Value ? dr["Codigo"].ToString() : ""),
                        CodPos = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : ""),
                        //CveCiudad = Convert.ToString(dr["CveCiudad"] != null && dr["CveCiudad"] != DBNull.Value ? dr["CveCiudad"].ToString() : ""),
                        CveEstado = Convert.ToString(dr["CveEstado"] != null && dr["CveEstado"] != DBNull.Value ? dr["CveEstado"].ToString() : ""),
                        CveMnpio = Convert.ToString(dr["CveMnpio"] != null && dr["CveMnpio"] != DBNull.Value ? dr["CveMnpio"].ToString() : ""),
                        CveTipoAsenta = Convert.ToString(dr["CveTipoAsenta"] != null && dr["CveTipoAsenta"] != DBNull.Value ? dr["CveTipoAsenta"].ToString() : ""),
                        DescEstado = Convert.ToString(dr["DescEstado"] != null && dr["DescEstado"] != DBNull.Value ? dr["DescEstado"].ToString() : ""),
                        DescMnpio = Convert.ToString(dr["DescMnpio"] != null && dr["DescMnpio"] != DBNull.Value ? dr["DescMnpio"].ToString() : ""),
                        DescTipoAsenta = Convert.ToString(dr["DescTipoAsenta"] != null && dr["DescTipoAsenta"] != DBNull.Value ? dr["DescTipoAsenta"].ToString() : ""),

                        //Oficina = Convert.ToString(dr["Oficina"] != null && dr["Oficina"] != DBNull.Value ? dr["Oficina"].ToString() : ""),
                        TipoAs = Convert.ToInt32(dr["TipoAs"] != null && dr["TipoAs"] != DBNull.Value ? dr["TipoAs"].ToString() : "0"),
                        idAsentaCPcons = Convert.ToString(dr["idAsentaCPcons"] != null && dr["idAsentaCPcons"] != DBNull.Value ? dr["idAsentaCPcons"].ToString() : ""),
                        //Zona = Convert.ToString(dr["Zona"] != null && dr["Zona"] != DBNull.Value ? dr["Zona"].ToString() : "")

                        //UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        //FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? Utilerias.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                        //UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        //FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? Utilerias.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                        //Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0"),
                    };

                    C.Municipio = new Municipio();
                    C.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "");
                    C.Municipio.SedeMunicipio = new SedeMunicipio();
                    C.Municipio.SedeMunicipio.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");


                    ListCP.Add(C);

                }

                #endregion

                return ListCP;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spCP != null)
                {
                    spCP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spCP.Dispose();
                }
            }


        }

        public List<CP> GetColoniasByCodigo(string cveEstado, string cveMunicipio, string codigo)
        {
            int tipo = (Int16)DBAction.BUSCAR;

            CCL.ResourceAccess.Procedures.uspCP spCP = new ResourceAccess.Procedures.uspCP();

            try
            {
                #region Consultar el listado de cp activos

                spCP.UseTransaction = false;

                spCP.Prepare(tipo, cveEstado, cveMunicipio, codigo, null);  // listar CP

                System.Data.DataSet ds = spCP.ToDataSet();

                List<CP> ListCP = new List<CP>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    CP C =
                    new CP()
                    {
                        Asenta = Convert.ToString(dr["Asenta"] != null && dr["Asenta"] != DBNull.Value ? dr["Asenta"].ToString() : ""),
                        Ciudad = Convert.ToString(dr["Ciudad"] != null && dr["Ciudad"] != DBNull.Value ? dr["Ciudad"].ToString() : ""),
                        Codigo = Convert.ToString(dr["Codigo"] != null && dr["Codigo"] != DBNull.Value ? dr["Codigo"].ToString() : ""),
                        CodPos = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : ""),
                        CveCiudad = Convert.ToString(dr["CveCiudad"] != null && dr["CveCiudad"] != DBNull.Value ? dr["CveCiudad"].ToString() : ""),
                        CveEstado = Convert.ToString(dr["CveEstado"] != null && dr["CveEstado"] != DBNull.Value ? dr["CveEstado"].ToString() : ""),
                        CveMnpio = Convert.ToString(dr["CveMnpio"] != null && dr["CveMnpio"] != DBNull.Value ? dr["CveMnpio"].ToString() : ""),
                        CveTipoAsenta = Convert.ToString(dr["CveTipoAsenta"] != null && dr["CveTipoAsenta"] != DBNull.Value ? dr["CveTipoAsenta"].ToString() : ""),
                        DescEstado = Convert.ToString(dr["DescEstado"] != null && dr["DescEstado"] != DBNull.Value ? dr["DescEstado"].ToString() : ""),
                        DescMnpio = Convert.ToString(dr["DescMnpio"] != null && dr["DescMnpio"] != DBNull.Value ? dr["DescMnpio"].ToString() : ""),
                        DescTipoAsenta = Convert.ToString(dr["DescTipoAsenta"] != null && dr["DescTipoAsenta"] != DBNull.Value ? dr["DescTipoAsenta"].ToString() : ""),

                        Oficina = Convert.ToString(dr["Oficina"] != null && dr["Oficina"] != DBNull.Value ? dr["Oficina"].ToString() : ""),
                        TipoAs = Convert.ToInt32(dr["TipoAs"] != null && dr["TipoAs"] != DBNull.Value ? dr["TipoAs"].ToString() : "0"),
                        idAsentaCPcons = Convert.ToString(dr["idAsentaCPcons"] != null && dr["idAsentaCPcons"] != DBNull.Value ? dr["idAsentaCPcons"].ToString() : ""),
                        Zona = Convert.ToString(dr["Zona"] != null && dr["Zona"] != DBNull.Value ? dr["Zona"].ToString() : "")

                        //UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        //FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? Utilerias.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                        //UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        //FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? Utilerias.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                        //Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0"),
                    };

                    C.Municipio = new Municipio();
                    C.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "");
                    C.Municipio.SedeMunicipio = new SedeMunicipio();
                    C.Municipio.SedeMunicipio.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");


                    ListCP.Add(C); 
                    
                }

                #endregion

                return ListCP;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spCP != null)
                {
                    spCP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spCP.Dispose();
                }
            }


        }

        
        public CP GetEntidadMpioByCP(string codigo)
        {
            int tipo = (Int16)DBAction.BUSCAR;

            CCL.ResourceAccess.Procedures.uspCP spCP = new ResourceAccess.Procedures.uspCP();
            try
            {
                #region Consultar el listado de cp activos


                spCP.UseTransaction = false;

                spCP.Prepare(tipo, null, null, codigo, null);  // listar CP

                System.Data.DataSet ds = spCP.ToDataSet();

                CP cp = new CP();

                if (ds != null && ds.Tables != null && ds.Tables.Count >0 && ds.Tables[0].Rows != null && 
                    ds.Tables[0].Rows.Count >0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    cp = new CP()
                    {
                        Asenta = Convert.ToString(dr["Asenta"] != null && dr["Asenta"] != DBNull.Value ? dr["Asenta"].ToString() : ""),
                        Ciudad = Convert.ToString(dr["Ciudad"] != null && dr["Ciudad"] != DBNull.Value ? dr["Ciudad"].ToString() : ""),
                        Codigo = Convert.ToString(dr["Codigo"] != null && dr["Codigo"] != DBNull.Value ? dr["Codigo"].ToString() : ""),
                        CodPos = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : ""),
                        CveCiudad = Convert.ToString(dr["CveCiudad"] != null && dr["CveCiudad"] != DBNull.Value ? dr["CveCiudad"].ToString() : ""),
                        CveEstado = Convert.ToString(dr["CveEstado"] != null && dr["CveEstado"] != DBNull.Value ? dr["CveEstado"].ToString() : ""),
                        CveMnpio = Convert.ToString(dr["CveMnpio"] != null && dr["CveMnpio"] != DBNull.Value ? dr["CveMnpio"].ToString() : ""),
                        CveTipoAsenta = Convert.ToString(dr["CveTipoAsenta"] != null && dr["CveTipoAsenta"] != DBNull.Value ? dr["CveTipoAsenta"].ToString() : ""),
                        DescEstado = Convert.ToString(dr["DescEstado"] != null && dr["DescEstado"] != DBNull.Value ? dr["DescEstado"].ToString() : ""),
                        DescMnpio = Convert.ToString(dr["DescMnpio"] != null && dr["DescMnpio"] != DBNull.Value ? dr["DescMnpio"].ToString() : ""),
                        DescTipoAsenta = Convert.ToString(dr["DescTipoAsenta"] != null && dr["DescTipoAsenta"] != DBNull.Value ? dr["DescTipoAsenta"].ToString() : ""),                        
                        Oficina = Convert.ToString(dr["Oficina"] != null && dr["Oficina"] != DBNull.Value ? dr["Oficina"].ToString() : ""),
                        TipoAs = Convert.ToInt32(dr["TipoAs"] != null && dr["TipoAs"] != DBNull.Value ? dr["TipoAs"].ToString() : "0"),
                        idAsentaCPcons = Convert.ToString(dr["idAsentaCPcons"] != null && dr["idAsentaCPcons"] != DBNull.Value ? dr["idAsentaCPcons"].ToString() : ""),
                        Zona = Convert.ToString(dr["Zona"] != null && dr["Zona"] != DBNull.Value ? dr["Zona"].ToString() : "")

                        //UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        //FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? Utilerias.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                        //UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        //FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? Utilerias.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                        //Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0"),
                    };

                    cp.Municipio = new Municipio();
                    cp.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "");
                    cp.Municipio.SedeMunicipio = new SedeMunicipio();
                    cp.Municipio.SedeMunicipio.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");


                }

                #endregion

                return cp;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spCP != null)
                {
                    spCP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spCP.Dispose();
                }
            }


        }


        public CP[] GetColoniasByCodigoArray(string cveEstado, string cveMunicipio, string codigo)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspCP spCP = new ResourceAccess.Procedures.uspCP();

            try
            {
                #region Consultar el listado de cp activos

                spCP.UseTransaction = false;

                spCP.Prepare(tipo, cveEstado, cveMunicipio, codigo, null);  // listar CP

                System.Data.DataSet ds = spCP.ToDataSet();

                CP[] ListCP = new CP[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                     CP C =
                        new CP()
                        {
                            Asenta = Convert.ToString(dr["Asenta"] != null && dr["Asenta"] != DBNull.Value ? dr["Asenta"].ToString() : ""),
                            Ciudad = Convert.ToString(dr["Ciudad"] != null && dr["Ciudad"] != DBNull.Value ? dr["Ciudad"].ToString() : ""),
                            Codigo = Convert.ToString(dr["Codigo"] != null && dr["Codigo"] != DBNull.Value ? dr["Codigo"].ToString() : ""),
                            CodPos = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : ""),
                            CveCiudad = Convert.ToString(dr["CveCiudad"] != null && dr["CveCiudad"] != DBNull.Value ? dr["CveCiudad"].ToString() : ""),
                            CveEstado = Convert.ToString(dr["CveEstado"] != null && dr["CveEstado"] != DBNull.Value ? dr["CveEstado"].ToString() : ""),
                            CveMnpio = Convert.ToString(dr["CveMnpio"] != null && dr["CveMnpio"] != DBNull.Value ? dr["CveMnpio"].ToString() : ""),
                            CveTipoAsenta = Convert.ToString(dr["CveTipoAsenta"] != null && dr["CveTipoAsenta"] != DBNull.Value ? dr["CveTipoAsenta"].ToString() : ""),
                            DescEstado = Convert.ToString(dr["DescEstado"] != null && dr["DescEstado"] != DBNull.Value ? dr["DescEstado"].ToString() : ""),
                            DescMnpio = Convert.ToString(dr["DescMnpio"] != null && dr["DescMnpio"] != DBNull.Value ? dr["DescMnpio"].ToString() : ""),
                            DescTipoAsenta = Convert.ToString(dr["DescTipoAsenta"] != null && dr["DescTipoAsenta"] != DBNull.Value ? dr["DescTipoAsenta"].ToString() : ""),                            
                            Oficina = Convert.ToString(dr["Oficina"] != null && dr["Oficina"] != DBNull.Value ? dr["Oficina"].ToString() : ""),
                            TipoAs = Convert.ToInt32(dr["TipoAs"] != null && dr["TipoAs"] != DBNull.Value ? dr["TipoAs"].ToString() : "0"),
                            idAsentaCPcons = Convert.ToString(dr["idAsentaCPcons"] != null && dr["idAsentaCPcons"] != DBNull.Value ? dr["idAsentaCPcons"].ToString() : ""),
                            Zona = Convert.ToString(dr["Zona"] != null && dr["Zona"] != DBNull.Value ? dr["Zona"].ToString() : "")

                            //UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            //FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? Utilerias.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                            //UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            //FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? Utilerias.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                            //Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0"),
                        };

                    C.Municipio = new Municipio();
                    C.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "");
                    C.Municipio.SedeMunicipio = new SedeMunicipio();
                    C.Municipio.SedeMunicipio.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");

                    ListCP[i] = C;

                   i += 1;
                }

                #endregion

                return ListCP;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spCP != null)
                {
                    spCP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spCP.Dispose();
                }
            }


        }


        
        public CP[] GetCodigosByColoniaArr(string cveEstado, string cveMunicipio, string colonia)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspCP spCP = new ResourceAccess.Procedures.uspCP();

            try
            {
                #region Consultar el listado de cp activos

                spCP.UseTransaction = false;

                spCP.Prepare(tipo, cveEstado, cveMunicipio, colonia, null, null);  // listar CP

                System.Data.DataSet ds = spCP.ToDataSet();

                CP[] ListCP = new CP[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    CP C =
                       new CP()
                       {
                           Asenta = Convert.ToString(dr["Asenta"] != null && dr["Asenta"] != DBNull.Value ? dr["Asenta"].ToString() : ""),
                           Ciudad = Convert.ToString(dr["Ciudad"] != null && dr["Ciudad"] != DBNull.Value ? dr["Ciudad"].ToString() : ""),
                           Codigo = Convert.ToString(dr["Codigo"] != null && dr["Codigo"] != DBNull.Value ? dr["Codigo"].ToString() : ""),
                           CodPos = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : ""),
                           CveCiudad = Convert.ToString(dr["CveCiudad"] != null && dr["CveCiudad"] != DBNull.Value ? dr["CveCiudad"].ToString() : ""),
                           CveEstado = Convert.ToString(dr["CveEstado"] != null && dr["CveEstado"] != DBNull.Value ? dr["CveEstado"].ToString() : ""),
                           CveMnpio = Convert.ToString(dr["CveMnpio"] != null && dr["CveMnpio"] != DBNull.Value ? dr["CveMnpio"].ToString() : ""),
                           CveTipoAsenta = Convert.ToString(dr["CveTipoAsenta"] != null && dr["CveTipoAsenta"] != DBNull.Value ? dr["CveTipoAsenta"].ToString() : ""),
                           DescEstado = Convert.ToString(dr["DescEstado"] != null && dr["DescEstado"] != DBNull.Value ? dr["DescEstado"].ToString() : ""),
                           DescMnpio = Convert.ToString(dr["DescMnpio"] != null && dr["DescMnpio"] != DBNull.Value ? dr["DescMnpio"].ToString() : ""),
                           DescTipoAsenta = Convert.ToString(dr["DescTipoAsenta"] != null && dr["DescTipoAsenta"] != DBNull.Value ? dr["DescTipoAsenta"].ToString() : ""),
                           Oficina = Convert.ToString(dr["Oficina"] != null && dr["Oficina"] != DBNull.Value ? dr["Oficina"].ToString() : ""),
                           TipoAs = Convert.ToInt32(dr["TipoAs"] != null && dr["TipoAs"] != DBNull.Value ? dr["TipoAs"].ToString() : "0"),
                           idAsentaCPcons = Convert.ToString(dr["idAsentaCPcons"] != null && dr["idAsentaCPcons"] != DBNull.Value ? dr["idAsentaCPcons"].ToString() : ""),
                           Zona = Convert.ToString(dr["Zona"] != null && dr["Zona"] != DBNull.Value ? dr["Zona"].ToString() : "")

                            //UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            //FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? Utilerias.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                            //UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            //FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? Utilerias.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                            //Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0"),
                        };

                    C.Municipio = new Municipio();
                    C.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "");
                    C.Municipio.SedeMunicipio = new SedeMunicipio();
                    C.Municipio.SedeMunicipio.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");

                    ListCP[i] = C;

                    i += 1;
                }

                #endregion

                return ListCP;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spCP != null)
                {
                    spCP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spCP.Dispose();
                }
            }


        }


        public CP[] GetColoniasByCodigoArray( string codigo)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspCP spCP = new ResourceAccess.Procedures.uspCP();

            try
            {
                #region Consultar el listado de cp activos

                spCP.UseTransaction = false;

                spCP.Prepare(tipo, null, null, codigo, null);  // listar CP

                System.Data.DataSet ds = spCP.ToDataSet();

                CP[] ListCP = new CP[ds.Tables[0].Rows.Count];

                int i = 0;

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    CP C=
                        new CP()
                        {
                            Asenta = Convert.ToString(dr["Asenta"] != null && dr["Asenta"] != DBNull.Value ? dr["Asenta"].ToString() : ""),
                            Ciudad = Convert.ToString(dr["Ciudad"] != null && dr["Ciudad"] != DBNull.Value ? dr["Ciudad"].ToString() : ""),
                            Codigo = Convert.ToString(dr["Codigo"] != null && dr["Codigo"] != DBNull.Value ? dr["Codigo"].ToString() : ""),
                            CodPos = Convert.ToString(dr["CP"] != null && dr["CP"] != DBNull.Value ? dr["CP"].ToString() : ""),
                            CveCiudad = Convert.ToString(dr["CveCiudad"] != null && dr["CveCiudad"] != DBNull.Value ? dr["CveCiudad"].ToString() : ""),
                            CveEstado = Convert.ToString(dr["CveEstado"] != null && dr["CveEstado"] != DBNull.Value ? dr["CveEstado"].ToString() : ""),
                            CveMnpio = Convert.ToString(dr["CveMnpio"] != null && dr["CveMnpio"] != DBNull.Value ? dr["CveMnpio"].ToString() : ""),
                            CveTipoAsenta = Convert.ToString(dr["CveTipoAsenta"] != null && dr["CveTipoAsenta"] != DBNull.Value ? dr["CveTipoAsenta"].ToString() : ""),
                            DescEstado = Convert.ToString(dr["DescEstado"] != null && dr["DescEstado"] != DBNull.Value ? dr["DescEstado"].ToString() : ""),
                            DescMnpio = Convert.ToString(dr["DescMnpio"] != null && dr["DescMnpio"] != DBNull.Value ? dr["DescMnpio"].ToString() : ""),
                            DescTipoAsenta = Convert.ToString(dr["DescTipoAsenta"] != null && dr["DescTipoAsenta"] != DBNull.Value ? dr["DescTipoAsenta"].ToString() : ""),                            
                            Oficina = Convert.ToString(dr["Oficina"] != null && dr["Oficina"] != DBNull.Value ? dr["Oficina"].ToString() : ""),
                            TipoAs = Convert.ToInt32(dr["TipoAs"] != null && dr["TipoAs"] != DBNull.Value ? dr["TipoAs"].ToString() : "0"),
                            idAsentaCPcons = Convert.ToString(dr["idAsentaCPcons"] != null && dr["idAsentaCPcons"] != DBNull.Value ? dr["idAsentaCPcons"].ToString() : ""),
                            Zona = Convert.ToString(dr["Zona"] != null && dr["Zona"] != DBNull.Value ? dr["Zona"].ToString() : "")

                            //UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            //FechaCaptura = dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? Utilerias.GetDateValue(dr["FechaCaptura"].ToString()) : DateTime.MinValue,
                            //UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            //FechaModifico = dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? Utilerias.GetDateValue(dr["FechaModifico"].ToString()) : DateTime.MinValue,
                            //Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"].ToString() : "0"),
                        };

                    C.Municipio = new Municipio();
                    C.Municipio.MunicipioID = Convert.ToString(dr["MunicipioID"] != null && dr["MunicipioID"] != DBNull.Value ? dr["MunicipioID"].ToString() : "");
                    C.Municipio.SedeMunicipio = new SedeMunicipio();
                    C.Municipio.SedeMunicipio.SedeID = Int16.Parse(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"].ToString() : "0");

                    ListCP[i] = C;

                    i += 1;
                }

                #endregion

                return ListCP;
            }
            catch (Exception ex)
            {

                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;

            }
            finally
            {
                if (spCP != null)
                {
                    spCP.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spCP.Dispose();
                }
            }


        }

        public bool DeleteLogicEntity(CP cp)
        {
            bool result = false;
            ResourceAccess.Procedures.uspCP spCP = new ResourceAccess.Procedures.uspCP();

            if (cp != null)
            {
                System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.DELETE;

                    tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spCP.UseTransaction = true;
                    spCP.ActiveTransaction = tran;
                    spCP.Prepare(action, cp.CveEstado,
                        cp.Municipio != null && cp.Municipio.MunicipioID != null ?  cp.Municipio.MunicipioID : "0", 
                        cp.idAsentaCPcons);

                    spCP.Execute();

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
                    if (spCP != null)
                    {
                        spCP.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spCP.Dispose();
                    }
                }
            }

            return result;
        }
    }
}
