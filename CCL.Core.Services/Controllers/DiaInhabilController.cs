using CCL.BusinessLogic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CCL.Core.Services.Controllers
{
    [System.Web.Http.RoutePrefix("DiaInhabil/v1")]
    public class DiaInhabilController : ApiController
    {
        [HttpGet]
        [Route("GetDiaInhabilCatalog")]
        public HttpResponseMessage GetDiaInhabilCatalog()
        {
            DiaInhabilBL objItem = new DiaInhabilBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalog());
        }

        [HttpGet]
        [Route("GetDiaInhabilCatValue")]
        public HttpResponseMessage GetDiaInhabilCatValue()
        {
            DiaInhabilBL obj = new DiaInhabilBL();
            return Request.CreateResponse(HttpStatusCode.OK, obj.GetCatValue());
        }


        [HttpGet]
        [Route("GetDiaInhabilCatalogPorSede/{sede}")]
        public HttpResponseMessage GetDiaInhabilCatalogPorSede(string sede)
        {
            DiaInhabilBL objItem = new DiaInhabilBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalogBySede(sede));
        }

        [HttpGet]
        [Route("GetDiaInhabilCatalogPorSedeAnio/{sede}/{anio}")]
        public HttpResponseMessage GetDiaInhabilCatalogPorSedeAnio(string sede, string anio)
        {
            DiaInhabilBL objItem = new DiaInhabilBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalogBySedeAnio(sede, anio));

        }

        [HttpGet]
        [Route("GetDiaInhabilCatalogPorSedeFecha/{sede}/{anio}/{mes}/{dia}")]
        public HttpResponseMessage GetDiaInhabilCatalogPorSedeFecha(string sede, string anio, string mes, string dia)
        {
            DiaInhabilBL objItem = new DiaInhabilBL();
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalogBySedeFecha(sede, anio, mes, dia));

        }

        [HttpPost]
        [Route("AddDiaInhabil")]
        public HttpResponseMessage AddDiaInhabil(DiaInhabilBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK, objItem.AddEntity(objItem));
        }

        [HttpPost]
        [Route("UpdateDiaInhabil")]
        public HttpResponseMessage UpdateDiaInhabil(DiaInhabilBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.UpdateEntity(objItem));
        }

        [HttpPost]
        [Route("DeleteLogicDiaInhabil")]
        public HttpResponseMessage DeleteLogicDiaInhabil(DiaInhabilBL objItem)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
            objItem.DeleteLogicEntity(objItem));
        }
    }
}