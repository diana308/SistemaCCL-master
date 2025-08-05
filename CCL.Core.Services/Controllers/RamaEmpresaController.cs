using System;
using System.Collections.Generic;
using System.Linq;

using System.Web.Http;
using System.Net;
using System.Net.Http;

//using System.Web.Http.Cors;

using CCL.BusinessLogic;
//using System.Web.Mvc;

namespace CCL.Core.Services.Controllers
{
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
    [System.Web.Http.RoutePrefix("RamaEmpresa/v1")]
    public class RamaEmpresaController : ApiController
    {
        // GET: RamaEmpresa
        [HttpGet]
        [Route("GetRamaEmpresaCatalog")]
        public HttpResponseMessage GetRamaEmpresaCatalog()
        {
            RamaEmpresaBL objItem = new RamaEmpresaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }


        [HttpGet]
        [Route("GetRamaEmpresaByID/{RamaEmpresaID}")]
        public HttpResponseMessage GetRamaEmpresaByID(string RamaEmpresaID)
        {
            RamaEmpresaBL objItem = new RamaEmpresaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetRamaEmpresaByID(RamaEmpresaID));
        }

        [HttpPost]
        [Route("AddRamaEmpresa")]
        public HttpResponseMessage AddRamaEmpresa(RamaEmpresaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }
        [HttpPost]
        [Route("UpdateRamaEmpresa")]
        public HttpResponseMessage UpdateRamaEmpresa(RamaEmpresaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }
        [HttpPost]
        [Route("DeleteLogicRamaEmpresa")]
        public HttpResponseMessage DeleteLogicRamaEmpresa(RamaEmpresaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
        [HttpGet]
        [Route("GetRamaEmpresaCatValue")]
        public HttpResponseMessage GetRamaEmpresaCatValue()
        {
            RamaEmpresaBL objItem = new RamaEmpresaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatValue());
        }
    }
}