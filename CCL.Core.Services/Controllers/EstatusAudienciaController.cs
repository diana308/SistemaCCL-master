using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

using CCL.BusinessLogic;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("EstatusAudiencia/v1")]
    public class EstatusAudienciaController : ApiController
    {
        [HttpGet]
        [Route("GetEstatusAudienciaCatalog")]
        public HttpResponseMessage GetEstatusAudienciaCatalog()
        {
            EstatusAudienciaBL objItem = new EstatusAudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetEstatusAudienciaCatValue")]
        public HttpResponseMessage GetEstatusAudienciaCatValue()
        {
            EstatusAudienciaBL objItem = new EstatusAudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatValue());
        }
        [HttpGet]
        [Route("GetEstatusAudCatValuePorListar/{Listar}")]
        public HttpResponseMessage GetEstatusAudCatValuePorListar(bool Listar)
        {
            EstatusAudienciaBL objItem = new EstatusAudienciaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatValuePorListar(Listar));
        }

    }
}
