using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("CP/v1")]
    public class CPController : ApiController
    {
        // GET: CP
        [HttpGet]
        [Route("GetCPCatalog")]
        public HttpResponseMessage GetCPCatalog()
        {
            CPBL obj = new CPBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetCPCatValue")]
        public HttpResponseMessage GetCPCatValue()
        {
            CPBL obj = new CPBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        [HttpGet]
        [Route("GetColoniasByEdoMpio/{cveEstado}/{cveMunicipio}")]
        public HttpResponseMessage GetColoniasByEdoMpio(string cveEstado, string cveMunicipio)
        {
            CPBL obj = new CPBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetColoniasByEdoMpio(cveEstado, cveMunicipio));
        }

        [HttpGet]
        [Route("GetColoniasByCod/{cveEstado}/{cveMunicipio}/{codigo}")]
        public HttpResponseMessage GetColoniasByCod(string cveEstado, string cveMunicipio, string codigo)
        {
            CPBL obj = new CPBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetColoniasByCodigo(cveEstado, cveMunicipio, codigo));
        }

        [HttpGet]
        [Route("GetEntidadMpioByCP/{codigo}")]
        public HttpResponseMessage GetEntidadMpioByCP(string codigo)
        {
            CPBL obj = new CPBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEntidadMpioByCP(codigo));
        }

        [HttpGet]
        [Route("GetColoniasByCodArr/{cveEstado}/{cveMunicipio}/{codigo}")]
        public HttpResponseMessage GetColoniasByCodArr(string cveEstado, string cveMunicipio, string codigo)
        {
            CPBL obj = new CPBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetColoniasByCodigoArray(cveEstado, cveMunicipio, codigo));
        }

        [HttpGet]
        [Route("GetCodigosByColoniaArr/{cveEstado}/{cveMunicipio}/{colonia}")]
        public HttpResponseMessage GetCodigosByColoniaArr(string cveEstado, string cveMunicipio, string colonia)
        {
            CPBL obj = new CPBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCodigosByColoniaArr(cveEstado, cveMunicipio, colonia));
        }

        [HttpGet]
        [Route("GetColoniasByCodArr/{codigo}")]
        public HttpResponseMessage GetColoniasByCodArr(string codigo)
        {
            CPBL obj = new CPBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetColoniasByCodigoArray(codigo));
        }

        //[HttpPost]
        //[Route("AddCP")]
        //public HttpResponseMessage AddCP(CPBL obj)
        //{
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        //}


        [HttpPost]
        [Route("UpdateCP")]
        public HttpResponseMessage UpdateCP(DomicilioBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }



        [HttpPost]
        [Route("DeleteLogicCP")]
        public HttpResponseMessage DeleteLogicCP(CPBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }

    }
}