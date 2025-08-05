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
    [System.Web.Http.RoutePrefix("TipoPago/v1")]
    public class TipoPagoController : ApiController
    {
        // GET: TipoPago
        [HttpGet]
        [Route("GetTipoPagoCatalog/")]
        public HttpResponseMessage GetTipoPagoCatalog()
        {
            TipoPagoBL obj = new TipoPagoBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpPost]
        [Route("AddTipoPago")]
        public HttpResponseMessage AddTipoPago(TipoPagoBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }

        [HttpPost]
        [Route("UpdateTipoPago")]
        public HttpResponseMessage UpdateTipoPago(TipoPagoBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }



        [HttpPost]
        [Route("DeleteLogicTipoPago")]
        public HttpResponseMessage DeleteLogicTipoPago(TipoPagoBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }
    }
}