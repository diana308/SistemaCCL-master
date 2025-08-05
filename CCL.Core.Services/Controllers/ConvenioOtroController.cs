using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("ConvenioOtro/v1")]
    public class ConvenioOtroController : ApiController
    {
        [HttpGet]
        [Route("GetConvenioOtroCatalog")]
        public HttpResponseMessage GetConvenioOtroCatalog()
        {
            ConvenioBL objItem = new ConvenioBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetConvenioOtroCatValue")]
        public HttpResponseMessage GetConvenioOtroCatValue()
        {
            ConvenioBL obj = new ConvenioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }


        [HttpGet]
        [Route("GetConvOtroByConvID/{ConvenioID}")]
        public HttpResponseMessage GetConvOtroByConvID(string ConvenioID)
        {
            ConvenioOtroBL objItem = new ConvenioOtroBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetConvOtroByConvID(ConvenioID));
        }

        [HttpGet]
        [Route("GetConvOtroArrayByConvID/{ConvenioID}")]
        public HttpResponseMessage GetConvOtroArrayByConvID(string ConvenioID)
        {
            ConvenioOtroBL objItem = new ConvenioOtroBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetConvOtroArrayByConvID(ConvenioID));
        }

        [HttpGet]
        [Route("GetConvOtroByOtroID/{ConvenioOtroID}")]
        public HttpResponseMessage GetConvOtroByOtroID(string ConvenioOtroID)
        {
            ConvenioOtroBL objItem = new ConvenioOtroBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetConvOtroByOtroID(ConvenioOtroID));
        }

        [HttpPost]
        [Route("AddConvenioOtro")]
        public HttpResponseMessage AddConvenioOtro(ConvenioOtroBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateConvenioOtro")]
        public HttpResponseMessage UpdateConvenioOtro(ConvenioOtroBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicConvenio")]
        public HttpResponseMessage DeleteLogicConvenio(ConvenioOtroBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }

    }
}
