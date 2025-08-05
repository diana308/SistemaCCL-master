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
    [System.Web.Http.RoutePrefix("Municipio/v1")]
    public class MunicipioController : ApiController
    {
        [HttpGet]
        [Route("GetMunicipioCatalog")]
        public HttpResponseMessage GetMunicipioCatalog()
        {
            MunicipioBL obj = new MunicipioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetMunicipioCatValue")]
        public HttpResponseMessage GetMunicipioCatValue()
        {
            MunicipioBL obj = new MunicipioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        //[HttpGet]
        //[Route("GetMunicipioByCod/{cveEstado}/{cveMunicipio}/{codigo}")]
        //public HttpResponseMessage GetColoniasByCod(string cveEstado, string cveMunicipio, string codigo)
        //{
        //    CPBL obj = new CPBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetColoniasByCodigo(cveEstado, cveMunicipio, codigo));
        //}

        [HttpGet]
        [Route("GetMunicipioByEntidad/{cveEstado}")]
        public HttpResponseMessage GetMunicipioByEntidad(string cveEstado)
        {
            MunicipioBL obj = new MunicipioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetMunicipioByEntidadCatVal(cveEstado)); 
        }

        [HttpGet]
        [Route("GetMunicipioByID/{MunicipioID}")]
        public HttpResponseMessage GetMunicipioByID(string MunicipioID)
        {
            MunicipioBL obj = new MunicipioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetMunicipioByID(MunicipioID));
        }

        [HttpPost]
        [Route("AddMunicipio")]
        public HttpResponseMessage AddMunicipio(MunicipioBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }


        [HttpPost]
        [Route("UpdateMunicipio")]
        public HttpResponseMessage UpdateMunicipio(MunicipioBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }



        [HttpPost]
        [Route("DeleteLogicMunicipio")]
        public HttpResponseMessage DeleteLogicMunicipio(MunicipioBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }

    }
}