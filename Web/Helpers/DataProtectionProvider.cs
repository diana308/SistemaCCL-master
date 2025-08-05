using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.DataProtection;

namespace Web.Helpers
{
    public static class StaticDataProtectionProvider
    {
        private static readonly IDataProtector _protector;

        static StaticDataProtectionProvider()
        {
            var provider = Microsoft.AspNetCore.DataProtection.DataProtectionProvider.Create("SistemaCCL");
            _protector = provider.CreateProtector("URLProtector");
        }

        public static string Encrypt(string plainText)
        {
            return _protector.Protect(plainText);
        }

        public static string Decrypt(string encryptedText)
        {
            return _protector.Unprotect(encryptedText);
        }
    }
}
