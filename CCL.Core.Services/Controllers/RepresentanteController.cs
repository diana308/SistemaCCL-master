using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;

using CCL.BusinessLogic;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("Representante/v1")]
    public class RepresentanteController : ApiController
    {
        // GET: Usuario
        [HttpGet]
        [Route("GetRepresentanteCatalog")]
        public HttpResponseMessage GetRepresentanteCatalog()
        {
            RepresentanteBL obj = new RepresentanteBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetRepresentanteCatValue")]
        public HttpResponseMessage GetRepresentanteCatValue()
        {
            RepresentanteBL obj = new RepresentanteBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        

        [HttpGet]
        [Route("GetCatalogBySede/{SedeID}/{Activo}")]
        public HttpResponseMessage GetCatalogBySede(Int16 SedeID, Int16 Activo)
        {
            RepresentanteBL obj = new RepresentanteBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogBySede(SedeID, Activo));
        }

        [HttpGet]
        [Route("GetCatalogBySedeEmp/{EmpresaID}/{SedeID}/{Activo}")]
        public HttpResponseMessage GetCatalogBySedeEmp(string EmpresaID, Int16 SedeID, Int16 Activo)
        {
            RepresentanteBL obj = new RepresentanteBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogBySedeEmp(EmpresaID, SedeID, Activo));
        }


        [HttpGet]
        [Route("GetCatalogByRepresentanteID/{RepresentanteID}")]
        public HttpResponseMessage RepresentanteID(string RepresentanteID)
        {
            RepresentanteBL obj = new RepresentanteBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogByRepresentanteID(RepresentanteID));
        }

        [HttpPost]
        [Route("AddRepresentante")]
        public HttpResponseMessage AddRepresentante(RepresentanteBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateRepresentante")]
        public HttpResponseMessage UpdateRepresentante(RepresentanteBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateRep")]
        public HttpResponseMessage UpdateRep(RepresentanteBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicRepresentante")]
        public HttpResponseMessage DeleteLogicRepresentante(RepresentanteBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}
