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
    public class PagoController : ControllerBase
    {
        private readonly CCLContext _context;

        public PagoController(CCLContext context)
        {
            _context = context;
        }

        //GET: api/
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pago>>> GetPago()
        {
            return await _context.Pago.ToListAsync();
        }

        // GET: api/PagoID/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Pago>> GetPago(Int64 id)
        {
            var pago = await _context.Pago.FindAsync(id);

            if (pago == null)
            {
                return NotFound();
            }
            return pago;
        }

        [HttpGet("GetPagoByRatificacionPatron/{RatificacionID}/{PatronID}")]
        public async Task<ActionResult<Pago>> GetPagoByRatificacionPatron(Guid RatificacionID, Guid PatronID)
        {
            try
            {
                var pago = from P in _context.Pago
                           join TP in _context.Set<TipoPago>() on P.TipoPagoID equals TP.TipoPagoID into TPLeft
                           from TipoP in TPLeft.DefaultIfEmpty()
                           where P.RatificacionID == RatificacionID && P.Activo == 1 && P.PatronID == PatronID
                           select new Pago()
                           {
                               PagoID = P != null && P.PagoID > 0 ? P.PagoID : 0,
                               RatificacionID = P != null && P.RatificacionID != Guid.Empty ? P.RatificacionID : Guid.Empty,
                               PatronID = P != null && P.PatronID != Guid.Empty ? P.PatronID : Guid.Empty,
                               Monto = P != null && P.Monto != null && P.Monto > 0 ? P.Monto : 0,
                               Cheque = P != null && P.Cheque != null && P.Cheque != string.Empty && P.Cheque != "" ? P.Cheque : "",
                               Cuenta = P != null && P.Cuenta != null && P.Cuenta != string.Empty && P.Cuenta != "" ? P.Cuenta : "",
                               Banco = P != null && P.Banco != null && P.Banco != string.Empty && P.Banco != "" ? P.Banco : "",
                               SalarioDiario = P != null && P.SalarioDiario != null && P.SalarioDiario > 0 ? P.SalarioDiario : 0,
                               TipoPagoID = P != null && P.TipoPagoID > 0 ? P.TipoPagoID : 0,
                               
                               };

                Pago p = new Pago();
                if (pago.Any())
                {
                    var rat = await pago.ToListAsync();
                    p.PagoID = rat.FirstOrDefault().PagoID;
                    p.RatificacionID = rat.FirstOrDefault().RatificacionID;
                    p.PatronID = rat.FirstOrDefault().PatronID;
                    p.Monto = rat.FirstOrDefault().Monto;
                    p.Cheque = rat.FirstOrDefault().Cheque;
                    p.Cuenta = rat.FirstOrDefault().Cuenta;
                    p.Banco = rat.FirstOrDefault().Banco;
                    p.SalarioDiario = rat.FirstOrDefault().SalarioDiario;
                    p.TipoPagoID =  rat.FirstOrDefault().TipoPagoID;
                }

                return p;
            }
            catch (Exception ex)
            { return null; }

        }

        [HttpPost]
        public async Task<ActionResult<Pago>> PostPago(Pago pago)
        {
                _context.Pago.Add(pago);
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetPago", new { id = pago.PagoID }, pago);
        }
    }
}