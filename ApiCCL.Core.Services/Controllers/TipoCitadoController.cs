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
    public class TipoCitadoController : ControllerBase
    {
        private readonly CCLContext _context;

        public TipoCitadoController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/TipoCitado
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoCitado>>> GetTipoCitado()
        {
            return await _context.TipoCitado.ToListAsync();
        }

        // GET: api/MotivoAbstencion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoCitado>> GetTipoCitado(short id)
        {
            var tipoCitado = await _context.TipoCitado.FindAsync(id);

            if (tipoCitado == null)
            {
                return NotFound();
            }

            return tipoCitado;
        }

        [HttpGet]
        [Route("GetCatTipoCitado/{activo}")]
        public async Task<ActionResult<IEnumerable<TipoCitado>>> GetCatTipoCitado(short activo)
        {
            var lst = from TC in _context.TipoCitado
                      where TC.Activo == 1
                      select new TipoCitado()
                      {
                          TipoCitadoID = TC.TipoCitadoID,
                          Nombre = TC.Nombre,
                          Activo = TC.Activo,
                          UsuarioCaptura = TC.UsuarioCaptura,
                          FechaCaptura = TC.FechaCaptura,
                          UsuarioModifico = TC.UsuarioModifico,
                          FechaModifico = TC.FechaModifico,
                      };
            var lstTC = await lst.ToListAsync();

            if (lstTC == null)
            {
                return NotFound();
            }
            return lstTC;
        }

    }
}
