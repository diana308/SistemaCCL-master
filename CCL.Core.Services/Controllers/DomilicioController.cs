using System;
using CCL.BusinessLogic;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Net;
using System.Net.Http;


namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("Domicilio/v1")]
    public class DomicilioController : ApiController
    {
        [HttpGet]
        [Route("GetDomicilioCatalog")]
        public HttpResponseMessage GetDomicilioCatalog()
        {
            DomicilioBL obj = new BusinessLogic.DomicilioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetDomicilioCatValue")]
        public HttpResponseMessage GetDomicilioCatValue()
        {
            DomicilioBL obj = new DomicilioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        [HttpGet]
        [Route("GetDomicilioByIDCP/{domicilioID}/{cp}")]
        public HttpResponseMessage GetDomicilioByIDCP(Int64 domicilioID, string cp)
        {
            DomicilioBL obj = new DomicilioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetDomicilioByCP(domicilioID, cp));
        }

        [HttpGet]
        [Route("GetDomicilioByAll/{LocalidadID}/{TipoVialidadID}/{CP}/{Calle}/{Colonia}/{NumExt}/{NumInt}")]
        public HttpResponseMessage GetDomicilioByAll(string LocalidadID, Int64 TipoVialidadID, string CP, string Calle, string Colonia, string NumExt, string NumInt)
        {
            DomicilioBL obj = new DomicilioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetDomicilioByAll(LocalidadID,TipoVialidadID, CP, Calle, Colonia, NumExt, NumInt));
        }

        [HttpGet]
        [Route("GetDomicilioByID/{domicilioID}")]
        public HttpResponseMessage GetDomicilioByID(Int64 domicilioID)
        {
            DomicilioBL obj = new DomicilioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetDomicilioByID(domicilioID));
        }

        [HttpPost]
        [Route("AddDomicilio")]
        public HttpResponseMessage AddDomicilio(DomicilioBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }


        [HttpPost]
        [Route("UpdateDomicilio")]
        public HttpResponseMessage UpdateDomicilio(DomicilioBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }



        [HttpPost]
        [Route("DeleteLogicDomicilio")]
        public HttpResponseMessage DeleteLogicDomicilio(DomicilioBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }

    }
}