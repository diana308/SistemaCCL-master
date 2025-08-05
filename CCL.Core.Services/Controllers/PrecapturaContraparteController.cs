using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("PrecapturaContraparte/v1")]
    public class PrecapturaContraparteController : ApiController
    {
        

        [HttpGet]
        [Route("GetContraparteBySolID/{SolicitudID}")]
        public HttpResponseMessage GetContraparteBySolID(string SolicitudID)
        {
            PrecapturaContraparteBL obj = new PrecapturaContraparteBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogContraparteBySolID(SolicitudID));
        }

        //[HttpPost]
        //[Route("AddContraparte")]
        //public HttpResponseMessage AddContraparte(ContraparteBL objItem)
        //{
        //    return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        //}

        //[HttpPost]
        //[Route("UpdateContraparte")]
        //public HttpResponseMessage UpdateContraparte(ContraparteBL objItem)
        //{
        //    return Request.CreateResponse(HttpStatusCode.OK,
        //    objItem.UpdateEntity(objItem));
        //}

        //[HttpPost]
        //[Route("DeleteLogicContraparte")]
        //public HttpResponseMessage DeleteLogicContraparte(ContraparteBL objItem)
        //{
        //    return Request.CreateResponse(HttpStatusCode.OK,
        //    objItem.DeleteLogicEntity(objItem));
        //}

        //[HttpPost]
        //[Route("UpdateContraparteValidadoID")]
        //public HttpResponseMessage UpdateContraparteValidadoID(ContraparteBL objItem)
        //{
        //    return Request.CreateResponse(HttpStatusCode.OK,
        //    objItem.UpdateEntityContraparteValidadoID(objItem));
        //}
    }
}