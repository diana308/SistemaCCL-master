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
    [System.Web.Http.RoutePrefix("BitacoraBuzon/v1")]
    public class BitacoraBuzonController : ApiController
    {
        [HttpGet]
        [Route("GetBitacoraBuzonCatalog/")]
        public HttpResponseMessage GetBitacoraBuzonCatalog()
        {
            BitacoraBuzonBL obj = new BitacoraBuzonBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetCatalogByNotificacion/{NotificacionID}/{Activo}")]
        public HttpResponseMessage GetCatalogByNotificacion(string NotificacionID, string Activo)
        {
            BitacoraBuzonBL obj = new BitacoraBuzonBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogByNotificacion (NotificacionID, Activo));
        }

        [HttpGet]
        [Route("GetCatalogByBuzon/{BuzonID}/{Activo}")]
        public HttpResponseMessage GetCatalogByBuzon(string BuzonID, string Activo)
        {
            BitacoraBuzonBL obj = new BitacoraBuzonBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogByBuzon(BuzonID, Activo));
        }

        [HttpGet]
        [Route("GetCatalogByUsuario/{Usuario}/{Activo}")]
        public HttpResponseMessage GetCatalogByUsuario(string Usuario, string Activo)
        {
            BitacoraBuzonBL obj = new BitacoraBuzonBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogByUsuario(Usuario, Activo));
        }

        [HttpPost]
        [Route("AddBitacoraBuzon")]
        public HttpResponseMessage AddBitacoraBuzon(BitacoraBuzonBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity (obj));
        }

        [HttpPost]
        [Route("UpdateBitacoraBuzon")]
        public HttpResponseMessage UpdateBitacoraBuzon(BitacoraBuzonBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicBitacoraBuzon")]
        public HttpResponseMessage DeleteLogicContraparte(BitacoraBuzonBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}
