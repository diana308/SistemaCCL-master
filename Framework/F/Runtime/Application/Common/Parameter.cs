using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace F.Runtime.Application.Common
{
    /// <summary>
    /// Parameter class
    /// </summary>
    public class Parameter
    {
        private string name;
        /// <summary>
        /// Parameter Name Property
        /// </summary>
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        private object value;
        /// <summary>
        /// Parameter Value Property
        /// </summary>
        public object Value
        {
            get { return this.value; }
            set { this.value = value; }
        }
        /// <summary>
        /// Parameter Constructor
        /// </summary>
        /// <param name="pName">Parameter name</param>
        /// <param name="pValue">Parameter value</param>
        public Parameter(string pName, object pValue) {
            this.name  = pName;
            this.value = pValue;
        }
        /// <summary>
        /// Parameter Default Constructor
        /// </summary>
        public Parameter() { 
        
        }
    }
}