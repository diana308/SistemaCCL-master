using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;

namespace F.Text.Parsing
{
    
    /// <summary>
    /// Summary description for PostFixParser.
    /// </summary>
    public class PostFixParser
    {
        public PostFixParser()
        {
        }
        public object EvaluateExpression(string szExpr, Type varType, bool bFormula, Hashtable htValues)
        {
            ArrayList arrExpr = GetPostFixNotation(szExpr, varType, bFormula);
            return EvaluatePostFixNotation(arrExpr, varType, htValues);
        }

        #region PostFixParser
        /// <summary>
        /// 1.	Initialize an empty stack (string stack), prepare input infix expression and clear PostFixNotation string 
        ///	2.	Repeat until we reach end of infix expression 
        ///		I.	Get token (operand or operator); skip white spaces 
        ///		II.	If token is: 
        ///			a.	Left parenthesis: Push it into stack 
        ///			b.	Right parenthesis: Keep popping from the stack and appending to 
        ///				PostFixNotation string until we reach the left parenthesis.
        ///				If stack becomes empty and we didn't reach the left parenthesis 
        ///				then break out with error "Unbalanced parenthesis" 
        ///			c.	Operator: If stack is empty or operator has a higher precedence than 
        ///				the top of the stack then push operator into stack. 
        ///				Else if operator has lower precedence then we keep popping and 
        ///				appending to PostFixNotation string, this is repeated until operator in stack 
        ///				has lower precedence than the current operator. 
        ///			d.	An operand: we simply append it to PostFixNotation string. 
        ///		III.	When the infix expression is finished, we start popping off the stack and 
        ///				appending to PostFixNotation string till stack becomes empty. 
        ///
        /// </summary>
        /// <param name=szExpr></param>
        /// 		
        public ArrayList GetPostFixNotation(string szExpr, Type varType, bool bFormula)
        {
            Stack stkOp = new Stack();
            ArrayList arrFinalExpr = new ArrayList();
            string szResult = "";

            Tokenizer tknzr = new Tokenizer(szExpr);
            foreach (Token token in tknzr)
            {
                string szToken = token.Value.Trim();
                if (szToken.Length == 0)
                    continue;
                if (!OperatorHelper.IsOperator(szToken))
                {
                    Operand oprnd = OperandHelper.CreateOperand(szToken, varType);
                    oprnd.ExtractAndSetValue(szToken, bFormula);
                    arrFinalExpr.Add(oprnd);

                    szResult += szToken;
                    continue;
                }
                string szOp = szToken;
                if (szOp == "(")
                {
                    stkOp.Push(szOp);
                }
                else if (szOp == ")")
                {
                    string szTop;
                    while ((szTop = (string)stkOp.Pop()) != "(")
                    {
                        IOperator oprtr = OperatorHelper.CreateOperator(szTop);
                        arrFinalExpr.Add(oprtr);

                        szResult += szTop;

                        if (stkOp.Count == 0)
                            throw new PostFixNotation_Exception("Unmatched braces!");
                    }
                }
                else
                {
                    if (stkOp.Count == 0 || (string)stkOp.Peek() == "("
                        || OperatorHelper.IsHigherPrecOperator(szOp, (string)stkOp.Peek()))
                    {
                        stkOp.Push(szOp);
                    }
                    else
                    {
                        while (stkOp.Count != 0)
                        {
                            if (OperatorHelper.IsLowerPrecOperator(szOp, (string)stkOp.Peek())
                                || OperatorHelper.IsEqualPrecOperator(szOp, (string)stkOp.Peek()))
                            {
                                string szTop = (string)stkOp.Peek();
                                if (szTop == "(")
                                    break;
                                szTop = (string)stkOp.Pop();

                                IOperator oprtr = OperatorHelper.CreateOperator(szTop);
                                arrFinalExpr.Add(oprtr);

                                szResult += szTop;
                            }
                            else
                                break;
                        }
                        stkOp.Push(szOp);
                    }
                }
            }
            while (stkOp.Count != 0)
            {
                string szTop = (string)stkOp.Pop();
                if (szTop == "(")
                    throw new PostFixNotation_Exception("Unmatched braces");

                IOperator oprtr = OperatorHelper.CreateOperator(szTop);
                arrFinalExpr.Add(oprtr);

                szResult += szTop;
            }
            return arrFinalExpr;
        }

        #endregion

        public string ToString(ArrayList arrExpr)
        {
            string szResult = "";
            foreach (object obj in arrExpr)
            {
                szResult += obj.ToString();
            }
            return szResult;
        }


        #region PostFixNotation_Evaluator

        /// <summary>
        /// Algo of EvaluatePostFixNotation (source : Expression Evaluator : using PostFixNotation by lallous 
        /// in the C++/MFC section of www.CodeProject.com.
        /// 1.	Initialize stack for storing results, prepare input postfix (or PostFixNotation) expression. 
        ///	2.	Start scanning from left to right till we reach end of PostFixNotation expression 
        ///	3.	Get token, if token is: 
        ///		I.	An operator: 
        ///			a.	Get top of stack and store into variable op2; Pop the stack 
        ///			b.	Get top of stack and store into variable op1; Pop the stack 
        ///			c.	Do the operation expression in operator on both op1 and op2 
        ///			d.	Push the result into the stack 
        ///		II.	An operand: stack its numerical representation into our numerical stack. 
        ///	4.	At the end of the PostFixNotation expression, the stack should only have one value and 
        ///	that should be the result and can be retrieved from the top of the stack. 
        /// </summary>
        /// <param name=szExpr>Expression to be evaluated in PostFixNotationotation with
        /// single character variables</param>
        /// <param name=htValues>Values for each of the variables in the expression</param>
        /// 		
        public object EvaluatePostFixNotation(ArrayList arrExpr, Type varType, Hashtable htValues)
        {
            // initialize stack (integer stack) for results
            Stack stPad = new Stack();
            // begin loop : scan from left to right till end of PostFixNotation expression
            foreach (object var in arrExpr)
            {
                Operand op1 = null;
                Operand op2 = null;
                IOperator oprtr = null;
                // Get token
                // if token is 
                if (var is IOperand)
                {
                    // Operand : push onto top of numerical stack
                    stPad.Push(var);
                }
                else if (var is IOperator)
                {
                    // Operator :	
                    //		Pop top of stack into var 1 - op2 first as top of stack is rhs
                    op2 = (Operand)stPad.Pop();
                    if (htValues != null)
                    {
                        if (Text.Input.IsNumeric(op2.Name))
                        {
                            op2.Value = op2.Name;
                        }
                        else
                        {
                            op2.Value = htValues[op2.Name];
                        }
                    }
                    //		Pop top of stack into var 2
                    op1 = (Operand)stPad.Pop();
                    if (htValues != null)
                    {
                        if (Text.Input.IsNumeric(op1.Name))
                        {
                            op1.Value = op1.Name;
                        }
                        else
                        {
                            op1.Value = htValues[op1.Name];
                        }
                    }
                    //		Do operation exp for 'this' operator on var1 and var2
                    oprtr = (IOperator)var;
                    IOperand opRes = oprtr.Eval(op1, op2);
                    //		Push results onto stack
                    stPad.Push(opRes);
                }
            }
            //	end loop
            // stack ends up with single value with final result
            return ((Operand)stPad.Pop()).Value;
        }
        #endregion
    }
    
}
