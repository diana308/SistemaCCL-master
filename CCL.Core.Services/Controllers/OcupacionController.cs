
using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("Ocupacion/v1")]
    public class OcupacionController : ApiController
    {
        [HttpGet]
        [Route("GetOcupacionCatalog")]
        public HttpResponseMessage GetOcupacionCatalog()
        {
            OcupacionBL objItem = new OcupacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetOcupacionCatValue")]
        public HttpResponseMessage GetOcupacionCatValue()
        {
            OcupacionBL objItem = new OcupacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatValue());
        }

        [HttpPost]
        [Route("AddOcupacion")]
        public HttpResponseMessage AddOcupacion(OcupacionBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateOcupacion")]
        public HttpResponseMessage UpdateOcupacion(OcupacionBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicOcupacion")]
        public HttpResponseMessage DeleteLogicOcupacion(OcupacionBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}
