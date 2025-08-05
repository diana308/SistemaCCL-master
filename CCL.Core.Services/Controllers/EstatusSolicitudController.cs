using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Net;
using System.Net.Http;

//using System.Web.Http.Cors;

using CCL.BusinessLogic;
//using System.Web.Mvc;

namespace CCL.Core.Services.Controllers
{
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
    [System.Web.Http.RoutePrefix("EstatusSolicitud/v1")]
    public class EstatusSolicitudController : ApiController
    {
        // GET: EstatusSolicitud
        [HttpGet]
        [Route("GetEstatusSolicitudCatalog")]
        public HttpResponseMessage GetEstatusSolicitudCatalog()
        {
            EstatusSolicitudBL objItem = new EstatusSolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }
        [HttpPost]
        [Route("AddEstatusSolicitud")]
        public HttpResponseMessage AddEstatusSolicitud(EstatusSolicitudBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }
        [HttpPost]
        [Route("UpdateEstatusSolicitud")]
        public HttpResponseMessage UpdateEstatusSolicitud(EstatusSolicitudBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }
        [HttpPost]
        [Route("DeleteLogicEstatusSolicitud")]
        public HttpResponseMessage DeleteLogicEstatusSolicitud(EstatusSolicitudBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}