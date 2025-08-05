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
    [System.Web.Http.RoutePrefix("NoLabora/v1")]
    public class NoLaboraController : ApiController
    {
        // GET: NoLabora
        [HttpGet]
        [Route("GetNoLaboraCatalog")]
        public HttpResponseMessage GetNoLaboraCatalog()
        {
            NoLaboraBL obj = new NoLaboraBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetNoLaboraByID/{NoLaboraID}")]   ///{ID}
        public HttpResponseMessage GetNoLaboraByID(string NoLaboraID)
        {
            NoLaboraBL obj = new NoLaboraBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEntityByID(NoLaboraID));
        }

        [HttpGet]
        [Route("GetEntityByConciliadorID/{ConciliadorID}/{Anio}/{Mes}/{Dia}/{Activo}")]   ///{ID}
        public HttpResponseMessage GetEntityByConciliadorID(short ConciliadorID,short Anio, short Mes, short Dia, short Activo )
        {
            NoLaboraBL obj = new NoLaboraBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEntityByConciliadorID(ConciliadorID, Anio, Mes, Dia, Activo ));
        }

        [HttpPost]
        [Route("AddNoLabora")]
        public HttpResponseMessage AddNoLabora(NoLaboraBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }

        [HttpPost]
        [Route("UpdateNoLabora")]
        public HttpResponseMessage UpdateNoLabora(NoLaboraBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }

        [HttpPost]
        [Route("DeleteLogicNoLabora")]
        public HttpResponseMessage DeleteLogicNoLabora(NoLaboraBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }


    }

}