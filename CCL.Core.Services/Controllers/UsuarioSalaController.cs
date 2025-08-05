using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using CCL.BusinessLogic;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{

    [System.Web.Http.RoutePrefix("UsuarioSala/v1")]
    public class UsuarioSalaController : ApiController
    {
        // GET: Usuario
        [HttpGet]
        [Route("GetUsuarioSalaCatalog")]
        public HttpResponseMessage GetUsuarioSalaCatalog()
        {
            UsuarioSalaBL obj = new UsuarioSalaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetUsuarioSalaCatValue")]
        public HttpResponseMessage GetUsuarioSalaCatValue()
        {
            UsuarioSalaBL obj = new UsuarioSalaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        [HttpGet]
        [Route("GetCatalogByUsr/{Usr}")]
        public HttpResponseMessage GetCatalogByUsr(string Usr)
        {
            UsuarioSalaBL obj = new UsuarioSalaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogByUsr(Usr));
        }

        [HttpGet]
        [Route("GetCatalogBySede/{SedeID}/{Activo}")]
        public HttpResponseMessage GetCatalogBySede(string SedeID, Int16 Activo)
        {
            UsuarioSalaBL obj = new UsuarioSalaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogBySede(SedeID,Activo));
        }

        [HttpGet]
        [Route("GetCatalogBySedeUsr/{Usr}/{SedeID}/{Activo}")]
        public HttpResponseMessage GetCatalogByUsrSede(string Usr, string SedeID, Int16 Activo)
        {
            UsuarioSalaBL obj = new UsuarioSalaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogBySedeUsr(Usr, SedeID, Activo));
        }

        [HttpPost]
        [Route("AddUsuarioSala")]
        public HttpResponseMessage AddUsuarioSala(UsuarioSalaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateUsuarioSala")]
        public HttpResponseMessage UpdateUsuarioSala(UsuarioSalaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicUsuarioSala")]
        public HttpResponseMessage DeleteLogicUsuarioSala(UsuarioSalaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }

    }
}
