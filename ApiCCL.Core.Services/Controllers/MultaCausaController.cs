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
    public class MultaCausaController : ControllerBase
    {

        private readonly CCLContext _context;

        public MultaCausaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Notificador
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MultaCausa>>> GetNotificador()
        {
            var lst = from MC in _context.MultaCausa
                      where MC.Activo == 1
                      select new MultaCausa()
                      {
                          MultaCausaID = MC.MultaCausaID,
                          Nombre = MC.Nombre,
                          Activo = MC.Activo,
                          UsuarioCaptura = MC.UsuarioCaptura,
                          FechaCaptura = MC.FechaCaptura,
                          UsuarioModifico = MC.UsuarioModifico,
                          FechaModifico = MC.FechaModifico,
                      };

            var lstNot = await lst.ToListAsync();

            if (lstNot == null)
            {
                return NotFound();
            }
            return lstNot;
        }
    }
}
