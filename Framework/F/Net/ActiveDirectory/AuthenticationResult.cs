using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace F.Net.ActiveDirectory
{
    public class AuthenticationResult
    {
        private bool isAuthenticated;

        public bool IsAuthenticated
        {
            get { return isAuthenticated; }
            set { isAuthenticated = value; }
        }
        
        private string nonAuthenticatedReason;

        public string NonAuthenticatedReason
        {
            get { return nonAuthenticatedReason; }
            set { nonAuthenticatedReason = value; }
        }

    }
}
