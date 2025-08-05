using System;
using System.Collections.Generic;
using System.Linq;
using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("Sala/v1")]
    public class SalaController : ApiController
    {
        // GET: Usuario
        [HttpGet]
        [Route("GetSalaCatalog")]
        public HttpResponseMessage GetSalaCatalog()
        {
            SalaBL obj = new SalaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetSalaCatValue")]
        public HttpResponseMessage GetSalaCatValue()
        {
            SalaBL obj = new SalaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        [HttpGet]
        [Route("GetCatalogBySede/{SedeID}")]
        public HttpResponseMessage GetCatalogBySede(string SedeID)
        {
            SalaBL obj = new SalaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogBySede(SedeID));
        }

        [HttpGet]
        [Route("GetSalaBySalaID/{SalaID}")]
        public HttpResponseMessage GetSalaBySalaID(string SalaID)
        {
            SalaBL obj = new SalaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetSalaBySalaID(SalaID));
        }

        [HttpGet]
        [Route("GetCatalogBySedeTodo/{SedeID}")]
        public HttpResponseMessage GetCatalogBySedeTodo(string SedeID)
        {
            SalaBL obj = new SalaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogBySedeTodo(SedeID));
        }


        [HttpGet]
        [Route("GetCatalogByConciliador/{UsuarioID}")]
        public HttpResponseMessage GetCatalogByConciliador(string UsuarioID)
        {
            SalaBL obj = new SalaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogByConciliador(UsuarioID));
        }

        [HttpGet]
        [Route("GetCatalogBySedeUltima/{SedeID}")]
        public HttpResponseMessage GetCatalogBySedeUltima(string SedeID)
        {
            SalaBL obj = new SalaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogBySedeUltima(SedeID));
        }

       

        [HttpGet]
        [Route("GetCatalogBySalaSede/{SalaID}/{SedeID}")]
        public HttpResponseMessage GetCatalogBySalaSede(string SalaID, string SedeID)
        {
            SalaBL obj = new SalaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogBySalaSede(SalaID, SedeID));
        }

        [HttpPost]
        [Route("AddSala")]
        public HttpResponseMessage AddSala(SalaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateSala")]
        public HttpResponseMessage UpdateSala(SalaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateUltimaSala")]
        public HttpResponseMessage UpdateUltimaSala(SalaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateUltimaSala(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicSala")]
        public HttpResponseMessage DeleteLogicSala(SalaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }

    }
}
