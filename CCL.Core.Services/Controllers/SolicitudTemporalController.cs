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
    [System.Web.Http.RoutePrefix("SolicitudTemporal/v1")]
    public class SolicitudTemporalController : ApiController
    {
        // GET: Buzon
        [HttpGet]
        [Route("GetSolicitudTemporalCatalog/")]
        public HttpResponseMessage GetSolicitudTemporalCatalog()
        {
            SolicitudTemporalBL obj = new SolicitudTemporalBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        //[HttpGet]
        //[Route("GetSolicitudTemporalCatalogBySolID/{SolID}/{EstatusSolicitudTemporal}")]
        //public HttpResponseMessage GetSolicitudTemporalCatalogBySolID(string SolID, string EstatusSolicitudTemporal)
        //{
        //    SolicitudTemporalBL obj = new SolicitudTemporalBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogBySolID(SolID, EstatusSolicitudTemporal));
        //}


        //[HttpGet]
        //[Route("GetSolicitudTemporalBySolID/{SolID}/{EstatusSolicitudTemporal}")]
        //public HttpResponseMessage GetSolicitudTemporalBySolID(string SolID, string EstatusSolicitudTemporal)
        //{
        //    SolicitudTemporalBL obj = new SolicitudTemporalBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetSolicitudTemporalBySolID(SolID, EstatusSolicitudTemporal));
        //}

        //[HttpGet]
        //[Route("GetListSolicitudTemporalBySolID/{SolID}")]
        //public HttpResponseMessage GetListSolicitudTemporalBySolID(string SolID)
        //{
        //    SolicitudTemporalBL obj = new SolicitudTemporalBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetListSolicitudTemporalBySolID(SolID));
        //}

        //[HttpGet]
        //[Route("GetSolicitudTemporalBySolIDCons/{SolID}/{Consecutivo}")]
        //public HttpResponseMessage GetSolicitudTemporalBySolIDCons(string SolID, Int16 Consecutivo)
        //{
        //    SolicitudTemporalBL obj = new SolicitudTemporalBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetSolicitudTemporalBySolIDCons(SolID, Consecutivo));
        //}

        //[HttpGet]
        //[Route("GetListSolicitudTemporalByAudID/{AudID}")]
        //public HttpResponseMessage GetListSolicitudTemporalByAudID(string AudID)
        //{
        //    SolicitudTemporalBL obj = new SolicitudTemporalBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetListSolicitudTemporalByAudID(AudID));
        //}

        //[HttpGet]
        //[Route("GetCatalogByFechaSede/{Anio}/{Mes}/{Dia}/{SalaID}/{SedeID}/{Activo}")]
        //public HttpResponseMessage GetCatalogByFechaSede(string Anio, string Mes, string Dia, string SalaID, string SedeID, bool Activo)
        //{
        //    SolicitudTemporalBL obj = new SolicitudTemporalBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogByFecha(Anio, Mes, Dia, SalaID, SedeID, Activo));
        //}

        //[HttpGet]
        //[Route("GetSolicitudTemporalByFechaHoraSedeSala/{Anio}/{Mes}/{Dia}/{Hora}/{Minuto}/{SalaID}/{SedeID}/{Activo}")]
        //public HttpResponseMessage GetSolicitudTemporalByFechaHoraSedeSala(string Anio, string Mes, string Dia, string Hora, string Minuto, string SalaID, string SedeID, bool Activo)
        //{
        //    SolicitudTemporalBL obj = new SolicitudTemporalBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetSolicitudTemporalByFechaHoraSedeSala(Anio, Mes, Dia, Hora, Minuto, SalaID, SedeID, Activo));
        //}

        //[HttpGet]
        //[Route("GetSolicitudTemporalCatalogBySalaSede/{SalaID}/{SedeID}/{Activo}")]
        //public HttpResponseMessage GetSolicitudTemporalCatalogBySalaSede(string SalaID, string SedeID, string Activo)
        //{
        //    SolicitudTemporalBL obj = new SolicitudTemporalBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogBySalaSede(SalaID, SedeID, Activo));
        //}

        [HttpPost]
        [Route("AddSolicitudTemporal")]
        public HttpResponseMessage AddSolicitudTemporal(SolicitudTemporalBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }

        [HttpPost]
        [Route("UpdateSolicitudTemporal")]
        public HttpResponseMessage UpdateSolicitudTemporal(SolicitudTemporalBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }

        [HttpPost]
        [Route("DeleteLogicSolicitudTemporal")]
        public HttpResponseMessage DeleteLogicSolicitudTemporal(SolicitudTemporalBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }
    }
}