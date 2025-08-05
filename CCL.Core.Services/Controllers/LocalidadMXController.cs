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
    [System.Web.Http.RoutePrefix("LocalidadMX/v1")]
    public class LocalidadMXController : ApiController
    {
        [HttpGet]
        [Route("GetLocalidadCatalog")]
        public HttpResponseMessage GetLocalidadCatalog()
        {
            LocalidadBL obj = new LocalidadBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetLocalidadCatValue")]
        public HttpResponseMessage GetLocalidadCatValue()
        {
            LocalidadBL obj = new LocalidadBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        [HttpGet]
        [Route("GetLocalidadByEntMun/{entidadID}/{municipioID}")]
        public HttpResponseMessage GetLocalidadByEntMun(string entidadID, string municipioID)
        {
            LocalidadBL obj = new LocalidadBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetLocalidadByEntMun(entidadID, municipioID));
        }

        [HttpGet]
        [Route("GetLocalidadByNombre/{entidadID}/{municipioID}/{Nombre}")]
        public HttpResponseMessage GetLocalidadByNombre(string entidadID, string municipioID, string Nombre)
        {
            LocalidadBL obj = new LocalidadBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetLocalidadByNombre(entidadID, municipioID, Nombre));
        }

        [HttpGet]
        [Route("GetLocalidadByEntMunArray/{entidadID}/{municipioID}")]
        public HttpResponseMessage GetLocalidadByEntMunArray(string entidadID, string municipioID)
        {
            LocalidadBL obj = new LocalidadBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetLocalidadByEntMunArray(entidadID, municipioID));
        }

        [HttpPost]
        [Route("AddLocalidad")]
        public HttpResponseMessage AddPersona(LocalidadBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }


        [HttpPost]
        [Route("UpdateLocalidad")]
        public HttpResponseMessage UpdateLocalidad(LocalidadBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }



        [HttpPost]
        [Route("DeleteLogicLocalidad")]
        public HttpResponseMessage DeleteLogicLocalidad(LocalidadBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }

    }
}