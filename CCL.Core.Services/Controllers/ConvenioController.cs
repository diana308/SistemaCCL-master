using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("Convenio/v1")]
    public class ConvenioController : ApiController
    {
        [HttpGet]
        [Route("GetConvenioCatalog")]
        public HttpResponseMessage GetConvenioCatalog()
        {
            ConvenioBL objItem = new ConvenioBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetConvenioCatValue")]
        public HttpResponseMessage GetConvenioCatValue()
        {
            ConvenioBL obj = new ConvenioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        //GetConvenioBySolID
        [HttpGet]
        [Route("GetConvenioBySolID/{SolicitudID}")]
        public HttpResponseMessage GetConvenioBySolID(string SolicitudID)
        {
            ConvenioBL objItem = new ConvenioBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetConvenioBySolID(SolicitudID));
        }

        [HttpPost]
        [Route("AddConvenio")]
        public HttpResponseMessage AddConvenio(ConvenioBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateConvenio")]
        public HttpResponseMessage UpdateConvenio(ConvenioBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicConvenio")]
        public HttpResponseMessage DeleteLogicConvenio(ConvenioBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}
