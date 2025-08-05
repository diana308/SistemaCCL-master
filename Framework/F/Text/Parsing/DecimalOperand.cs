using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace F.Text.Parsing
{
    /// <summary>
    /// Operand corresponding to the Decimal (Double/Decimal) datatypes.
    /// </summary>
    public class DecimalOperand : Operand, IArithmeticOperations, IComparisonOperations
    {
        public DecimalOperand(string szVarName, object varValue)
            : base(szVarName, varValue)
        {
        }
        public DecimalOperand(string szVarName)
            : base(szVarName)
        {
        }
        public override string ToString()
        {
            return m_szVarName;
        }
        public override void ExtractAndSetValue(string szValue, bool bFormula)
        {
            m_VarValue = !bFormula ? Convert.ToDecimal(szValue) : 0;
        }
        /// IArithmeticOperations methods.  Return of these methods is again a DecimalOperand
        public IOperand Plus(IOperand rhs)
        {
            if (!(rhs is DecimalOperand))
                throw new PostFixNotation_Exception("Argument invalid in DecimalOperand.Plus : rhs");
            DecimalOperand oprResult = new DecimalOperand("Result", Type.GetType("System.Decimal"));
            oprResult.Value = Convert.ToDecimal(this.Value) + Convert.ToDecimal(((Operand)rhs).Value);
            return oprResult;
        }
        public IOperand Minus(IOperand rhs)
        {
            if (!(rhs is DecimalOperand))
                throw new PostFixNotation_Exception("Argument invalid in DecimalOperand.Minus : rhs");
            DecimalOperand oprResult = new DecimalOperand("Result", Type.GetType("System.Decimal"));
            oprResult.Value = Convert.ToDecimal(this.Value) - Convert.ToDecimal(((Operand)rhs).Value);
            return oprResult;
        }
        public IOperand Multiply(IOperand rhs)
        {
            if (!(rhs is DecimalOperand))
                throw new ArgumentException("Argument invalid in DecimalOperand.Multiply : rhs");
            DecimalOperand oprResult = new DecimalOperand("Result", Type.GetType("System.Decimal"));
            oprResult.Value = Convert.ToDecimal(this.Value) * Convert.ToDecimal(((Operand)rhs).Value);
            return oprResult;
        }
        public IOperand Divide(IOperand rhs)
        {
            if (!(rhs is DecimalOperand))
                throw new PostFixNotation_Exception("Argument invalid in DecimalOperand.Divide : rhs");
            DecimalOperand oprResult = new DecimalOperand("Result", Type.GetType("System.Decimal"));
            oprResult.Value = Convert.ToDecimal(this.Value) / Convert.ToDecimal(((Operand)rhs).Value);
            return oprResult;
        }
        public IOperand Exponent(IOperand rhs)
        {
            if (!(rhs is DecimalOperand))
                throw new PostFixNotation_Exception("Argument invalid in DecimalOperand.Exponent : rhs");
            DecimalOperand oprResult = new DecimalOperand("Result", Type.GetType("System.Decimal"));
            oprResult.Value = Convert.ToDecimal (Math.Pow ( Convert.ToDouble (this.Value) , Convert.ToDouble(((Operand)rhs).Value)));
            return oprResult;
        }
        public IOperand Modulo(IOperand rhs)
        {
            if (!(rhs is DecimalOperand))
                throw new PostFixNotation_Exception("Argument invalid in DecimalOperand.Modulo : rhs");
            DecimalOperand oprResult = new DecimalOperand("Result", Type.GetType("System.Decimal"));
            oprResult.Value = Convert.ToDecimal(this.Value) % Convert.ToDecimal(((Operand)rhs).Value);
            return oprResult;
        }

        /// IComparisonOperators methods.  Return values are always BooleanOperands type
        public IOperand EqualTo(IOperand rhs)
        {
            if (!(rhs is DecimalOperand))
                throw new PostFixNotation_Exception("Argument invalid in DecimalOperand.== : rhs");
            BoolOperand oprResult = new BoolOperand("Result");
            oprResult.Value = Convert.ToDecimal(this.Value) == Convert.ToDecimal(((Operand)rhs).Value);
            return oprResult;
        }
        public IOperand NotEqualTo(IOperand rhs)
        {
            if (!(rhs is DecimalOperand))
                throw new PostFixNotation_Exception("Argument invalid in DecimalOperand.!= : rhs");
            BoolOperand oprResult = new BoolOperand("Result");
            oprResult.Value = (Convert.ToDecimal(this.Value) != Convert.ToDecimal(((Operand)rhs).Value)) ? true : false;
            return oprResult;
        }
        public IOperand LessThan(IOperand rhs)
        {
            if (!(rhs is DecimalOperand))
                throw new PostFixNotation_Exception("Argument invalid in DecimalOperand.< : rhs");
            BoolOperand oprResult = new BoolOperand("Result");
            oprResult.Value = (Convert.ToDecimal(this.Value) < Convert.ToDecimal(((Operand)rhs).Value)) ? true : false;
            return oprResult;
        }
        public IOperand LessThanOrEqualTo(IOperand rhs)
        {
            if (!(rhs is DecimalOperand))
                throw new PostFixNotation_Exception("Argument invalid in DecimalOperand.<= : rhs");
            BoolOperand oprResult = new BoolOperand("Result");
            oprResult.Value = (Convert.ToDecimal(this.Value) <= Convert.ToDecimal(((Operand)rhs).Value)) ? true : false;
            return oprResult;
        }
        public IOperand GreaterThan(IOperand rhs)
        {
            if (!(rhs is DecimalOperand))
                throw new PostFixNotation_Exception("Argument invalid in DecimalOperand.> : rhs");
            BoolOperand oprResult = new BoolOperand("Result");
            oprResult.Value = (Convert.ToDecimal(this.Value) > Convert.ToDecimal(((Operand)rhs).Value)) ? true : false;
            return oprResult;
        }
        public IOperand GreaterThanOrEqualTo(IOperand rhs)
        {
            if (!(rhs is DecimalOperand))
                throw new PostFixNotation_Exception("Argument invalid in DecimalOperand.>= : rhs");
            BoolOperand oprResult = new BoolOperand("Result");
            oprResult.Value = (Convert.ToDecimal(this.Value) >= Convert.ToDecimal(((Operand)rhs).Value)) ? true : false;
            return oprResult;
        }
    }
}
