using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace F.Runtime.Application.Common
{
    /// <summary>
    /// Sort mode enummerate
    /// </summary>
    public enum SortMode
    {
        NONE,
        ASC,
        DESC
    }
    /// <summary>
    /// 
    /// </summary>
    public class SortExpression
    {
        #region Properties
        private string field;
        /// <summary>
        /// Field to be used as a Sorting criteria
        /// </summary>
        public string Field
        {
            get { return field; }
            set { field = value; }
        }

        private SortMode order;
        /// <summary>
        /// Sort Mode, ASC/DESC
        /// </summary>
        public SortMode Order
        {
            get { return order; }
            set { order = value; }
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// return the sort expression
        /// </summary>
        /// <returns>string</returns>
        public string ToString()
        {
            return field + " " + order.ToString();
        }
        #endregion

    }
    /// <summary>
    /// 
    /// </summary>
    public class SortExpressionCollection : List<SortExpression>
    {
        #region Public Methods
        /// <summary>
        /// Converts the sort expression collection into a single sort expression
        /// </summary>
        /// <returns>string</returns>
        public string ToString()
        {
            string R = string.Empty;
            if (this != null)
            {
                if (this.Count > 0)
                {
                    foreach (SortExpression s in this)
                    {
                        if (s.Order != SortMode.NONE)
                        {
                            R += s.ToString() + ", ";
                        }
                    }
                }
            }
            if (R.Length > 0)
            {
                R = R.Substring(0, R.Length - 2);
            }
            return R;
        }
        /// <summary>
        /// Converts the sort expression collection into a datatable
        /// </summary>
        /// <returns>DataTable</returns>
        public DataTable ToDataTable()
        {
            return F.Runtime.Reflection.Reflecter.ToDataTableByProperties(this.ToArray());
        }
        #endregion 
    }

}
