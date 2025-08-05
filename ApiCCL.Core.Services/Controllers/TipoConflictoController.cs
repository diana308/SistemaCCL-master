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
    public class TipoConflictoController : ControllerBase
    {
        private readonly CCLContext _context;

        public TipoConflictoController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/TipoConflicto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoConflicto>>> GetTipoConflicto()
        {
            var lst = from TC in _context.TipoConflicto                     
                      where TC.Activo == 1
                      select new TipoConflicto()
                      {
                          TipoConflictoID = TC.TipoConflictoID,
                          Nombre = TC.Nombre,
                          Activo = TC.Activo,
                          UsuarioCaptura = TC.UsuarioCaptura,
                          FechaCaptura = TC.FechaCaptura,
                          UsuarioModifico = TC.UsuarioModifico,
                          FechaModifico = TC.FechaModifico,                          
                      };
            var lstTP = await lst.ToListAsync();

            if (lstTP == null)
            {
                return NotFound();
            }
            return lstTP;
        }

        // GET: api/TipoConflicto/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoConflicto>> GetTipoConflicto(byte id)
        {
            var tipoconf = await _context.TipoConflicto.FindAsync(id);

            if (tipoconf == null)
            {
                return NotFound();
            }

            //asesoria.Excepcion = await _context.Excepcion.FindAsync(aseosria.id);
            return tipoconf;
        }

    }
}
