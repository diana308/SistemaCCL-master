using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("ConvenioCheque/v1")]
    public class ConvenioChequeController : ApiController
    {
        [HttpGet]
        [Route("GetConvenioChequeCatalog")]
        public HttpResponseMessage GetConvenioChequeCatalog()
        {
            ConvenioBL objItem = new ConvenioBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetConvenioChequeCatValue")]
        public HttpResponseMessage GetConvenioChequeCatValue()
        {
            ConvenioBL obj = new ConvenioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        //GetConvenioByConvID
        [HttpGet]
        [Route("GetConvChequeByConvID/{ConvenioID}")]
        public HttpResponseMessage GetConvChequeByConvID(string ConvenioID)
        {
            ConvenioChequeBL objItem = new ConvenioChequeBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetConvChequeByConvID(ConvenioID));
        }


        [HttpPost]
        [Route("AddConvenioCheque")]
        public HttpResponseMessage AddConvenioCheque(ConvenioChequeBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateConvenioCheque")]
        public HttpResponseMessage UpdateConvenioCheque(ConvenioChequeBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicConvenio")]
        public HttpResponseMessage DeleteLogicConvenio(ConvenioChequeBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}
