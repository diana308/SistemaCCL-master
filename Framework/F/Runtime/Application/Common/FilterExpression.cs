using System;
using System.Reflection;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace F.Runtime.Application.Common
{
    /// <summary>
    /// 
    /// </summary>
    public class FilterExpression
    {
        #region Properties
        private string _openEncloser;
        /// <summary>
        /// Opener bracket or separator
        /// </summary>
        public string OpenEncloser
        {
            get { return _openEncloser; }
            set { _openEncloser = value; }
        }
        private string _field;
        /// <summary>
        /// Field to be used in the filter expression
        /// </summary>
        public string Field
        {
            get { return _field; }
            set { _field = value; }
        }
        private string _operator;
        /// <summary>
        /// Operator to apply in the expression
        /// </summary>
        public string Operator
        {
            get { return _operator; }
            set { _operator = value; }
        }
        private string _value;
        /// <summary>
        /// Value
        /// </summary>
        public string Value
        {
            get { return _value; }
            set { _value = value; }
        }
        private string _closeEncloser;
        /// <summary>
        /// Closing braket
        /// </summary>
        public string CloseEncloser
        {
            get { return _closeEncloser; }
            set { _closeEncloser = value; }
        }
        /// <summary>
        /// Is this expression valid
        /// </summary>
        public bool IsValid
        {
            get
            {
                string s = ToString();
                bool t = false;
                if (s != null)
                {
                    s = s.Replace(" ", "");
                    t = (MatchBrakets(s)
                        );
                }
                return t;
            }
        }
        #endregion 

        #region Public Methods
        /// <summary>
        /// Determines if the brakets 
        /// </summary>
        /// <param name="exp"></param>
        /// <returns></returns>
        public static bool MatchBrakets(string exp)
        {
            Int16 op, cl, i;
            op = 0;
            cl = 0;

            if (exp != null)
            {
                for (i = 0; i < exp.Length; i++)
                {
                    if (exp[i] == '(') op++;
                    if (exp[i] == ')') cl++;
                }
            }

            return (cl == op);
        }
        /// <summary>
        /// Converts the filter expression model to string
        /// </summary>
        /// <returns></returns>
        public  string ToString()
        {
            string R = string.Empty;
            try
            {
                R = _openEncloser + " " + _field;

                if (_operator.Contains("begins"))
                {
                    R += " like '" + _value + "%' ";
                }
                else
                    if (_operator.Contains("ends"))
                    {
                        R += " like '%" + _value + "' ";
                    }
                    else
                        if (_operator.Contains("contains"))
                        {
                            R += " like '%" + _value + "%' ";
                        }
                        else
                        {
                            float f = 0;
                            if (float.TryParse(_value, out f))
                            {
                                R += _operator + " " + _value + " ";
                            }
                            else
                            {
                                R += _operator + " '" + _value + "' ";
                            }

                        }
                R += _closeEncloser;
            }
            catch
            {
                R = string.Empty;
            }
            return R;
        }
        /// <summary>
        /// Builds the search expression based on a data type and a value to find
        /// </summary>
        /// <param name="T"></param>
        /// <param name="ToFind"></param>
        /// <returns></returns>
        public static string BuildSearchFilter(Type T, string ToFind)
        {
            try
            {
                string Flt = "";
                if (T != null)
                {
                    foreach (PropertyInfo p in T.GetProperties())
                    {
                        if (p.PropertyType.FullName.Contains("System.String"))
                        {
                            Flt += p.Name + " like '%" + ToFind + "%' Or ";
                        }
                    }
                    if (Flt.Length > 3)
                    {
                        Flt = Flt.Substring(0, Flt.Length - 4);
                    }
                }
                return Flt;
            }

            catch
            {
                return string.Empty;
            }
        }
        #endregion
    }
    /// <summary>
    /// Collection of atomic filter expressions or binary decitions
    /// </summary>
    public class FilterExpressionCollection : List<FilterExpression>
    {
        #region Properties
        /// <summary>
        /// This property determines if a filter expression is correct
        /// </summary>
        public bool IsValid
        {
            get
            {
                string s = ToString();
                bool t = false;
                if (s != null)
                {
                    s = s.Replace(" ", "");
                    t = (!HasInvalidExp(s) &&
                        MatchBrakets(s)
                        );
                }
                return t;
            }
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Converts the filter expression collection in one single filter expression
        /// </summary>
        /// <returns></returns>
        public string ToString()
        {
            string R = string.Empty;
            if (this != null)
            {
                if (this.Count > 0)
                {
                    foreach (FilterExpression f in this)
                    {
                        R += f.ToString();
                    }
                }
            }
            return R;
        }
        /// <summary>
        /// Adds a filter expression into the collection
        /// </summary>
        /// <param name="pOpenEncloser">Opening bracket</param>
        /// <param name="pField">Field to be used in the expression</param>
        /// <param name="pOperator">Operator to be used</param>
        /// <param name="pValue">Comparation value</param>
        /// <param name="pCloseEncloser">Closing bracket</param>
        /// <returns></returns>
        public FilterExpression Add(string pOpenEncloser, string pField, string pOperator, string pValue, string pCloseEncloser)
        {
            FilterExpression itm = new FilterExpression();
            itm.OpenEncloser = pOpenEncloser;
            itm.Field = pField;
            itm.Operator = pOperator;
            itm.Value = pValue;
            itm.CloseEncloser = pCloseEncloser;
            this.Add(itm);
            return itm;

        }
        /// <summary>
        /// Converts the filter expression collection to datatable
        /// </summary>
        /// <returns></returns>
        public DataTable ToDataTable()
        {
            return F.Runtime.Reflection.Reflecter.ToDataTableByProperties(this.ToArray());
        }
        
        /// <summary>
        /// Validates the correctness of an expression
        /// </summary>
        /// <param name="s">expression to validate</param>
        /// <returns></returns>
        public static bool HasInvalidExp(string s)
        {
            if (s != null)
            {
                string exp = s.ToLower().Replace(" ", "");
                return exp.Contains(")(") || exp.EndsWith("and") || exp.EndsWith("or");
            }
            return false;
        }
        /// <summary>
        /// Validate the expression brakets
        /// </summary>
        /// <param name="exp">Filter expression</param>
        /// <returns></returns>
        public static bool MatchBrakets(string exp)
        {
            Int16 op, cl, i;
            op = 0;
            cl = 0;

            if (exp != null)
            {
                for (i = 0; i < exp.Length; i++)
                {
                    if (exp[i] == '(') op++;
                    if (exp[i] == ')') cl++;
                }
            }

            return (cl == op);
        }
        #endregion

    }
    /// <summary>
    /// Arguments for an filter event
    /// </summary>
    public class FilterEventArgs : EventArgs
    {

        #region Properties
        private string exp;
        /// <summary>
        /// Filter expression
        /// </summary>
        public string Expression
        {
            get { return exp; }
            set { exp = value; }
        }
        #endregion

    }

}
