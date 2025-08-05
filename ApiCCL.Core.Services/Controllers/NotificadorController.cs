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
    public class NotificadorController : ControllerBase
    {

        private readonly CCLContext _context;

        public NotificadorController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Notificador
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Notificador>>> GetNotificador()
        {
            return await _context.Notificador.ToListAsync();
        }

        // GET: api/Notificador/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Notificador>> GetTipoCitado(short id)
        {
            var notificador = await _context.Notificador.FindAsync(id);

            if (notificador == null)
            {
                return NotFound();
            }

            return notificador;
        }

        [HttpGet]
        [Route("GetCatNotificador/{activo}")]
        public async Task<ActionResult<IEnumerable<Notificador>>> GetCatNotificador(short activo)
        {
            var lst = from N in _context.Notificador
                      where N.Activo == 1
                      select new Notificador()
                      {
                          NotificadorID = N.NotificadorID,
                          Nombre = N.Nombre,
                          Activo = N.Activo,
                          UsuarioCaptura = N.UsuarioCaptura,
                          FechaCaptura = N.FechaCaptura,
                          UsuarioModifico = N.UsuarioModifico,
                          FechaModifico = N.FechaModifico,
                      };

            var lstNot = await lst.ToListAsync();

            if (lstNot == null)
            {
                return NotFound();
            }
            return lstNot;
        }

        [HttpGet]
        [Route("GetCatNotificadorXSede/{sedeid}/{activo}")]
        public async Task<ActionResult<IEnumerable<Notificador>>> GetCatNotificadorXSede(short sedeid, short activo)
        {
            var lst = from N in _context.Notificador
                      where N.Activo == 1 && N.SedeID == sedeid
                      select new Notificador()
                      {
                          NotificadorID = N.NotificadorID,
                          Nombre = N.Nombre,
                          Activo = N.Activo,
                          UsuarioCaptura = N.UsuarioCaptura,
                          FechaCaptura = N.FechaCaptura,
                          UsuarioModifico = N.UsuarioModifico,
                          FechaModifico = N.FechaModifico,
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
