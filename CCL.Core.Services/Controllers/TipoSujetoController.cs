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
    [System.Web.Http.RoutePrefix("TipoSujeto/v1")]
    public class TipoSujetoController : ApiController
    {
        // GET: TipoSujeto
        [System.Web.Http.HttpGet]
        [Route("GetTipoSujetoCatalog")]
        public HttpResponseMessage GetTipoSujetoCatalog()
        {
            TipoSujetoBL objItem = new TipoSujetoBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetTipoSujetoCatValue")]
        public HttpResponseMessage GetCatValue()
        {
            TipoSujetoBL obj = new TipoSujetoBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        [HttpGet]
        [Route("GetTipoSujetoByID/{TipoSujetoID}")]
        public HttpResponseMessage GetTipoSujetoByID(string TipoSujetoID)
        {
            TipoSujetoBL obj = new TipoSujetoBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetTipoSujetoByID(TipoSujetoID));
        }

        [HttpPost]
        [Route("AddTipoSujeto")]
        public HttpResponseMessage AddTipoSujeto(TipoSujetoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }


        [HttpPost]
        [Route("UpdateTipoSujeto")]
        public HttpResponseMessage UpdateTipoSujeto(TipoSujetoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.UpdateEntity(objItem));
        }



        [HttpPost]
        [Route("Delete")]
        public HttpResponseMessage Delete(TipoSujetoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.DeleteEntity(objItem));
        }
    }
}