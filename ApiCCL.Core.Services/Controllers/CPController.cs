using ApiCCL.Core.Services.Data;
using CCL.Core.BusinessEntities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CPController : ControllerBase
    {
        private readonly CCLContext _context;

        public CPController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/CP
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CP>>> GetCP()
        {
            return await _context.CP.ToListAsync();
        }


        // GET: api/CP/5
        [HttpGet("ByCP/{Codigo}")]
        public async Task<ActionResult<List<CP>>> GetCP(string? Codigo)
        {
            var cod = from C in _context.CP
                      join M in _context.Set<Municipio>() on C.MunicipioID equals M.MunicipioID
                      join SeM in _context.Set<SedeMunicipio>() on M.MunicipioID equals SeM.MunicipioID into SeMLeft
                      from SM in SeMLeft.DefaultIfEmpty()

                      where C.Codigo == Codigo
                      select new CP()
                      {
                          Asenta = C.Asenta,
                          Ciudad = C.Ciudad,
                          Codigo = C.Codigo,
                          CodPos = C.CodPos,
                          CveCiudad = C.CveCiudad,
                          CveEstado = C.CveEstado,
                          CveMnpio = C.CveMnpio,
                          CveTipoAsenta = C.CveTipoAsenta,
                          DescEstado = C.DescEstado,
                          DescMnpio = C.DescMnpio,
                          DescTipoAsenta = C.DescTipoAsenta,
                          Oficina = C.Oficina,
                          TipoAs = C.TipoAs,
                          idAsentaCPcons = C.idAsentaCPcons,
                          Zona = C.Zona,
                          Municipio = new Municipio()
                          {
                              MunicipioID = C.MunicipioID,
                              Nombre = M.Nombre,
                              SedeMunicipio = new SedeMunicipio() 
                              { 
                                  MunicipioID = M != null && M.MunicipioID != null && M.MunicipioID != string.Empty && M.MunicipioID != "" ?  M.MunicipioID : "",
                                  SedeID = SM != null && SM.SedeID > 0 ? SM.SedeID : (short)0,
                              }

                          },
                      };
            var lstCP = await cod.ToListAsync();

            if (cod == null)
            {
                return NotFound();
            }

            return lstCP;
        }

        [HttpGet("ByEntidadMunicipio/{CveEstado}/{MunicipioID}")]
        public async Task<ActionResult<List<CP>>> GetCP(string? CveEstado, string? MunicipioID)
        {
            var cod = from C in _context.CP
                      join M in _context.Set<Municipio>() on C.MunicipioID equals M.MunicipioID
                      join SM in _context.Set<SedeMunicipio>() on M.MunicipioID equals SM.MunicipioID

                      where C.CveEstado == CveEstado && C.MunicipioID == MunicipioID
                      select new CP()
                      {
                          Asenta = C.Asenta,
                          Ciudad = C.Ciudad,
                          Codigo = C.Codigo,
                          CodPos = C.CodPos,
                          CveCiudad = C.CveCiudad,
                          CveEstado = C.CveEstado,
                          CveMnpio = C.CveMnpio,
                          CveTipoAsenta = C.CveTipoAsenta,
                          DescEstado = C.DescEstado,
                          DescMnpio = C.DescMnpio,
                          DescTipoAsenta = C.DescTipoAsenta,
                          Oficina = C.Oficina,
                          TipoAs = C.TipoAs,
                          idAsentaCPcons = C.idAsentaCPcons,
                          Zona = C.Zona,
                          Municipio = new Municipio()
                          {
                              MunicipioID = C.MunicipioID,
                              Nombre = M.Nombre,
                              SedeMunicipio = (new SedeMunicipio() { MunicipioID = M.MunicipioID, SedeID = SM.SedeID })
                          },
                      };
            var lstCP = await cod.ToListAsync();

            if (cod == null)
            {
                return NotFound();
            }

            return lstCP;
        }

        // PUT: api/CP/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCP(string? id, CP cp)
        {
            if (id != cp.Codigo)
            {
                return BadRequest();
            }

            _context.Entry(cp).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CPExists(id))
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

        // POST: api/CP
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CP>> PostCP(CP cp)
        {
            _context.CP.Add(cp);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCP", new { id = cp.Codigo }, cp);
        }

        // DELETE: api/CP/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCP(string? id)
        {
            var cp = await _context.CP.FindAsync(id);
            if (cp == null)
            {
                return NotFound();
            }

            _context.CP.Remove(cp);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CPExists(string? id)
        {
            return _context.CP.Any(e => e.Codigo == id);
        }
    }
}
