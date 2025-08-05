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
    [RoutePrefix("Pais/v1")]
    public class PaisController : ApiController
    {
        [HttpGet]
        [Route("GetPaisCatalog")]
        public HttpResponseMessage GetPaisCatalog()
        {
            PaisBL obj = new PaisBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }
    }
}