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
    [System.Web.Http.RoutePrefix("Notificacion/v1")]
    public class NotificacionController : ApiController
    {
        // GET: Notificacion
        [HttpGet]
        [Route("GetNotificacionCatalog")]
        public HttpResponseMessage GetNotificacionCatalog()
        {
            NotificacionBL obj = new NotificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalog());
        }

        [HttpGet]
        [Route("GetNotificacionPendientesCatalog")]
        public HttpResponseMessage GetNotificacionPendientesCatalog()
        {
            NotificacionBL obj = new NotificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetPendientesCatalog());
        }

        // GET: By PropietarioID
        [HttpGet]
        [Route("GetNotificacionCatalogByPropietario/{PropietarioID}")]
        public HttpResponseMessage GetNotificacionCatalogByPropietario(string PropietarioID)
        { /*por propietario*/
            NotificacionBL obj = new NotificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogByPropietario(PropietarioID));
        }
        // GET: By NotificadorID
        [HttpGet]
        [Route("GetNotificacionCatalogByNotificador/{NotificadorID}")]
        public HttpResponseMessage GetNotificacionCatalogByNotificador(String NotificadorID)
        {
            NotificacionBL obj = new NotificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatalogByNotificador(NotificadorID));
        }

        [HttpGet]
        [Route("GetNotificacionByAudienciaDesID/{AudienciaID}/{DestinatarioID}")]
        public HttpResponseMessage GetNotificacionByAudienciaDesID(String AudienciaID, String DestinatarioID)
        {
            NotificacionBL obj = new NotificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetNotificacionByAudienciaDesID(AudienciaID, DestinatarioID));
        }
        
        //GetNotificacionByAudienciaContraID
        [HttpGet]
        [Route("GetNotificacionByAudienciaContraID/{AudienciaID}/{ContraparteID}/{Activo}")]
        public HttpResponseMessage GetNotificacionByAudienciaContraID(Guid AudienciaID, Int64 ContraparteID, Int16 Activo)
        {
            NotificacionBL obj = new NotificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetNotificacionByAudienciaContraID(AudienciaID, ContraparteID, Activo));
        }



        [HttpGet]
        [Route("GetNotificacionByAudiencia/{AudienciaID}")]
        public HttpResponseMessage GetNotificacionByAudiencia(String AudienciaID)
        {
            NotificacionBL obj = new NotificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetNotificacionByAudiencia(AudienciaID));
        }

        [HttpGet]
        [Route("GetNotificacionByDigitalizacion/{digitalizacionID}")]
        public HttpResponseMessage GetNotificacionByDigitalizacion(String digitalizacionID)
        {
            NotificacionBL obj = new NotificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetNotificacionByDigitalizacion(digitalizacionID));
        }
        [HttpGet]
        [Route("GetNotificacionByAudienciaDesClave/{AudienciaID}/{Clave}")]
        public HttpResponseMessage GetNotificacionByAudienciaDesClave(String AudienciaID, String Clave)
        {
            NotificacionBL obj = new NotificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetNotificacionByAudienciaDesClave(AudienciaID, Clave));
        }

        [HttpGet]
        [Route("GetNotificacionByAudienciaDesNombre/{AudienciaID}/{Nombre}")]
        public HttpResponseMessage GetNotificacionByAudienciaDesNombre(String AudienciaID, String Nombre)
        {
            NotificacionBL obj = new NotificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetNotificacionByAudienciaDesNombre(AudienciaID, Nombre));
        }

        [HttpGet]
        [Route("GetNotificacionCatalogByEstatus/{EstatusNotificacionID}/{SedeID}")]
        public HttpResponseMessage GetNotificacionCatalogByEstatus(string EstatusNotificacionID, string SedeID)
        {
            NotificacionBL obj = new NotificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetNotificacionCatalogByEstatus(EstatusNotificacionID, SedeID));
        }

        [HttpGet]
        [Route("GetNotificacionCatalogBySede/{SedeID}")]
        public HttpResponseMessage GetNotificacionCatalogBySede(string SedeID)
        {
            NotificacionBL obj = new NotificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetNotificacionCatalogBySede(SedeID));
        }

        [HttpGet]
        [Route("GetNotificacionBuscar/{AnioInicio}/{MesInicio}/{DiaInicio}/{AnioFin}/{MesFin}/{DiaFin}/{SedeID}/{TipoNotificacionID}/{Tipo}")]
        public HttpResponseMessage GetNotificacionBuscar(string AnioInicio, string MesInicio, string DiaInicio, string AnioFin, string MesFin, string DiaFin, string SedeID, string TipoNotificacionID, string Tipo)
        {
            NotificacionBL obj = new NotificacionBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetNotificacionBuscar(AnioInicio, MesInicio, DiaInicio, AnioFin, MesFin, DiaFin, SedeID, TipoNotificacionID, Tipo));
        }

        [HttpPost]
        [Route("AddNotificacion")]
        public HttpResponseMessage AddNotificacion(NotificacionBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.AddEntity(obj));
        }
        [HttpPost]
        [Route("UpdateNotificacion")]
        public HttpResponseMessage UpdateNotificacion(NotificacionBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateEntity(obj));
        }

        
        [HttpPost]
        [Route("UpdateNotificadorEntity")]
        public HttpResponseMessage UpdateNotificadorEntity(NotificacionBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateNotificadorEntity(obj));
        }

        
        [HttpPost]
        [Route("UpdateDigitalizacionEntity")]
        public HttpResponseMessage UpdateDigitalizacionEntity(NotificacionBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.UpdateDigitalizacionEntity(obj));
        }


        [HttpPost]
        [Route("DeleteLogicNotificacion")]
        public HttpResponseMessage DeleteLogicNotificacion(NotificacionBL obj)
        {
            return Request.CreateResponse(HttpStatusCode.OK, obj.DeleteLogicEntity(obj));
        }
    }

}