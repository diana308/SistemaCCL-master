using System;
using System.Collections.Generic;
using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("MotivoAsesoria/v1")]
    public class MotivoAsesoriaController : ApiController
    {
        [HttpGet]
        [Route("GetMotivoAsesoriaCatalog")]
        public HttpResponseMessage GetMotivoAsesoriaCatalog()
        {
            MotivoAsesoriaBL objItem = new MotivoAsesoriaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetMotivoAsesoriaCatValue")]
        public HttpResponseMessage GetMotivoAsesoriaCatValue()
        {
            MotivoAsesoriaBL objItem = new MotivoAsesoriaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatValue());
        }


        [HttpPost]
        [Route("AddMotivoAsesoria")]
        public HttpResponseMessage AddMotivoAsesoria(MotivoAsesoriaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateMotivoAsesoria")]
        public HttpResponseMessage UpdateMotivoAsesoria(MotivoAsesoriaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicMotivoAsesoria")]
        public HttpResponseMessage DeleteLogicMotivoAsesoria(MotivoAsesoriaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }

    }
}
