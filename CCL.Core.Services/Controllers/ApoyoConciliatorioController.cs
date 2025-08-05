using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("ApoyoConciliatorio/v1")]
    public class ApoyoConciliatorioController : ApiController
    {
        [HttpGet]
        [Route("GetApoyoConciliatorioCatalog")]
        public HttpResponseMessage GetApoyoConciliatorioCatalog()
        {
            ApoyoConciliatorioBL objItem = new ApoyoConciliatorioBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetApoyoConciliatorioPorID/{ApoyoConciliatorioID}")]
        public HttpResponseMessage GetApoyoConciliatorioPorID(string ApoyoConciliatorioID)
        {
            ApoyoConciliatorioBL objItem = new ApoyoConciliatorioBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetApoyoConciliatorioPorID(ApoyoConciliatorioID));
        }

        [HttpGet]
        [Route("GetApoyoConciliatorioPorUsuCaptura/{Usuario}")]
        public HttpResponseMessage GetApoyoConciliatorioPorUsuCaptura(string Usuario)
        {
            ApoyoConciliatorioBL objItem = new ApoyoConciliatorioBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetApoyoConciliatorioPorUsuCap(Usuario));
        }

        [HttpPost]
        [Route("AddApoyoConciliatorio")]
        public HttpResponseMessage AddApoyoConciliatorio(ApoyoConciliatorioBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateApoyoConciliatorio")]
        public HttpResponseMessage UpdateApoyoConciliatorio(ApoyoConciliatorioBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicApoyoConciliatorio")]
        public HttpResponseMessage DeleteLogicApoyoConciliatorio(ApoyoConciliatorioBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}
