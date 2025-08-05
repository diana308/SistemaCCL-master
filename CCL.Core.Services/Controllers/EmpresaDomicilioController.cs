using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("EmpresaDomicilio/v1")]
    public class EmpresaDomicilioController : ApiController
    {
        [HttpGet]
        [Route("GetEmpresaDomicilioCatalog")]
        public HttpResponseMessage GetEmpresaDomicilioCatalog()
        {
            EmpresaDomicilioBL obj = new EmpresaDomicilioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetEmpresaDomicilioCatValue")]
        public HttpResponseMessage GetEmpresaDomicilioCatValue()
        {
            EmpresaDomicilioBL obj = new EmpresaDomicilioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        [HttpGet]
        [Route("GetEmpresaDomicilio/{EmpID}/{DomID}")]
        public HttpResponseMessage GetEmpresaDomicilio(string EmpID, string DomID)
        {
            EmpresaDomicilioBL obj = new EmpresaDomicilioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEmpDomicilio(EmpID, DomID));
        }


        [HttpPost]
        [Route("AddEmpresaDomicilio")]
        public HttpResponseMessage AddEmpresaDomicilio(EmpresaDomicilioBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));

        }


        [HttpPost]
        [Route("UpdateEmpresaDomicilio")]
        public HttpResponseMessage UpdateEmpresaDomicilio(EmpresaDomicilioBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }



        [HttpPost]
        [Route("DeleteLogicEmpresaDomicilio")]
        public HttpResponseMessage DeleteLogicEmpresaDomicilio(EmpresaDomicilioBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }


    }
}