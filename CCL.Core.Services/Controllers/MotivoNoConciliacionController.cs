using System;
using System.Collections.Generic;
using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("MotivoNoConciliacion/v1")]
    public class MotivoNoConciliacionController : ApiController
    {
        [HttpGet]
        [Route("GetMotivoNoConciliacionCatalog")]
        public HttpResponseMessage GetMotivoNoConciliacionCatalog()
        {
            MotivoNoConciliacionBL objItem = new MotivoNoConciliacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetMotivoNoConciliacionActivo/{Activo}")]
        public HttpResponseMessage GetMotivoNoConciliacionActivo( string Activo)
        {
            MotivoNoConciliacionBL objItem = new MotivoNoConciliacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetMotivoNoConciliacionActivo(Activo));

        }
        [HttpGet]
        [Route("GetMotivoNoConciliacionCatValue")]
        public HttpResponseMessage GetMotivoNoConciliacionCatValue()
        {
            MotivoNoConciliacionBL objItem = new MotivoNoConciliacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatValue());
        }


        [HttpPost]
        [Route("AddMotivoNoConciliacion")]
        public HttpResponseMessage AddMotivoNoConciliacion(MotivoNoConciliacionBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateMotivoNoConciliacion")]
        public HttpResponseMessage UpdateMotivoNoConciliacion(MotivoNoConciliacionBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicMotivoNoConciliacion")]
        public HttpResponseMessage DeleteLogicMotivoNoConciliacion(MotivoNoConciliacionBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }

    }
}
