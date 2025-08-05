using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Net;
using System.Net.Http;
using CCL.BusinessLogic;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("Excepcion/v1")]
    public class ExcepcionController : ApiController
    {
        [HttpGet]
        [Route("GetExcepcionCatalog")]
        public HttpResponseMessage GetExcepcionCatalog()
        {
            ExcepcionBL obj = new ExcepcionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetExcepcionCatValue")]
        public HttpResponseMessage GetExcepcionCatValue()
        {
            ExcepcionBL obj = new ExcepcionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        //[HttpGet]
        //[Route("GetExcepcionByRFC/{rfc}")]
        //public HttpResponseMessage GetEmpresaByRFC(string rfc)
        //{
        //    ExcepcionBL obj = new ExcepcionBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetEmpresaByRFC(rfc));
        //}

        [HttpPost]
        [Route("AddExcepcion")]
        public HttpResponseMessage AddEmpresa(ExcepcionBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }


        [HttpPost]
        [Route("UpdateExcepcion")]
        public HttpResponseMessage UpdateExcepcion(ExcepcionBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }



        [HttpPost]
        [Route("DeleteLogicExcepcion")]
        public HttpResponseMessage DeleteLogicExcepcion(ExcepcionBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }

    }
}