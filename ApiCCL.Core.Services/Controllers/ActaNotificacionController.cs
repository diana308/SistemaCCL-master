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
    public class ActaNotificacionController : ControllerBase
    {

        private readonly CCLContext _context;

        public ActaNotificacionController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/ActaNotificacion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActaNotificacion>>> GetActaNotificacion()
        {
            return await _context.ActaNotificacion.ToListAsync();
        }


        // GET: api/ActaNotificacion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ActaNotificacion>> GetActaNotificacion(short id)
        {
            var actaNotificacion = await _context.ActaNotificacion.FindAsync(id);

            if (actaNotificacion == null)
            {
                return NotFound();
            }

            return actaNotificacion;
        }

        [HttpGet]
        [Route("GetCatActaNotificacion/{activo}")]
        public async Task<ActionResult<IEnumerable<ActaNotificacion>>> GetCatActaNotificacion(short activo)
        {
            var lst = from AN in _context.ActaNotificacion
                      where AN.Activo == 1
                      select new ActaNotificacion()
                      {
                          ActaNotificacionID = AN.ActaNotificacionID,
                          AudienciaID = AN.AudienciaID,
                          DigitalizacionID = AN.DigitalizacionID,
                          TipoActaNotificacionID =AN.TipoActaNotificacionID,
                          FechaNotificacion = AN.FechaNotificacion,            
                          MotivoAbstencionID = AN.MotivoAbstencionID,
                          TipoCitadoID = AN.TipoCitadoID,
                          NotificadorID = AN.NotificadorID,
                          Activo = AN.Activo,
                          UsuarioCaptura = AN.UsuarioCaptura,
                          FechaCaptura = AN.FechaCaptura,
                          UsuarioModifico = AN.UsuarioModifico,
                          FechaModifico = AN.FechaModifico,
                      };
            var lstAN = await lst.ToListAsync();

            if (lstAN == null)
            {
                return NotFound();
            }
            return lstAN;
        }

        [HttpGet]
        [Route("GetActaNotificacionXDigiAud/{digitalizacionID}/{audienciaID}")]
        public async Task<ActionResult<ActaNotificacion>> GetActaNotificacionXDigiAud(Int64 digitalizacionID, Guid audienciaID)
        {
            ActaNotificacion ANoti = new ActaNotificacion();
            
            var lst = from AN in _context.ActaNotificacion
                      where AN.Activo == 1 && AN.DigitalizacionID == digitalizacionID  && AN.AudienciaID == audienciaID
                      select new ActaNotificacion()
                      {
                          ActaNotificacionID = AN.ActaNotificacionID,
                          AudienciaID = AN.AudienciaID,
                          DigitalizacionID = AN.DigitalizacionID,
                          TipoActaNotificacionID = AN.TipoActaNotificacionID,
                          FechaNotificacion = AN.FechaNotificacion,
                          MotivoAbstencionID = AN.MotivoAbstencionID,
                          TipoCitadoID = AN.TipoCitadoID,
                          NotificadorID = AN.NotificadorID,
                          Activo = AN.Activo,
                          UsuarioCaptura = AN.UsuarioCaptura,
                          FechaCaptura = AN.FechaCaptura,
                          UsuarioModifico = AN.UsuarioModifico,
                          FechaModifico = AN.FechaModifico,
                      };
            var lstAN = await lst.ToListAsync();

            if (lstAN == null)
            {
                return NotFound();
            }
            else 
            {
                ANoti = lstAN.FirstOrDefault();    
            }
            return ANoti;
        }



        // PUT: api/MotivoAbstencion/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActaNotificacion(short id, ActaNotificacion actaNotificacion)
        {
            if (id != actaNotificacion.ActaNotificacionID)
            {
                return BadRequest();
            }

            _context.Entry(actaNotificacion).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ActaNotificacionExists(id))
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

        // POST: api/MotivoAbstencion
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ActaNotificacion>> PostActaNotificacion(ActaNotificacion actaNotificacion)
        {
            if (actaNotificacion != null && actaNotificacion.ActaNotificacionID >0)
            {
                _context.Entry(actaNotificacion).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    long AID = actaNotificacion.ActaNotificacionID ?? 0;
                    if (!ActaNotificacionExists(AID))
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
            else
            {

                _context.ActaNotificacion.Add(actaNotificacion);
                await _context.SaveChangesAsync();

                return CreatedAtAction("GetActaNotificacion", new { id = actaNotificacion.ActaNotificacionID }, actaNotificacion);
            }
            
        }

        // DELETE: api/ActaNotificacion/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActaNotificacion(short id)
        {
            var actaNotificacion = await _context.ActaNotificacion.FindAsync(id);
            if (actaNotificacion == null)
            {
                return NotFound();
            }

            _context.ActaNotificacion.Remove(actaNotificacion);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ActaNotificacionExists(long id)
        {
            return _context.ActaNotificacion.Any(e => e.ActaNotificacionID == id);
        }



    }
}
