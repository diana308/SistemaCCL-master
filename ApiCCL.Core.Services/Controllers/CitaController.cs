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
using System.Globalization;

namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CitaController : ControllerBase
    {
        private readonly CCLContext _context;


        public CitaController(CCLContext context)
        {
            _context = context;
        }

        // GET: api/Cita
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cita>>> GetCita()
        {
            return await _context.Cita.ToListAsync();
        }

        // GET: api/Cita/GetCitas
        [HttpGet("GetCitas")]
        public async Task<ActionResult<IEnumerable<Citas>>> GetCitas()
        {
            List<Citas> citasV = new List<Citas>();
            try
            {
                var citas = from C in _context.Cita
                            join S in _context.Set<Sede>() on C.SedeID equals S.SedeID
                            join PS in _context.Set<PrecapturaRatificacion>() on C.PrecapturaRatificacionID equals PS.PrecapturaRatificacionID
                            join V in _context.Set<Ventanilla>() on C.VentanillaID equals V.VentanillaID
                            join UC in _context.Set<Usuario>() on C.UsuarioCaptura equals UC.Usr
                            join UM in _context.Set<Usuario>() on C.UsuarioModifico equals UM.Usr
                            join EC in _context.Set<EstatusCita>() on C.EstatusCitaID equals EC.EstatusCitaID
                            where
                            //C.SedeID == SedeID
                            //&& C.VentanillaID == VentanillaID
                            //&&
                            C.Activo == 1
                            select new Citas()
                            {
                                CitaID = C.CitaID,
                                PrecapturaRatificacionID = C.PrecapturaRatificacionID,
                                Trabajador = C.Trabajador ?? "",
                                Patron = C.Patron ?? "",
                                PrecapturaRatificacion = new PrecapturaRatificaciones()
                                {
                                    PrecapturaRatificacionID = PS.PrecapturaRatificacionID,
                                    NumeroExpediente = PS.NumeroExpediente ?? "",
                                },
                                CitaInicio = C.CitaInicio,
                                CitaTermino = C.CitaTermino,
                                SedeID = C.SedeID,
                                Sede = new Sede()
                                {
                                    SedeID = S.SedeID ?? 0,
                                    Nombre = S.Nombre ?? "",
                                },
                                VentanillaID = C.VentanillaID,
                                Ventanilla = new Ventanilla()
                                {
                                    VentanillaID = V.VentanillaID ?? 0,
                                    Nombre = V.Nombre ?? "",
                                },
                                EstatusCita = new EstatusCita()
                                {
                                    EstatusCitaID = (Int16)(EC.EstatusCitaID > 0 ? EC.EstatusCitaID : 0),
                                    Nombre = EC.Nombre ?? "",
                                },
                                Activo = C.Activo,
                                UsuarioCaptura = UC.Nombre + " " + UC.PrimerApellido + " " + UC.SegundoApellido,
                                FechaCaptura = C.FechaCaptura,
                                UsuarioModifico = UM.Nombre + " " + UM.PrimerApellido + " " + UM.SegundoApellido,
                                FechaModifico = C.FechaModifico

                            };
                citasV = citas.ToList();

                if (citasV == null)
                {
                    return NotFound();
                }

                return citasV;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        // GET: api/Cita/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cita>> GetCita(Int64? id)
        {
            Cita citaR = new Cita();
            try
            {
                var citas = from C in _context.Cita
                            where C.CitaID == id
                            && C.Activo == 1
                            select new Cita()
                            {
                                CitaID = C != null && C.CitaID > 0 ? C.CitaID : Convert.ToInt64(0),
                                PrecapturaRatificacionID = C != null && C.PrecapturaRatificacionID != Guid.Empty ? C.PrecapturaRatificacionID : Guid.Empty,
                                CitaInicio = C != null ? C.CitaInicio : DateTime.MinValue,
                                CitaTermino = C != null ? C.CitaTermino : DateTime.MinValue,
                                Trabajador = C.Trabajador ?? "",
                                Patron = C.Patron ?? "",
                                SedeID = C != null && C.SedeID > 0 ? C.SedeID : 0,
                                Activo = C.Activo,
                                UsuarioCaptura = C.UsuarioCaptura,
                                FechaCaptura = C.FechaCaptura,
                                UsuarioModifico = C.UsuarioModifico,
                                FechaModifico = C.FechaModifico,
                                EstatusCitaID = C.EstatusCitaID,
                                VentanillaID = C != null && C.VentanillaID > 0 ? C.VentanillaID : Convert.ToInt16(0)
                            };



                if (citas.Any())
                {
                    var ci = await citas.ToListAsync();
                    citaR.CitaID = ci.FirstOrDefault().CitaID;
                    citaR.PrecapturaRatificacionID = ci.FirstOrDefault().PrecapturaRatificacionID;
                    citaR.CitaInicio = ci.FirstOrDefault().CitaInicio;
                    citaR.CitaTermino = ci.FirstOrDefault().CitaTermino;
                    citaR.Trabajador = ci.FirstOrDefault().Trabajador;
                    citaR.Patron = ci.FirstOrDefault().Patron;
                    citaR.SedeID = ci.FirstOrDefault().SedeID;
                    citaR.Activo = ci.FirstOrDefault().Activo;
                    citaR.UsuarioCaptura = ci.FirstOrDefault().UsuarioCaptura;
                    citaR.FechaCaptura = ci.FirstOrDefault().FechaCaptura;
                    citaR.UsuarioModifico = ci.FirstOrDefault().UsuarioModifico;
                    citaR.FechaModifico = ci.FirstOrDefault().FechaModifico;
                    citaR.EstatusCitaID = ci.FirstOrDefault().EstatusCitaID;
                    citaR.VentanillaID = ci.FirstOrDefault().VentanillaID;
                }
                if (citaR == null)
                {
                    return NotFound();
                }

                return citaR;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        // GET: api/Cita/5
        [HttpGet("CitaID/{id}")]
        public async Task<ActionResult<Citas>> GetCitaID(Int64? id)
        {
            Citas citaR = new Citas();
            try
            {
                var citas = from C in _context.Cita
                            join S in _context.Set<Sede>() on C.SedeID equals S.SedeID
                            join R in _context.Set<PrecapturaRatificacion>() on C.PrecapturaRatificacionID equals R.PrecapturaRatificacionID
                            join V in _context.Set<Ventanilla>() on C.VentanillaID equals V.VentanillaID
                            join P in _context.Set<PrecapturaPersona>() on R.EmpleadoID equals P.PrecapturaPersonaID
                            join PP in _context.Set<PrecapturaPersona>() on R.PatronID equals PP.PrecapturaPersonaID into PersonaLeft
                            from Per in PersonaLeft.DefaultIfEmpty()
                            join PE in _context.Set<PrecapturaEmpresa>() on R.PatronID equals PE.PrecapturaEmpresaID into EmpresaLeft
                            from Emp in EmpresaLeft.DefaultIfEmpty()
                            where C.CitaID == id
                            && C.Activo == 1
                            select new Citas()
                            {
                                CitaID = C != null && C.CitaID > 0 ? C.CitaID : Convert.ToInt64(0),
                                PrecapturaRatificacionID = C != null && C.PrecapturaRatificacionID != Guid.Empty ? C.PrecapturaRatificacionID : Guid.Empty,
                                CitaInicio = C != null ? C.CitaInicio : DateTime.MinValue,
                                CitaTermino = C != null ? C.CitaTermino : DateTime.MinValue,
                                Trabajador = C.Trabajador ?? "",
                                Patron = C.Patron ?? "",
                                SedeID = C != null && C.SedeID > 0 ? C.SedeID : 0,
                                Activo = C.Activo,
                                UsuarioCaptura = C.UsuarioCaptura,
                                FechaCaptura = C.FechaCaptura,
                                UsuarioModifico = C.UsuarioModifico,
                                FechaModifico = C.FechaModifico,
                                VentanillaID = C != null && C.VentanillaID > 0 ? C.VentanillaID : Convert.ToInt16(0),
                                Ventanilla = new Ventanilla()
                                {
                                    VentanillaID = V.VentanillaID ?? 0,
                                    Nombre = V.Nombre ?? "",
                                    Correo = V.Correo ?? "",

                                },
                                Sede = new Sede()
                                {
                                    SedeID = S.SedeID ?? 0,
                                    Nombre = S.Nombre ?? "",
                                },
                                PrecapturaRatificacion = new PrecapturaRatificaciones()
                                {
                                    NumeroExpediente = R.NumeroExpediente,
                                    FechaCaptura = R.FechaCaptura,

                                    PersonaEmpleado = new PrecapturaPersonas()
                                    {
                                        PrecapturaPersonaID = P.PrecapturaPersonaID,
                                        Nombre = P.Nombre + " " + P.PrimerApellido + " " + P.SegundoApellido,
                                        Correo = P.Correo ?? ""
                                    },
                                    PersonaPatron = new PrecapturaPersonas()
                                    {
                                        PrecapturaPersonaID = Per != null ? Per.PrecapturaPersonaID : Guid.Empty,
                                        Nombre = Per != null && Per.Nombre != null && Per.Nombre != "" && Per.Nombre != string.Empty ? Per.Nombre + " " + Per.PrimerApellido + " " + Per.SegundoApellido : "",
                                        Correo = Per.Correo ?? ""
                                    },
                                    EmpresaPatron = new PrecapturaEmpresas()
                                    {
                                        PrecapturaEmpresaID = Emp != null ? Emp.PrecapturaEmpresaID : Guid.Empty,
                                        RazonSocial = Emp != null && Emp.RazonSocial != null ? Emp.RazonSocial : "",
                                        Correo = Emp.Correo ?? ""
                                    }
                                }
                            };

                if (citas.Any())
                {
                    var ci = await citas.ToListAsync();
                    citaR.CitaID = ci.FirstOrDefault().CitaID;
                    citaR.PrecapturaRatificacionID = ci.FirstOrDefault().PrecapturaRatificacionID;
                    citaR.CitaInicio = ci.FirstOrDefault().CitaInicio;
                    citaR.CitaTermino = ci.FirstOrDefault().CitaTermino;
                    citaR.Trabajador = ci.FirstOrDefault().Trabajador;
                    citaR.Patron = ci.FirstOrDefault().Patron;
                    citaR.Activo = ci.FirstOrDefault().Activo;
                    citaR.UsuarioCaptura = ci.FirstOrDefault().UsuarioCaptura;
                    citaR.FechaCaptura = ci.FirstOrDefault().FechaCaptura;
                    citaR.UsuarioModifico = ci.FirstOrDefault().UsuarioModifico;
                    citaR.FechaModifico = ci.FirstOrDefault().FechaModifico;

                    citaR.Sede = ci.FirstOrDefault().Sede;
                    citaR.PrecapturaRatificacion = ci.FirstOrDefault().PrecapturaRatificacion;


                    citaR.VentanillaID = ci.FirstOrDefault().VentanillaID;
                }
                if (citaR == null)
                {
                    return NotFound();
                }

                return citaR;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        [HttpGet("GetCitaSede/{SedeID}")]
        public async Task<ActionResult<IEnumerable<Citas>>> GetCitaSede(Int16? SedeID)
        {
            List<Citas> citaR = new List<Citas>();
            try
            {
                var citas = from C in _context.Cita
                            join S in _context.Set<Sede>() on C.SedeID equals S.SedeID
                            join R in _context.Set<PrecapturaRatificacion>() on C.PrecapturaRatificacionID equals R.PrecapturaRatificacionID into PRatLeft
                            from pR in PRatLeft.DefaultIfEmpty()

                            join V in _context.Set<Ventanilla>() on C.VentanillaID equals V.VentanillaID
                            join P in _context.Set<PrecapturaPersona>() on pR.EmpleadoID equals P.PrecapturaPersonaID into PPerLeft
                            from PPer in PPerLeft.DefaultIfEmpty()


                            join PP in _context.Set<PrecapturaPersona>() on pR.PatronID equals PP.PrecapturaPersonaID into PersonaLeft
                            from Per in PersonaLeft.DefaultIfEmpty()

                            join PE in _context.Set<PrecapturaEmpresa>() on pR.PatronID equals PE.PrecapturaEmpresaID into EmpresaLeft
                            from Emp in EmpresaLeft.DefaultIfEmpty()
                            where C.SedeID == SedeID
                            && C.Activo == 1
                            select new Citas()
                            {
                                CitaID = C.CitaID,
                                CitaInicio = C.CitaInicio,
                                CitaTermino = C.CitaTermino,
                                Trabajador = C.Trabajador ?? "",
                                Patron = C.Patron ?? "",
                                VentanillaID = C.VentanillaID ?? 0,
                                SedeID = C.SedeID ?? 0,
                                EstatusCitaID = C.EstatusCitaID ?? 0,
                                UsuarioCaptura = C.UsuarioCaptura ?? "",
                                FechaCaptura = C.FechaCaptura,
                                UsuarioModifico = C.UsuarioModifico ?? "",
                                FechaModifico = C.FechaModifico,
                                PrecapturaRatificacionID = C.PrecapturaRatificacionID ?? Guid.Empty,
                                Ventanilla = new Ventanilla()
                                {
                                    VentanillaID = V.VentanillaID ?? 0,
                                    Nombre = V.Nombre ?? "",
                                    Correo = V.Correo ?? "",

                                },
                                Sede = new Sede()
                                {
                                    SedeID = S.SedeID ?? 0,
                                    Nombre = S.Nombre ?? "",
                                },
                                PrecapturaRatificacion = new PrecapturaRatificaciones()
                                {
                                    NumeroExpediente = pR.NumeroExpediente ?? "",
                                    //FechaCaptura = pR.FechaCaptura  ?? DateTime.MinValue,

                                    PersonaEmpleado = new PrecapturaPersonas()
                                    {
                                        PrecapturaPersonaID = PPer != null ? PPer.PrecapturaPersonaID : Guid.Empty,
                                        Nombre = PPer.Nombre + " " + PPer.PrimerApellido + " " + PPer.SegundoApellido
                                    },
                                    PersonaPatron = new PrecapturaPersonas()
                                    {
                                        PrecapturaPersonaID = Per != null ? Per.PrecapturaPersonaID : Guid.Empty,
                                        Nombre = Per != null && Per.Nombre != null && Per.Nombre != "" && Per.Nombre != string.Empty ? Per.Nombre + " " + Per.PrimerApellido + " " + Per.SegundoApellido : "",
                                    },
                                    EmpresaPatron = new PrecapturaEmpresas()
                                    {
                                        PrecapturaEmpresaID = Emp != null ? Emp.PrecapturaEmpresaID : Guid.Empty,
                                        RazonSocial = Emp != null && Emp.RazonSocial != null ? Emp.RazonSocial : "",
                                    }
                                },

                            };
                if (citas == null)
                {
                    return NotFound();
                }

                return citaR = citas.ToList(); ;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        [HttpGet("GetCitaPRat/{PrecapturaRatificacionID}/{SedeID}")]
        public async Task<ActionResult<Citas>> GetCitaPRat(Guid? PrecapturaRatificacionID, Int16? SedeID)
        {
            Citas citaR = new Citas();
            try
            {
                var citas = from C in _context.Cita
                            join S in _context.Set<Sede>() on C.SedeID equals S.SedeID
                            join R in _context.Set<PrecapturaRatificacion>() on C.PrecapturaRatificacionID equals R.PrecapturaRatificacionID
                            join P in _context.Set<PrecapturaPersona>() on R.EmpleadoID equals P.PrecapturaPersonaID
                            join PP in _context.Set<PrecapturaPersona>() on R.PatronID equals PP.PrecapturaPersonaID into PersonaLeft
                            from Per in PersonaLeft.DefaultIfEmpty()
                            join PE in _context.Set<PrecapturaEmpresa>() on R.PatronID equals PE.PrecapturaEmpresaID into EmpresaLeft
                            from Emp in EmpresaLeft.DefaultIfEmpty()
                            where C.SedeID == SedeID
                            && C.PrecapturaRatificacionID == PrecapturaRatificacionID
                            && C.Activo == 1
                            select new Citas()
                            {
                                CitaID = C != null && C.CitaID > 0 ? C.CitaID : Convert.ToInt64(0),
                                CitaInicio = C != null ? C.CitaInicio : DateTime.MinValue,
                                CitaTermino = C != null ? C.CitaTermino : DateTime.MinValue,
                                Trabajador = C.Trabajador ?? "",
                                Patron = C.Patron ?? "",
                                Sede = new Sede()
                                {
                                    SedeID = S.SedeID ?? 0,
                                    Nombre = S.Nombre ?? "",
                                },
                                PrecapturaRatificacion = new PrecapturaRatificaciones()
                                {
                                    NumeroExpediente = R != null && R.NumeroExpediente != string.Empty && R.NumeroExpediente != "" && R.NumeroExpediente != null ? R.NumeroExpediente : "",
                                    FechaCaptura = R != null ? R.FechaCaptura : DateTime.MinValue,
                                    PersonaEmpleado = new PrecapturaPersonas()
                                    {
                                        PrecapturaPersonaID = P != null && P.PrecapturaPersonaID != Guid.Empty ? P.PrecapturaPersonaID : Guid.Empty,
                                        Nombre = P != null && P.Nombre != null && P.Nombre != string.Empty && P.Nombre != "" ? P.Nombre + " " + P.PrimerApellido + " " + P.SegundoApellido : "",
                                    },
                                    PersonaPatron = new PrecapturaPersonas()
                                    {
                                        PrecapturaPersonaID = Per != null && Per.PrecapturaPersonaID != Guid.Empty ? Per.PrecapturaPersonaID : Guid.Empty,
                                        Nombre = Per != null && Per.Nombre != null && Per.Nombre != string.Empty && Per.Nombre != "" ? Per.Nombre + " " + Per.PrimerApellido + " " + Per.SegundoApellido : "",
                                    },
                                    EmpresaPatron = new PrecapturaEmpresas()
                                    {
                                        PrecapturaEmpresaID = Emp != null && Emp.PrecapturaEmpresaID != Guid.Empty ? Emp.PrecapturaEmpresaID : Guid.Empty,
                                        RazonSocial = Emp != null && Emp.RazonSocial != null && Emp.RazonSocial != string.Empty && Emp.RazonSocial != "" ? Emp.RazonSocial : "",
                                    }
                                },

                            };

                if (citas.Any())
                {
                    var ci = await citas.ToListAsync();
                    citaR.CitaID = ci.FirstOrDefault().CitaID;
                    citaR.PrecapturaRatificacionID = ci.FirstOrDefault().PrecapturaRatificacionID;
                    citaR.CitaInicio = ci.FirstOrDefault().CitaInicio;
                    citaR.CitaTermino = ci.FirstOrDefault().CitaTermino;
                    citaR.Trabajador = ci.FirstOrDefault().Trabajador;
                    citaR.Patron = ci.FirstOrDefault().Patron;
                    citaR.PrecapturaRatificacion = ci.FirstOrDefault().PrecapturaRatificacion;
                    citaR.PrecapturaRatificacion.PersonaEmpleado = ci.FirstOrDefault().PrecapturaRatificacion.PersonaEmpleado;
                    citaR.PrecapturaRatificacion.PersonaPatron = ci.FirstOrDefault().PrecapturaRatificacion.PersonaPatron;
                    citaR.PrecapturaRatificacion.EmpresaPatron = ci.FirstOrDefault().PrecapturaRatificacion.EmpresaPatron;
                }
                if (citaR == null)
                {
                    return NotFound();
                }

                return citaR;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        [HttpGet("GetCitaFechaSede/{SedeID}/{anio}/{mes}/{dia}")]
        public async Task<ActionResult<IEnumerable<Citas>>> GetCitaFechaSede(Int16? SedeID, Int16 anio, Int16 mes, Int16 dia)
        {

            try
            {
                List<Citas> citaR = new List<Citas>();
                var citas = from C in _context.Cita
                            join S in _context.Set<Sede>() on C.SedeID equals S.SedeID
                            join V in _context.Set<Ventanilla>() on C.VentanillaID equals V.VentanillaID
                            join R in _context.Set<PrecapturaRatificacion>() on C.PrecapturaRatificacionID equals R.PrecapturaRatificacionID into PRatLeft
                            from PRat in PRatLeft.DefaultIfEmpty()
                            join P in _context.Set<PrecapturaPersona>() on PRat.EmpleadoID equals P.PrecapturaPersonaID into EPerLeft
                            from EPer in EPerLeft.DefaultIfEmpty()
                            join PP in _context.Set<PrecapturaPersona>() on PRat.PatronID equals PP.PrecapturaPersonaID into PersonaLeft
                            from Per in PersonaLeft.DefaultIfEmpty()
                            join PE in _context.Set<PrecapturaEmpresa>() on PRat.PatronID equals PE.PrecapturaEmpresaID into EmpresaLeft
                            from Emp in EmpresaLeft.DefaultIfEmpty()
                            join EC in _context.Set<EstatusCita>() on C.EstatusCitaID equals EC.EstatusCitaID
                            join UM in _context.Set<Usuario>() on C.UsuarioModifico equals UM.Usr

                            where C.SedeID == SedeID
                                    && C.Activo == 1
                                    && C.CitaInicio.Value.Day == dia
                                    && C.CitaInicio.Value.Month == mes
                                    && C.CitaInicio.Value.Year == anio
                            && C.Activo == 1
                            select new Citas()
                            {
                                CitaID = C != null ? C.CitaID : 0,
                                CitaInicio = C != null ? C.CitaInicio : DateTime.MinValue,
                                CitaTermino = C != null ? C.CitaTermino : DateTime.MinValue,
                                Trabajador = C.Trabajador ?? "",
                                Patron = C.Patron ?? "",
                                VentanillaID = C != null ? C.VentanillaID : 0,
                                PrecapturaRatificacionID = C.PrecapturaRatificacionID ?? Guid.Empty,
                                Sede = new Sede()
                                {
                                    SedeID = S.SedeID ?? 0,
                                    Nombre = S.Nombre ?? "",
                                },
                                Ventanilla = new Ventanilla()
                                {
                                    VentanillaID = V.VentanillaID ?? 0,
                                    Nombre = V.Nombre ?? "",
                                },
                                EstatusCita = new EstatusCita()
                                {
                                    EstatusCitaID = (Int16)(EC.EstatusCitaID > 0 ? EC.EstatusCitaID : 0),
                                    Nombre = EC.Nombre ?? "",
                                },
                                PrecapturaRatificacion = new PrecapturaRatificaciones()
                                {
                                    NumeroExpediente = PRat.NumeroExpediente ?? "",
                                    FechaCaptura = PRat != null ? Convert.ToDateTime(PRat.FechaCaptura) : DateTime.MinValue,
                                    TipoPersonaPatron = PRat.TipoPersonaPatron ?? 0,
                                    PersonaEmpleado = new PrecapturaPersonas()
                                    {
                                        PrecapturaPersonaID = EPer != null ? EPer.PrecapturaPersonaID : Guid.Empty,
                                        Nombre = EPer != null ? EPer.Nombre + " " + EPer.PrimerApellido + " " + EPer.SegundoApellido : ""
                                    },
                                    PersonaPatron = new PrecapturaPersonas()
                                    {
                                        PrecapturaPersonaID = Per != null ? Per.PrecapturaPersonaID : Guid.Empty,
                                        Nombre = Per != null && Per.Nombre != null && Per.Nombre != "" && Per.Nombre != string.Empty ? Per.Nombre + " " + Per.PrimerApellido + " " + Per.SegundoApellido : "",
                                    },
                                    EmpresaPatron = new PrecapturaEmpresas()
                                    {
                                        PrecapturaEmpresaID = Emp != null ? Emp.PrecapturaEmpresaID : Guid.Empty,
                                        RazonSocial = Emp != null && Emp.RazonSocial != null ? Emp.RazonSocial : "",
                                    }
                                },
                                Usuario = new Usuario()
                                {
                                    UsuarioID = UM != null && UM.UsuarioID > 0 ? UM.UsuarioID : 0,
                                    Usr = UM.Usr ?? "",
                                    Nombre = UM.Nombre ?? "",
                                    PrimerApellido = UM.PrimerApellido ?? "",
                                    SegundoApellido = UM.SegundoApellido ?? "",
                                },

                            };
                if (citas == null)
                {
                    return NotFound();
                }
                return citaR = citas.ToList(); ;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        // POST: api/Cita
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Cita>> PostCita(Cita cita)
        {
            if (cita.CitaID > 0)
            {
                _context.Entry(cita).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetCita", new { id = cita.CitaID }, cita);
            }
            else
            {
                _context.Cita.Add(cita);
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetCita", new { id = cita.CitaID }, cita);
            }
        }

        // DELETE: api/Cita/5
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteCita(Int64? id)
        {

            var cita = await _context.Cita.FindAsync(id);
            if (cita == null)
            {
                return NotFound();
            }

            cita.Activo = 0;
            _context.Entry(cita).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CitaExists(id))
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

        private bool CitaExists(Int64? id)
        {
            return _context.Cita.Any(e => e.CitaID == id);
        }
    }
}
