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
    [RoutePrefix("Nacionalidad/v1")]
    public class NacionalidadController : ApiController
    {
        [HttpGet]
        [Route("GetNacionalidadCatalog")]
        public HttpResponseMessage GetNacionalidadCatalog()
        {
            NacionalidadBL obj = new NacionalidadBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetNacionalidadCatValue")]
        public HttpResponseMessage GetNacionalidadCatValue()
        {
            NacionalidadBL obj = new NacionalidadBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }
    }
}