using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ApiCCL.Core.Services.Data;
using ApiCCL.Core.Services.Common;

namespace ApiCCL.Core.Services.Auth
{
    public class JwtAuthenticationService : IJwtAuthenticationService
    {
        private readonly string _key;
        private readonly ApiCCL.Core.Services.Data.CCLContext _context;

        public JwtAuthenticationService(string key, IConfiguration cfg)
        {
            _key = key;
            //Environment.GetEnvironmentVariable("CCLContext");
            var connectionstring =  cfg.GetConnectionString("CCLContext");

            var optionsBuilder = new DbContextOptionsBuilder<CCLContext>();
            optionsBuilder.UseSqlServer(connectionstring);

            _context = new CCLContext(optionsBuilder.Options);
            
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public async Task<string> Authenticate(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return null;
            }
            else
            {
                var users = await _context.Usuario.ToListAsync ();

                if (users == null)
                {
                    return null;
                }
                else
                {
                    var U = users.FirstOrDefault(u => u.Usr.Equals(username));
                    if(U != null)
                    {
                        var aES = new ApiCCL.Core.Services.Common.AES256();
                        var pass = Encrypt.GetSHA256(U.Psw);
                        //ApiCCL.Core.Services.Common.AES256.UTF8BytesToString(ApiCCL.Core.Services.Common.AES256.Decrypt(U.Psw, aES.PassKey));
                        if (!password.Equals(pass))
                        {
                            return null;
                        }
                    }
                    else
                    {
                        return null;
                    }
                    
                }
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenKey = Encoding.ASCII.GetBytes(_key);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name, username)
                }),
                Expires = DateTime.UtcNow.AddHours(8), //1  AddHours(8)
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(tokenKey), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public string IsAuthenticated(string username)
        {

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenKey = Encoding.ASCII.GetBytes(_key);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name, username)
                }),
                Expires = DateTime.UtcNow.AddHours(8), //1  AddHours(8)
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(tokenKey), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}



