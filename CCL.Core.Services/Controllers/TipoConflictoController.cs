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
    [System.Web.Http.RoutePrefix("TipoConflicto/v1")]
    public class TipoConflictoController : ApiController
    {
        // GET: TipoConflicto
        [HttpGet]
        [Route("GetTipoConflictoCatalog")]
        public HttpResponseMessage GetTipoConflictoCatalog()
        {
            TipoConflictoBL objItem = new TipoConflictoBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }


        [HttpGet]
        [Route("GetTipoConflictoCatValue")]
        public HttpResponseMessage GetTipoConflictoCatValue()
        {
            TipoConflictoBL objItem = new TipoConflictoBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatValue());
        }

        [HttpGet]
        [Route("GetTipoConflictoActivos/{Activo}")]
        public HttpResponseMessage GetTipoConflictoActivos(Int16 Activo)
        {
            TipoConflictoBL objItem = new TipoConflictoBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatValueActivos(Activo));
        }


        [HttpPost]
        [Route("AddTipoConflicto")]
        public HttpResponseMessage AddTipoConflicto(TipoConflictoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }
        [HttpPost]
        [Route("UpdateTipoConflicto")]
        public HttpResponseMessage UpdateTipoConflicto(TipoConflictoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }
        [HttpPost]
        [Route("DeleteLogicTipoConflicto")]
        public HttpResponseMessage DeleteLogicTipoConflicto(TipoConflictoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}