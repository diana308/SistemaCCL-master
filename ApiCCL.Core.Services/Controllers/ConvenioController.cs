using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiCCL.Core.Services.Data;
using CCL.Core.BusinessEntities;
using System.Globalization;

namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ConvenioController : ControllerBase
    {
        private readonly CCLContext _context;

        public ConvenioController(CCLContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<Convenio>>> GetConvenio()
        {
            return await _context.Convenio.ToListAsync();
        }

        // GET: api/Conciliador/1/1
        [HttpGet]
        [Route("GetConvenioAudiencia/{audienciaId}/{activo}")]
        public async Task<ActionResult<IEnumerable<Convenio>>> GetConvenioAudiencia(Guid audienciaId, Int16 activo)
        {
            //return await _context.Conciliador.FromSqlRaw("EXECUTE [dbo].[uspConciliador] {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", (Int16)DBAction.BUSCAR, null,null,null,null, sedeId,null,null,null,null,activo).ToListAsync();

            List<Convenio> LstCon = new List<Convenio>();

            var conciliadores = from A in _context.Audiencia
                                join Conv in _context.Set<Convenio>() on A.AudienciaID equals Conv.AudienciaID into LeftAudC
                                from Co in LeftAudC.DefaultIfEmpty()
                              
                                where A.AudienciaID == audienciaId && Co.Activo == activo
                                select new Convenio()
                                {
                                    ConvenioID = Co.ConvenioID,
                                   
                                    UsuarioCaptura = Co.UsuarioCaptura,
                                    FechaCaptura = Co.FechaCaptura,
                                    UsuarioModifico = Co.UsuarioModifico,
                                    FechaModifico = Co.FechaModifico,
                                    Activo = Co.Activo,
                                    
                                    
                                };


            if (conciliadores.Any())
            {
                LstCon = await conciliadores.ToListAsync();
            }

            return LstCon;
        }


    }
}
