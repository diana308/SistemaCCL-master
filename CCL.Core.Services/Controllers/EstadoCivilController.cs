using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System;
using System.Collections.Generic;
using System.Linq;


namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("EstadoCivil/v1")]
    public class EstadoCivilController : ApiController
    {
        [HttpGet]
        [Route("GetEstadoCivilCatalog")]
        public HttpResponseMessage GetEstadoCivilCatalog()
        {
            EstadoCivilBL objItem = new EstadoCivilBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetEscolaridadCatValue")]
        public HttpResponseMessage GetEscolaridadCatValue()
        {
            EstadoCivilBL objItem = new EstadoCivilBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatValue());
        }
    }
}
