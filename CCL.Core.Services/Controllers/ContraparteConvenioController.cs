using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("ContraparteConvenio/v1")]
    public class ContraparteConvenioController : ApiController
    {
        [HttpGet]
        [Route("GetContraparteConvenioCatalog")]
        public HttpResponseMessage GetContraparteConvenioCatalog()
        {
            ContraparteConvenioBL objItem = new ContraparteConvenioBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetContraparteConvenioCatValue")]
        public HttpResponseMessage GetContraparteConvenioCatValue()
        {
            ContraparteConvenioBL obj = new ContraparteConvenioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        //GetConvenioByConvID
        [HttpGet]
        [Route("GetContraConvByConvID/{ConvenioID}")]
        public HttpResponseMessage GetContraConvByConvID(string ConvenioID)
        {
            ContraparteConvenioBL objItem = new ContraparteConvenioBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetContraConvByConvID(ConvenioID));
        }

        [HttpGet]
        [Route("GetContraConvByConvIDConVal/{ConvenioID}/{ContraValidadoID}")]
        public HttpResponseMessage GetContraConvByConvIDConVal(string ConvenioID, string ContraValidadoID)
        {
            ContraparteConvenioBL objItem = new ContraparteConvenioBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetContraConvByConvIDConVal(ConvenioID, ContraValidadoID));
        }

        [HttpPost]
        [Route("AddContraConvenio")]
        public HttpResponseMessage AddContraConvenio(ContraparteConvenioBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateContraConvenio")]
        public HttpResponseMessage UpdateContraConvenio(ContraparteConvenioBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicContraConvenio")]
        public HttpResponseMessage DeleteLogicContraConvenio(ContraparteConvenioBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}
