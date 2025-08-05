using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("Parametro/v1")]
    public class ParametroController : ApiController
    {
        [HttpGet]
        [Route("GetParametroCatalog")]
        public HttpResponseMessage GetParametroCatalog()
        {
            ParametroBL obj = new ParametroBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetParametroSede/{sede}")]
        public HttpResponseMessage GetParametroSede(string sede)
        {
            ParametroBL obj = new ParametroBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetParametroSede(sede));
        }

        [HttpGet]
        [Route("GetParametroCatValue")]
        public HttpResponseMessage GetParametroCatValue()
        {
            ParametroBL obj = new ParametroBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }


        [HttpPost]
        [Route("AddParametro")]
        public HttpResponseMessage AddParametro(ParametroBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }


        [HttpPost]
        [Route("UpdateParametro")]
        public HttpResponseMessage UpdateParametro(ParametroBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }



        [HttpPost]
        [Route("DeleteLogicParametro")]
        public HttpResponseMessage DeleteLogicParametro(ParametroBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }


    }
}