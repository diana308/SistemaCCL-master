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
    [System.Web.Http.RoutePrefix("RegimenJuridico/v1")]
    public class RegimenJuridicoController : ApiController
    {
        // GET: RegimenJuridico
        [HttpGet]
        [Route("GetRegimenJuridicoCatalog")]
        public HttpResponseMessage GetRegimenJuridicoCatalog()
        {
            RegimenJuridicoBL obj = new RegimenJuridicoBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetRegimenJuridicoCatValue")]
        public HttpResponseMessage GetRegimenJuridicoCatValue()
        {
            RegimenJuridicoBL obj = new RegimenJuridicoBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }


        [HttpPost]
        [Route("AddRegimenJuridico")]
        public HttpResponseMessage AddRegimenJuridico(RegimenJuridicoBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }

        [HttpPost]
        [Route("UpdateRegimenJuridico")]
        public HttpResponseMessage UpdateRegimenJuridico(RegimenJuridicoBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }

        [HttpPost]
        [Route("DeleteLogicRegimenJuridico")]
        public HttpResponseMessage DeleteLogicRegimenJuridico(RegimenJuridicoBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }
    }
}