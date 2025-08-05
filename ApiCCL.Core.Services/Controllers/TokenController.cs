using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ApiCCL.Core.Services.Data;
using CCL.Core.BusinessEntities;
using ApiCCL.Core.Services.Auth;
using System.Security.Cryptography;
using System.Text;
using ApiCCL.Core.Services.Common;
using System.Threading;

namespace ApiCCL.Core.Services.Controllers
{
    public class TokenController : Controller
    {
        private readonly CCLContext _context;
        private readonly IJwtAuthenticationService _authService;

        // GET: TokenController
        public ActionResult Index()
        {
            return View();
        }

        // GET: TokenController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: TokenController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TokenController/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        // public ActionResult Create(IFormCollection collection)
        // {
        //     try
        //     {
        //         return RedirectToAction(nameof(Index));
        //     }
        //     catch
        //     {
        //         return View();
        //     }
        // }
        [HttpPost]
        [AllowAnonymous]
        [Route("Token")]
        //public Task<String>(string token)
             //public async Task<ActionResult> PostToken(String token)
               public async Task<ActionResult<UsuarioSesion>> LOGIN([FromBody] UsuarioSesion authinfo)
        {
            string tokenVal;

            try
            {
                UsuarioSesion US = new UsuarioSesion();
                authinfo.Token = Encrypt.GetSHA256(authinfo.Token);
                authinfo.Token = _authService.IsAuthenticated(authinfo.Token);
             
            }
            catch (Exception ex)
            { 

                return NotFound();
            }


            return authinfo;
        }


        // GET: TokenController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: TokenController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TokenController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: TokenController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
