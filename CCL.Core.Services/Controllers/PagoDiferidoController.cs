using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("PagoDiferido/v1")]
    public class PagoDiferidoController : ApiController
    {
        [HttpGet]
        [Route("GetPagoDiferidoCatalog")]
        public HttpResponseMessage GetPagoDiferidoCatalog()
        {
            PagoDiferidoBL objItem = new PagoDiferidoBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }
        [HttpGet]
        [Route("GetPagoDiferidoCatalogRatificacionID/{ID}")]
        public HttpResponseMessage GetPagoDiferidoCatalogRatificacionID(string ID)
        {
            PagoDiferidoBL objItem = new PagoDiferidoBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalogRatificacionID(ID));
        }
        [HttpPost]
        [Route("AddPagoDiferido")]
        public HttpResponseMessage AddPagoDiferido(PagoDiferidoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdatePagoDiferido")]
        public HttpResponseMessage UpdatePagoDiferido(PagoDiferidoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicPagoDiferido")]
        public HttpResponseMessage DeleteLogicPagoDiferidoa(PagoDiferidoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}
