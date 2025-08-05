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
    [System.Web.Http.RoutePrefix("Persona/v1")]
    public class PersonaController : ApiController
    {
        // GET: Persona
        //[HttpGet]
        //[Route("GetPersonaCatalog")]
        //public HttpResponseMessage GetPersonaCatalog()
        //{
        //    PersonaBL obj = new PersonaBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        //}

        //[HttpGet]
        //[Route("GetPersonaCatValue")]
        //public HttpResponseMessage GetPersonaCatValue()
        //{
        //    PersonaBL obj = new PersonaBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        //}

        [HttpGet]
        [Route("GetPersonaByCURP/{curp}")]
        public HttpResponseMessage GetPersonaByCURP(string curp)
        {
            PersonaBL obj = new PersonaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetPersonaByCURP(curp));
        }

        [HttpGet]
        [Route("GetPersonaByNombre/{Nombre}/{PrimerApellido}/{SegundoApellido}")]
        public HttpResponseMessage GetPersonaByNombre(string Nombre, string PrimerApellido, string SegundoApellido)
        {
            PersonaBL obj = new PersonaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetPersonaByNombre(Nombre, PrimerApellido,  SegundoApellido));
        }

        [HttpGet]
        [Route("GetPersonaByCURPNombre/{CURP}/{Nombre}/{PrimerApellido}/{SegundoApellido}")]
        public HttpResponseMessage GetPersonaByCURPNombre(string CURP, string Nombre, string PrimerApellido, string SegundoApellido)
        {
            PersonaBL obj = new PersonaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetPersonaByCURPNombre(CURP, Nombre, PrimerApellido, SegundoApellido));
        }

        [HttpGet]
        [Route("GetPersonaByPersonaID/{PersonaID}")]
        public HttpResponseMessage GetPersonaByPersonaID(string PersonaID)
        {
            PersonaBL obj = new PersonaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetPersonaByPersonaID(PersonaID));
        }

        [HttpGet]
        [Route("GetPersonaByID/{ID}")]
        public HttpResponseMessage GetPersonaByID(string ID)
        {
            PersonaBL obj = new PersonaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetPersonaByID(ID));
        }

        [HttpPost]
        [Route("AddPersona")]
        public HttpResponseMessage AddPersona(PersonaBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }


        [HttpPost]
        [Route("AddPersonaPer")]
        public HttpResponseMessage AddPersonaPer(PersonaBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntityPer(obj));
        }

        [HttpPost]
        [Route("UpdatePersona")]
        public HttpResponseMessage UpdatePersona(PersonaBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }



        [HttpPost]
        [Route("DeleteLogicPersona")]
        public HttpResponseMessage DeleteLogicPersona(PersonaBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }
    }
}