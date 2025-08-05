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
    [System.Web.Http.RoutePrefix("TipoVialidad/v1")]
    public class TipoVialidadController : ApiController
    {
        [HttpGet]
        [Route("GetTipoVialidadCatalog")]
        public HttpResponseMessage GetTipoVialidadCatalog()
        {
            TipoVialidadBL obj = new TipoVialidadBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetTipoVialidadCatValue")]
        public HttpResponseMessage GetTipoVialidadCatValue()
        {
            TipoVialidadBL obj = new TipoVialidadBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }


        [HttpGet]
        [Route("GetTipoVialidadByNombre/{TipoVialidad}")]
        public HttpResponseMessage GetTipoVialidadByNombre(string TipoVialidad)
        {
            TipoVialidadBL obj = new TipoVialidadBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetTipoVialidadByNombre(TipoVialidad));
        }


        [HttpPost]
        [Route("AddTipoVialidad")]
        public HttpResponseMessage AddPersona(TipoVialidadBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }


        [HttpPost]
        [Route("UpdateTipoVialidad")]
        public HttpResponseMessage UpdateTipoVialidad(TipoVialidadBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }



        [HttpPost]
        [Route("DeleteLogicTipoVialidad")]
        public HttpResponseMessage DeleteLogicTipoVialidad(TipoVialidadBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }
    }
}