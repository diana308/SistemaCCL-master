using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("Testigo/v1")]
    public class TestigoController : ApiController
    {
        [HttpGet]
        [Route("GetTestigoCatalog")]
        public HttpResponseMessage GetTestigoCatalog()
        {
            TestigoBL objItem = new TestigoBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }
        [HttpGet]
        [Route("GetTestigoCatalogRatificacionID/{ID}")]
        public HttpResponseMessage GetTestigoCatalogRatificacionID(string ID)
        {
            TestigoBL objItem = new TestigoBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalogRatificacionID(ID));
        }
        [HttpPost]
        [Route("AddTestigo")]
        public HttpResponseMessage AddTestigo(TestigoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateTestigo")]
        public HttpResponseMessage UpdateTestigo(TestigoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicTestigo")]
        public HttpResponseMessage DeleteLogicTestigoa(TestigoBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}
