using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;

namespace F.Text.Parsing
{
    /// <summary>
    /// Represents each token in the expression
    /// </summary>
    public class Token
    {
        public Token(string szValue)
        {
            m_szValue = szValue;
        }
        public string Value
        {
            get
            {
                return m_szValue;
            }
        }
        string m_szValue;
    }
}
