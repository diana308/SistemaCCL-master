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
    [System.Web.Http.RoutePrefix("Sede/v1")]
    public class SedeController : ApiController
    {
        // GET: Usuario
        [HttpGet]
        [Route("GetSedeCatalog")]
        public HttpResponseMessage GetSedeCatalog()
        {
            SedeBL obj = new SedeBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetSedeCatValue")]
        public HttpResponseMessage GetSedeCatValue()
        {
            SedeBL obj = new SedeBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        [HttpGet]
        [Route("GetSedeByAct/{Activo}")]   ///{ID}
        public HttpResponseMessage GetSedeByAct(Int16 Activo)
        {
            SedeBL obj = new SedeBL();

            return Request.CreateResponse(HttpStatusCode.OK, obj.GetSedeByAct(Activo));
        }

       

        [HttpGet]
        [Route("GetSedeByID/{SedeID}")]   ///{ID}
        public HttpResponseMessage GetSedeByID(Int16 SedeID)
        {
            SedeBL obj = new SedeBL();

            return Request.CreateResponse(HttpStatusCode.OK, obj.GetSedeByID(SedeID));
        }

        [HttpGet]
        [Route("GetSedeByAbreviatura/{Abreviatura}")]   
        public HttpResponseMessage GetSedeByAbreviatura(string Abreviatura)
        {
            SedeBL obj = new SedeBL();

            return Request.CreateResponse(HttpStatusCode.OK, obj.GetSedeByAbreviatura(Abreviatura));
        }

        [HttpPost]
        [Route("AddSede")]
        public HttpResponseMessage AddSede(SedeBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateSede")]
        public HttpResponseMessage UpdateSede(SedeBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicSede")]
        public HttpResponseMessage DeleteLogicSede(SedeBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}