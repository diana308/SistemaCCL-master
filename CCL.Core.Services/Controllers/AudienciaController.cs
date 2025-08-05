using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Net;
using System.Net.Http;
using CCL.BusinessLogic;


namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("Audiencia/v1")]
    public class AudienciaController : ApiController
    {
        // GET: Buzon
        [HttpGet]
        [Route("GetAudienciaCatalog/")]
//        [DisabledRequestSizeLimit]
        public HttpResponseMessage GetAudienciaCatalog()
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetAudienciaCatalogSedeActivo/{SedeID}/{Activo}")]
        public HttpResponseMessage GetAudienciaCatalogSedeActivo(Int16 SedeID, Int16 Activo)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogSedeActivo(SedeID,Activo));
        }

        [HttpGet]
        [Route("GetAudienciaCatalogBySolID/{SolID}/{EstatusAudiencia}")]
        public HttpResponseMessage GetAudienciaCatalogBySolID(string SolID, string EstatusAudiencia)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogBySolID(SolID, EstatusAudiencia));
        }

        
        [HttpGet]
        [Route("GetAudienciaBySolID/{SolID}/{EstatusAudiencia}")]
        public HttpResponseMessage GetAudienciaBySolID(string SolID, string EstatusAudiencia)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetAudienciaBySolID(SolID, EstatusAudiencia));
        }

        [HttpGet]
        [Route("GetListAudienciaBySolID/{SolID}")]
        public HttpResponseMessage GetListAudienciaBySolID(string SolID)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetListAudienciaBySolID(SolID));
        }

        [HttpGet]
        [Route("GetAudienciaMaxBySolID/{SolID}")]
        public HttpResponseMessage GetAudienciaMaxBySolID(string SolID)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetAudienciaMaxBySolID(SolID));
        }

        ///NUEVO 18 DE FEB
        ///Si activas, recuperar solo activas y no canceladas
        ///Si inactivas, recuperar inactivas y canceladas
        [HttpGet]
        [Route("GetListAudienciaActivasBySolID/{SolID}/{Activo}")]
        public HttpResponseMessage GetListAudienciaActivasBySolID(string SolID, string Activo)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetListAudienciaActivasBySolID(SolID, Activo));
        }

        [HttpGet]
        [Route("GetAudienciaBySolIDCons/{SolID}/{Consecutivo}")]
        public HttpResponseMessage GetAudienciaBySolIDCons(string SolID, Int16 Consecutivo)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetAudienciaBySolIDCons(SolID,Consecutivo));
        }

        [HttpGet]
        [Route("GetListAudienciaByAudID/{AudID}")]
        public HttpResponseMessage GetListAudienciaByAudID(string AudID)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetListAudienciaByAudID(AudID));
        }

        [HttpGet]
        [Route("GetAudienciaByAudID/{AudID}")]
        public HttpResponseMessage GetAudienciaByAudID(string AudID)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetAudienciaByAudID(AudID));
        }

        [HttpGet]
        [Route("GetCatalogByFechaSede/{Anio}/{Mes}/{Dia}/{SalaID}/{SedeID}/{Activo}")]
        public HttpResponseMessage GetCatalogByFechaSede(string Anio, string Mes, string Dia, string SalaID, string SedeID, bool Activo)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogByFecha(Anio, Mes, Dia, SalaID, SedeID, Activo));
        }

        //GetCatalogByFechaConciliadorSede
        [HttpGet]
        [Route("GetCatalogByFechaConciliadorSede/{Anio}/{Mes}/{Dia}/{ConciliadorID}/{SedeID}/{Activo}")]
        public HttpResponseMessage GetCatalogByFechaConciliadorSede(string Anio, string Mes, string Dia, string ConciliadorID, string SedeID, bool Activo)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogByFechaConciliador(Anio, Mes, Dia, ConciliadorID, SedeID, Activo));
        }

        [HttpGet]
        [Route("GetCatalogByFechaIniSede/{Anio}/{Mes}/{Dia}/{SedeID}/{Activo}")]
        public HttpResponseMessage GetCatalogByFechaIniSede(string Anio, string Mes, string Dia,  string SedeID, bool Activo)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogByFechaIniSede(Anio, Mes, Dia,  SedeID, Activo));
        }

        [HttpGet]
        [Route("GetCatalogByFechaManSede/{Anio}/{Mes}/{Dia}/{SalaID}/{SedeID}/{Activo}")]
        public HttpResponseMessage GetCatalogByFechaManSede(string Anio, string Mes, string Dia, string SalaID, string SedeID, bool Activo)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogByFechaManual(Anio, Mes, Dia, SalaID, SedeID, Activo));
        }

        [HttpGet]
        [Route("GetCatalogByFechaManualSede/{Anio}/{Mes}/{Dia}/{SedeID}/{Activo}")]
        public HttpResponseMessage GetCatalogByFechaManualSede(string Anio, string Mes, string Dia,  string SedeID, bool Activo)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogByFechaManualSede(Anio, Mes, Dia,  SedeID, Activo));
        }

        [HttpGet]
        [Route("GetAudienciaByFechaHoraSedeSala/{Anio}/{Mes}/{Dia}/{Hora}/{Minuto}/{SalaID}/{SedeID}/{Activo}")]
        public HttpResponseMessage GetAudienciaByFechaHoraSedeSala(string Anio, string Mes, string Dia, string Hora, string Minuto, string SalaID, string SedeID, bool Activo)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetAudienciaByFechaHoraSedeSala(Anio, Mes, Dia, Hora, Minuto, SalaID, SedeID, Activo));
        }

        [HttpGet]
        [Route("GetAudienciaByFechaHoraManualSedeSala/{Anio}/{Mes}/{Dia}/{Hora}/{Minuto}/{SalaID}/{SedeID}/{Activo}")]
        public HttpResponseMessage GetAudienciaByFechaHoraManualSedeSala(string Anio, string Mes, string Dia, string Hora, string Minuto, string SalaID, string SedeID, bool Activo)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetAudienciaByFechaHoraManualSedeSala(Anio, Mes, Dia, Hora, Minuto, SalaID, SedeID, Activo));
        }

        [HttpGet]
        [Route("GetAudienciaCatalogBySalaSede/{SalaID}/{SedeID}/{Activo}")]
        public HttpResponseMessage GetAudienciaCatalogBySalaSede(string SalaID, string SedeID, string Activo)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogBySalaSede(SalaID, SedeID, Activo));
        }

        [HttpGet]
        [Route("GetAudienciaBuscar/{AnioInicio}/{MesInicio}/{DiaInicio}/{AnioFin}/{MesFin}/{DiaFin}/{EstatusAudienciaID}/{SedeID}/{SalaAudID}/{Tipo}/{ConciliadorID}")]
        public HttpResponseMessage GetAudienciaBuscar(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin, string EstatusAudienciaID, string SedeID, string SalaAudID, string Tipo, string ConciliadorID)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetAudienciaBuscar(AnioInicio, MesInicio, DiaInicio, AnioFin, MesFin, DiaFin, EstatusAudienciaID, SedeID, SalaAudID, Tipo, ConciliadorID));
        }

        [HttpGet]
        [Route("GetAudienciaBoletin/{AnioInicio}/{MesInicio}/{DiaInicio}/{AnioFin}/{MesFin}/{DiaFin}/{EstatusAudienciaID}/{SedeID}/{SalaAudID}/{Tipo}/{ConciliadorID}")]
        public HttpResponseMessage GetAudienciaBoletin(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin, string EstatusAudienciaID, string SedeID, string SalaAudID, string Tipo, string ConciliadorID)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetAudienciaBoletin(AnioInicio, MesInicio, DiaInicio, AnioFin, MesFin, DiaFin, EstatusAudienciaID, SedeID, SalaAudID, Tipo, ConciliadorID));
        }

        [HttpGet]
        [Route("GetCatalogByNumeroExpediente/{NumeroExpediente}")]
        public HttpResponseMessage GetCatalogByNumeroExpediente(string NumeroExpediente)
        {
            AudienciaBL obj = new AudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogByNumeroExpediente(NumeroExpediente));
        }


        [HttpPost]
        [Route("AddAudiencia")]
        public HttpResponseMessage AddAudiencia(AudienciaBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }

        [HttpPost]
        [Route("UpdateDigAcuseEntity")]
        public HttpResponseMessage UpdateDigAcuseEntity(AudienciaBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateDigAcuseEntity(obj));
        }


        [HttpPost]
        [Route("UpdateAudiencia")]
        public HttpResponseMessage UpdateAudiencia(AudienciaBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }

        [HttpPost]
        [Route("UpdateAudienciaCita")]
        public HttpResponseMessage UpdateAudienciaCita(AudienciaBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntityCita(obj));
        }

        [HttpPost]
        [Route("UpdateAudienciaEstatus")]
        public HttpResponseMessage UpdateAudienciaEstatus(AudienciaBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateAudienciaEstatus(obj));
        }

        [HttpPost]
        [Route("DeleteLogicAudiencia")]
        public HttpResponseMessage DeleteLogicAudiencia(AudienciaBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }





    }
}