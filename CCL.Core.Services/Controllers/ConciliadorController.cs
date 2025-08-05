using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Net;
using System.Net.Http;
using CCL.BusinessLogic;

namespace CCL.Core.Services.Controllers
{
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
    [System.Web.Http.RoutePrefix("Conciliador/v1")]
    public class ConciliadorController : ApiController
    {
        // GET: Usuario
        [HttpGet]
        [Route("GetConciliadorCatalog")]
        public HttpResponseMessage GetConciliadorCatalog()
        {
            ConciliadorBL obj = new ConciliadorBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }


        [HttpGet]
        [Route("GetConciliadorCatValue")]
        public HttpResponseMessage GetConciliadorCatValue()
        {
            ConciliadorBL obj = new ConciliadorBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }


        [HttpGet]
        [Route("GetConciliadorBySede/{SedeID}")]
        public HttpResponseMessage GetConciliadorBySede(string SedeID)
        {
            ConciliadorBL obj = new ConciliadorBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetConciliadorArrayBySede(SedeID));
        }

        [HttpGet]
        [Route("GetConciliadorSinSalaActiva/{SedeID}")]
        public HttpResponseMessage GetConciliadorSinSalaActiva(string SedeID)
        {
            ConciliadorBL obj = new ConciliadorBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetConciliadorArraySinSalaActiva(SedeID));
        }

        [HttpGet]
        [Route("GetConciliadorByID/{ConciliadorID}")]
        public HttpResponseMessage GetConciliadorByID(string ConciliadorID)
        {
            ConciliadorBL obj = new ConciliadorBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEntityByID(ConciliadorID));
        }

        [HttpGet]
        [Route("GetConciliadorByUsuario/{UsuarioID}")]
        public HttpResponseMessage GetConciliadorByUsuario(string UsuarioID)
        {
            ConciliadorBL obj = new ConciliadorBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEntityByUsuario(UsuarioID));
        }


        [HttpPost]
        [Route("AddConciliador")]
        public HttpResponseMessage AddConciliador(ConciliadorBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }

        [HttpPost]
        [Route("UpdateConciliador")]
        public HttpResponseMessage UpdateConciliador(ConciliadorBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }

        [HttpPost]
        [Route("DeleteLogicConciliador")]
        public HttpResponseMessage DeleteLogicConciliador(ConciliadorBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }
    }
}