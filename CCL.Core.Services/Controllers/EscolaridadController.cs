
//using System.Web.Http.Cors;

using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
//using System.Web.Mvc;

namespace CCL.Core.Services.Controllers
{
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
    [System.Web.Http.RoutePrefix("Escolaridad/v1")]
    public class EscolaridadController : ApiController
    {
        // GET: Escolaridad
        [HttpGet]
        [Route("GetEscolaridadCatalog")]
        public HttpResponseMessage GetEscolaridadCatalog()
        {
            EscolaridadBL objItem = new EscolaridadBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetEscolaridadCatValue")]
        public HttpResponseMessage GetEscolaridadCatValue()
        {
            EscolaridadBL objItem = new EscolaridadBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatValue());
        }


        [HttpPost]
        [Route("AddEscolaridad")]
        public HttpResponseMessage AddEscolaridad(EscolaridadBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateEscolaridad")]
        public HttpResponseMessage UpdateEscolaridad(EscolaridadBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicEscolaridad")]
        public HttpResponseMessage DeleteLogicEscolaridad(EscolaridadBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
             
        }
    }
}