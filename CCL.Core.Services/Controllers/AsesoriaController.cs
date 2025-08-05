using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("Asesoria/v1")]
    public class AsesoriaController : ApiController
    {
        [HttpGet]
        [Route("GetAsesoriaCatalog")]
        public HttpResponseMessage GetAsesoriaCatalog()
        {
            AsesoriaBL objItem = new AsesoriaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetAsesoriaCatValue")]
        public HttpResponseMessage GetAsesoriaCatValue()
        {
            AsesoriaBL obj = new AsesoriaBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }

        [HttpGet]
        [Route("GetAsesoriaPorID/{asesoriaID}")]
        public HttpResponseMessage GetAsesoriaPorID(string asesoriaID)
        {
            AsesoriaBL objItem = new AsesoriaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetAsesoriaPorID(asesoriaID));
        }

        [HttpGet]
        [Route("GetAsesoriaCatalogPorSede/{SedeID}/{Activo}")]
        public HttpResponseMessage GetAsesoriaCatalogPorSede(string SedeID, string Activo)
        {
            AsesoriaBL objItem = new AsesoriaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalogBySedeID(SedeID, Activo));
        }


        [HttpGet]
        [Route("GetAsesoriaCatalogPorTipo/{tipoAsesoriaID}/{activo}")]
        public HttpResponseMessage GetAsesoriaCatalogPorTipo(string tipoAsesoriaID, string activo)
        {
            AsesoriaBL objItem = new AsesoriaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalogByTipoID(tipoAsesoriaID,activo));
        }

        [HttpGet]
        [Route("GetAsesoriaCatPorTipoFecSede/{tipoAsesoriaID}/{sedeID}/{Anio}/{Mes}/{Dia}/{activo}")]
        public HttpResponseMessage GetAsesoriaCatPorTipoFecSede(string tipoAsesoriaID, string sedeID, string Anio, 
            string Mes, string Dia, string activo)
        {
            AsesoriaBL objItem = new AsesoriaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetAsesoriaCatPorTipoFecSede(tipoAsesoriaID, sedeID, Anio, Mes, Dia, activo));
        }

        [HttpGet]
        [Route("GetAsesoriaCatPorMotivoFecSede/{motivoAsesoriaID}/{sedeID}/{Anio}/{Mes}/{Dia}/{activo}")]
        public HttpResponseMessage GetAsesoriaCatPorMotivoFecSede(string motivoAsesoriaID, string sedeID, string Anio,
           string Mes, string Dia, string activo)
        {
            AsesoriaBL objItem = new AsesoriaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetAsesoriaCatPorMotivoFecSede(motivoAsesoriaID, sedeID, Anio, Mes, Dia, activo));
        }

        [HttpGet]
        [Route("GetAsesoriaCatPorTipoMotFecSede/{tipoAsesoriaID}/{motivoAsesoriaID}/{sedeID}/{Anio}/{Mes}/{Dia}/{activo}")]
        public HttpResponseMessage GetAsesoriaCatPorTipoMotFecSede(string tipoAsesoriaID, string motivoAsesoriaID, string sedeID, string Anio,
          string Mes, string Dia, string activo)
        {
            AsesoriaBL objItem = new AsesoriaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetAsesoriaCatPorTipMotFecSede(tipoAsesoriaID, motivoAsesoriaID, sedeID, Anio, Mes, Dia, activo));
        }

        [HttpGet]
        [Route("GetAsesoriaBuscar/{AnioInicio}/{MesInicio}/{DiaInicio}/{AnioFin}/{MesFin}/{DiaFin}/{SedeID}/{TipoAsesoriaID}/{MotivoAsesoriaID}/{Tipo}")]
        public HttpResponseMessage GetAsesoriaBuscar(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin, string SedeID, string TipoAsesoriaID, string MotivoAsesoriaID, string Tipo)
        {
            AsesoriaBL objItem = new AsesoriaBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetAsesoriaBuscar(AnioInicio, MesInicio, DiaInicio, AnioFin, MesFin, DiaFin, SedeID, TipoAsesoriaID, MotivoAsesoriaID, Tipo));
        }


        [HttpPost]
        [Route("AddAsesoria")]
        public HttpResponseMessage AddAsesoria(AsesoriaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateAsesoria")]
        public HttpResponseMessage UpdateAsesoria(AsesoriaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicAsesoria")]
        public HttpResponseMessage DeleteLogicAsesoria(AsesoriaBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}
