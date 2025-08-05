using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;

namespace F.Text.Parsing
{
    /// <summary>
    /// The given expression can be parsed as either Arithmetic or Logical or 
    /// Comparison ExpressionTypes.  This is controlled by the enums 
    /// ExpressionType::ET_ARITHMETIC, ExpressionType::ET_COMPARISON and
    /// ExpressionType::ET_LOGICAL.  A combination of these enum types can also be given.
    /// E.g. To parse the expression as all of these, pass 
    /// ExpressionType.ET_ARITHMETIC|ExpressionType.ET_COMPARISON|ExpressionType.ET_LOGICAL 
    /// to the Tokenizer c'tor.
    /// </summary>
    [Flags]
    public enum ExpressionType
    {
        ET_ARITHMETIC = 0x0001,
        ET_COMPARISON = 0x0002,
        ET_LOGICAL = 0x0004
    }
    /// <summary>
    /// Currently not used.
    /// </summary>
    public enum TokenType
    {
        TT_OPERATOR,
        TT_OPERAND
    }
}