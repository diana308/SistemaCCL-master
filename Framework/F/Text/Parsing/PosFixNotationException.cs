using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;

namespace F.Text.Parsing
{
    /// <summary>
    /// For the exceptions thrown by this module.
    /// </summary>
    public class PostFixNotation_Exception : ApplicationException
    {
        public PostFixNotation_Exception()
        {
        }
        public PostFixNotation_Exception(string szMessage)
            : base(szMessage)
        {
        }
        public PostFixNotation_Exception(string szMessage, Exception innerException)
            : base(szMessage, innerException)
        {
        }
    }
}
