using System;
using System.Collections.Generic;
using System.Linq;
using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("ContraparteNoConcilia/v1")]
    public class ContraparteNoConciliaController : ApiController
    {
        [HttpGet]
        [Route("GetContraparteNoConciliaCatalog")]
        public HttpResponseMessage GetContraparteNoConciliaCatalog()
        {
            ContraparteNoConciliaBL objItem = new ContraparteNoConciliaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetContraparteNoConciliaCatValue")]
        public HttpResponseMessage GetContraparteNoConciliaCatValue()
        {
            ContraparteNoConciliaBL obj = new ContraparteNoConciliaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        //GetConvenioByConvID
        [HttpGet]
        [Route("GetContraNoConByNConcID/{NoConciliacionID}/{Activo}")]
        public HttpResponseMessage GetContraNoConByNConcID(Int64 NoConciliacionID, Int16 Activo)
        {
            ContraparteNoConciliaBL objItem = new ContraparteNoConciliaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetContraNoConByNConcID(NoConciliacionID, Activo));
        }

        [HttpGet]
        [Route("GetContraNoConByNConcIDCont/{NoConciliacionID}/{ContraID}")]
        public HttpResponseMessage GetContraNoConByNConcIDCont(string NoConciliacionID, string ContraID)
        {
            ContraparteNoConciliaBL objItem = new ContraparteNoConciliaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetContraNoConByNConcIDCont(NoConciliacionID, ContraID));
        }

        [HttpPost]
        [Route("AddContraNoConcilia")]
        public HttpResponseMessage AddContraNoConcilia(ContraparteNoConciliaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateContraNoConcilia")]
        public HttpResponseMessage UpdateContraNoConcilia(ContraparteNoConciliaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicContraNoConcilia")]
        public HttpResponseMessage DeleteLogicContraConvenio(ContraparteNoConciliaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}
