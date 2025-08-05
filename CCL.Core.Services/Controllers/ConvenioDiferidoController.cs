using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("ConvenioDiferido/v1")]
    public class ConvenioDiferidoController : ApiController
    {
        [HttpGet]
        [Route("GetConvenioDiferidoCatalog")]
        public HttpResponseMessage GetConvenioDiferidoCatalog()
        {
            ConvenioBL objItem = new ConvenioBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetConvenioDiferidoCatValue")]
        public HttpResponseMessage GetConvenioDiferidoCatValue()
        {
            ConvenioBL obj = new ConvenioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }


        [HttpGet]
        [Route("GetConvDiferidoByConvID/{ConvenioID}")]
        public HttpResponseMessage GetConvDiferidoByConvID(string ConvenioID)
        {
            ConvenioDiferidoBL objItem = new ConvenioDiferidoBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetConvDiferidoByConvID(ConvenioID));
        }

        [HttpGet]
        [Route("GetConvDiferidoArrayByConvID/{ConvenioID}")]
        public HttpResponseMessage GetConvDiferidoArrayByConvID(string ConvenioID)
        {
            ConvenioDiferidoBL objItem = new ConvenioDiferidoBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetConvDiferidoArrayByConvID(ConvenioID));
        }

        [HttpGet]
        [Route("GetConvDiferidoByDifID/{ConvenioDifID}")]
        public HttpResponseMessage GetConvDiferidoByDifID(string ConvenioDifID)
        {
            ConvenioDiferidoBL objItem = new ConvenioDiferidoBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetConvDiferidoByDifID(ConvenioDifID));
        }

        [HttpPost]
        [Route("AddConvenioDiferido")]
        public HttpResponseMessage AddConvenioDiferido(ConvenioDiferidoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateConvenioDiferido")]
        public HttpResponseMessage UpdateConvenioDiferido(ConvenioDiferidoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicConvenio")]
        public HttpResponseMessage DeleteLogicConvenio(ConvenioDiferidoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}
