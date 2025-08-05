using System;
using System.Collections.Generic;
using System.Linq;

using System.Web.Http;
using System.Net;
using System.Net.Http;

using CCL.BusinessLogic;

namespace CCL.Core.Services.Controllers
{
    [RoutePrefix("GrupoVulnerable/v1")]
    public class GrupoVulnerableController : ApiController
    {
        // GET: GrupoVulnerable

        [HttpGet]
        [Route("GetGpoVulnerableCatalog")]
        public HttpResponseMessage GetGpoVulnerableCatalog()
        {
            GrupoVulnerableBL obj = new GrupoVulnerableBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetGpoVulnerableCatValue")]
        public HttpResponseMessage GetGpoVulnerableCatValue()
        {
            GrupoVulnerableBL obj = new GrupoVulnerableBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

    }
}