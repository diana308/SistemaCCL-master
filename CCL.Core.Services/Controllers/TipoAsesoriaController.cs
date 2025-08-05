using System;
using System.Collections.Generic;
using System.Linq;

using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("TipoAsesoria/v1")]
    public class TipoAsesoriaController : ApiController
    {
        [HttpGet]
        [Route("GetTipoAsesoriaCatalog")]
        public HttpResponseMessage GetEscolaridadCatalog()
        {
            TipoAsesoriaBL objItem = new TipoAsesoriaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetTipoAsesoriaCatValue")]
        public HttpResponseMessage GetTipoAsesoriaCatValue()
        {
            TipoAsesoriaBL objItem = new TipoAsesoriaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatValue());
        }


        [HttpPost]
        [Route("AddTipoAsesoria")]
        public HttpResponseMessage AddTipoAsesoria(TipoAsesoriaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateTipoAsesoria")]
        public HttpResponseMessage UpdateTipoAsesoria(TipoAsesoriaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicTipoAsesoria")]
        public HttpResponseMessage DeleteLogicTipoAsesoria(TipoAsesoriaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}
