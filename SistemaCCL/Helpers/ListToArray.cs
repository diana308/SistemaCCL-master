using CCL.Core.BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CCL.BusinessLogic;

namespace SistemaCCL.Herpers
{
    public class ListToArray
    {
        public static async Task<SedeMunicipio[]> IniSedeMunicipio(string MunicipioID)
        {
            List<SedeMunicipio> SedeMunicipioList = new List<SedeMunicipio>();
            SedeMunicipio[] SedeMunicipioArr = new SedeMunicipio[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(MunicipioID))
                {
                    SedeMunicipioList = await JsonHttpClient.GetAsync<List<SedeMunicipio>>("api/SedeMunicipio");
                }
                else
                {
                    SedeMunicipioList = await JsonHttpClient.GetAsync<List<SedeMunicipio>>("api/SedeMunicipio/" + MunicipioID);
                }

                Array.Resize(ref SedeMunicipioArr, (SedeMunicipioList != null ? SedeMunicipioList.Count() : 0));
                SedeMunicipioArr = (SedeMunicipioList?.ToArray());
                return SedeMunicipioArr;
            }
            catch (Exception ex)
            {
                return SedeMunicipioArr;
            }
        }

        public static async Task<TipoSujeto[]> IniTipoSujeto(string TipoSujetoID)
        {
            List<TipoSujeto> TipoSujetoList = new List<TipoSujeto>();
            TipoSujeto[] TipoSujetoArr = new TipoSujeto[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(TipoSujetoID))
                {
                    TipoSujetoList = await JsonHttpClient.GetAsync<List<TipoSujeto>>("api/TipoSujeto");
                }
                else
                {
                    TipoSujetoList = await JsonHttpClient.GetAsync<List<TipoSujeto>>("api/TipoSujeto/ByTipoSujeto/" + TipoSujetoID);
                }

                Array.Resize(ref TipoSujetoArr, (TipoSujetoList != null ? TipoSujetoList.Count() : 0));
                TipoSujetoArr = (TipoSujetoList?.ToArray());
                return TipoSujetoArr;
            }
            catch (Exception ex)
            {
                return TipoSujetoArr;
            }
        }

        #region Persona
        public static async Task<Escolaridad[]> IniEscolaridad(string cpID)
        {
            List<Escolaridad> EscolaridadList = new List<Escolaridad>();
            Escolaridad[] EscolaridadArr = new Escolaridad[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(cpID))
                {
                    EscolaridadList = await JsonHttpClient.GetAsync<List<Escolaridad>>("api/Escolaridad");
                }
                else
                {
                    EscolaridadList = await JsonHttpClient.GetAsync<List<Escolaridad>>("api/Escolaridad/ByCP/" + cpID);
                }

                Array.Resize(ref EscolaridadArr, (EscolaridadList != null ? EscolaridadList.Count() : 0));
                EscolaridadArr = (EscolaridadList != null ? EscolaridadList.ToArray() : null);
                return EscolaridadArr;
            }
            catch (Exception ex)
            {
                return EscolaridadArr;
            }
        }
        public static async Task<Nacionalidad[]> IniNacionalidad(string cpID)
        {
            List<Nacionalidad> NacionalidadList = new List<Nacionalidad>();
            Nacionalidad[] NacionalidadArr = new Nacionalidad[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(cpID))
                {
                    NacionalidadList = await JsonHttpClient.GetAsync<List<Nacionalidad>>("api/Nacionalidad");
                }
                else
                {
                    NacionalidadList = await JsonHttpClient.GetAsync<List<Nacionalidad>>("api/Nacionalidad/ByCP/" + cpID);
                }

                Array.Resize(ref NacionalidadArr, (NacionalidadList != null ? NacionalidadList.Count() : 0));
                NacionalidadArr = (NacionalidadList != null ? NacionalidadList.ToArray() : null);
                return NacionalidadArr;
            }
            catch (Exception ex)
            {
                return NacionalidadArr;
            }
        }
        public static async Task<EstadoCivil[]> IniEstadoCivil(string cpID)
        {
            List<EstadoCivil> EstadoCivilList = new List<EstadoCivil>();
            EstadoCivil[] EstadoCivilArr = new EstadoCivil[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(cpID))
                {
                    EstadoCivilList = await JsonHttpClient.GetAsync<List<EstadoCivil>>("api/EstadoCivil");
                }
                else
                {
                    EstadoCivilList = await JsonHttpClient.GetAsync<List<EstadoCivil>>("api/EstadoCivil/ByCP/" + cpID);
                }

                Array.Resize(ref EstadoCivilArr, (EstadoCivilList != null ? EstadoCivilList.Count() : 0));
                EstadoCivilArr = (EstadoCivilList != null ? EstadoCivilList.ToArray() : null);
                return EstadoCivilArr;
            }
            catch (Exception ex)
            {
                return EstadoCivilArr;
            }
        }

        public static async Task<GrupoVulnerable[]> IniGrupoVulnerable(string cpID)
        {
            List<GrupoVulnerable> GrupoVulnerableList = new List<GrupoVulnerable>();
            GrupoVulnerable[] GrupoVulnerableArr = new GrupoVulnerable[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(cpID))
                {
                    GrupoVulnerableList = await JsonHttpClient.GetAsync<List<GrupoVulnerable>>("api/GrupoVulnerable");
                }
                else
                {
                    GrupoVulnerableList = await JsonHttpClient.GetAsync<List<GrupoVulnerable>>("api/GrupoVulnerable/ByCP/" + cpID);
                }

                Array.Resize(ref GrupoVulnerableArr, (GrupoVulnerableList != null ? GrupoVulnerableList.Count() : 0));
                GrupoVulnerableArr = (GrupoVulnerableList != null ? GrupoVulnerableList.ToArray() : null);
                return GrupoVulnerableArr;
            }
            catch (Exception ex)
            {
                return GrupoVulnerableArr;
            }
        }

        public static async Task<TipoIdentificacion[]> IniTipoIdentificacion(string cpID)
        {
            List<TipoIdentificacion> TipoIdentificacionList = new List<TipoIdentificacion>();
            TipoIdentificacion[] TipoIdentificacionArr = new TipoIdentificacion[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(cpID))
                {
                    TipoIdentificacionList = await JsonHttpClient.GetAsync<List<TipoIdentificacion>>("api/TipoIdentificacion");
                }
                else
                {
                    TipoIdentificacionList = await JsonHttpClient.GetAsync<List<TipoIdentificacion>>("api/TipoIdentificacion/ByCP/" + cpID);
                }

                Array.Resize(ref TipoIdentificacionArr, (TipoIdentificacionList != null ? TipoIdentificacionList.Count() : 0));
                TipoIdentificacionArr = (TipoIdentificacionList != null ? TipoIdentificacionList.ToArray() : null);
                return TipoIdentificacionArr;
            }
            catch (Exception ex)
            {
                return TipoIdentificacionArr;
            }
        }

        public static async Task<TipoIdentificacionEnLinea[]> IniTipoIdentificacionEnLinea(string cpID)
        {
            List<TipoIdentificacionEnLinea> TipoIdentificacionEnLineaList = new List<TipoIdentificacionEnLinea>();
            TipoIdentificacionEnLinea[] TipoIdentificacionEnLineaArr = new TipoIdentificacionEnLinea[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(cpID))
                {
                    TipoIdentificacionEnLineaList = await JsonHttpClient.GetAsync<List<TipoIdentificacionEnLinea>>("api/TipoIdentificacionEnLinea");
                }
                else
                {
                    TipoIdentificacionEnLineaList = await JsonHttpClient.GetAsync<List<TipoIdentificacionEnLinea>>("api/TipoIdentificacionEnLinea/ByCP/" + cpID);
                }

                Array.Resize(ref TipoIdentificacionEnLineaArr, (TipoIdentificacionEnLineaList != null ? TipoIdentificacionEnLineaList.Count() : 0));
                TipoIdentificacionEnLineaArr = (TipoIdentificacionEnLineaList != null ? TipoIdentificacionEnLineaList.ToArray() : null);
                return TipoIdentificacionEnLineaArr;
            }
            catch (Exception ex)
            {
                return TipoIdentificacionEnLineaArr;
            }
        }

        #endregion

        #region Domicilio
        public static async Task<CCL.Core.BusinessEntities.CP[]> IniCP(string codigo, string cveEstado, string municpioID)
        {
            List<CCL.Core.BusinessEntities.CP> CPList = new List<CCL.Core.BusinessEntities.CP>();
            CCL.Core.BusinessEntities.CP[] CPArr = new CCL.Core.BusinessEntities.CP[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(codigo) && string.IsNullOrEmpty(cveEstado) && string.IsNullOrEmpty(municpioID))
                {
                    CPList = await JsonHttpClient.GetAsync<List<CCL.Core.BusinessEntities.CP>>("api/CP");
                }
                else if (string.IsNullOrEmpty(codigo))
                {
                    CPList = await JsonHttpClient.GetAsync<List<CCL.Core.BusinessEntities.CP>>("api/CP/ByEntidadMunicipio/" + cveEstado + "/" + municpioID);
                }
                else
                {
                    CPList = await JsonHttpClient.GetAsync<List<CCL.Core.BusinessEntities.CP>>("api/CP/ByCP/" + codigo);
                }

                Array.Resize(ref CPArr, (CPList != null ? CPList.Count() : 0));
                CPArr = (CPList?.ToArray());
                return CPArr;
            }
            catch (Exception ex)
            {
                return CPArr;
            }
        }
        public static async Task<Entidad[]> IniEntidad(string cpID)
        {
            List<Entidad> EntidadList = new List<Entidad>();
            Entidad[] EntidadArr = Array.Empty<Entidad>();
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(cpID))
                {
                    EntidadList = await JsonHttpClient.GetAsync<List<Entidad>>("api/Entidad");
                }
                else
                {
                    EntidadList = await JsonHttpClient.GetAsync<List<Entidad>>("api/Entidad/ByCP/" + cpID);
                }

                Array.Resize(ref EntidadArr, (EntidadList != null ? EntidadList.Count() : 0));
                EntidadArr = (EntidadList?.ToArray());
                return EntidadArr;
            }
            catch (Exception ex)
            {
                return EntidadArr;
            }
        }


        public static async Task<Municipio[]> IniMunicipio(string entID)
        {
            List<Municipio> MunicipioList = new List<Municipio>();
            Municipio[] MunicipioArr = new Municipio[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(entID))
                {
                    MunicipioList = await JsonHttpClient.GetAsync<List<Municipio>>("api/Municipio");
                }
                else
                {
                    MunicipioList = await JsonHttpClient.GetAsync<List<Municipio>>("api/Municipio/GetMunicipioByEntidad/" + entID);
                }

                Array.Resize(ref MunicipioArr, (MunicipioList != null ? MunicipioList.Count() : 0));
                MunicipioArr = (MunicipioList != null ? MunicipioList.ToArray() : null);
                return MunicipioArr;
            }
            catch (Exception ex)
            {
                return MunicipioArr;
            }
        }

        public static async Task<Localidad[]> IniLocalidad(string LocalidadID)
        {
            List<Localidad> LocalidadList = new List<Localidad>();
            Localidad[] LocalidadArr = new Localidad[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(LocalidadID))
                {
                    LocalidadList = await JsonHttpClient.GetAsync<List<Localidad>>("api/Localidad");
                }
                else
                {
                    LocalidadList = await JsonHttpClient.GetAsync<List<Localidad>>("api/Localidad/ByLocalidad/" + LocalidadID);
                }

                Array.Resize(ref LocalidadArr, (LocalidadList != null ? LocalidadList.Count() : 0));
                LocalidadArr = (LocalidadList != null ? LocalidadList.ToArray() : null);
                return LocalidadArr;
            }
            catch (Exception ex)
            {
                return LocalidadArr;
            }
        }

        public static async Task<TipoVialidad[]> IniTipoVialidad(string TipoVialidadID)
        {
            List<TipoVialidad> TipoVialidadList = new List<TipoVialidad>();
            TipoVialidad[] TipoVialidadArr = new TipoVialidad[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(TipoVialidadID))
                {
                    TipoVialidadList = await JsonHttpClient.GetAsync<List<TipoVialidad>>("api/TipoVialidad");
                }
                else
                {
                    TipoVialidadList = await JsonHttpClient.GetAsync<List<TipoVialidad>>("api/TipoVialidad/ByTipoVialidad/" + TipoVialidadID);
                }

                Array.Resize(ref TipoVialidadArr, (TipoVialidadList != null ? TipoVialidadList.Count() : 0));
                TipoVialidadArr = (TipoVialidadList != null ? TipoVialidadList.ToArray() : null);
                return TipoVialidadArr;
            }
            catch (Exception ex)
            {
                return TipoVialidadArr;
            }
        }

        #endregion

        #region Conflicto
        public static async Task<TipoConflicto[]> IniTipoConflicto(string TipoConflictoID)
        {
            List<TipoConflicto> TipoConflictoList = new List<TipoConflicto>();
            TipoConflicto[] TipoConflictoArr = new TipoConflicto[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(TipoConflictoID))
                {
                    TipoConflictoList = await JsonHttpClient.GetAsync<List<TipoConflicto>>("api/TipoConflicto");
                }
                else
                {
                    TipoConflictoList = await JsonHttpClient.GetAsync<List<TipoConflicto>>("api/TipoConflicto/ByTipoConflicto/" + TipoConflictoID);
                }

                Array.Resize(ref TipoConflictoArr, (TipoConflictoList != null ? TipoConflictoList.Count() : 0));
                TipoConflictoArr = (TipoConflictoList != null ? TipoConflictoList.ToArray() : null);
                return TipoConflictoArr;
            }
            catch (Exception ex)
            {
                return TipoConflictoArr;
            }
        }

        public static async Task<Excepcion[]> IniExcepcion(string ExcepcionID)
        {
            List<Excepcion> ExcepcionList = new List<Excepcion>();
            Excepcion[] ExcepcionArr = new Excepcion[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(ExcepcionID))
                {
                    ExcepcionList = await JsonHttpClient.GetAsync<List<Excepcion>>("api/Excepcion");
                }
                else
                {
                    ExcepcionList = await JsonHttpClient.GetAsync<List<Excepcion>>("api/Excepcion/ByExcepcion/" + ExcepcionID);
                }

                Array.Resize(ref ExcepcionArr, (ExcepcionList != null ? ExcepcionList.Count() : 0));
                ExcepcionArr = (ExcepcionList != null ? ExcepcionList.ToArray() : null);
                return ExcepcionArr;
            }
            catch (Exception ex)
            {
                return ExcepcionArr;
            }
        }
        public static async Task<RamaEmpresa[]> IniRamaEmpresa(string RamaEmpresaID)
        {
            List<RamaEmpresa> RamaEmpresaList = new List<RamaEmpresa>();
            RamaEmpresa[] RamaEmpresaArr = new RamaEmpresa[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(RamaEmpresaID))
                {
                    RamaEmpresaList = await JsonHttpClient.GetAsync<List<RamaEmpresa>>("api/RamaEmpresa");
                }
                else
                {
                    RamaEmpresaList = await JsonHttpClient.GetAsync<List<RamaEmpresa>>("api/RamaEmpresa/ByRamaEmpresa/" + RamaEmpresaID);
                }

                Array.Resize(ref RamaEmpresaArr, (RamaEmpresaList != null ? RamaEmpresaList.Count() : 0));
                RamaEmpresaArr = (RamaEmpresaList != null ? RamaEmpresaList.ToArray() : null);
                return RamaEmpresaArr;
            }
            catch (Exception ex)
            {
                return RamaEmpresaArr;
            }
        }
        public static async Task<CCL.Core.BusinessEntities.GiroEmpresa[]> IniGiroEmpresa(string GiroEmpresaID, string RamaEmpresaID)
        {
            List<CCL.Core.BusinessEntities.GiroEmpresa> GiroEmpresaList = new List<CCL.Core.BusinessEntities.GiroEmpresa>();
            CCL.Core.BusinessEntities.GiroEmpresa[] GiroEmpresaArr = new CCL.Core.BusinessEntities.GiroEmpresa[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(GiroEmpresaID) && string.IsNullOrEmpty(RamaEmpresaID))
                {
                    GiroEmpresaList = await JsonHttpClient.GetAsync<List<CCL.Core.BusinessEntities.GiroEmpresa>>("api/GiroEmpresa");
                }
                else if (!string.IsNullOrEmpty(GiroEmpresaID))
                {
                    GiroEmpresaList = await JsonHttpClient.GetAsync<List<CCL.Core.BusinessEntities.GiroEmpresa>>("api/GiroEmpresa/ByGiroEmpresa/" + GiroEmpresaID);
                }
                else
                {
                    GiroEmpresaList = await JsonHttpClient.GetAsync<List<CCL.Core.BusinessEntities.GiroEmpresa>>("api/GiroEmpresa/ByRamaEmpresa/" + RamaEmpresaID);
                }

                Array.Resize(ref GiroEmpresaArr, (GiroEmpresaList != null ? GiroEmpresaList.Count() : 0));
                GiroEmpresaArr = (GiroEmpresaList != null ? GiroEmpresaList.ToArray() : null);
                return GiroEmpresaArr;
            }
            catch (Exception ex)
            {
                return GiroEmpresaArr;
            }
        }

        public static async Task<Ocupacion[]> IniOcupacion(string OcupacionID)
        {
            List<Ocupacion> OcupacionList = new List<Ocupacion>();
            Ocupacion[] OcupacionArr = new Ocupacion[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(OcupacionID))
                {
                    OcupacionList = await JsonHttpClient.GetAsync<List<Ocupacion>>("api/Ocupacion");
                }
                else
                {
                    OcupacionList = await JsonHttpClient.GetAsync<List<Ocupacion>>("api/Ocupacion/ByOcupacion/" + OcupacionID);
                }

                Array.Resize(ref OcupacionArr, (OcupacionList != null ? OcupacionList.Count() : 0));
                OcupacionArr = (OcupacionList != null ? OcupacionList.ToArray() : null);
                return OcupacionArr;
            }
            catch (Exception ex)
            {
                return OcupacionArr;
            }
        }


        #endregion
        public static async Task<RegimenJuridico[]> IniRegimenJuridico(string RegimenJuridicoID)
        {
            List<RegimenJuridico> RegimenJuridicoList = new List<RegimenJuridico>();
            RegimenJuridico[] RegimenJuridicoArr = new RegimenJuridico[] { };
            try
            {
                //Inicializar lista municipios
                if (string.IsNullOrEmpty(RegimenJuridicoID))
                {
                    RegimenJuridicoList = await JsonHttpClient.GetAsync<List<RegimenJuridico>>("api/RegimenJuridico");
                }
                else
                {
                    RegimenJuridicoList = await JsonHttpClient.GetAsync<List<RegimenJuridico>>("api/RegimenJuridico/ByOcupacion/" + RegimenJuridicoID);
                }

                Array.Resize(ref RegimenJuridicoArr, (RegimenJuridicoList != null ? RegimenJuridicoList.Count() : 0));
                RegimenJuridicoArr = (RegimenJuridicoList != null ? RegimenJuridicoList.ToArray() : null);
                return RegimenJuridicoArr;
            }
            catch (Exception ex)
            {
                return RegimenJuridicoArr;
            }
        }
    }
}


//public static async Task<Array> IniMunicipiook(List<object> lista)
//{
//    Municipio[] MunArr = new Municipio[] { };
//    return MunArr;
//}