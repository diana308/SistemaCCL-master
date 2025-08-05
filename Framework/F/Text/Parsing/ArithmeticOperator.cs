using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace F.Text.Parsing
{
    /// <summary>
    /// Arithmetic Operator Class providing evaluation services for "+-/*%" operators.
    /// </summary>
    public class ArithmeticOperator : Operator
    {
        public ArithmeticOperator(char cOperator)
            : base(cOperator)
        {
        }
        public ArithmeticOperator(string szOperator)
            : base(szOperator)
        {
        }
        //bool bBinaryOperator = true;

        public override IOperand Eval(IOperand lhs, IOperand rhs)
        {
            if (!(lhs is IArithmeticOperations))
                throw new PostFixNotation_Exception("Argument invalid in ArithmeticOperator.Eval - Invalid Expression : lhs");
            switch (m_szOperator)
            {
                case "+":
                    return ((IArithmeticOperations)lhs).Plus(rhs);
                case "-":
                    return ((IArithmeticOperations)lhs).Minus(rhs);
                case "*":
                    return ((IArithmeticOperations)lhs).Multiply(rhs);
                case "/":
                    return ((IArithmeticOperations)lhs).Divide(rhs);
                case "%":
                    return ((IArithmeticOperations)lhs).Modulo(rhs);
                case "^":
                    return ((IArithmeticOperations)lhs).Exponent(rhs);

            }
            throw new PostFixNotation_Exception("Unsupported Arithmetic operation " + m_szOperator);
        }
    }
}
