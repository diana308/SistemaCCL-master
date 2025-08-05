using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiCCL.Core.Services.Data;
using CCL.Core.BusinessEntities;

namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AsesoriaController : ControllerBase
    {
        private readonly CCLContext _context;

        public AsesoriaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Asesoria
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Asesoria>>> GetAsesoria()
        {
            List<Asesoria> lstA = new List<Asesoria>();

            lstA= await _context.Asesoria.Include(a => a.Excepcion).Include(a => a.RamaEmpresa).Include(a => a.GiroEmpresa).Include(a=> a.MotivoAsesoria).Include(a=> a.TipoAsesoria).ToListAsync();
            
            return lstA;
           
        }

        // GET: api/Asesoria/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Asesoria>> GetAsesoria(long id)
        {
            var asesoria = await _context.Asesoria.FindAsync(id);
                        
            if (asesoria == null)
            {
                return NotFound();
            }
                        
            //asesoria.Excepcion = await _context.Excepcion.FindAsync(aseosria.id);
            return asesoria;
        }

        // PUT: api/Asesoria/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsesoria(long id, Asesoria asesoria)
        {
            if (id != asesoria.AsesoriaID)
            {
                return BadRequest();
            }

            _context.Entry(asesoria).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AsesoriaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Asesoria
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Asesoria>> PostAsesoria(Asesoria asesoria)
        {
            _context.Asesoria.Add(asesoria);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAsesoria", new { id = asesoria.AsesoriaID }, asesoria);
        }

        // DELETE: api/Asesoria/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsesoria(long id)
        {
            var asesoria = await _context.Asesoria.FindAsync(id);
            if (asesoria == null)
            {
                return NotFound();
            }

            _context.Asesoria.Remove(asesoria);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AsesoriaExists(long id)
        {
            return _context.Asesoria.Any(e => e.AsesoriaID == id);
        }

        [HttpGet]
        [Route("GetAsesoriaCatalog")]
        public async Task<ActionResult<IEnumerable<Asesoria>>> GetAsesoriaCatalog()
        {

            List<Asesoria> items = await _context.Asesoria.FromSqlRaw("EXECUTE [dbo].[uspAsesoria] {0}   ", (Int16)DBAction.SELECT ).ToListAsync();
            //if (items != null && items.Count() > 0)
            //{
            //    item = items.FirstOrDefault(i => i.CUENTAUSUARIO == USUARIO);
            //}
            return items;
        }

        [HttpGet]
        [Route("GetPersonaCatValue")]
        public async Task<ActionResult<IEnumerable<Asesoria>>> GetPersonaCatValue()
        {

            Guid ResulID = new Guid();
            List<Asesoria> items = await _context.Asesoria.FromSqlRaw("EXECUTE [dbo].[uspPersona] {0}   ", (Int16)DBAction.SELECT).ToListAsync();
            //if (items != null && items.Count() > 0)
            //{
            //    item = items.FirstOrDefault(i => i.CUENTAUSUARIO == USUARIO);
            //}
            return items;
        }



        ///Faltan
        ///

        [HttpGet]
        [Route("GetAsesoriaPorID/{asesoriaID}")]
        public async Task<ActionResult<IEnumerable<Asesoria>>> GetAsesoriaPorID(string asesoriaID)
        {
            Int64 ResultID = 0;
            List<Asesoria> items = await _context.Asesoria.FromSqlRaw("EXECUTE [dbo].[uspAsesoria] {0},{1},{2}   ", (Int16)DBAction.BUSCAR, ResultID,asesoriaID).ToListAsync();
            //if (items != null && items.Count() > 0)
            //{
            //    item = items.FirstOrDefault(i => i.CUENTAUSUARIO == USUARIO);
            //}

            foreach (Asesoria item in items)
            {
                item.GiroEmpresa = new GiroEmpresa();
               // item.GiroEmpresa = await _context.GiroEmp
            }
            return items;
        }
       
        /*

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
            return Request.CreateResponse(HttpStatusCode.OK, objItem.GetCatalogByTipoID(tipoAsesoriaID, activo));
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
        */

    }
}
