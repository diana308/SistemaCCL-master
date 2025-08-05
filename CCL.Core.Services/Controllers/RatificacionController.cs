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
    [System.Web.Http.RoutePrefix("Ratificacion/v1")]
    public class RatificacionController : ApiController
    {
        // GET: Ratificacion
        [HttpGet]
        [Route("GetRatificacionCatalog/")]
        public HttpResponseMessage GetRatificacionCatalog()
        {
            RatificacionBL obj = new RatificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        // GET: Ratificacion by Sede
        [HttpGet]
        [Route("GetRatificacionCatalogBySede/{sede}")]
        public HttpResponseMessage GetRatificacionCatalogBySede(string sede)
        {
            RatificacionBL obj = new RatificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogBySede(sede));
        }
        // GET: Ratificacion by ID
        [HttpGet]
        [Route("GetRatificacionCatalogByID/{ID}")]
        public HttpResponseMessage GetRatificacionCatalogByID(string ID)
        {
            RatificacionBL obj = new RatificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogByID(ID));
        }

        [HttpGet]
        [Route("GetRatificacionBuscar/{AnioInicio}/{MesInicio}/{DiaInicio}/{AnioFin}/{MesFin}/{DiaFin}/{SedeID}/{Tipo}")]
        public HttpResponseMessage GetRatificacionBuscar(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin, string SedeID, string Tipo)
        {
            RatificacionBL obj = new RatificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetRatificacionBuscar(AnioInicio, MesInicio, DiaInicio, AnioFin, MesFin, DiaFin, SedeID, Tipo));
        }


        [HttpGet]
        [Route("GetRatificacionBySedeMesAnio/{SedeID}/{AnioI}/{MesI}/{DiaI}/{AnioF}/{MesF}/{DiaF}/{EmpleadoCURP}/{EmpleadoNombre}/{EmpleadoPrimerApellido}/{EmpleadoSegundoApellido}/{PatronCurpRfc}/{PatronNombre}/{NumeroExp}/{Tipo}")]
        public HttpResponseMessage GetRatificacionBySedeMesAnio(string SedeID, string AnioI, string MesI, string DiaI, string AnioF, string MesF, string DiaF, string EmpleadoCURP, string EmpleadoNombre, string EmpleadoPrimerApellido, string EmpleadoSegundoApellido, string PatronCurpRfc, string PatronNombre, string NumeroExp, string Tipo)
        {
            RatificacionBL obj = new RatificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetRatificacionBySedeMesAnio(SedeID, AnioI, MesI, DiaI, AnioF, MesF, DiaF, EmpleadoCURP, EmpleadoNombre, EmpleadoPrimerApellido, EmpleadoSegundoApellido, PatronCurpRfc, PatronNombre, NumeroExp, Tipo));
        }

        [HttpPost]
        [Route("AddRatificacion")]
        public HttpResponseMessage AddRatificacion(RatificacionBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }

        [HttpPost]
        [Route("UpdateRatificacion")]
        public HttpResponseMessage UpdateRatificacion(RatificacionBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }



        [HttpPost]
        [Route("DeleteLogicRatificacion")]
        public HttpResponseMessage DeleteLogicRatificacion(RatificacionBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }
    }
}