using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("PrecapturaSolicitud/v1")]

    //SolicitudController
    public class PrecapturaSolicitudController : ApiController
    {
        // GET: Solicitud
        // GET: TipoSujeto
        [System.Web.Http.HttpGet]
        [Route("GetPrecapturaSolicitudCatalog")]
        public HttpResponseMessage GetPrecapturaSolicitudCatalog()
        {
            SolicitudBL objItem = new SolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [System.Web.Http.HttpGet]
        [Route("GetPrecapturaSolCatalogBySede/{SedeID}")]
        public HttpResponseMessage GetCatalogBySede(string SedeID)
        {
            SolicitudBL objItem = new SolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalogBySede(SedeID));
        }

        [HttpGet]
        [Route("GetPrecapturaSolicitudCatValue")]
        public HttpResponseMessage GetCatValue()
        {
            SolicitudBL obj = new SolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        [HttpGet]
        [Route("GetPrecapturaSolicitudByID/{SolicitudID}")]
        public HttpResponseMessage GetPrecapturaSolicitudByID(string SolicitudID)
        {
            PrecapturaSolicitudBL obj = new PrecapturaSolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetPrecapturaSolicitudByID(SolicitudID));
        }

        [HttpGet]
        [Route("GetSolicitudByIDExp/{SolicitudID}/{NumeroExp}")]
        public HttpResponseMessage GetSolicitudByIDExp(string SolicitudID, string NumExp)
        {
            SolicitudBL obj = new SolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetSolicitudByIDNumExp(SolicitudID, NumExp));
        }

        [HttpGet]
        [Route("GetSolicitudBySolicitanteSede/{Clave}/{SedeID}")]
        public HttpResponseMessage GetSolicitudBySolicitanteSede(string Clave, string SedeID)
        {
            SolicitudBL obj = new SolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetSolicitudBySolicitanteSede(Clave, SedeID));
        }

        [HttpGet]
        [Route("GetSolicitudBySolicitanteNombreSede/{Clave}/{Nombre}/{PrimerApellido}/{SegundoApellido}/{SedeID}")]
        public HttpResponseMessage GetSolicitudBySolicitanteNombreSede(string Clave, string Nombre, string PrimerApellido, string SegundoApellido, string SedeID)
        {
            SolicitudBL obj = new SolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetSolicitudBySolicitanteNombreSede(Clave, Nombre, PrimerApellido, SegundoApellido, SedeID));
        }
        [HttpGet]
        [Route("GetSolicitudBuscar/{AnioInicio}/{MesInicio}/{DiaInicio}/{AnioFin}/{MesFin}/{DiaFin}/{EstatusSolicitudID}/{SedeID}/{SalaAudID}/{Tipo}/{Nombre}/{ConciliadorID}")]
        public HttpResponseMessage GetSolicitudBuscar(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin, string EstatusSolicitudID, string SedeID, string SalaAudID, string Tipo, string Nombre, string ConciliadorID)
        {
            SolicitudBL obj = new SolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetSolicitudBuscar(AnioInicio, MesInicio, DiaInicio, AnioFin, MesFin, DiaFin, EstatusSolicitudID, SedeID, SalaAudID, Tipo, Nombre, ConciliadorID));
        }

        [HttpPost]
        [Route("AddSolicitud")]
        public HttpResponseMessage AddSolicitud(SolicitudBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }


        [HttpPost]
        [Route("UpdateSolicitud")]
        public HttpResponseMessage UpdateSolicitud(SolicitudBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.UpdateEntity(objItem));
        }


        [HttpPost]
        [Route("UpdateEstatusSolicitud")]
        public HttpResponseMessage UpdateEstatusSolicitud(SolicitudBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.UpdateEstatusEntity(objItem));
        }

        [HttpPost]
        [Route("Delete")]
        public HttpResponseMessage Delete(SolicitudBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.DeleteEntity(objItem));
        }
    }
}