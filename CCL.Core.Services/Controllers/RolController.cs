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
    [System.Web.Http.RoutePrefix("Rol/v1")]
    public class RolController : ApiController
    {
        // GET: Usuario
        [HttpGet]
        [Route("GetRolCatalog")]
        public HttpResponseMessage GetRolCatalog()
        {
            RolBL obj = new RolBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetRolCatValue")]
        public HttpResponseMessage GetRolCatValue()
        {
            RolBL obj = new RolBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        //[HttpGet]
        //[Route("GetRolByID/{RolID}")]   ///{ID}
        //public HttpResponseMessage GetRolByLogin(Int16 RolID)
        //{
        //    RolBL obj = new RolBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetEntityByID(RolID));
        //}


        [HttpPost]
        [Route("AddRol")]
        public HttpResponseMessage AddRol(RolBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }

        [HttpPost]
        [Route("UpdateRol")]
        public HttpResponseMessage UpdateRol(RolBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }



        [HttpPost]
        [Route("DeleteLogicRol")]
        public HttpResponseMessage DeleteLogicRol(RolBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }

    }
}