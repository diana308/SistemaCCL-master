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
    [System.Web.Http.RoutePrefix("GiroEmpresa/v1")]
    public class GiroEmpresaController : ApiController
    {
        // GET: GiroEmpresa
        [HttpGet]
        [Route("GetGiroEmpresaCatalog")]
        public HttpResponseMessage GetGiroEmpresaCatalog()
        {
            GiroEmpresaBL obj = new GiroEmpresaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetGiroEmpresaCatalogByRama/{RamaID}")]
        public HttpResponseMessage GetGiroEmpresaCatalogByRama(string RamaID)
        {
            GiroEmpresaBL obj = new GiroEmpresaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValueByRama(RamaID));
        }

        [HttpGet]
        [Route("GetGiroEmpresaCatalogByRamaGiro/{RamaID}/{GiroID}")]
        public HttpResponseMessage GetGiroEmpresaCatalogByRamaGiro(string RamaID, string GiroID)
        {
            GiroEmpresaBL obj = new GiroEmpresaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValueByRamaGiro(RamaID, GiroID));
        }

        [HttpGet]
        [Route("GetGiroEmpresaByID/{GiroID}")]
        public HttpResponseMessage GetGiroEmpresaByID(string GiroID)
        {
            GiroEmpresaBL obj = new GiroEmpresaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValueByRamaGiro(null, GiroID));
        }

        [HttpPost]
        [Route("AddGiroEmpresa")]
        public HttpResponseMessage AddGiroEmpresa(GiroEmpresaBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }

        /*
        [HttpGet]
        [Route("GetUsuarioByID/{ID}")]
        public HttpResponseMessage GetUsuarioByID(Guid ID)
        {
            UsuarioBL objItem = new UsuarioBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetEntityByGUID(ID));
        }

        */


        [HttpPost]
        [Route("UpdateGiroEmpresa")]
        public HttpResponseMessage UpdateGiroEmpresa(GiroEmpresaBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }



        [HttpPost]
        [Route("DeleteLogicGiroEmpresa")]
        public HttpResponseMessage DeleteLogicGiroEmpresa(GiroEmpresaBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }


    }

}