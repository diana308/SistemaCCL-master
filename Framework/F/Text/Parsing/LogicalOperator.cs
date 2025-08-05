using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace F.Text.Parsing
{
    /// <summary>
    /// Logical Operator Class providing evaluation services for && and || operators.
    /// </summary>
    public class LogicalOperator : Operator
    {
        public LogicalOperator(char cOperator)
            : base(cOperator)
        {
        }
        public LogicalOperator(string szOperator)
            : base(szOperator)
        {
        }
        //bool bBinaryOperator = true;

        //{"&&", "||"}
        public override IOperand Eval(IOperand lhs, IOperand rhs)
        {
            if (!(lhs is ILogicalOperations))
                throw new PostFixNotation_Exception("Argument invalid in LogicalOperator.Eval - Invalid Expression : lhs");
            
            switch (m_szOperator)
            {
                case "&&":
                    return ((ILogicalOperations)lhs).AND(rhs);
                case "and":
                    return ((ILogicalOperations)lhs).AND(rhs);
                case "||":
                    return ((ILogicalOperations)lhs).OR(rhs);
                case "or":
                    return ((ILogicalOperations)lhs).OR(rhs);
            }
            throw new PostFixNotation_Exception("Unsupported Logical operation " + m_szOperator);
        }
    }
}
