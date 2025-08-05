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
    public class PrecapturaPagoController : ControllerBase
    {
        private readonly CCLContext _context;

        public PrecapturaPagoController(CCLContext context)
        {
            _context = context;
        }

        //GET: api/
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrecapturaPago>>> GetPrecapturaPago()
        {
            return await _context.PrecapturaPago.ToListAsync();
        }

        // GET: api/PrecapturaPagoID/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PrecapturaPago>> GetPrecapturaPago(Int64 id)
        {
            var precapturaPago = await _context.PrecapturaPago.FindAsync(id);

            if (precapturaPago == null)
            {
                return NotFound();
            }
            return precapturaPago;
        }

        [HttpGet("GetPrecapturaPagoByRatificacion/{PrecapturaRatificacionID}")]
        public async Task<ActionResult<PrecapturaPago>> GetPrecapturaPagoByRatificacionPatron(Guid PrecapturaRatificacionID)
        {
            try
            {
                var pago = from P in _context.PrecapturaPago
                           join TP in _context.Set<TipoPago>() on P.TipoPagoID equals TP.TipoPagoID into TPLeft
                           from TipoP in TPLeft.DefaultIfEmpty()
                           where P.PrecapturaRatificacionID == PrecapturaRatificacionID && P.Activo == 1
                           select new PrecapturaPago()
                           {
                               PrecapturaPagoID = P != null && P.PrecapturaPagoID > 0 ? P.PrecapturaPagoID : 0,
                               PrecapturaRatificacionID = P != null && P.PrecapturaRatificacionID != Guid.Empty ? P.PrecapturaRatificacionID : Guid.Empty,
                               PatronID = P != null && P.PatronID != Guid.Empty ? P.PatronID : Guid.Empty,
                               Monto = P != null && P.Monto != null && P.Monto > 0 ? P.Monto : 0,
                               Cheque = P != null && P.Cheque != null && P.Cheque != string.Empty && P.Cheque != "" ? P.Cheque : "",
                               Cuenta = P != null && P.Cuenta != null && P.Cuenta != string.Empty && P.Cuenta != "" ? P.Cuenta : "",
                               Banco = P != null && P.Banco != null && P.Banco != string.Empty && P.Banco != "" ? P.Banco : "",
                               SalarioDiario = P != null && P.SalarioDiario != null && P.SalarioDiario > 0 ? P.SalarioDiario : 0,
                               TipoPagoID = P != null && P.TipoPagoID > 0 ? P.TipoPagoID : 0,

                           };

                PrecapturaPago p = new PrecapturaPago();
                if (pago.Any())
                {
                    var rat = await pago.ToListAsync();
                    p.PrecapturaPagoID = rat.FirstOrDefault().PrecapturaPagoID;
                    p.PrecapturaRatificacionID = rat.FirstOrDefault().PrecapturaRatificacionID;
                    p.PatronID = rat.FirstOrDefault().PatronID;
                    p.Monto = rat.FirstOrDefault().Monto;
                    p.Cheque = rat.FirstOrDefault().Cheque;
                    p.Cuenta = rat.FirstOrDefault().Cuenta;
                    p.Banco = rat.FirstOrDefault().Banco;
                    p.SalarioDiario = rat.FirstOrDefault().SalarioDiario;
                    p.TipoPagoID = rat.FirstOrDefault().TipoPagoID;
                }
                return p;
            }
            catch (Exception ex)
            { return null; }
        }

        [HttpPost]
        public async Task<ActionResult<PrecapturaPago>> PostPrecapturaPago(PrecapturaPago precapturaPago)
        {
            _context.PrecapturaPago.Add(precapturaPago);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetPrecapturaPago", new { id = precapturaPago.PrecapturaPagoID }, precapturaPago);
        }
    }
}