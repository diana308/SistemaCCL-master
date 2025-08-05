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
    [System.Web.Http.RoutePrefix("TipoDocumento/v1")]
    public class TipoDocumentoController : ApiController
    {
        // GET: TipoDocumento
        [System.Web.Http.HttpGet]
        [Route("GetTipoDocumentoCatalog")]
        public HttpResponseMessage GetTipoDocumentoCatalog()
        {
            TipoDocumentoBL objItem = new TipoDocumentoBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetTipoDocumentoCatValue")]
        public HttpResponseMessage GetCatValue()
        {
            TipoDocumentoBL obj = new TipoDocumentoBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        [HttpGet]
        [Route("GetTipoDocumentoByID/{TipoDocumentoID}")]
        public HttpResponseMessage GetTipoDocumentoByID(string TipoDocumentoID)
        {
            TipoDocumentoBL obj = new TipoDocumentoBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetTipoDocumentoByID(TipoDocumentoID));
        }

        [HttpGet]
        [Route("GetTipoDocumentoBySCL/{SCL}/{Activo}")]
        public HttpResponseMessage GetTipoDocumentoBySCL(string SCL, string Activo)
        {
            TipoDocumentoBL obj = new TipoDocumentoBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetTipoDocumentoBySCL(SCL, Activo));
        }

        [HttpGet]
        [Route("GetTipoDocumentoByINC/{INC}/{Activo}")]
        public HttpResponseMessage GetTipoDocumentoByINC(bool INC, Int16 Activo)
        {
            TipoDocumentoBL obj = new TipoDocumentoBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetTipoDocumentoByINC(INC, Activo));
        }


        [HttpGet]
        [Route("GetTipoDocumentoByAbreviatura/{Abreviatura}")]
        public HttpResponseMessage GetTipoDocumentoByAbreviatura(string Abreviatura)
        {
            TipoDocumentoBL obj = new TipoDocumentoBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetTipoDocumentoByAbreviatura(Abreviatura));
        }

        [HttpPost]
        [Route("AddTipoDocumento")]
        public HttpResponseMessage AddTipoDocumento(TipoDocumentoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }


        [HttpPost]
        [Route("UpdateTipoDocumento")]
        public HttpResponseMessage UpdateTipoDocumento(TipoDocumentoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.UpdateEntity(objItem));
        }



        [HttpPost]
        [Route("Delete")]
        public HttpResponseMessage Delete(TipoDocumentoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.DeleteEntity(objItem));
        }
    }
}