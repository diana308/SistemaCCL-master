using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("PersonaDomicilio/v1")]
    public class PersonaDomicilioController : ApiController
    {
        // GET: PersonaDomicilio
        [HttpGet]
        [Route("GetPersonaDomicilioCatalog")]
        public HttpResponseMessage GetPersonaDomicilioCatalog()
        {
            PersonaDomicilioBL obj = new PersonaDomicilioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetPersonaDomicilioCatValue")]
        public HttpResponseMessage GetPersonaDomicilioCatValue()
        {
            PersonaDomicilioBL obj = new PersonaDomicilioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }



        [HttpPost]
        [Route("AddPersonaDomicilio")]
        public HttpResponseMessage AddPersonaDomicilio(PersonaDomicilioBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }


        [HttpPost]
        [Route("UpdatePersonaDomicilio")]
        public HttpResponseMessage UpdatePersonaDomicilio(PersonaDomicilioBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }



        [HttpPost]
        [Route("DeleteLogicPersonaDomicilio")]
        public HttpResponseMessage DeleteLogicPersonaDomicilio(PersonaDomicilioBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }

    }
}