using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using CCL.BusinessLogic;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("RepresentanteSolicitud/v1")]
    public class RepresentanteSolicitudController : ApiController
    {
        [HttpGet]
        [Route("GetRepresentanteSolCatalog")]
        public HttpResponseMessage GetRepresentanteSolCatalog()
        {
            RepresentanteSolicitudBL obj = new RepresentanteSolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetRepresentanteSolCatValue")]
        public HttpResponseMessage GetRepresentanteSolCatValue()
        {
            RepresentanteSolicitudBL obj = new RepresentanteSolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        [HttpGet]
        [Route("GetRepresentanteBySolID/{SolicitudID}/{PerEmpID}/{Activo}")]
        public HttpResponseMessage GetRepresentanteBySolID(String SolicitudID, string PerEmpID, String Activo)
        {
            RepresentanteSolicitudBL obj = new RepresentanteSolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetRepBySolicitudID(SolicitudID, PerEmpID, Int16.Parse(Activo)));
        }

        [HttpPost]
        [Route("AddRepSolicitud")]
        public HttpResponseMessage AddRepresentante(RepresentanteSolicitudBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateRepSolicitud")]
        public HttpResponseMessage UpdateRepresentante(RepresentanteSolicitudBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicRepSol")]
        public HttpResponseMessage DeleteLogicRepSol(RepresentanteSolicitudBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }

    }
}
