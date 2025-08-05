using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using CCL.BusinessLogic;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("Entidad/v1")]
    public class EntidadController : ApiController
    {
        [HttpGet]
        [Route("GetEntidadCatalog")]
        public HttpResponseMessage GetEntidadCatalog()
        {
            EntidadBL obj = new EntidadBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetEntidadCatValue")]
        public HttpResponseMessage GetEntidadCatValue()
        {
            EntidadBL obj = new EntidadBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

     

        [HttpPost]
        [Route("AddEntidad")]
        public HttpResponseMessage AddMunicipio(EntidadBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }


        [HttpPost]
        [Route("UpdateEntidad")]
        public HttpResponseMessage UpdateEntidad(EntidadBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }



        [HttpPost]
        [Route("DeleteLogicEntidad")]
        public HttpResponseMessage DeleteLogicEntidad(EntidadBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }
    }
}
