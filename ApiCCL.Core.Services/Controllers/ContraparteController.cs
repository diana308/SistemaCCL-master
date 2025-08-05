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
    public class ContraparteController : ControllerBase
    {
        private readonly CCLContext _context;

        public ContraparteController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Conciliador
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Contraparte>>> GetContraparte()
        {
            return await _context.Contraparte.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Contraparte>> GetContraparte(short? id)
        {
            var contraparte = await _context.Contraparte.FindAsync(id);

            if (contraparte == null)
            {
                return NotFound();
            }

            return contraparte;
        }

        [HttpGet]
        [Route("GetContraparteBySolID/{SolicitudId}")]
        public async Task<ActionResult<Contraparte>> GetContraparteBySolID(Guid? SolicitudId)
        {
            var contr = from C in _context.Set<Contraparte>()
                        join S in _context.Set<Solicitud>() on C.SolicitudID equals S.SolicitudID
                        join TS in _context.Set<TipoSujeto>() on C.TipoPersonaID equals TS.TipoSujetoID
                        join B in _context.Set<Buzon>() on C.ContraparteValidadoID equals B.PropietarioID into BContraparte
                        from BCon in BContraparte.DefaultIfEmpty()
                        join DI in _context.Set<Digitalizacion>() on BCon.DigitalizacionID equals DI.DigitalizacionID into DIContraparte
                        from DICont in DIContraparte.DefaultIfEmpty ()
                        join RA in _context.Set<RamaEmpresa>() on C.RamaEmpresaID equals RA.RamaEmpresaID
                        join GI in _context.Set<GiroEmpresa>() on C.GiroEmpresaID equals GI.GiroEmpresaID
                        join Dom in _context.Set<Domicilio>() on C.DomicilioID equals Dom.DomicilioID
                        where S.SolicitudID == SolicitudId && C.ContraparteValidadoID.ToString() != "00000000-0000-0000-0000-000000000000"
                        select new Contraparte
                        {
                            ContraparteID = C.ContraparteID,
                            SolicitudID = SolicitudId,
                            TipoPersonaID = TS.TipoSujetoID,
                            TipoPersona = new TipoSujeto() { TipoSujetoID = TS.TipoSujetoID },
                            Activo = C.Activo,
                            Buzon = new Buzon() { BuzonID = BCon.BuzonID },
                            Clave = C.Clave,
                            Nombre = C.Nombre,
                            PrimerApellido = C.PrimerApellido,
                            SegundoApellido = C.SegundoApellido,
                            EsEmpleado = C.EsEmpleado,
                            ContraparteValidadoID = C.ContraparteValidadoID,
                            Digitalizacion = new Digitalizacion() { DigitalizacionID = DICont.DigitalizacionID },
                            Domicilio = new Domicilio() { Activo = Dom.Activo }
                        };




            //      Entidad EN WITH(NOLOCK) ON C.EntidadID = EN.EntidadID LEFT JOIN

            //      Municipio M WITH(NOLOCK) ON C.MunicipioID = M.MunicipioID LEFT JOIN

            //      Localidad L WITH(NOLOCK) ON C.LocalidadID = L.LocalidadID LEFT JOIN

            //      TipoVialidad TV WITH(NOLOCK) ON C.TipoVialidadID = TV.TipoVialidadID  LEFT JOIN

            //      Empresa E WITH(NOLOCK) ON C.ContraparteValidadoID = E.EmpresaID LEFT JOIN

            //      Persona P WITH(NOLOCK) ON C.ContraparteValidadoID = P.PersonaID LEFT JOIN

            //      RepresentanteSolicitud RS WITH(NOLOCK) ON S.SolicitudID = RS.SolicitudID AND C.ContraparteValidadoID = RS.EmpresaID AND RS.Activo = 1 LEFT JOIN

            //      Representante REP WITH(NOLOCK) ON RS.RepresentanteID = REP.RepresentanteID

            //          C.[ContraparteID],
            //C.[SolicitudID],
            //C.TipoPersonaID,
            //C.[Clave],
            //C.[Nombre],
            //C.[RazonSocial],
            //C.[PrimerApellido],
            //C.[SegundoApellido],
            //C.EsFuente,
            //C.RamaEmpresaID,
            //R.Nombre Rama,
            //      C.ContraparteValidadoID,
            //C.DomicilioValidadoID,
            //C.GiroEmpresaID,
            //C.GiroObservaciones, 
            //G.Nombre Giro,
            //      C.DomicilioID,
            //C.[UsuarioCaptura],
            //C.[FechaCaptura],
            //C.[UsuarioModifico],
            //C.[FechaModifico],
            //C.[Activo],
            //C.DomicilioID,
            //C.EntidadID,
            //EN.Nombre Entidad,
            //      C.MunicipioID,
            //M.Nombre Municipio,
            //      C.LocalidadID,
            //L.NombreLocalidad Localidad,
            //      C.TipoVialidadID, 
            //TV.Nombre TipoVialidad,
            //      C.Calle,
            //C.TipoPersonaID,
            //C.CP,
            //C.Colonia,
            //C.EsNuevaColonia,
            //'' AS Observaciones,
            //      C.NumeroExterior,
            //C.NumeroInterior,
            //C.ReferenciaCalles,
            //C.Latitud,
            //C.Longitud,
            //B.DigitalizacionID,
            //B.Activo AS ActivoBuzon,
            //EN.Nombre AS NombreEntidad,
            //M.Nombre As NombreMunicipio,
            //L.NombreLocalidad,
            //TV.Nombre AS NombreTipoVialidad,
            //B.PropietarioID,
            //DI.Nombre AS NombreDigitalizacion,
            //DI.NumeroExpediente AS NumeroExpedienteDigitalizacion,
            //S.NumeroExpediente,
            //TP.Nombre AS NombreTipoPersona,
            //E.EmpresaID,
            //E.RFC,
            //E.RazonSocial RazonSocialEmpresa,
            //      E.NombreComercial,
            //REP.Nombre + ' ' + REP.PrimerApellido + ' ' + REP.SegundoApellido Representante,
            //REP.Nombre RepresentanteNombre,
            //      REP.PrimerApellido RepresentantePrimerApellido,
            //      REP.SegundoApellido RepresentanteSegundoApellido,
            //      P.PersonaID ,
            //P.CURP,
            //P.Nombre NombrePersona,
            //      P.PrimerApellido PrimerApellidoPersona,
            //      P.SegundoApellido SegundoApellidoPersona

            Contraparte con = new Contraparte();
            if (contr.Any())
            {
                var lstcon = await contr.ToListAsync();
                con = lstcon.FirstOrDefault();

            }

            if (contr == null)
            {
                return NotFound();
            }

            return con;
        }


        [HttpGet]
        [Route("GetContraparteBySolicitudID/{SolicitudId}")]
        public async Task<ActionResult<List<Contraparte>>> GetContraparteBySolicitudID(Guid? SolicitudId)
        {
            List<Contraparte> listcon = new List<Contraparte>();
            Contraparte con = new Contraparte();
            try
            {
                var contr = from C in _context.Set<Contraparte>()
                            //join S in _context.Set<Solicitud>() on C.SolicitudID equals S.SolicitudID


                            join TS in _context.Set<TipoSujeto>() on C.TipoPersonaID equals TS.TipoSujetoID
                            join B in _context.Set<Buzon>() on C.ContraparteValidadoID equals B.PropietarioID into BContraparte
                            from BCon in BContraparte.DefaultIfEmpty()

                            join Domi in _context.Set<Domicilio>() on C.DomicilioID equals Domi.DomicilioID into DomiNV
                            from Dom in DomiNV.DefaultIfEmpty()
                            join Mpio in _context.Set<Municipio>() on C.MunicipioID equals Mpio.MunicipioID into MpioNV
                            from MuNV in MpioNV.DefaultIfEmpty()
                            join Enti in _context.Set<Entidad>() on C.EntidadID equals Enti.EntidadID into EntiNV
                            from EnNV in EntiNV.DefaultIfEmpty()

                            join P in _context.Set<Persona>() on C.ContraparteValidadoID equals P.PersonaID into PValidado
                            from PVal in PValidado.DefaultIfEmpty()
                            join E in _context.Set<Empresa>() on C.ContraparteValidadoID equals E.EmpresaID into EValidado
                            from EVal in EValidado.DefaultIfEmpty()

                            join D in _context.Set<Domicilio>() on C.DomicilioValidadoID equals D.DomicilioID into DValidado
                            from DVal in DValidado.DefaultIfEmpty()
                            join M in _context.Set<Municipio>() on DVal.MunicipioID equals M.MunicipioID into MValidado
                            from MVal in MValidado.DefaultIfEmpty()
                            join Ent in _context.Set<Entidad>() on DVal.MunicipioID equals Ent.EntidadID into EntValidado
                            from EnVal in EntValidado.DefaultIfEmpty()

                            join Ra in _context.Set<RamaEmpresa>() on C.RamaEmpresaID equals Ra.RamaEmpresaID into RaValidado
                            from RaVal in RaValidado.DefaultIfEmpty()

                            join Gi in _context.Set<GiroEmpresa>() on C.GiroEmpresaID equals Gi.GiroEmpresaID into GiValidado
                            from GiVal in GiValidado.DefaultIfEmpty()

                            join RS in _context.Set<RepresentanteSolicitud>() on new { C.SolicitudID, EmpresaID = C.ContraparteValidadoID, } equals new { RS.SolicitudID, EmpresaID = RS.EmpresaID, } into RSJoin
                            from RSVal in RSJoin.DefaultIfEmpty()

                            join REP in _context.Set<Representante>() on RSVal.RepresentanteID equals REP.RepresentanteID into REPJoin
                            from REPVal in REPJoin.DefaultIfEmpty()

                            where C.SolicitudID == SolicitudId
                            select new Contraparte
                            {
                                Buzon = new Buzon()
                                {
                                    BuzonID = BCon != null && BCon.BuzonID != Guid.Empty ? BCon.BuzonID : Guid.Empty,
                                },
                                ContraparteID = C.ContraparteID,
                                SolicitudID = SolicitudId,
                                TipoPersona = new TipoSujeto() { TipoSujetoID = TS.TipoSujetoID },
                                Clave = (PVal != null && !string.IsNullOrWhiteSpace(PVal.CURP)) ? PVal.CURP : (EVal != null && !string.IsNullOrWhiteSpace(EVal.RFC)) ? EVal.RFC : C.Clave,
                                Nombre = PVal != null && !string.IsNullOrWhiteSpace(PVal.Nombre) ? PVal.Nombre : C.Nombre,
                                PrimerApellido = PVal != null && !string.IsNullOrWhiteSpace(PVal.PrimerApellido) ? PVal.PrimerApellido : C.PrimerApellido,
                                SegundoApellido = PVal != null && !string.IsNullOrWhiteSpace(PVal.SegundoApellido) ? PVal.SegundoApellido : C.SegundoApellido,
                                RazonSocial = EVal != null && !string.IsNullOrWhiteSpace(EVal.RazonSocial) ? EVal.RazonSocial : C.RazonSocial,
                                EsEmpleado = C.EsEmpleado,
                                ContraparteValidadoID = C.ContraparteValidadoID,
                                DomicilioID = C.DomicilioValidadoID > 0 ? C.DomicilioValidadoID : C.DomicilioID,
                                RamaEmpresaID = C.RamaEmpresaID > 0 ? C.RamaEmpresaID : C.RamaEmpresaID,
                                RamaEmpresa = new RamaEmpresa()
                                {
                                    RamaEmpresaID = RaVal != null && RaVal.RamaEmpresaID > 0 ? RaVal.RamaEmpresaID : Convert.ToInt16(0),

                                    Nombre = RaVal != null && !string.IsNullOrWhiteSpace(RaVal.Nombre) ? RaVal.Nombre : "",
                                },
                                GiroEmpresa = new GiroEmpresa()
                                {
                                    GiroEmpresaID = GiVal != null && GiVal.GiroEmpresaID > 0 ? GiVal.GiroEmpresaID : Convert.ToInt32(0),

                                    Nombre = GiVal != null && !string.IsNullOrWhiteSpace(GiVal.Nombre) ? GiVal.Nombre : "",
                                },
                                Domicilio = new Domicilio()
                                {
                                    DomicilioID = C.DomicilioValidadoID > 0 ? C.DomicilioValidadoID : C.DomicilioID,
                                    Calle = DVal != null && !string.IsNullOrWhiteSpace(DVal.Calle) ? DVal.Calle : C.Calle,
                                    NumeroExterior = DVal != null && !string.IsNullOrWhiteSpace(DVal.NumeroExterior) ? DVal.NumeroExterior : C.NumeroExterior,
                                    NumeroInterior = DVal != null && !string.IsNullOrWhiteSpace(DVal.NumeroInterior) ? DVal.NumeroInterior : C.NumeroInterior,
                                    Colonia = DVal != null && !string.IsNullOrWhiteSpace(DVal.Colonia) ? DVal.Colonia : C.Colonia,
                                    //Activo = C.Activo,
                                    CP = DVal != null && !string.IsNullOrWhiteSpace(DVal.CP) ? DVal.CP : C.CP,
                                    Municipio = new Municipio()
                                    {
                                        MunicipioID = MVal != null && !string.IsNullOrWhiteSpace(MVal.MunicipioID) ? MVal.MunicipioID : C.MunicipioID,
                                        Nombre = MVal != null && !string.IsNullOrWhiteSpace(MVal.Nombre) ? MVal.Nombre : MuNV.Nombre,
                                    },
                                    Entidad = new Entidad()
                                    {
                                        EntidadID = EnVal != null && !string.IsNullOrWhiteSpace(EnVal.EntidadID) ? EnVal.EntidadID : C.EntidadID,
                                        Nombre = EnVal != null && !string.IsNullOrWhiteSpace(EnVal.Nombre) ? EnVal.Nombre : EnNV.Nombre,
                                    },
                                },
                                Persona = new Persona()
                                {
                                    PersonaID = PVal != null && PVal.PersonaID != Guid.Empty ? PVal.PersonaID : Guid.Empty,
                                    CURP = PVal != null && !string.IsNullOrWhiteSpace(PVal.CURP) ? PVal.CURP : "",
                                    Nombre = PVal != null && !string.IsNullOrWhiteSpace(PVal.Nombre) ? PVal.Nombre : "",
                                    PrimerApellido = PVal != null && !string.IsNullOrWhiteSpace(PVal.PrimerApellido) ? PVal.PrimerApellido : "",
                                    SegundoApellido = PVal != null && !string.IsNullOrWhiteSpace(PVal.SegundoApellido) ? PVal.SegundoApellido : "",
                                    Representante = new Representante()
                                    {
                                        RepresentanteID = REPVal != null && REPVal.RepresentanteID > 0 ? REPVal.RepresentanteID : 0,
                                        Nombre = REPVal != null && !string.IsNullOrWhiteSpace(REPVal.Nombre) ? REPVal.Nombre : "",
                                        PrimerApellido = REPVal != null && !string.IsNullOrWhiteSpace(REPVal.PrimerApellido) ? REPVal.PrimerApellido : "",
                                        SegundoApellido = REPVal != null && !string.IsNullOrWhiteSpace(REPVal.SegundoApellido) ? REPVal.SegundoApellido : "",
                                    },
                                    Domicilio = new Domicilio()
                                    {
                                        DomicilioID = C.DomicilioValidadoID > 0 ? C.DomicilioValidadoID : C.DomicilioID,
                                        Calle = DVal != null && !string.IsNullOrWhiteSpace(DVal.Calle) ? DVal.Calle : C.Calle,
                                        NumeroExterior = DVal != null && !string.IsNullOrWhiteSpace(DVal.NumeroExterior) ? DVal.NumeroExterior : C.NumeroExterior,
                                        NumeroInterior = DVal != null && !string.IsNullOrWhiteSpace(DVal.NumeroInterior) ? DVal.NumeroInterior : C.NumeroInterior,
                                        Colonia = DVal != null && !string.IsNullOrWhiteSpace(DVal.Colonia) ? DVal.Colonia : C.Colonia,
                                        //Activo = C.Activo,
                                        CP = DVal != null && !string.IsNullOrWhiteSpace(DVal.CP) ? DVal.CP : C.CP,
                                        Municipio = new Municipio()
                                        {
                                            MunicipioID = MVal != null && !string.IsNullOrWhiteSpace(MVal.MunicipioID) ? MVal.MunicipioID : C.MunicipioID,
                                            Nombre = MVal != null && !string.IsNullOrWhiteSpace(MVal.Nombre) ? MVal.Nombre : MuNV.Nombre,
                                        },
                                        Entidad = new Entidad()
                                        {
                                            EntidadID = EnVal != null && !string.IsNullOrWhiteSpace(EnVal.EntidadID) ? EnVal.EntidadID : C.EntidadID,
                                            Nombre = EnVal != null && !string.IsNullOrWhiteSpace(EnVal.Nombre) ? EnVal.Nombre : EnNV.Nombre,
                                        }
                                    },
                                },
                                Empresa = new Empresa()
                                {
                                    EmpresaID = EVal != null && EVal.EmpresaID != Guid.Empty ? EVal.EmpresaID : Guid.Empty,
                                    RFC = EVal != null && !string.IsNullOrWhiteSpace(EVal.RFC) ? EVal.RFC : "",
                                    RazonSocial = EVal != null && !string.IsNullOrWhiteSpace(EVal.RazonSocial) ? EVal.RazonSocial : "",
                                    Representante = new Representante()
                                    {
                                        RepresentanteID = REPVal != null && REPVal.RepresentanteID > 0 ? REPVal.RepresentanteID : 0,
                                        Nombre = REPVal != null && !string.IsNullOrWhiteSpace(REPVal.Nombre) ? REPVal.Nombre : "",
                                        PrimerApellido = REPVal != null && !string.IsNullOrWhiteSpace(REPVal.PrimerApellido) ? REPVal.PrimerApellido : "",
                                        SegundoApellido = REPVal != null && !string.IsNullOrWhiteSpace(REPVal.SegundoApellido) ? REPVal.SegundoApellido : "",
                                    },
                                    Domicilio = new Domicilio()
                                    {
                                        DomicilioID = C.DomicilioValidadoID > 0 ? C.DomicilioValidadoID : C.DomicilioID,
                                        Calle = DVal != null && !string.IsNullOrWhiteSpace(DVal.Calle) ? DVal.Calle : C.Calle,
                                        NumeroExterior = DVal != null && !string.IsNullOrWhiteSpace(DVal.NumeroExterior) ? DVal.NumeroExterior : C.NumeroExterior,
                                        NumeroInterior = DVal != null && !string.IsNullOrWhiteSpace(DVal.NumeroInterior) ? DVal.NumeroInterior : C.NumeroInterior,
                                        Colonia = DVal != null && !string.IsNullOrWhiteSpace(DVal.Colonia) ? DVal.Colonia : C.Colonia,
                                       // Activo = C.Activo,
                                        CP = DVal != null && !string.IsNullOrWhiteSpace(DVal.CP) ? DVal.CP : C.CP,
                                        Municipio = new Municipio()
                                        {
                                            MunicipioID = MVal != null && !string.IsNullOrWhiteSpace(MVal.MunicipioID) ? MVal.MunicipioID : C.MunicipioID,
                                            Nombre = MVal != null && !string.IsNullOrWhiteSpace(MVal.Nombre) ? MVal.Nombre : MuNV.Nombre,
                                        },
                                        Entidad = new Entidad()
                                        {
                                            EntidadID = EnVal != null && !string.IsNullOrWhiteSpace(EnVal.EntidadID) ? EnVal.EntidadID : C.EntidadID,
                                            Nombre = EnVal != null && !string.IsNullOrWhiteSpace(EnVal.Nombre) ? EnVal.Nombre : EnNV.Nombre,
                                        }
                                    },

                                },

                            };

                if (contr.Any())
                {
                    listcon = await contr.ToListAsync();
                }
                if (contr == null)
                {
                    return NotFound();
                }
                return listcon;
            }
            catch (Exception ex)
            {
                return listcon;
            }

        }

        // PUT: api/Contraparte/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutContraparte(Int64? id, Contraparte contraparte)
        {
            if (id != contraparte.ContraparteID)
            {
                return BadRequest();
            }

            _context.Entry(contraparte).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ContraparteExists(id))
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

        // POST: api/Conciliador
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Contraparte>> PostContraparte(Contraparte contraparte)
        {
            _context.Contraparte.Add(contraparte);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetContraparte", new { id = contraparte.ContraparteID }, contraparte);
        }

        // DELETE: api/Contraparte/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteConciliador(Int64? id)
        {
            var contraparte = await _context.Contraparte.FindAsync(id);
            if (contraparte == null)
            {
                return NotFound();
            }

            _context.Contraparte.Remove(contraparte);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ContraparteExists(Int64? id)
        {
            return _context.Contraparte.Any(e => e.ContraparteID == id);
        }
    }
}
