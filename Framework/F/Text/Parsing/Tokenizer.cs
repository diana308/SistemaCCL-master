using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;

namespace F.Text.Parsing
{
    /// <summary>
    /// Is the tokenizer which does the actual parsing of the expression.
    /// </summary>
    public class Tokenizer : IEnumerable
    {
        public Tokenizer(string szExpression)
            : this(szExpression, ExpressionType.ET_ARITHMETIC |
                ExpressionType.ET_COMPARISON |
                ExpressionType.ET_LOGICAL)
        {
        }
        public Tokenizer(string szExpression, ExpressionType exType)
        {
            m_szExpression = szExpression;
            m_exType = exType;
            m_RegEx = new Regex(OperatorHelper.GetOperatorsRegEx(m_exType));
            m_strarrTokens = SplitExpression(szExpression);
        }
        public IEnumerator GetEnumerator()
        {
            return new TokenEnumerator(m_strarrTokens);
        }
        public string[] SplitExpression(string szExpression)
        {
            return m_RegEx.Split(szExpression);
        }
        ExpressionType m_exType;
        string m_szExpression;
        string[] m_strarrTokens;
        Regex m_RegEx;
    }
}
