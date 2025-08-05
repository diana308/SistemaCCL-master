using System;
using System.Collections.Generic;
using System.Linq;

using System.Web.Http;
using System.Net;
using System.Net.Http;

//using System.Web.Http.Cors;

using CCL.BusinessLogic;
//using System.Web.Mvc;

namespace CCL.Core.Services.Controllers
{
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
    [System.Web.Http.RoutePrefix("Buzon/v1")]
    public class BuzonController : ApiController
    {
        // GET: Buzon
        [HttpGet]
        [Route("GetBuzonCatalog")]
        public HttpResponseMessage GetBuzonCatalog()
        {
            BuzonBL obj = new BuzonBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetBuzonByLogin/{Usuario}/{Contrasena}")]   ///{ID}
        public HttpResponseMessage GetBuzonByLogin(string Usuario, string Contrasena)
        {
            BuzonBL obj = new BuzonBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEntityByLogin(Usuario, Contrasena));
        }
        [HttpGet]
        [Route("GetBuzonByUsuario/{Usuario}")] //Buzon
        public HttpResponseMessage GetBuzonByUsuario(string Usuario)
        {
            BuzonBL obj = new BuzonBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEntityByUsuario(Usuario));
        }

        [HttpGet]
        [Route("GetBuzonByPropietario/{PropietarioID}")]  
        public HttpResponseMessage GetBuzonByPropietario(string PropietarioID)
        {
            BuzonBL obj = new BuzonBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEntityByPropietario(PropietarioID));
        }

        [HttpGet]
        [Route("GetBuzonByID/{BuzonID}")]
        public HttpResponseMessage GetBuzonByID(string BuzonID)
        {
            BuzonBL obj = new BuzonBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetEntityByID(BuzonID));
        }

        [HttpPost]
        [Route("AddBuzon")]
        public HttpResponseMessage AddBuzon(BuzonBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }

        
        [HttpGet]
        [Route("GetBuzonByToken/{Token}")]
        public HttpResponseMessage GetBuzonByToken(String Token)
        {
            BuzonBL objItem = new BuzonBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetEntityByToken(Token));
        }

        


        [HttpPost]
        [Route("UpdateBuzon")]
        public HttpResponseMessage UpdateBuzon(BuzonBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }



        [HttpPost]
        [Route("DeleteLogicBuzon")]
        public HttpResponseMessage DeleteLogicBuzon(BuzonBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }

        [HttpPost]
        [Route("UpdateBuzonToken")]
        public HttpResponseMessage UpdateBuzonToken(BuzonBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateToken(obj));
        }

        [HttpPost]
        [Route("UpdateBuzonContrasena")]
        public HttpResponseMessage UpdateBuzonContrasena(BuzonBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateContrasena(obj));
        }


    }

}