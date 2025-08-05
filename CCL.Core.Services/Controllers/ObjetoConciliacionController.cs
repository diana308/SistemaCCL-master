using System;
using System.Collections.Generic;
using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("ObjetoConciliacion/v1")]
    public class ObjetoConciliacionController : ApiController
    {
        [HttpGet]
        [Route("GetObjetoConciliacionCatalog")]
        public HttpResponseMessage GetObjetoConciliacionCatalog()
        {
            ObjetoConciliacionBL objItem = new ObjetoConciliacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetObjetoConciliacionActivo/{Activo}")]
        public HttpResponseMessage GetObjetoConciliacionActivo(string Activo)
        {
            ObjetoConciliacionBL objItem = new ObjetoConciliacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetObjetoConciliacionActivo(Activo));

        }
        [HttpGet]
        [Route("GetObjetoConciliacionCatValue")]
        public HttpResponseMessage GetObjetoConciliacionCatValue()
        {
            ObjetoConciliacionBL objItem = new ObjetoConciliacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatValue());
        }


        [HttpPost]
        [Route("AddObjetoConciliacion")]
        public HttpResponseMessage AddObjetoConciliacion(ObjetoConciliacionBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateObjetoConciliacion")]
        public HttpResponseMessage UpdateMotivoNoConciliacion(ObjetoConciliacionBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicObjetoConciliacion")]
        public HttpResponseMessage DeleteLogicObjetoConciliacion(ObjetoConciliacionBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}
