using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("NoConciliacion/v1")]
    public class NoConciliacionController : ApiController
    {
        //[HttpGet]
        //[Route("GetNoConciliacionCatalog")]
        //public HttpResponseMessage GetNoConciliacionCatalog()
        //{
        //    NoConciliacionBL objItem = new NoConciliacionBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        //}

        //[HttpGet]
        //[Route("GetContraparteCatValue")]
        //public HttpResponseMessage GetContraparteCatValue()
        //{
        //    ContraparteBL obj = new ContraparteBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        //}

        [HttpGet]
        [Route("GetNoConciliacionPorAudID/{AudienciaID}")]
        public HttpResponseMessage GetNoConciliacionPorAudID(string AudienciaID)
        {
            NoConciliacionBL objItem = new NoConciliacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetNoConciliacionPorAudID(AudienciaID));
        }

        [HttpPost]
        [Route("AddNoConciliacion")]
        public HttpResponseMessage AddNoConciliacion(NoConciliacionBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        
        [HttpPost]
        [Route("UpdateNoConciliacion")]
        public HttpResponseMessage UpdateNoConciliacion(NoConciliacionBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        //[HttpPost]
        //[Route("DeleteLogicContraparte")]
        //public HttpResponseMessage DeleteLogicContraparte(ContraparteBL objItem)
        //{
        //    return Request.CreateResponse(HttpStatusCode.OK,
        //    objItem.DeleteLogicEntity(objItem));
        //}



    }
}
