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
    public class PrecapturaPagoDiferidoController : ControllerBase
    {
        private readonly CCLContext _context;

        public PrecapturaPagoDiferidoController(CCLContext context)
        {
            _context = context;
        }

        //GET: api/
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrecapturaPagoDiferido>>> GetPrecapturaPagoDiferido()
        {
            return await _context.PrecapturaPagoDiferido.ToListAsync();
        }

        // GET: api/PrecapturaPagoDiferidoID/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PrecapturaPagoDiferido>> GetPrecapturaPagoDiferido(Int64 id)
        {
            var precapturaPagoDiferido = await _context.PrecapturaPagoDiferido.FindAsync(id);

            if (precapturaPagoDiferido == null)
            {
                return NotFound();
            }
            return precapturaPagoDiferido;
        }


        [HttpGet("GetPrecapturaPagoDiferidoByRatificacion/{PrecapturaRatificacionID}")]
        public async Task<ActionResult<List<PrecapturaPagoDiferido>>> GetPrecapturaPagoDiferidoByRatificacion(Guid PrecapturaRatificacionID)
        //public async Task<ActionResult<IEnumerable<PrecapturaPagoDiferido>>> GetPrecapturaPagoDiferidoByRatificacion(Guid PrecapturaRatificacionID)
        {
            //try
            //{
            //    var pagoDiferido = from P in _context.PrecapturaPagoDiferido
            //               //join TP in _context.Set<TipoPago>() on P.TipoPagoID equals TP.TipoPagoID into TPLeft
            //               //from TipoP in TPLeft.DefaultIfEmpty()
            //               where P.PrecapturaRatificacionID == PrecapturaRatificacionID && P.Activo == 1 /*&& P.PrecapturaPatronID == PrecapturaPatronID*/
            //               select new PrecapturaPagoDiferido()
            //               {
            //                   PrecapturaPagoDiferidoID = P != null && P.PrecapturaPagoDiferidoID > 0 ? P.PrecapturaPagoDiferidoID : 0,
            //                   PrecapturaRatificacionID = P != null && P.PrecapturaRatificacionID != Guid.Empty ? P.PrecapturaRatificacionID : Guid.Empty,
            //                   //PrecapturaPatronID = P != null && P.PrecapturaPatronID != Guid.Empty ? P.PrecapturaPatronID : Guid.Empty,
            //                   //Monto = P != null && P.Monto != null && P.Monto > 0 ? P.Monto : 0,
            //                   //Cheque = P != null && P.Cheque != null && P.Cheque != string.Empty && P.Cheque != "" ? P.Cheque : "",
            //                   //Cuenta = P != null && P.Cuenta != null && P.Cuenta != string.Empty && P.Cuenta != "" ? P.Cuenta : "",
            //                   //Banco = P != null && P.Banco != null && P.Banco != string.Empty && P.Banco != "" ? P.Banco : "",
            //                   //SalarioDiario = P != null && P.SalarioDiario != null && P.SalarioDiario > 0 ? P.SalarioDiario : 0,
            //                   //TipoPago = new TipoPago() { TipoPagoID = P.TipoPagoID ?? Convert.ToInt16(0), Nombre = TipoP.Nombre },

            //               };

            //    PrecapturaPagoDiferido p = new PrecapturaPagoDiferido();
            //    if (pagoDiferido.Any())
            //    {
            //        var rat = await pagoDiferido.ToListAsync();
            //        p.PrecapturaPagoDiferidoID = rat.FirstOrDefault().PrecapturaPagoDiferidoID;
            //        //p.PrecapturaRatificacionID = rat.FirstOrDefault().PrecapturaRatificacionID;
            //        //p.PrecapturaPatronID = rat.FirstOrDefault().PrecapturaPatronID;
            //        //p.Monto = rat.FirstOrDefault().Monto;
            //        //p.Cheque = rat.FirstOrDefault().Cheque;
            //        //p.Cuenta = rat.FirstOrDefault().Cuenta;
            //        //p.Banco = rat.FirstOrDefault().Banco;
            //        //p.SalarioDiario = rat.FirstOrDefault().SalarioDiario;
            //        //p.TipoPago = new TipoPago();
            //        //p.TipoPago = rat.FirstOrDefault().TipoPago;
            //    }
            //    return p;
            //}
            //catch (Exception ex)
            //{ return null; }

            try
            {
                var pPagoDiferido = from P in _context.PrecapturaPagoDiferido
                                    where P.PrecapturaRatificacionID == PrecapturaRatificacionID
                                    select new PrecapturaPagoDiferido()
                           {
                                        PrecapturaPagoDiferidoID = P != null && P.PrecapturaPagoDiferidoID > 0 ? P.PrecapturaPagoDiferidoID : 0,
                                        PrecapturaRatificacionID = P != null && P.PrecapturaRatificacionID != Guid.Empty ? P.PrecapturaRatificacionID : Guid.Empty,
                                        Numero = (short?)(P != null && P.Numero != null && P.Numero > 0 ? P.Numero : 0),
                                        FechaPago = P.FechaPago,
                                        Monto = P != null && P.Monto != null && P.Monto > 0 ? P.Monto : 0,
                                    };
                var lstPrecapturaPagoD = await pPagoDiferido.ToListAsync();

                if (lstPrecapturaPagoD == null)
                {
                    return NotFound();
                }

                return lstPrecapturaPagoD;
            }
            catch (Exception ex) { return null; }
        }

        [HttpPost]
        public async Task<ActionResult<PrecapturaPagoDiferido>> PostPrecapturaPagoDiferido(PrecapturaPagoDiferido precapturaPagoDiferido)
        {
            _context.PrecapturaPagoDiferido.Add(precapturaPagoDiferido);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetPrecapturaPagoDiferido", new { id = precapturaPagoDiferido.PrecapturaPagoDiferidoID }, precapturaPagoDiferido);
        }
    }
}