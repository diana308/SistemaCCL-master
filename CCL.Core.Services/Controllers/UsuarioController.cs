using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Net;
using System.Net.Http;


using CCL.BusinessLogic;


namespace CCL.Core.Services.Controllers
{
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
    [System.Web.Http.RoutePrefix("Usuario/v1")]
    public class UsuarioController : ApiController
    {
        // GET: Usuario
        [HttpGet]
        [Route("GetUsuarioCatalog")]
        public HttpResponseMessage GetUsuarioCatalog()
        {
            UsuarioBL obj = new UsuarioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }


        [HttpGet]
        [Route("GetUsuarioCatValue")]
        public HttpResponseMessage GetUsuarioCatValue()
        {
            UsuarioBL obj = new UsuarioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }


        [HttpGet]
        [Route("GetUsuarioByLogin/{Usr}/{Password}")]   ///{ID}
        public HttpResponseMessage GetUsuarioByLogin(string Usr, string Password)
        {
            UsuarioBL obj = new UsuarioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEntityByNamePsw(Usr, Password));
        }

        [HttpGet]
        [Route("GetUsuarioByMail/{Mail}")]   ///{ID}
        public HttpResponseMessage GetUsuarioByMail(string Mail)
        {
            UsuarioBL obj = new UsuarioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEntityByMail(Mail));
        }

        [HttpGet]
        [Route("GetUsuarioByToken/{Token}")]   ///{ID}
        public HttpResponseMessage GetUsuarioByToken(string Token)
        {
            UsuarioBL obj = new UsuarioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEntityByToken(Token));
        }

        [HttpGet]
        [Route("GetUsuarioByRol/{SedeID}/{RolID}/{Activo}")]   ///{ID}
        public HttpResponseMessage GetUsuarioByRolID(string SedeID, string RolID, string Activo)
        {
            UsuarioBL obj = new UsuarioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEntityByRolID(SedeID, RolID, Activo));
        }

        [HttpGet]
        [Route("GetUsuarioArrayByRol/{SedeID}/{RolID}/{Activo}")]   ///{ID}
        public HttpResponseMessage GetUsuarioArrayByRol(string SedeID, string RolID, string Activo)
        {
            UsuarioBL obj = new UsuarioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetUsuarioArrayByRol(SedeID, RolID, Activo));
        }

        [HttpGet]
        [Route("GetUsuarioArrayBySede/{SedeID}/{Activo}")]   ///{ID}
        public HttpResponseMessage GetUsuarioArrayBySede(string SedeID, string Activo)
        {
            UsuarioBL obj = new UsuarioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetUsuarioArrayBySede(SedeID, Activo));
        }

        [HttpGet]
        [Route("GetUsuarioByID/{UsuarioID}")]   ///{ID}
        public HttpResponseMessage GetUsuarioByID(string UsuarioID)
        {
            UsuarioBL obj = new UsuarioBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEntityByID(UsuarioID));
        }

        [HttpPost]
        [Route("AddUsuario")]
        public HttpResponseMessage AddUsuario(UsuarioBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }

        /*
        [HttpGet]
        [Route("GetUsuarioByID/{ID}")]
        public HttpResponseMessage GetUsuarioByID(Guid ID)
        {
            UsuarioBL objItem = new UsuarioBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetEntityByGUID(ID));
        }

        */


        [HttpPost]
        [Route("UpdateUsuario")]
        public HttpResponseMessage UpdateUsuario(UsuarioBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }

        [HttpPost]
        [Route("UpdateUsuarioToken")]
        public HttpResponseMessage UpdateUsuarioToken(UsuarioBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateToken(obj));
        }


        [HttpPost]
        [Route("DeleteLogicUsuario")]
        public HttpResponseMessage DeleteLogicUsuario(UsuarioBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }


    }

}