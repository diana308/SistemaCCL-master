using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("Solicitud/v1")]

    //SolicitudController
    public class SolicitudController : ApiController
    {
        // GET: Solicitud
        // GET: TipoSujeto
        //[System.Web.Http.HttpGet]
        //[Route("GetSolicitudCatalog")]
        //public HttpResponseMessage GetSolicitudCatalog()
        //{
        //    SolicitudBL objItem = new SolicitudBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        //}

        //[System.Web.Http.HttpGet]
        //[Route("GetCatalogBySede/{SedeID}")]
        //public HttpResponseMessage GetCatalogBySede(string SedeID)
        //{
        //    SolicitudBL objItem = new SolicitudBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalogBySede(SedeID));
        //}

        //[HttpGet]
        //[Route("GetSolicitudCatValue")]
        //public HttpResponseMessage GetCatValue()
        //{
        //    SolicitudBL obj = new SolicitudBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        //}

        [HttpGet]
        [Route("GetSolicitudByID/{SolicitudID}")]
        public HttpResponseMessage GetSolicitudByID(string SolicitudID)
        {
            SolicitudBL obj = new SolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetSolicitudByID(SolicitudID));
        }

        [HttpGet]
        [Route("GetConvenioNoPagadoHoy")]
        public HttpResponseMessage GetConvenioNoPagadoHoy()
        {
            SolicitudBL obj = new SolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetConvenioNoPagadoHoy());
        }

        [HttpGet]
        [Route("GetSolicitudByIDExp/{SolicitudID}/{NumeroExp}")]
        public HttpResponseMessage GetSolicitudByIDExp(string SolicitudID, string NumExp)
        {
            SolicitudBL obj = new SolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetSolicitudByIDNumExp(SolicitudID, NumExp));
        }

        [HttpGet]
        [Route("GetSolicitudBySolicitanteSede/{Clave}/{SedeID}")]
        public HttpResponseMessage GetSolicitudBySolicitanteSede(string Clave, string SedeID)
        {
            SolicitudBL obj = new SolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetSolicitudBySolicitanteSede(Clave, SedeID));
        }

        //[HttpGet]
        //[Route("GetSolicitudBySolicitanteNombreSede/{Clave}/{Nombre}/{PrimerApellido}/{SegundoApellido}/{SedeID}")]
        //public HttpResponseMessage GetSolicitudBySolicitanteNombreSede(string Clave, string Nombre, string PrimerApellido, string SegundoApellido, string SedeID)
        //{
        //    SolicitudBL obj = new SolicitudBL();
        //    return Request.CreateResponse(HttpStatusCode.OK, obj.GetSolicitudBySolicitanteNombreSede(Clave, Nombre, PrimerApellido, SegundoApellido, SedeID));
        //}
        [HttpGet]
        [Route("GetSolicitudBuscar/{AnioInicio}/{MesInicio}/{DiaInicio}/{AnioFin}/{MesFin}/{DiaFin}/{EstatusSolicitudID}/{SedeID}/{SalaAudID}/{Tipo}/{Nombre}/{ConciliadorID}")]
        public HttpResponseMessage GetSolicitudBuscar(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin, string EstatusSolicitudID, string SedeID, string SalaAudID, string Tipo, string Nombre, string ConciliadorID)
        {
            SolicitudBL obj = new SolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetSolicitudBuscar(AnioInicio, MesInicio, DiaInicio, AnioFin, MesFin, DiaFin, EstatusSolicitudID, SedeID, SalaAudID, Tipo, Nombre, ConciliadorID));
        }

        [HttpGet]
        [Route("GetSolicitudBuscarSolRat/{AnioInicio}/{MesInicio}/{DiaInicio}/{AnioFin}/{MesFin}/{DiaFin}/{EstatusSolicitudID}/{SedeID}/{SalaAudID}/{Tipo}/{Nombre}/{ConciliadorID}")]
        public HttpResponseMessage GetSolicitudBuscarSolRat(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin, string EstatusSolicitudID, string SedeID, string SalaAudID, string Tipo, string Nombre, string ConciliadorID)
        {
            SolicitudBL obj = new SolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetSolicitudBuscarSolRat(AnioInicio, MesInicio, DiaInicio, AnioFin, MesFin, DiaFin, EstatusSolicitudID, SedeID, SalaAudID, Tipo, Nombre, ConciliadorID));
        }

        [HttpGet]
        [Route("GetSolicitudIncompetencia/{AnioInicio}/{MesInicio}/{DiaInicio}/{AnioFin}/{MesFin}/{DiaFin}/{SedeCompetenciaID}/{Tipo}")]
        public HttpResponseMessage GetSolicitudIncompetencia(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin, string SedeCompetenciaID, string Tipo)
        {
            SolicitudBL obj = new SolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetSolicitudIncompetencia(AnioInicio, MesInicio, DiaInicio, AnioFin, MesFin, DiaFin, SedeCompetenciaID, Tipo));
        }

        [HttpGet]
        [Route("GetInegi/{AnioInicio}/{MesInicio}/{DiaInicio}/{AnioFin}/{MesFin}/{DiaFin}")]
        public HttpResponseMessage GetInegi(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin)
        {
            SolicitudBL obj = new SolicitudBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetInegi(AnioInicio, MesInicio, DiaInicio, AnioFin, MesFin, DiaFin));
        }

        [HttpPost]
        [Route("AddSolicitud")]
        public HttpResponseMessage AddSolicitud(SolicitudBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }


        [HttpPost]
        [Route("UpdateSolicitud")]
        public HttpResponseMessage UpdateSolicitud(SolicitudBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.UpdateEntity(objItem));
        }


        [HttpPost]
        [Route("UpdateEstatusSolicitud")]
        public HttpResponseMessage UpdateEstatusSolicitud(SolicitudBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.UpdateEstatusEntity(objItem));
        }

        [HttpPost]
        [Route("Delete")]
        public HttpResponseMessage Delete(SolicitudBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.DeleteEntity(objItem));
        }
    }
}