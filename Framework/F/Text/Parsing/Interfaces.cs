using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;

namespace F.Text.Parsing {
    public interface IOperand { }
    public interface IOperator
    {
        IOperand Eval(IOperand lhs, IOperand rhs);
    }

    public interface IArithmeticOperations
    {
        // to support {"+", "-", "*", "/", "%"} operators
        IOperand Plus(IOperand rhs);
        IOperand Minus(IOperand rhs);
        IOperand Multiply(IOperand rhs);
        IOperand Divide(IOperand rhs);
        IOperand Modulo(IOperand rhs);
        IOperand Exponent(IOperand rhs);
    }
    public interface IComparisonOperations
    {
        // to support {"==", "!=","<", "<=", ">", ">="} operators
        IOperand EqualTo(IOperand rhs);
        IOperand NotEqualTo(IOperand rhs);
        IOperand LessThan(IOperand rhs);
        IOperand LessThanOrEqualTo(IOperand rhs);
        IOperand GreaterThan(IOperand rhs);
        IOperand GreaterThanOrEqualTo(IOperand rhs);
    }
    public interface ILogicalOperations
    {
        // to support {"||", "&&" } operators
        IOperand OR(IOperand rhs);
        IOperand AND(IOperand rhs);
    }
    
}
