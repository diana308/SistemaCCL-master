using CCL.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCL.BusinessLogic
{
    public class AsesoriaBL : Asesoria
    {

        public List<Asesoria> GetCatalog()
        {

            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspAsesoria spA = new ResourceAccess.Procedures.uspAsesoria();
            try
            {
                #region Consultar el listado 

                spA.UseTransaction = false;

                spA.Prepare(tipo);  // listar Asesoria

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                List<Asesoria> ListA = new List<Asesoria>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Asesoria A = new Asesoria()
                    {
                        AsesoriaID = Int64.Parse(dr["AsesoriaID"] != null && dr["AsesoriaID"] != DBNull.Value ? dr["AsesoriaID"].ToString() : "0"),
                        Fecha = dr["Fecha"] != null && dr["Fecha"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["Fecha"].ToString()) : DateTime.MinValue,
                        Nombre = dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "",
                        PrimerApellido = dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "",
                        SegundoApellido = dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "",
                        GeneroID = Int16.Parse(dr["GeneroID"] != null && dr["GeneroID"] != DBNull.Value ? dr["GeneroID"].ToString() : "0"),
                        Descripcion = dr["Descripcion"] != null && dr["Descripcion"] != DBNull.Value ? dr["Descripcion"].ToString() : "",
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };

                    A.TipoAsesoria = new TipoAsesoria();
                    A.TipoAsesoria.TipoAsesoriaID = Convert.ToInt16(dr["TipoAsesoriaID"] != null && dr["TipoAsesoriaID"] != DBNull.Value ? dr["TipoAsesoriaID"] : 0);
                    A.TipoAsesoria.Nombre = Convert.ToString(dr["TipoAsesoria"] != null && dr["TipoAsesoria"] != DBNull.Value ? dr["TipoAsesoria"] : 0);

                    A.MotivoAsesoria = new MotivoAsesoria();
                    A.MotivoAsesoria.MotivoAsesoriaID = Convert.ToInt16(dr["MotivoAsesoriaID"] != null && dr["MotivoAsesoriaID"] != DBNull.Value ? dr["MotivoAsesoriaID"] : 0);
                    A.MotivoAsesoria.Nombre = Convert.ToString(dr["MotivoAsesoria"] != null && dr["MotivoAsesoria"] != DBNull.Value ? dr["MotivoAsesoria"] : 0);

                    A.RamaEmpresa = new RamaEmpresa();
                    A.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"] : 0);
                    A.RamaEmpresa.Nombre = Convert.ToString(dr["RamaEmpresa"] != null && dr["RamaEmpresa"] != DBNull.Value ? dr["RamaEmpresa"] : 0);

                    A.GiroEmpresa = new GiroEmpresa();
                    A.GiroEmpresa.GiroEmpresaID = Convert.ToInt16(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"] : 0);
                    A.GiroEmpresa.Nombre = Convert.ToString(dr["GiroEmpresa"] != null && dr["GiroEmpresa"] != DBNull.Value ? dr["GiroEmpresa"] : 0);

                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : 0);


                    ListA.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListA;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }


        public Asesoria GetAsesoriaPorID(string AsesoriaID)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspAsesoria spA = new ResourceAccess.Procedures.uspAsesoria();

            try
            {
                #region Consultar el listado 

                spA.UseTransaction = false;

                spA.Prepare(tipo, Int16.Parse(AsesoriaID), null, null, null, null);  // listar Asesorias por Tipo ID

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                Asesoria A = new Asesoria();

                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    System.Data.DataRow dr = ds.Tables[0].Rows[0];

                    A = new Asesoria()
                    {
                        AsesoriaID = Int64.Parse(dr["AsesoriaID"] != null && dr["AsesoriaID"] != DBNull.Value ? dr["AsesoriaID"].ToString() : "0"),

                        Fecha = dr["Fecha"] != null && dr["Fecha"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["Fecha"].ToString()) : DateTime.MinValue,
                        Nombre = dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "",
                        PrimerApellido = dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "",
                        SegundoApellido = dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "",
                        GeneroID = Int16.Parse(dr["GeneroID"] != null && dr["GeneroID"] != DBNull.Value ? dr["GeneroID"].ToString() : "0"),
                        Descripcion = dr["Descripcion"] != null && dr["Descripcion"] != DBNull.Value ? dr["Descripcion"].ToString() : "",
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };

                    A.TipoAsesoria = new TipoAsesoria();
                    A.TipoAsesoria.TipoAsesoriaID = Convert.ToInt16(dr["TipoAsesoriaID"] != null && dr["TipoAsesoriaID"] != DBNull.Value ? dr["TipoAsesoriaID"] : 0);
                    A.TipoAsesoria.Nombre = Convert.ToString(dr["TipoAsesoria"] != null && dr["TipoAsesoria"] != DBNull.Value ? dr["TipoAsesoria"] : 0);

                    A.MotivoAsesoria = new MotivoAsesoria();
                    A.MotivoAsesoria.MotivoAsesoriaID = Convert.ToInt16(dr["MotivoAsesoriaID"] != null && dr["MotivoAsesoriaID"] != DBNull.Value ? dr["MotivoAsesoriaID"] : 0);
                    A.MotivoAsesoria.Nombre = Convert.ToString(dr["MotivoAsesoria"] != null && dr["MotivoAsesoria"] != DBNull.Value ? dr["MotivoAsesoria"] : 0);

                    A.RamaEmpresa = new RamaEmpresa();
                    A.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"] : 0);
                    A.RamaEmpresa.Nombre = Convert.ToString(dr["RamaEmpresa"] != null && dr["RamaEmpresa"] != DBNull.Value ? dr["RamaEmpresa"] : 0);

                    A.GiroEmpresa = new GiroEmpresa();
                    A.GiroEmpresa.GiroEmpresaID = Convert.ToInt16(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"] : 0);
                    A.GiroEmpresa.Nombre = Convert.ToString(dr["GiroEmpresa"] != null && dr["GiroEmpresa"] != DBNull.Value ? dr["GiroEmpresa"] : 0);

                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : 0);


                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return A;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }


        public List<Asesoria> GetCatalogBySedeID(string SedeID, String Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspAsesoria spA = new ResourceAccess.Procedures.uspAsesoria();

            try
            {
                #region Consultar el listado 

                spA.UseTransaction = false;

                spA.Prepare(tipo, SedeID, Int16.Parse(Activo));  // listar Asesorias por Tipo ID

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                List<Asesoria> ListA = new List<Asesoria>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Asesoria A = new Asesoria()
                    {
                        AsesoriaID = Int64.Parse(dr["AsesoriaID"] != null && dr["AsesoriaID"] != DBNull.Value ? dr["AsesoriaID"].ToString() : "0"),

                        Fecha = dr["Fecha"] != null && dr["Fecha"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["Fecha"].ToString()) : DateTime.MinValue,
                        Nombre = dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "",
                        PrimerApellido = dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "",
                        SegundoApellido = dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "",
                        GeneroID = Int16.Parse(dr["GeneroID"] != null && dr["GeneroID"] != DBNull.Value ? dr["GeneroID"].ToString() : "0"),
                        Descripcion = dr["Descripcion"] != null && dr["Descripcion"] != DBNull.Value ? dr["Descripcion"].ToString() : "",
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };

                    A.TipoAsesoria = new TipoAsesoria();
                    A.TipoAsesoria.TipoAsesoriaID = Convert.ToInt16(dr["TipoAsesoriaID"] != null && dr["TipoAsesoriaID"] != DBNull.Value ? dr["TipoAsesoriaID"] : 0);
                    A.TipoAsesoria.Nombre = Convert.ToString(dr["TipoAsesoria"] != null && dr["TipoAsesoria"] != DBNull.Value ? dr["TipoAsesoria"] : 0);

                    A.MotivoAsesoria = new MotivoAsesoria();
                    A.MotivoAsesoria.MotivoAsesoriaID = Convert.ToInt16(dr["MotivoAsesoriaID"] != null && dr["MotivoAsesoriaID"] != DBNull.Value ? dr["MotivoAsesoriaID"] : 0);
                    A.MotivoAsesoria.Nombre = Convert.ToString(dr["MotivoAsesoria"] != null && dr["MotivoAsesoria"] != DBNull.Value ? dr["MotivoAsesoria"] : 0);

                    A.RamaEmpresa = new RamaEmpresa();
                    A.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"] : 0);
                    A.RamaEmpresa.Nombre = Convert.ToString(dr["RamaEmpresa"] != null && dr["RamaEmpresa"] != DBNull.Value ? dr["RamaEmpresa"] : 0);

                    A.GiroEmpresa = new GiroEmpresa();
                    A.GiroEmpresa.GiroEmpresaID = Convert.ToInt16(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"] : 0);
                    A.GiroEmpresa.Nombre = Convert.ToString(dr["GiroEmpresa"] != null && dr["GiroEmpresa"] != DBNull.Value ? dr["GiroEmpresa"] : 0);

                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : 0);


                    ListA.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListA;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }



        public List<Asesoria> GetCatalogByTipoID(string TipoAsesoriaID, String Activo)
        {

            int tipo = (Int16)DBAction.BUSCAR;
            CCL.ResourceAccess.Procedures.uspAsesoria spA = new ResourceAccess.Procedures.uspAsesoria();
            try
            {
                #region Consultar el listado 

                spA.UseTransaction = false;

                spA.Prepare(tipo, null, TipoAsesoriaID, null, null, Int16.Parse(Activo));  // listar Asesorias por Tipo ID

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                List<Asesoria> ListA = new List<Asesoria>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Asesoria A = new Asesoria()
                    {
                        AsesoriaID = Int64.Parse(dr["AsesoriaID"] != null && dr["AsesoriaID"] != DBNull.Value ? dr["AsesoriaID"].ToString() : "0"),

                        Fecha = dr["Fecha"] != null && dr["Fecha"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["Fecha"].ToString()) : DateTime.MinValue,
                        Nombre = dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "",
                        PrimerApellido = dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "",
                        SegundoApellido = dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "",
                        GeneroID = Int16.Parse(dr["GeneroID"] != null && dr["GeneroID"] != DBNull.Value ? dr["GeneroID"].ToString() : "0"),
                        Descripcion = dr["Descripcion"] != null && dr["Descripcion"] != DBNull.Value ? dr["Descripcion"].ToString() : "",
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };

                    A.TipoAsesoria = new TipoAsesoria();
                    A.TipoAsesoria.TipoAsesoriaID = Convert.ToInt16(dr["TipoAsesoriaID"] != null && dr["TipoAsesoriaID"] != DBNull.Value ? dr["TipoAsesoriaID"] : 0);
                    A.TipoAsesoria.Nombre = Convert.ToString(dr["TipoAsesoria"] != null && dr["TipoAsesoria"] != DBNull.Value ? dr["TipoAsesoria"] : 0);

                    A.MotivoAsesoria = new MotivoAsesoria();
                    A.MotivoAsesoria.MotivoAsesoriaID = Convert.ToInt16(dr["MotivoAsesoriaID"] != null && dr["MotivoAsesoriaID"] != DBNull.Value ? dr["MotivoAsesoriaID"] : 0);
                    A.MotivoAsesoria.Nombre = Convert.ToString(dr["MotivoAsesoria"] != null && dr["MotivoAsesoria"] != DBNull.Value ? dr["MotivoAsesoria"] : 0);

                    A.RamaEmpresa = new RamaEmpresa();
                    A.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"] : 0);
                    A.RamaEmpresa.Nombre = Convert.ToString(dr["RamaEmpresa"] != null && dr["RamaEmpresa"] != DBNull.Value ? dr["RamaEmpresa"] : 0);

                    A.GiroEmpresa = new GiroEmpresa();
                    A.GiroEmpresa.GiroEmpresaID = Convert.ToInt16(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"] : 0);
                    A.GiroEmpresa.Nombre = Convert.ToString(dr["GiroEmpresa"] != null && dr["GiroEmpresa"] != DBNull.Value ? dr["GiroEmpresa"] : 0);

                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : 0);


                    ListA.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListA;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }

        //GetAsesoriaCatPorTipoFecSede(tipoAsesoriaID, sedeID, Anio, Mes, Dia, activo));
        public List<Asesoria> GetAsesoriaCatPorTipoFecSede(string TipoAsesoriaID, string SedeID, string Anio, string Mes, string Dia,
            String Activo)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            DateTime Fecha;
            CCL.ResourceAccess.Procedures.uspAsesoria spA = new ResourceAccess.Procedures.uspAsesoria();

            try
            {
                #region Consultar el listado 

                Fecha = new DateTime(Int16.Parse(Anio), Int16.Parse(Mes), Int16.Parse(Dia));


                spA.UseTransaction = false;

                spA.Prepare(tipo, null, TipoAsesoriaID, null, Int16.Parse(SedeID), Fecha, Int16.Parse(Activo));  // listar Asesorias por Tipo ID

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                List<Asesoria> ListA = new List<Asesoria>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Asesoria A = new Asesoria()
                    {
                        AsesoriaID = Int64.Parse(dr["AsesoriaID"] != null && dr["AsesoriaID"] != DBNull.Value ? dr["AsesoriaID"].ToString() : "0"),

                        Fecha = dr["Fecha"] != null && dr["Fecha"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["Fecha"].ToString()) : DateTime.MinValue,
                        Nombre = dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "",
                        PrimerApellido = dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "",
                        SegundoApellido = dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "",
                        GeneroID = Int16.Parse(dr["GeneroID"] != null && dr["GeneroID"] != DBNull.Value ? dr["GeneroID"].ToString() : "0"),
                        Descripcion = dr["Descripcion"] != null && dr["Descripcion"] != DBNull.Value ? dr["Descripcion"].ToString() : "",
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };

                    A.TipoAsesoria = new TipoAsesoria();
                    A.TipoAsesoria.TipoAsesoriaID = Convert.ToInt16(dr["TipoAsesoriaID"] != null && dr["TipoAsesoriaID"] != DBNull.Value ? dr["TipoAsesoriaID"] : 0);
                    A.TipoAsesoria.Nombre = Convert.ToString(dr["TipoAsesoria"] != null && dr["TipoAsesoria"] != DBNull.Value ? dr["TipoAsesoria"] : 0);

                    A.MotivoAsesoria = new MotivoAsesoria();
                    A.MotivoAsesoria.MotivoAsesoriaID = Convert.ToInt16(dr["MotivoAsesoriaID"] != null && dr["MotivoAsesoriaID"] != DBNull.Value ? dr["MotivoAsesoriaID"] : 0);
                    A.MotivoAsesoria.Nombre = Convert.ToString(dr["MotivoAsesoria"] != null && dr["MotivoAsesoria"] != DBNull.Value ? dr["MotivoAsesoria"] : 0);

                    A.RamaEmpresa = new RamaEmpresa();
                    A.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"] : 0);
                    A.RamaEmpresa.Nombre = Convert.ToString(dr["RamaEmpresa"] != null && dr["RamaEmpresa"] != DBNull.Value ? dr["RamaEmpresa"] : 0);

                    A.GiroEmpresa = new GiroEmpresa();
                    A.GiroEmpresa.GiroEmpresaID = Convert.ToInt16(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"] : 0);
                    A.GiroEmpresa.Nombre = Convert.ToString(dr["GiroEmpresa"] != null && dr["GiroEmpresa"] != DBNull.Value ? dr["GiroEmpresa"] : 0);

                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : 0);


                    ListA.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListA;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }


        public List<Asesoria> GetAsesoriaCatPorMotivoFecSede(string MotivoAsesoriaID, string SedeID, string Anio, string Mes, string Dia,
            String Activo)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            DateTime Fecha;
            CCL.ResourceAccess.Procedures.uspAsesoria spA = new ResourceAccess.Procedures.uspAsesoria();
            try
            {
                #region Consultar el listado 

                Fecha = new DateTime(Int16.Parse(Anio), Int16.Parse(Mes), Int16.Parse(Dia));


                spA.UseTransaction = false;

                spA.Prepare(tipo, null, null, MotivoAsesoriaID, Int16.Parse(SedeID), Fecha, Int16.Parse(Activo));  // listar Asesorias por Tipo ID

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                List<Asesoria> ListA = new List<Asesoria>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Asesoria A = new Asesoria()
                    {
                        AsesoriaID = Int64.Parse(dr["AsesoriaID"] != null && dr["AsesoriaID"] != DBNull.Value ? dr["AsesoriaID"].ToString() : "0"),

                        Fecha = dr["Fecha"] != null && dr["Fecha"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["Fecha"].ToString()) : DateTime.MinValue,
                        Nombre = dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "",
                        PrimerApellido = dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "",
                        SegundoApellido = dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "",
                        GeneroID = Int16.Parse(dr["GeneroID"] != null && dr["GeneroID"] != DBNull.Value ? dr["GeneroID"].ToString() : "0"),
                        Descripcion = dr["Descripcion"] != null && dr["Descripcion"] != DBNull.Value ? dr["Descripcion"].ToString() : "",
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };

                    A.TipoAsesoria = new TipoAsesoria();
                    A.TipoAsesoria.TipoAsesoriaID = Convert.ToInt16(dr["TipoAsesoriaID"] != null && dr["TipoAsesoriaID"] != DBNull.Value ? dr["TipoAsesoriaID"] : 0);
                    A.TipoAsesoria.Nombre = Convert.ToString(dr["TipoAsesoria"] != null && dr["TipoAsesoria"] != DBNull.Value ? dr["TipoAsesoria"] : 0);

                    A.MotivoAsesoria = new MotivoAsesoria();
                    A.MotivoAsesoria.MotivoAsesoriaID = Convert.ToInt16(dr["MotivoAsesoriaID"] != null && dr["MotivoAsesoriaID"] != DBNull.Value ? dr["MotivoAsesoriaID"] : 0);
                    A.MotivoAsesoria.Nombre = Convert.ToString(dr["MotivoAsesoria"] != null && dr["MotivoAsesoria"] != DBNull.Value ? dr["MotivoAsesoria"] : 0);

                    A.RamaEmpresa = new RamaEmpresa();
                    A.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"] : 0);
                    A.RamaEmpresa.Nombre = Convert.ToString(dr["RamaEmpresa"] != null && dr["RamaEmpresa"] != DBNull.Value ? dr["RamaEmpresa"] : 0);

                    A.GiroEmpresa = new GiroEmpresa();
                    A.GiroEmpresa.GiroEmpresaID = Convert.ToInt16(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"] : 0);
                    A.GiroEmpresa.Nombre = Convert.ToString(dr["GiroEmpresa"] != null && dr["GiroEmpresa"] != DBNull.Value ? dr["GiroEmpresa"] : 0);

                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : 0);


                    ListA.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListA;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }

        public List<Asesoria> GetAsesoriaCatPorTipMotFecSede(string TipoAsesoriaID, string MotivoAsesoriaID, string SedeID, string Anio, string Mes, string Dia,
            String Activo)
        {
            int tipo = (Int16)DBAction.BUSCAR;
            DateTime Fecha;
            CCL.ResourceAccess.Procedures.uspAsesoria spA = new ResourceAccess.Procedures.uspAsesoria();

            try
            {
                #region Consultar el listado 

                Fecha = new DateTime(Int16.Parse(Anio), Int16.Parse(Mes), Int16.Parse(Dia));


                spA.UseTransaction = false;

                spA.Prepare(tipo, null, TipoAsesoriaID, MotivoAsesoriaID, Int16.Parse(SedeID), Fecha, Int16.Parse(Activo));  // listar Asesorias por Tipo ID

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                List<Asesoria> ListA = new List<Asesoria>();

                foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                {
                    Asesoria A = new Asesoria()
                    {
                        AsesoriaID = Int64.Parse(dr["AsesoriaID"] != null && dr["AsesoriaID"] != DBNull.Value ? dr["AsesoriaID"].ToString() : "0"),

                        Fecha = dr["Fecha"] != null && dr["Fecha"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["Fecha"].ToString()) : DateTime.MinValue,
                        Nombre = dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "",
                        PrimerApellido = dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "",
                        SegundoApellido = dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "",
                        GeneroID = Int16.Parse(dr["GeneroID"] != null && dr["GeneroID"] != DBNull.Value ? dr["GeneroID"].ToString() : "0"),
                        Descripcion = dr["Descripcion"] != null && dr["Descripcion"] != DBNull.Value ? dr["Descripcion"].ToString() : "",
                        Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                        UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                        FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                        UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                        FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                    };

                    A.TipoAsesoria = new TipoAsesoria();
                    A.TipoAsesoria.TipoAsesoriaID = Convert.ToInt16(dr["TipoAsesoriaID"] != null && dr["TipoAsesoriaID"] != DBNull.Value ? dr["TipoAsesoriaID"] : 0);
                    A.TipoAsesoria.Nombre = Convert.ToString(dr["TipoAsesoria"] != null && dr["TipoAsesoria"] != DBNull.Value ? dr["TipoAsesoria"] : 0);

                    A.MotivoAsesoria = new MotivoAsesoria();
                    A.MotivoAsesoria.MotivoAsesoriaID = Convert.ToInt16(dr["MotivoAsesoriaID"] != null && dr["MotivoAsesoriaID"] != DBNull.Value ? dr["MotivoAsesoriaID"] : 0);
                    A.MotivoAsesoria.Nombre = Convert.ToString(dr["MotivoAsesoria"] != null && dr["MotivoAsesoria"] != DBNull.Value ? dr["MotivoAsesoria"] : 0);

                    A.RamaEmpresa = new RamaEmpresa();
                    A.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"] : 0);
                    A.RamaEmpresa.Nombre = Convert.ToString(dr["RamaEmpresa"] != null && dr["RamaEmpresa"] != DBNull.Value ? dr["RamaEmpresa"] : 0);

                    A.GiroEmpresa = new GiroEmpresa();
                    A.GiroEmpresa.GiroEmpresaID = Convert.ToInt16(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"] : 0);
                    A.GiroEmpresa.Nombre = Convert.ToString(dr["GiroEmpresa"] != null && dr["GiroEmpresa"] != DBNull.Value ? dr["GiroEmpresa"] : 0);

                    A.Sede = new Sede();
                    A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                    A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : 0);


                    ListA.Add(A);

                }

                //ds.Tables[0].Rows[0].ItemArray
                #endregion

                return ListA;
            }
            catch (Exception ex)
            {
                //Bitacora de errores XML
                //System.Common.Log.LogAnException(ex);
                return null;
            }
            finally
            {
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }

        public Asesoria[] GetCatValue()
        {
            int tipo = (Int16)DBAction.SELECT;
            CCL.ResourceAccess.Procedures.uspAsesoria spA = new ResourceAccess.Procedures.uspAsesoria();
            try
            {
                #region Consultar el listado 


                spA.UseTransaction = false;

                spA.Prepare(tipo);  // listar 

                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    Asesoria[] ListA = new Asesoria[ds.Tables[0].Rows.Count];
                    int i = 0;

                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Asesoria A = new Asesoria()
                        {
                            AsesoriaID = Int64.Parse(dr["AsesoriaID"] != null && dr["AsesoriaID"] != DBNull.Value ? dr["AsesoriaID"].ToString() : "00000000-0000-0000-0000-000000000000"),
                            Fecha = dr["Fecha"] != null && dr["Fecha"] != DBNull.Value ? UtileriasBL.GetDateValue(dr["Fecha"].ToString()) : DateTime.MinValue,
                            Nombre = dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"].ToString() : "",
                            PrimerApellido = dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"].ToString() : "",
                            SegundoApellido = dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"].ToString() : "",
                            GeneroID = Int16.Parse(dr["GeneroID"] != null && dr["GeneroID"] != DBNull.Value ? dr["GeneroID"].ToString() : "0"),
                            Descripcion = dr["Descripcion"] != null && dr["Descripcion"] != DBNull.Value ? dr["Descripcion"].ToString() : "",
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : DateTime.MinValue),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : DateTime.MinValue),
                        };

                        A.TipoAsesoria = new TipoAsesoria();
                        A.TipoAsesoria.TipoAsesoriaID = Convert.ToInt16(dr["TipoAsesoriaID"] != null && dr["TipoAsesoriaID"] != DBNull.Value ? dr["TipoAsesoriaID"] : 0);
                        A.TipoAsesoria.Nombre = Convert.ToString(dr["TipoAsesoria"] != null && dr["TipoAsesoria"] != DBNull.Value ? dr["TipoAsesoria"] : 0);

                        A.MotivoAsesoria = new MotivoAsesoria();
                        A.MotivoAsesoria.MotivoAsesoriaID = Convert.ToInt16(dr["MotivoAsesoriaID"] != null && dr["MotivoAsesoriaID"] != DBNull.Value ? dr["MotivoAsesoriaID"] : 0);
                        A.MotivoAsesoria.Nombre = Convert.ToString(dr["MotivoAsesoria"] != null && dr["MotivoAsesoria"] != DBNull.Value ? dr["MotivoAsesoria"] : 0);

                        A.RamaEmpresa = new RamaEmpresa();
                        A.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"] : 0);
                        A.RamaEmpresa.Nombre = Convert.ToString(dr["RamaEmpresa"] != null && dr["RamaEmpresa"] != DBNull.Value ? dr["RamaEmpresa"] : 0);

                        A.GiroEmpresa = new GiroEmpresa();
                        A.GiroEmpresa.GiroEmpresaID = Convert.ToInt16(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"] : 0);
                        A.GiroEmpresa.Nombre = Convert.ToString(dr["GiroEmpresa"] != null && dr["GiroEmpresa"] != DBNull.Value ? dr["GiroEmpresa"] : 0);

                        A.Sede = new Sede();
                        A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                        A.Sede.Nombre = Convert.ToString(dr["Sede"] != null && dr["Sede"] != DBNull.Value ? dr["Sede"] : 0);

                        ListA[i] = A;

                        i += 1;
                    }

                    return ListA;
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
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }

            }
        }

        public Asesoria[] GetAsesoriaBuscar(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin, string SedeID, string TipoAsesoriaID, string MotivoAsesoriaID, string Tipo)
        {
            int tipo = (Int16)DBAction.BUSCAR_SEGUNDA;

            CCL.ResourceAccess.Procedures.uspAsesoria spA = new ResourceAccess.Procedures.uspAsesoria();

            try
            {
                #region Consultar el listado 
                DateTime FechaInicio = new DateTime(Int16.Parse(AnioInicio), Int16.Parse(MesInicio), Int16.Parse(DiaInicio), 0, 0, 1);
                DateTime FechaFin = new DateTime(Int16.Parse(AnioFin), Int16.Parse(MesFin), Int16.Parse(DiaFin), 23, 59, 59);
                SedeID = SedeID != "0" ? SedeID : null;
                TipoAsesoriaID = TipoAsesoriaID != "0" ? TipoAsesoriaID : null;
                MotivoAsesoriaID = MotivoAsesoriaID != "0" ? MotivoAsesoriaID : null;
                spA.UseTransaction = false;
                spA.Prepare(tipo, Convert.ToDateTime(FechaInicio), Convert.ToDateTime(FechaFin), SedeID, TipoAsesoriaID, MotivoAsesoriaID, Convert.ToInt16(Tipo), 1);
                System.Data.DataSet ds = spA.ToDataSet();
                spA.CloseConnection();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Asesoria[] ListA = new Asesoria[ds.Tables[0].Rows.Count];
                    int i = 0;
                    foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
                    {
                        Asesoria A = new Asesoria()
                        {
                            AsesoriaID = Convert.ToInt64(dr["AsesoriaID"] != null && dr["AsesoriaID"] != DBNull.Value ? dr["AsesoriaID"] : 0),
                            Fecha = Convert.ToDateTime(dr["Fecha"] != null && dr["Fecha"] != DBNull.Value ? dr["Fecha"] : DateTime.MinValue),
                            Nombre = Convert.ToString(dr["Nombre"] != null && dr["Nombre"] != DBNull.Value ? dr["Nombre"] : ""),
                            PrimerApellido = Convert.ToString(dr["PrimerApellido"] != null && dr["PrimerApellido"] != DBNull.Value ? dr["PrimerApellido"] : ""),
                            SegundoApellido = Convert.ToString(dr["SegundoApellido"] != null && dr["SegundoApellido"] != DBNull.Value ? dr["SegundoApellido"] : ""),
                            GeneroID = Convert.ToInt16(dr["GeneroID"] != null && dr["GeneroID"] != DBNull.Value ? dr["GeneroID"] : 0),
                            Descripcion = Convert.ToString(dr["Descripcion"] != null && dr["Descripcion"] != DBNull.Value ? dr["Descripcion"] : ""),
                            Activo = Convert.ToInt16(dr["Activo"] != null && dr["Activo"] != DBNull.Value ? dr["Activo"] : 0),
                            UsuarioCaptura = Convert.ToString(dr["UsuarioCaptura"] != null && dr["UsuarioCaptura"] != DBNull.Value ? dr["UsuarioCaptura"] : ""),
                            FechaCaptura = Convert.ToDateTime(dr["FechaCaptura"] != null && dr["FechaCaptura"] != DBNull.Value ? dr["FechaCaptura"] : "01/01/1900 00:00:00"),
                            UsuarioModifico = Convert.ToString(dr["UsuarioModifico"] != null && dr["UsuarioModifico"] != DBNull.Value ? dr["UsuarioModifico"] : ""),
                            FechaModifico = Convert.ToDateTime(dr["FechaModifico"] != null && dr["FechaModifico"] != DBNull.Value ? dr["FechaModifico"] : "01/01/1900 00:00:00"),
                            //UsrCaptura = Convert.ToString(dr["UsrCaptura"] != null && dr["UsrCaptura"] != DBNull.Value ? dr["UsrCaptura"] : ""),
                            //UsrModifico = Convert.ToString(dr["UsrModifico"] != null && dr["UsrModifico"] != DBNull.Value ? dr["UsrModifico"] : ""),

                        };
                        try
                        {
                            A.TipoAsesoria = new TipoAsesoria();
                            A.TipoAsesoria.TipoAsesoriaID = Convert.ToInt16(dr["TipoAsesoriaID"] != null && dr["TipoAsesoriaID"] != DBNull.Value ? dr["TipoAsesoriaID"] : 0);
                            A.TipoAsesoria.Nombre = Convert.ToString(dr["TipoAsesoriaNombre"] != null && dr["TipoAsesoriaNombre"] != DBNull.Value ? dr["TipoAsesoriaNombre"] : "");

                            A.MotivoAsesoria = new MotivoAsesoria();
                            A.MotivoAsesoria.MotivoAsesoriaID = Convert.ToInt16(dr["MotivoAsesoriaID"] != null && dr["MotivoAsesoriaID"] != DBNull.Value ? dr["MotivoAsesoriaID"] : 0);
                            A.MotivoAsesoria.Nombre = Convert.ToString(dr["MotivoAsesoriaNombre"] != null && dr["MotivoAsesoriaNombre"] != DBNull.Value ? dr["MotivoAsesoriaNombre"] : "");

                            A.Sede = new Sede();
                            A.Sede.SedeID = Convert.ToInt16(dr["SedeID"] != null && dr["SedeID"] != DBNull.Value ? dr["SedeID"] : 0);
                            A.Sede.Nombre = Convert.ToString(dr["SedeNombre"] != null && dr["SedeNombre"] != DBNull.Value ? dr["SedeNombre"] : "");


                            A.RamaEmpresa = new RamaEmpresa();
                            A.RamaEmpresa.RamaEmpresaID = Convert.ToInt16(dr["RamaEmpresaID"] != null && dr["RamaEmpresaID"] != DBNull.Value ? dr["RamaEmpresaID"] : 0);
                            A.RamaEmpresa.Nombre = Convert.ToString(dr["RamaEmpresaNombre"] != null && dr["RamaEmpresaNombre"] != DBNull.Value ? dr["RamaEmpresaNombre"] : "");

                            A.GiroEmpresa = new GiroEmpresa();
                            A.GiroEmpresa.GiroEmpresaID = Convert.ToInt16(dr["GiroEmpresaID"] != null && dr["GiroEmpresaID"] != DBNull.Value ? dr["GiroEmpresaID"] : 0);
                            A.GiroEmpresa.Nombre = Convert.ToString(dr["GiroEmpresaNombre"] != null && dr["GiroEmpresaNombre"] != DBNull.Value ? dr["GiroEmpresaNombre"] : "");

                            A.Excepcion = new Excepcion();
                            A.Excepcion.ExcepcionID = Convert.ToInt16(dr["ExcepcionID"] != null && dr["ExcepcionID"] != DBNull.Value ? dr["ExcepcionID"] : 0);
                            A.Excepcion.Nombre = Convert.ToString(dr["ExcepcionNombre"] != null && dr["ExcepcionNombre"] != DBNull.Value ? dr["ExcepcionNombre"] : "");
                        }
                        catch (Exception ex)
                        {
                        }
                        ListA[i] = A;
                        i += 1;
                    }
                    #endregion
                    return ListA;
                }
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
                if (spA != null)
                {
                    spA.CloseConnection();
                    System.Data.SqlClient.SqlConnection.ClearAllPools();
                    spA.Dispose();
                }
            }
        }


        public Int64 AddEntity(Asesoria asesoria)
        {
            bool result = false;
            Int64 ResultID = 0; // Int64.Parse("0");
            ResourceAccess.Procedures.uspAsesoria spA = new ResourceAccess.Procedures.uspAsesoria();

            if (asesoria != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;
                try
                {
                    int action = (Int16)DBAction.INSERT;
                    //  tran = CCL.ResourceAccess.Transaction.BeginTransaction();


                    spA.UseTransaction = false; // true;
                    //spA.ActiveTransaction = tran;
                    spA.Prepare(action, null,
                        asesoria.TipoAsesoria != null ? asesoria.TipoAsesoria.TipoAsesoriaID : 0,
                        asesoria.MotivoAsesoria != null ? asesoria.MotivoAsesoria.MotivoAsesoriaID : 0,
                        asesoria.Sede != null ? asesoria.Sede.SedeID : 0,
                        asesoria.Fecha,
                        asesoria.RamaEmpresa != null ? asesoria.RamaEmpresa.RamaEmpresaID : 0,
                        asesoria.GiroEmpresa != null ? asesoria.GiroEmpresa.GiroEmpresaID : 0,
                        asesoria.Excepcion != null ? asesoria.Excepcion.ExcepcionID : 0,
                        asesoria.Nombre, asesoria.PrimerApellido, asesoria.SegundoApellido, asesoria.GeneroID,
                        asesoria.Descripcion,
                        asesoria.UsuarioCaptura, DateTime.Now, asesoria.UsuarioModifico, DateTime.Now, asesoria.Activo);

                    spA.Execute();

                    ResultID = Int64.Parse(spA.Parameters["ResultID"].Value.ToString());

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
                    if (spA != null)
                    {
                        spA.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spA.Dispose();
                    }

                }
            }
            return ResultID;
        }


        public bool UpdateEntity(Asesoria asesoria)
        {
            bool result = false;
            ResourceAccess.Procedures.uspAsesoria spA = new ResourceAccess.Procedures.uspAsesoria();

            if (asesoria != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.UPDATE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spA.UseTransaction = false; // true;
                    //spA.ActiveTransaction = tran;
                    spA.Prepare(action, null,
                        asesoria.TipoAsesoria != null ? asesoria.TipoAsesoria.TipoAsesoriaID : 0,
                        asesoria.MotivoAsesoria != null ? asesoria.MotivoAsesoria.MotivoAsesoriaID : 0,
                        asesoria.Sede != null ? asesoria.Sede.SedeID : 0,
                        asesoria.Fecha,
                        asesoria.RamaEmpresa != null ? asesoria.RamaEmpresa.RamaEmpresaID : 0,
                        asesoria.GiroEmpresa != null ? asesoria.GiroEmpresa.GiroEmpresaID : 0,
                        asesoria.Excepcion != null ? asesoria.Excepcion.ExcepcionID : 0,
                        asesoria.Nombre, asesoria.PrimerApellido, asesoria.SegundoApellido, asesoria.GeneroID,
                        asesoria.Descripcion,
                        asesoria.UsuarioCaptura, DateTime.Now, asesoria.UsuarioModifico, DateTime.Now, asesoria.Activo);

                    spA.Execute();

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
                    if (spA != null)
                    {
                        spA.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spA.Dispose();
                    }

                }
            }
            return result;
        }

        public bool DeleteLogicEntity(Asesoria asesoria)
        {
            bool result = false;
            ResourceAccess.Procedures.uspAsesoria spA = new ResourceAccess.Procedures.uspAsesoria();
            if (asesoria != null)
            {
                //System.Data.SqlClient.SqlTransaction tran = null;

                try
                {
                    int action = (Int16)DBAction.DELETE;
                    //tran = CCL.ResourceAccess.Transaction.BeginTransaction();

                    spA.UseTransaction = false;   // true;
                    //spA.ActiveTransaction = tran;
                    spA.Prepare(action, asesoria.AsesoriaID, asesoria.UsuarioModifico, DateTime.Now, 0);
                    spA.Execute();
                    spA.CloseConnection();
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
                    if (spA != null)
                    {
                        spA.CloseConnection();
                        System.Data.SqlClient.SqlConnection.ClearAllPools();
                        spA.Dispose();
                    }

                }
            }
            return result;
        }



    }
}
