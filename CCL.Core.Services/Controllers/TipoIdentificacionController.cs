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
    [System.Web.Http.RoutePrefix("TipoIdentificacion/v1")]
    public class TipoIdentificacionController : ApiController
    {
        // GET: Tipo
        [System.Web.Http.HttpGet]
        [Route("GetTipoIdentificacionCatalog")]
        public HttpResponseMessage GetTipoIdentificacionCatalog()
        {
            TipoIdentificacionBL objItem = new TipoIdentificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetTipoIdentificacionCatValue")]
        public HttpResponseMessage GetCatValue()
        {
            TipoIdentificacionBL obj = new TipoIdentificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        [HttpPost]
        [Route("AddTipoIdentificacion")]
        public HttpResponseMessage AddTipoIdentificacion(TipoIdentificacionBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }


        [HttpPost]
        [Route("UpdateTipoIdentificacion")]
        public HttpResponseMessage UpdateTipoIdentificacion(TipoIdentificacionBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.UpdateEntity(objItem));
        }



        [HttpPost]
        [Route("Delete")]
        public HttpResponseMessage Delete(TipoIdentificacionBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.DeleteEntity(objItem));
        }
    }
}