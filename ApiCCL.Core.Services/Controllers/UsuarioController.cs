using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiCCL.Core.Services.Data;
using CCL.Core.BusinessEntities;
using ApiCCL.Core.Services.Auth;
using System.Security.Cryptography;
using System.Text;
using ApiCCL.Core.Services.Common;
using System.Threading;
using ApiCCL.Core.Services.Helpers;

namespace ApiCCL.Core.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly CCLContext _context;
        private readonly IJwtAuthenticationService _authService;
        //public UsuarioController(CCLContext context)
        //{
        //    _context = context;

        //}

        public UsuarioController(CCLContext context, Auth.IJwtAuthenticationService authService)
        {
            _context = context;
            _authService = authService;
        }

        // GET: api/Usuarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuario()
        {
            return await _context.Usuario.ToListAsync();
        }

        // GET: api/Usuarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetUsuario(long id)
        {
            var usuario = await _context.Usuario.FindAsync(id);

            if (usuario == null)
            {
                return NotFound();
            }

            return usuario;
        }

        [HttpGet]
        [Route("GetUsuarioDelegado/{SedeID}")]
        public async Task<ActionResult<Usuario>> GetUsuarioDelegado(Int16 SedeID)
        {

            var usuarios = from U in _context.Usuario
                           where U.Delegado==true && U.SedeID == SedeID && U.Activo == 1
                           select new Usuario()
                           {
                               UsuarioID = U.UsuarioID,
                               Nombre = U.Nombre,
                               Activo = U.Activo,
                               PrimerApellido = U.PrimerApellido,
                               SegundoApellido = U.SegundoApellido,
                               NombreCompleto = U.Nombre + ' ' + U.PrimerApellido + ' ' + U.SegundoApellido,
                               Usr = U.Usr,
                               SedeID = SedeID,
                               RolID = U.RolID,
                               Psw = U.Psw,
                               Rol = new Rol() { RolID = U.RolID},

                           };

            Usuario usu = new Usuario();
            if (usuarios.Any())
            {
                var lstusu = await usuarios.ToListAsync();
                usu = lstusu.FirstOrDefault();

            }

            return usu;
        }

        // PUT: api/Usuarios/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        //[HttpPut("{id}")]
        //public async Task<IActionResult> PutUsuario(long id, Usuario usuario)
        //{
        //    if (id != usuario.UsuarioID)
        //    {
        //        return BadRequest();
        //    }

        //    _context.Entry(usuario).State = EntityState.Modified;

        //    try
        //    {
        //        await _context.SaveChangesAsync();
        //    }
        //    catch (DbUpdateConcurrencyException)
        //    {
        //        if (!UsuarioExists(id))
        //        {
        //            return NotFound();
        //        }
        //        else
        //        {
        //            throw;
        //        }
        //    }

        //    return NoContent();
        //}

        // POST: api/Usuarios
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        //[HttpPost]
        //public async Task<ActionResult<Usuario>> PostUsuario(Usuario usuario)
        //{
        //    _context.Usuario.Add(usuario);
        //    await _context.SaveChangesAsync();

        //    return CreatedAtAction("GetUsuario", new { id = usuario.UsuarioID }, usuario);
        //}

        // DELETE: api/Usuarios/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(long id)
        {
            var usuario = await _context.Usuario.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            _context.Usuario.Remove(usuario);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UsuarioExists(long id)
        {
            return _context.Usuario.Any(e => e.UsuarioID == id);
        }

        [HttpPost]
        [AllowAnonymous]
        [Route("LoginCCL")]
        public async Task<ActionResult<UsuarioSesion>> LOGIN([FromBody] UsuarioSesion authinfo)
        {
            if (authinfo == null || string.IsNullOrWhiteSpace(authinfo.Usr) || string.IsNullOrWhiteSpace(authinfo.Psw))
            {
                return BadRequest(new { Message = "El usuario o contraseña no pueden estar vacíos." });
            }

            try
            {
                // Obtiene la lista de usuarios desde la base de datos.
                var users = await _context.Usuario
                    .Where(u => u.RolID != 8 && u.Activo == 1 && u.Usr.ToLower() == authinfo.Usr.ToLower())
                    .ToListAsync();

                if (!users.Any())
                {
                    return Unauthorized(new { Message = "Usuario no autorizado o no existe." });
                }

                var user = users.FirstOrDefault();
                var inputPasswordHash = Encrypt.GetSHA256(authinfo.Psw);

                if (!user.Psw.Equals(inputPasswordHash))
                {
                    return Unauthorized(new { Message = "La contraseña es incorrecta." });
                }

                // Genera el token para el usuario autenticado.
                var token = _authService.IsAuthenticated(user.Usr);

                // Retorna la sesión del usuario con el token.
                return Ok(new UsuarioSesion
                {
                    Usr = user.Usr,
                    Token = token
                });
            }
            catch (Exception ex)
            {
                // Log de error (puedes implementar un servicio de bitácoras aquí).
                // LogError(authinfo.Usr, "LOGIN", ex.Message);

                return StatusCode(500, new { Message = "Ocurrió un error interno en el servidor.", Error = ex.Message });
            }
        }

        //public async Task<ActionResult<UsuarioSesion>> LOGIN([FromBody] UsuarioSesion authinfo)
        //{
        //    var usr = new UsuarioSesion();
        //    //BitacoraPJ BitPJ = new BitacoraPJ();

        //    try
        //    {

        //        var users = await _context.Usuario.ToListAsync();

        //        #region Inicializar bitacora
        //        try
        //        {
        //            /*BitPJ.Anio = Int16.Parse(DateTime.Now.Year.ToString());
        //            BitPJ.Fecha = DateTime.Now;
        //            BitPJ.NumeroExpediente = "00000/0000/00/000";
        //            BitPJ.Servicio = "LOGIN";
        //            BitPJ.SedeID = 0;
        //            BitPJ.Usuario = authinfo.Usr;
        //            */


        //        }
        //        catch (Exception ex) { }
        //        #endregion

        //        if (users == null)
        //        {
        //           // BitPJ.Observaciones = "NOT FOUND";

        //           // _context.BitacoraPJ.Add(BitPJ);
        //           // await _context.SaveChangesAsync();

        //            return NotFound();
        //        }
        //        else
        //        {

        //            var _U = from u in _context.Set<Usuario>()
        //                     where u.RolID != 8 && u.Usr.ToLower().Equals(authinfo.Usr)
        //                            && u.Activo == 1
        //                     select u;


        //            //var U = users.FirstOrDefault(u => u.Usr.Equals(authinfo.Usr)); 
        //            var U = _U.FirstOrDefault();
        //            usr.Usr = "";//authinfo.Usr;
        //            usr.Psw = "";//authinfo.Psw;
        //                         //var pass = authinfo.Codificado ? authinfo.Psw : Encrypt.GetSHA256(authinfo.Psw);
        //            var pass = Encrypt.GetSHA256(authinfo.Psw);

        //            if (U == null)
        //            {
        //                //BitPJ.Observaciones = "SIN PERMISOS";

        //                //_context.BitacoraPJ.Add(BitPJ);
        //                //await _context.SaveChangesAsync();
        //            }
        //            else
        //            {
        //                if (!U.Psw.Equals(pass))
        //                {
        //                    //BitPJ.Observaciones = "PSW INCORRECTO";

        //                    //_context.BitacoraPJ.Add(BitPJ);
        //                    //await _context.SaveChangesAsync();

        //                    return NotFound();
        //                }
        //                else
        //                {
        //                    usr.Token = _authService.IsAuthenticated(authinfo.Usr);

        //                    //BitPJ.Observaciones = "EXITO";

        //                    //_context.BitacoraPJ.Add(BitPJ);
        //                    //await _context.SaveChangesAsync();
        //                }
        //            }

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //BitPJ.Observaciones = "INCORRECTO: " + ex.Message;

        //        //_context.BitacoraPJ.Add(BitPJ);
        //        //await _context.SaveChangesAsync();

        //        return NotFound();
        //    }


        //    return usr;
        //}



        [HttpPost]
        [AllowAnonymous]
        [Route("Login")]
        public async Task<ActionResult<UsuarioSesion>> LOGINPJ([FromBody] UsuarioSesion authinfo)
        {
            var usr = new UsuarioSesion();
            BitacoraPJ BitPJ = new BitacoraPJ();

            try
            {

                var users = await _context.Usuario.ToListAsync();

                #region Inicializar bitacora
                try
                {
                    BitPJ.Anio = Int16.Parse(DateTime.Now.Year.ToString());
                    BitPJ.Fecha = DateTime.Now;
                    BitPJ.NumeroExpediente = "00000/0000/00/000";
                    BitPJ.Servicio = "LOGIN";
                    BitPJ.SedeID = 0;
                    BitPJ.Usuario = authinfo.Usr;


                }
                catch (Exception ex) { }
                #endregion

                if (users == null)
                {
                    BitPJ.Observaciones = "NOT FOUND";

                    _context.BitacoraPJ.Add(BitPJ);
                    await _context.SaveChangesAsync();

                    return NotFound();
                }
                else
                {

                    var _U = from u in _context.Set<Usuario>()
                             where u.RolID == 8 && u.Usr.ToLower().Equals(authinfo.Usr)
                                && u.Activo == 1
                             select u;


                    //var U = users.FirstOrDefault(u => u.Usr.Equals(authinfo.Usr)); 
                    var U = _U.FirstOrDefault();
                    usr.Usr = "";//authinfo.Usr;
                    usr.Psw = "";//authinfo.Psw;
                    var pass = Encrypt.GetSHA256(authinfo.Psw);

                    if (U == null)
                    {
                        BitPJ.Observaciones = "SIN PERMISOS";

                        _context.BitacoraPJ.Add(BitPJ);
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        if (!U.Psw.Equals(pass))
                        {
                            BitPJ.Observaciones = "PSW INCORRECTO";

                            _context.BitacoraPJ.Add(BitPJ);
                            await _context.SaveChangesAsync();

                            return NotFound();
                        }
                        else
                        {
                            usr.Token = _authService.IsAuthenticated(authinfo.Usr);

                            BitPJ.Observaciones = "EXITO";

                            _context.BitacoraPJ.Add(BitPJ);
                            await _context.SaveChangesAsync();
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                BitPJ.Observaciones = "INCORRECTO: " + ex.Message;

                _context.BitacoraPJ.Add(BitPJ);
                await _context.SaveChangesAsync();

                return NotFound();
            }


            return usr;
        }
                
        [HttpGet]
        [Route("RecuperaPsw/{email}")]
        public async Task<ActionResult<Usuario>> RecuperaPsw(string email)
        {
            // Validar que el correo no esté vacío
            if (string.IsNullOrEmpty(email))
            {
                return BadRequest(new { Message = "El correo no puede estar vacío." });
            }

            // Buscar el usuario con el correo proporcionado y activo
            var usuario = await _context.Usuario
                                        .Where(U => U.Correo == email && U.Activo == 1)
                                        .FirstOrDefaultAsync();

            if (usuario == null)
            {
                // Si no se encuentra el usuario, devolver un mensaje de error
                return BadRequest(new { Message = "No se encontró un usuario con ese correo." });
            }

            // Generar un nuevo token
            string newToken = Guid.NewGuid().ToString();
            usuario.Token = newToken; // Actualizar el token del usuario
            usuario.FechaVigencia = DateTime.Now.AddDays(1); //Vigencia solo el día de hoy

            // Actualizar el usuario en la base de datos
            _context.Entry(usuario).State = EntityState.Modified;
            await _context.SaveChangesAsync(); // Guardar los cambios en la base de datos

            // Intentar enviar el correo con el enlace de recuperación
            try
            {
                // Crear una instancia de la clase Correo (asegúrate de que la clase esté correctamente definida)
                Correo CBL = new Correo
                {
                    CorreoDestino = usuario.Correo,
                    Asunto = "Recuperación de contraseña",
                    Cuerpo = //"Hemos recibido una solicitud para restablecer la contraseña de su cuenta del SistemaCCL. Para completar este proceso, haga clic en el siguiente enlace: " +
                    //         $"<a href='https://localhost:44331//usuariopsw/{newToken}'>Recuperar contraseña</a><br><br>" +
                    //         "Si no solicitó este cambio de contraseña, por favor ignore este correo electrónico y su contraseña seguirá siendo la misma."


                        "Hemos recibido una solicitud para restablecer la contraseña de su cuenta del SistemaCCL. Para completar este proceso, haga clic en el siguiente enlace: " +
                                 $"<a href='https://sistemaconciliaciongto.guanajuato.gob.mx//usuariopsw/{newToken}'>Recuperar contraseña</a><br><br>" +
                                 "Si no solicitó este cambio de contraseña, por favor ignore este correo electrónico y su contraseña seguirá siendo la misma."
                };

                // Enviar el correo
                CBL.EnviarCorreo();

                // Si todo fue exitoso, retorna el usuario con el token.
                return Ok(new Usuario
                {
                    Usr = usuario.Usr,
                    Token = usuario.Correo,
                    FechaVigencia = usuario.FechaVigencia
                });

            }
            catch (Exception ex)
            {
                // Si ocurre un error al enviar el correo
                return StatusCode(500, new { Message = "Hubo un error al intentar enviar el correo. Intente nuevamente más tarde.", Error = ex.Message });
            }
        }


        [HttpPut()]
        [AllowAnonymous]
        public async Task<ActionResult<AuthorizeData>> AUTHORIZE([FromBody] CCL.Core.BusinessEntities.AuthorizeData authinfo)
        {

            try
            {

                authinfo.Token = await _authService.Authenticate(authinfo.Usuario, authinfo.Clave);
                authinfo.Clave = string.Empty;

            }
            catch (Exception ex)
            {

                return NotFound();
            }


            return authinfo;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<Usuario>> PostUsuario(Usuario usuario)
        {

            if (usuario.UsuarioID != 0)
            {
                _context.Entry(usuario).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetUsuario", new
                {
                    id = usuario.UsuarioID
                }, usuario);
            }
            else
            {
                var totalSol = from U in _context.Usuario
                               where U.Correo == usuario.Correo                            
                               select new Usuario()
                               {
                                   UsuarioID = U.UsuarioID
                               };
                if(totalSol != null)

                {
                    return BadRequest(new { Message = "El correo de usuario ya esta registrado." });
                }
                else
                {
                    await _context.SaveChangesAsync();
                    return CreatedAtAction("GetUsuario", new { id = usuario.UsuarioID }, usuario);
                }
        
            }
}


    }
}
