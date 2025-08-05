using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace F.Text.Parsing
{
    /// <summary>
    /// Operand corresponding to the Decimal (Double/Decimal) datatypes.
    /// </summary>
    public class DoubleOperand : Operand, IArithmeticOperations, IComparisonOperations
    {
        public DoubleOperand(string szVarName, object varValue)
            : base(szVarName, varValue)
        {
        }
        public DoubleOperand(string szVarName)
            : base(szVarName)
        {
        }
        public override string ToString()
        {
            return m_szVarName;
        }
        public override void ExtractAndSetValue(string szValue, bool bFormula)
        {
            m_VarValue = !bFormula ? Convert.ToDouble(szValue) : 0;
        }
        /// IArithmeticOperations methods.  Return of these methods is again a DoubleOperand
        public IOperand Plus(IOperand rhs)
        {
            if (!(rhs is DoubleOperand))
                throw new PostFixNotation_Exception("Argument invalid in DoubleOperand.Plus : rhs");
            DoubleOperand oprResult = new DoubleOperand("Result", Type.GetType("System.Decimal"));
            oprResult.Value = Convert.ToDouble(this.Value) + Convert.ToDouble(((Operand)rhs).Value);
            return oprResult;
        }
        public IOperand Minus(IOperand rhs)
        {
            if (!(rhs is DoubleOperand))
                throw new PostFixNotation_Exception("Argument invalid in DoubleOperand.Minus : rhs");
            DoubleOperand oprResult = new DoubleOperand("Result", Type.GetType("System.Decimal"));
            oprResult.Value = Convert.ToDouble(this.Value) - Convert.ToDouble(((Operand)rhs).Value);
            return oprResult;
        }
        public IOperand Multiply(IOperand rhs)
        {
            if (!(rhs is DoubleOperand))
                throw new ArgumentException("Argument invalid in DoubleOperand.Multiply : rhs");
            DoubleOperand oprResult = new DoubleOperand("Result", Type.GetType("System.Decimal"));
            oprResult.Value = Convert.ToDouble(this.Value) * Convert.ToDouble(((Operand)rhs).Value);
            return oprResult;
        }
        public IOperand Divide(IOperand rhs)
        {
            if (!(rhs is DoubleOperand))
                throw new PostFixNotation_Exception("Argument invalid in DoubleOperand.Divide : rhs");
            DoubleOperand oprResult = new DoubleOperand("Result", Type.GetType("System.Decimal"));
            oprResult.Value = Convert.ToDouble(this.Value) / Convert.ToDouble(((Operand)rhs).Value);
            return oprResult;
        }
        public IOperand Exponent(IOperand rhs)
        {
            if (!(rhs is DoubleOperand))
                throw new PostFixNotation_Exception("Argument invalid in DoubleOperand.Exponent : rhs");
            DoubleOperand oprResult = new DoubleOperand("Result", Type.GetType("System.Decimal"));
            oprResult.Value = Math.Pow(Convert.ToDouble(this.Value), Convert.ToDouble(((Operand)rhs).Value));
            return oprResult;
        }
        public IOperand Modulo(IOperand rhs)
        {
            if (!(rhs is DoubleOperand))
                throw new PostFixNotation_Exception("Argument invalid in DoubleOperand.Modulo : rhs");
            DoubleOperand oprResult = new DoubleOperand("Result", Type.GetType("System.Decimal"));
            oprResult.Value = Convert.ToDouble(this.Value) % Convert.ToDouble(((Operand)rhs).Value);
            return oprResult;
        }

        /// IComparisonOperators methods.  Return values are always BooleanOperands type
        public IOperand EqualTo(IOperand rhs)
        {
            if (!(rhs is DoubleOperand))
                throw new PostFixNotation_Exception("Argument invalid in DoubleOperand.== : rhs");
            BoolOperand oprResult = new BoolOperand("Result");
            oprResult.Value = Convert.ToDouble(this.Value) == Convert.ToDouble(((Operand)rhs).Value);
            return oprResult;
        }
        public IOperand NotEqualTo(IOperand rhs)
        {
            if (!(rhs is DoubleOperand))
                throw new PostFixNotation_Exception("Argument invalid in DoubleOperand.!= : rhs");
            BoolOperand oprResult = new BoolOperand("Result");
            oprResult.Value = (Convert.ToDouble(this.Value) != Convert.ToDouble(((Operand)rhs).Value)) ? true : false;
            return oprResult;
        }
        public IOperand LessThan(IOperand rhs)
        {
            if (!(rhs is DoubleOperand))
                throw new PostFixNotation_Exception("Argument invalid in DoubleOperand.< : rhs");
            BoolOperand oprResult = new BoolOperand("Result");
            oprResult.Value = (Convert.ToDouble(this.Value) < Convert.ToDouble(((Operand)rhs).Value)) ? true : false;
            return oprResult;
        }
        public IOperand LessThanOrEqualTo(IOperand rhs)
        {
            if (!(rhs is DoubleOperand))
                throw new PostFixNotation_Exception("Argument invalid in DoubleOperand.<= : rhs");
            BoolOperand oprResult = new BoolOperand("Result");
            oprResult.Value = (Convert.ToDouble(this.Value) <= Convert.ToDouble(((Operand)rhs).Value)) ? true : false;
            return oprResult;
        }
        public IOperand GreaterThan(IOperand rhs)
        {
            if (!(rhs is DoubleOperand))
                throw new PostFixNotation_Exception("Argument invalid in DoubleOperand.> : rhs");
            BoolOperand oprResult = new BoolOperand("Result");
            oprResult.Value = (Convert.ToDouble(this.Value) > Convert.ToDouble(((Operand)rhs).Value)) ? true : false;
            return oprResult;
        }
        public IOperand GreaterThanOrEqualTo(IOperand rhs)
        {
            if (!(rhs is DoubleOperand))
                throw new PostFixNotation_Exception("Argument invalid in DoubleOperand.>= : rhs");
            BoolOperand oprResult = new BoolOperand("Result");
            oprResult.Value = (Convert.ToDouble(this.Value) >= Convert.ToDouble(((Operand)rhs).Value)) ? true : false;
            return oprResult;
        }
    }
}
