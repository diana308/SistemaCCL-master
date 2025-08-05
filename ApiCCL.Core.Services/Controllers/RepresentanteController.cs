using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiCCL.Core.Services.Data;
using CCL.Core.BusinessEntities;
using Microsoft.AspNetCore.Authorization;

namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RepresentanteController : ControllerBase
    {
        private readonly CCLContext _context;

        public RepresentanteController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Representante
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Representante>>> GetRepresentante()
        {
            Int64 ResultID = new Int64();
            List<Representante> items = await _context.Representante.FromSqlRaw("EXECUTE [dbo].[uspRepresentante] {0},{1},{2}  ", (Int16)DBAction.SELECT, null, ResultID).ToListAsync();


          foreach (Representante r in items)
          {                
              try { r.Personalidad = await _context.Personalidad.FindAsync(r.PersonalidadID); } catch { };
              try { r.Sede = await _context.Sede.FindAsync(r.SedeID); } catch { };

            }
            return items;
            

        }

       

        [HttpGet("GetCatalogBySede/{SedeID}/{Activo}")]
        public async Task<ActionResult<List<Representante>>> GetCatalogBySede(Int16 SedeID, Int16 Activo)
        {
            Int64 ResultID = new Int64();
            List<Representante> items = await _context.Representante.FromSqlRaw("EXECUTE [dbo].[uspRepresentante] {0},{1},{2},{3},{4},{5},{6},{7},{8},{9} ", (Int16)DBAction.BUSCAR, null, ResultID, null, null,
                                    null, null, null, SedeID, null, null, null, null, Activo).ToListAsync();


            foreach (Representante r in items)
            {
                try { r.Personalidad = await _context.Personalidad.FindAsync(r.PersonalidadID); } catch { };
                try { r.Sede = await _context.Sede.FindAsync(r.SedeID); } catch { };

            }
            return items;
        }

        //[Route("GetCatalogBySedeEmp/{EmpresaID}/{SedeID}/{Activo}")]
        //public HttpResponseMessage GetCatalogBySedeEmp(string EmpresaID, Int16 SedeID, Int16 Activo)

        [HttpGet("GetCatalogBySedeEmp/{EmpPerID}/{SedeID}/{Activo}")]
        public async Task<ActionResult<List<Representante>>> GetCatalogBySedeEmp(Guid EmpPerID, Int16 SedeID, Int16 Activo)
        {
            Int64 ResultID = new Int64();
            List<Representante> items = await _context.Representante.FromSqlRaw("EXECUTE [dbo].[uspRepresentante] {0},{1},{2},{3},{4},{5},{6},{7},{8},{9} ", (Int16)DBAction.BUSCAR, null, ResultID, null, null,
                                    null, EmpPerID, null,  SedeID, null, null, null, null, Activo).ToListAsync();


            foreach (Representante r in items)
            {
                try { r.Personalidad = await _context.Personalidad.FindAsync(r.PersonalidadID); } catch { };
                try { r.Sede = await _context.Sede.FindAsync(r.SedeID); } catch { };

            }
            return items;
        }
    }
}
