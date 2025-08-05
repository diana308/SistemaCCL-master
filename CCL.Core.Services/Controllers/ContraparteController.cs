using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("Contraparte/v1")]
    public class ContraparteController : ApiController
    {
        [HttpGet]
        [Route("GetContraparteCatalog")]
        public HttpResponseMessage GetContraparteCatalog()
        {
            ContraparteBL objItem = new ContraparteBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetContraparteCatValue")]
        public HttpResponseMessage GetContraparteCatValue()
        {
            ContraparteBL obj = new ContraparteBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        [HttpGet]
        [Route("GetContraparteBySolID/{SolicitudID}")]
        public HttpResponseMessage GetContraparteBySolID(string SolicitudID)
        {
            ContraparteBL obj = new ContraparteBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogContraparteBySolID(SolicitudID ));
        }

        [HttpPost]
        [Route("AddContraparte")]
        public HttpResponseMessage AddContraparte(ContraparteBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateContraparte")]
        public HttpResponseMessage UpdateContraparte(ContraparteBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }
        
        [HttpPost]
        [Route("DeleteLogicContraparte")]
        public HttpResponseMessage DeleteLogicContraparte(ContraparteBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateContraparteValidadoID")]
        public HttpResponseMessage UpdateContraparteValidadoID(ContraparteBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntityContraparteValidadoID(objItem));
        }
    }
}