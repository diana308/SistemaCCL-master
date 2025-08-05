using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("Solicitante/v1")]
    public class SolicitanteController : ApiController
    {
        // GET: Solicitante
        [System.Web.Http.HttpGet]
        [Route("GetSolicitanteCatalog")]
        public HttpResponseMessage GetSolicitanteCatalog()
        {
            SolicitanteBL objItem = new SolicitanteBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetSolicitanteCatValue")]
        public HttpResponseMessage GetCatValue()
        {
            SolicitanteBL obj = new SolicitanteBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        [System.Web.Http.HttpGet]
        [Route("GetSolicitanteCatalogByID/{SolicitudID}")]
        public HttpResponseMessage GetSolicitanteCatalogByID(string SolicitudID)
        {
            SolicitanteBL objItem = new SolicitanteBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetSolicitanteBySolID(SolicitudID));
        }

        [HttpPost]
        [Route("AddSolicitante")]
        public HttpResponseMessage AddSolicitante(SolicitanteBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }


        [HttpPost]
        [Route("UpdateSolicitante")]
        public HttpResponseMessage UpdateSolicitante(SolicitanteBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.UpdateEntity(objItem));
        }



        [HttpPost]
        [Route("DeleteLogicSolicitante")]
        public HttpResponseMessage DeleteLogicSolicitante(SolicitanteBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.DeleteEntity(objItem));
        }
    }
}