using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [RoutePrefix("ConvenioEspecie/v1")]
    public class ConvenioEspecieController : ApiController
    {
        [HttpGet]
        [Route("GetConvenioEspecieCatalog")]
        public HttpResponseMessage GetConvenioEspecieCatalog()
        {
            ConvenioBL objItem = new ConvenioBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetConvenioEspecieCatValue")]
        public HttpResponseMessage GetConvenioEspecieCatValue()
        {
            ConvenioBL obj = new ConvenioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }


        [HttpGet]
        [Route("GetConvEspecieByConvID/{ConvenioID}")]
        public HttpResponseMessage GetConvEspecieByConvID(string ConvenioID)
        {
            ConvenioEspecieBL objItem = new ConvenioEspecieBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetConvEspecieByConvID(ConvenioID));
        }

        [HttpGet]
        [Route("GetConvEspecieArrayByConvID/{ConvenioID}")]
        public HttpResponseMessage GetConvEspecieArrayByConvID(string ConvenioID)
        {
            ConvenioEspecieBL objItem = new ConvenioEspecieBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetConvEspecieArrayByConvID(ConvenioID));
        }

        [HttpGet]
        [Route("GetConvEspecieByEspID/{ConvenioEspID}")]
        public HttpResponseMessage GetConvEspecieByEspID(string ConvenioEspID)
        {
            ConvenioEspecieBL objItem = new ConvenioEspecieBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetConvEspecieByEspID(ConvenioEspID));
        }

        [HttpPost]
        [Route("AddConvenioEspecie")]
        public HttpResponseMessage AddConvenioEspecie(ConvenioEspecieBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateConvenioEspecie")]
        public HttpResponseMessage UpdateConvenioEspecie(ConvenioEspecieBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicConvenio")]
        public HttpResponseMessage DeleteLogicConvenio(ConvenioEspecieBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }

    }
}
