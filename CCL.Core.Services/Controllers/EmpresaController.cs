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
    [System.Web.Http.RoutePrefix("Empresa/v1")]
    public class EmpresaController : ApiController
    {
        // GET: Persona
        //[HttpGet]
        //[Route("GetEmpresaCatalog")]
        //public HttpResponseMessage GetEmpresaCatalog()
        //{
        //    EmpresaBL obj = new EmpresaBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        //}
        // GET: Persona by ID
        [HttpGet]
        [Route("GetEmpresaCatalogByID/{ID}")]
        public HttpResponseMessage GetEmpresaCatalogByID(string ID)
        {
            EmpresaBL obj = new EmpresaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEmpresaByID(ID));
        }

        //[HttpGet]
        //[Route("GetEmpresaCatValue")]
        //public HttpResponseMessage GetEmpresaCatValue()
        //{
        //    EmpresaBL obj = new EmpresaBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        //}

        [HttpGet]
        [Route("GetEmpresaByRFC/{rfc}")]
        public HttpResponseMessage GetEmpresaByRFC(string rfc)
        {
            EmpresaBL obj = new EmpresaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEmpresaByRFC(rfc));
        }

        [HttpGet]
        [Route("GetEmpresaByNombre/{RFC}/{Razon}/{Nombre}")]
        public HttpResponseMessage GetEmpresaByNombre(string RFC, string Razon, string Nombre)
        {
            EmpresaBL obj = new EmpresaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEmpresaByNombre(RFC, Razon, Nombre));
        }

        [HttpPost]
        [Route("AddEmpresa")]
        public HttpResponseMessage AddEmpresa(EmpresaBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }


        [HttpPost]
        [Route("UpdateEmpresa")]
        public HttpResponseMessage UpdateEmpresa(EmpresaBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }



        [HttpPost]
        [Route("DeleteLogicEmpresa")]
        public HttpResponseMessage DeleteLogicEmpresa(EmpresaBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }
    }
}