using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;

namespace F.Text.Parsing
{

    /// <summary>
    /// Enumerator to enumerate over the tokens.
    /// </summary>
    public class TokenEnumerator : IEnumerator
    {
        Token m_Token;
        int m_nIdx;
        string[] m_strarrTokens;

        public TokenEnumerator(string[] strarrTokens)
        {
            m_strarrTokens = strarrTokens;
            Reset();
        }
        public object Current
        {
            get
            {
                return m_Token;
            }
        }
        public bool MoveNext()
        {
            if (m_nIdx >= m_strarrTokens.Length)
                return false;

            m_Token = new Token(m_strarrTokens[m_nIdx]);
            m_nIdx++;
            return true;
        }
        public void Reset()
        {
            m_nIdx = 0;
        }
    }
}
