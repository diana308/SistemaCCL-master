using System;
using System.Collections.Generic;
using System.Linq;

using System.Web.Http;
using System.Net;
using System.Net.Http;

//using System.Web.Http.Cors;

using CCL.BusinessLogic;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("TipoConvenio/v1")]
    public class TipoConvenioController : ApiController
    {
        [HttpGet]
        [Route("GetTipoConvenioCatalog")]
        public HttpResponseMessage GetTipoConvenioCatalog()
        {
            TipoConvenioBL objItem = new TipoConvenioBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }


        [HttpGet]
        [Route("GetTipoConvenioCatValue")]
        public HttpResponseMessage GetTipoConvenioCatValue()
        {
            TipoConvenioBL objItem = new TipoConvenioBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatValue());
        }

        [HttpPost]
        [Route("AddTipoConvenio")]
        public HttpResponseMessage AddTipoConvenio(TipoConvenioBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }
        [HttpPost]
        [Route("UpdateTipoConvenio")]
        public HttpResponseMessage UpdateTipoConvenio(TipoConvenioBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }
        [HttpPost]
        [Route("DeleteLogicTipoConvenio")]
        public HttpResponseMessage DeleteLogicTipoConvenio(TipoConvenioBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}
