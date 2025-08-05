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
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
    [System.Web.Http.RoutePrefix("Digitalizacion/v1")]
    public class DigitalizacionController : ApiController
    {
        // GET: Digitalizacion
        [HttpGet]
        [Route("GetDigitalizacionCatalog")]
        public HttpResponseMessage GetDigitalizacionCatalog()
        {
            DigitalizacionBL obj = new DigitalizacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        // GET: Digitalizacion By RatificacionID
        [HttpGet]
        [Route("GetDigitalizacionCatalogByRatificacionID/{ID}")]
        public HttpResponseMessage GetDigitalizacionCatalogByRatificacionID(string ID)
        {
            DigitalizacionBL obj = new DigitalizacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetDigitalizacionByRatificacionID(ID));
        }

        [HttpGet]
        [Route("GetDigitalizacionBySolIDTipoDoc/{SolicitudID}/{TipoDocumentoID}")]
        public HttpResponseMessage GetDigitalizacionBySolIDTipoDoc(string SolicitudID, string TipoDocumentoID)
        {
            DigitalizacionBL obj = new DigitalizacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetDigitalizacionBySolTipoDoc(SolicitudID, TipoDocumentoID,1));
        }

        [HttpGet]
        [Route("GetListDigitalizacionBySolIDTipoDoc/{SolicitudID}/{TipoDocumentoID}")]
        public HttpResponseMessage GetListDigitalizacionBySolIDTipoDoc(string SolicitudID, string TipoDocumentoID)
        {
            DigitalizacionBL obj = new DigitalizacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetListDigitalizacionBySolTipoDoc(SolicitudID, TipoDocumentoID, 1));
        }

        [HttpGet]
        [Route("GetListDigitalizacionBySolIDActaNot/{SolicitudID}/{FechaAudiencia}")]
        public HttpResponseMessage GetListDigitalizacionBySolIDActaNot(string SolicitudID, DateTime FechaAudiencia)
        {
            DigitalizacionBL obj = new DigitalizacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetListDigitalizacionBySolIDActaNot(SolicitudID, FechaAudiencia, 1));
        }

        [HttpGet]
        [Route("GetDigitalizacionBySolIDTipoDocNom/{SolicitudID}/{TipoDocumentoID}/{Nombre}")]
        public HttpResponseMessage GetDigitalizacionBySolIDTipoDocNom(string SolicitudID, string TipoDocumentoID, string Nombre)
        {
            DigitalizacionBL obj = new DigitalizacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetDigitalizacionBySolTipoDocNom(SolicitudID, TipoDocumentoID, Nombre, 1));

        }
        [HttpGet]
        [Route("GetDigitListBySolIDTipoDoc/{SolicitudID}/{TipoDocumentoID}")]
        public HttpResponseMessage GetDigitListBySolIDTipoDoc(string SolicitudID, string TipoDocumentoID)
        {
            DigitalizacionBL obj = new DigitalizacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetDigitListBySolTipoDoc(SolicitudID, TipoDocumentoID, 1));
        }

        [HttpGet]
        [Route("GetDigitalizacionBySolID/{SolicitudID}/{Activo}")]
        public HttpResponseMessage GetDigitalizacionBySolID(string SolicitudID, string Activo)
        {
            DigitalizacionBL obj = new DigitalizacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetDigitalizacionBySol(SolicitudID, Activo));
        }

        [HttpGet]
        [Route("GetDigitalizacionBySolIDComPJ/{SolicitudID}/{CompartirPJ}/{Activo}")]
        public HttpResponseMessage GetDigitalizacionBySolIDComPJ(string SolicitudID, Int16 CompartirPJ, string Activo)
        {
            DigitalizacionBL obj = new DigitalizacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetDigitalizacionBySolComPJ(SolicitudID,  CompartirPJ, Activo));
        }

        [HttpPost]
        [Route("AddDigitalizacion")]
        public HttpResponseMessage AddDigitalizacion(DigitalizacionBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }

        [HttpPost]
        [Route("UpdateDigitalizacion")]
        public HttpResponseMessage UpdateDigitalizacion(DigitalizacionBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }
        [HttpPost]
        [Route("UpdateDigitalizacion2")]
        public HttpResponseMessage UpdateDigitalizacion2(DigitalizacionBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity2(obj));
        }

        [HttpPost]
        [Route("DeleteLogicDigitalizacion")]
        public HttpResponseMessage DeleteLogicDigitalizacion(DigitalizacionBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }
    }
}
