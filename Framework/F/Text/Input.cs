using System;
using System.Text.RegularExpressions;

namespace F.Text
{
    public class Input
    {
        /// <summary>
        /// IIf VB.NET equivalen function in C#
        /// </summary>
        /// <param name="expre">Boolean Expression</param>
        /// <param name="trueVal">Value to return in case of expre is true</param>
        /// <param name="falseVal">Value to return in case of expre is false</param>
        /// <returns></returns>
        public static object IIf(bool expre, object trueVal, object falseVal)
        {
            if (expre)
                return trueVal;
            else
                return falseVal;
        }
        /// -----------------------------------------------------------------------------
        /// <summary>
        /// RepeatChar VB.NET function equivalent in C#
        /// 
        /// </summary>
        /// <param name="chr">Char to be repeated</param>
        /// <param name="times">Times to be repeated</param>
        /// <returns></returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  05/19/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static string RepeatChar(char chr, Int16 times)
        {
            string s = string.Empty;
            for (int i = 1; i <= times; i++)
            {
                s += chr;
            }
            return s;
        }
        /// <summary>
        /// VB.NET String.Right function equivalent in C#
        /// </summary>
        /// <param name="str">Source String</param>
        /// <param name="chars">Right chars</param>
        /// <returns></returns>
        public static string Right(string str, int chars)
        {
            string result = "";
            int offset = 0;
            if (str != null)
                if (chars <= str.Length)
                {
                    offset = str.Length - chars;
                    result = str.Substring(offset, chars);
                }
            return result;
        }
        /// <summary>
        /// VB.NET String.Left function equivalent in C#
        /// </summary>
        /// <param name="str">Source String</param>
        /// <param name="chars">Left chars</param>
        /// <returns></returns>
        public static string Left(string str, int chars)
        {
            string result = "";
            int offset = 0;
            if (str != null)
                if (chars <= str.Length)
                {
                    result = str.Substring(offset, chars);
                }
            return result;
        }
        /// <summary>
        /// Chek if expression is numeric
        /// </summary>
        /// <param name="Expression">expression</param>
        /// <returns></returns>
        public static bool IsNumeric(object Expression)
        {
            bool isNum;
            double retNum;

            isNum = Double.TryParse(Convert.ToString(Expression), System.Globalization.NumberStyles.Any, System.Globalization.NumberFormatInfo.InvariantInfo, out retNum);
            return isNum;
        }

        /// <summary>
        /// check if a string is null
        /// </summary>
        /// <param name="Str"></param>
        /// <returns></returns>
        public static bool IsNullString(string Str)
        {
            return (Str.Trim() == "");
        }

        /// <summary>
        /// check if a string is null and returns a default value
        /// </summary>
        /// <param name="Str"></param>
        /// <param name="DefaultValue"></param>
        /// <returns></returns>
        public static object NullString(object Str, object DefaultValue)
        {
            if (Str.GetType().ToString().ToLower() == ("system.string").ToLower())
            {
                if (Convert.ToString(Str).Trim().Length > 0)
                    return Str;
                else
                    return DefaultValue;
            }
            else
            {
                return DefaultValue;
            }
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// Check if a value is not null
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/19/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static bool IsNotNull(object obj)
        {
            return !(obj == null);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// Checks if a value is null
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/19/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static bool IsNull(object obj)
        {
            return (obj == null || obj == DBNull.Value);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// Checks if a value is a "" or nothing and optionaly get a 
        /// </summary>
        /// <param name="value">Value to check</param>
        /// <param name="valueByDefect">By Defect value</param>
        /// <returns></returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/16/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static object IsNullable(object value, object valueByDefect)
        {
            try
            {
                if (Convert.ToString(value) == "" || value == null || value == DBNull.Value)
                {
                    return valueByDefect;
                }
                else
                {
                    return value;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// check is a date is well conformed
        /// </summary>
        /// <param name="value"></param>
        /// <param name="valueByDefect"></param>
        /// <returns></returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/16/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static object CheckDate(DateTime value, object valueByDefect, int pyear, int pmonth, int pday)
        {
            try
            {
                if (value.Year == pyear & value.Month == pmonth & value.Day == pday)
                {
                    return valueByDefect;
                }
                else
                {
                    return value;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        ///  Validates if a value is a date
        /// </summary>
        /// <param name="value">Value to validate</param>
        /// <param name="defaultValue">optional by defect value</param>
        /// <param name="DateFmt">Date Format to Get</param>
        /// <returns></returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/16/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static object DBDate(object value, object defaultValue)
        {
            try
            {

                DateTime dt = (DateTime)value;
                return dt;

            }
            catch
            {
                return defaultValue;
            }
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// Check a value for a DBNull, optionally you can put a by defect value
        /// </summary>
        /// <param name="value">value to check for DBnull</param>
        /// <param name="defaultValue">Optional by defect value</param>
        /// <returns></returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/16/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static object DBValue(object value, object defaultValue)
        {
            return (value == null || value == DBNull.Value ? defaultValue : value);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// Validate a number for DBNull and optinally you can put a by defect value when is null and the format number to get
        /// </summary>
        /// <param name="value">value to check if is a number</param>
        /// <param name="defaultValue">value by defect</param>
        /// <param name="numericFormat">numeric format to get</param>
        /// <returns></returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/16/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static object DBNumber(object value, object defaultValue, string numericFormat)
        {
            return DBValue(value, defaultValue);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// Verifies if obj is not null and return a valid value to compare
        /// </summary>
        /// <param name="obj">Object to validate</param>
        /// <param name="value">Value to return when is the object is null</param>
        /// <returns>object</returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/16/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static object IsNothing(object obj, object value)
        {
            return (obj == null || obj == DBNull.Value ? value : obj);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        ///  Validates if Value is a number and additionaly checks a range of values
        /// </summary>
        /// <param name="Value">value to check if it's a number</param>
        /// <param name="Min">Minimal value for the range is optional</param>
        /// <param name="Max">Maximal value for the range is optional</param>
        /// <returns></returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/16/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static bool ValidateNumber(object Value, object Min, object Max)
        {
            bool IsValid = false;
            try
            {
                double dValue = Convert.ToDouble(Value);
                IsValid = true;
                if (!((Min == null || Min == DBNull.Value)))
                {
                    if (Convert.ToDouble(Value) < Convert.ToDouble(Min))
                    {
                        IsValid = false;
                    }
                }
                if (!((Max == null || Max == DBNull.Value)))
                {
                    if (Convert.ToDouble(Value) > Convert.ToDouble(Max))
                    {
                        IsValid = false;
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return IsValid;
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// Validates if a value is date and can validate a range of dates at sametime
        /// </summary>
        /// <param name="Value">Value to check if is a date</param>
        /// <param name="Min">Minimal valid date is optional</param>
        /// <param name="Max">Maximal valid date is optional</param>
        /// <returns>boolean</returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/16/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static bool ValidateDate(object Value, object Min, object Max)
        {
            bool IsValid = false;
            try
            {
                DateTime dt = (DateTime)Value;

                IsValid = true;
                if (!((Min == null || Min == DBNull.Value)))
                {
                    if (Convert.ToDateTime(Value) < Convert.ToDateTime(Min))
                    {
                        IsValid = false;
                    }
                }
                if (!((Max == null || Max == DBNull.Value)))
                {
                    if (Convert.ToDateTime(Value) > Convert.ToDateTime(Max))
                    {
                        IsValid = false;
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return IsValid;
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// Replace in an expression using regular a expression
        /// </summary>
        /// <param name="Expression"></param>
        /// <param name="RegExpression"></param>
        /// <param name="NewExpression"></param>
        /// <returns></returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/16/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static string ReplaceWithRegEx(string Expression, string RegExpression, string NewExpression)
        {
            return Regex.Replace(Expression, RegExpression, NewExpression);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        ///  Evaluates a string using a Free Regular Expression, if match return true if does not return false
        /// </summary>
        /// <param name="Expression">Expression to validate</param>
        /// <param name="RegExpression">Regular expression for validation</param>
        /// <returns>boolean</returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/16/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static bool ValidateExpression(string Expression, string RegExpression)
        {
            return Regex.IsMatch(Expression, RegExpression);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// Validate a Email input
        /// </summary>
        /// <param name="Value"></param>
        /// <returns></returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/16/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static bool ValidateEmail(string Value)
        {
            return Regex.IsMatch(Value, ("^([\\w-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$"));
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// Cleans a string from non-word o non-printable characters
        /// </summary>
        /// <param name="Value">String to clean</param>
        /// <returns>string</returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/16/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static string CleanString(string Value)
        {
            return Regex.Replace(Value, "[^\\w\\.@-]", "");
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// Change a date string from Format MDY to DMY
        /// </summary>
        /// <param name="InputDate">string date</param>
        /// <returns></returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/16/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static string MDYToDMY(string InputDate)
        {
            return Regex.Replace(InputDate, "\\b(?<month>\\d{1,2})/(?<day>\\d{1,2})/(?<year>\\d{2,4})\\b", "${day}-${month}-${year}");
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// Change a date string from Format DMY to MDY
        /// </summary>
        /// <param name="InputDate">string date</param>
        /// <returns>string</returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/16/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static string DMYToMDY(string InputDate)
        {
            return Regex.Replace(InputDate, "\\b(?(?<day>\\d{1,2})/<month>\\d{1,2})/(?<year>\\d{2,4})\\b", "${month}-${day}-${year}");
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// From a URL o URI extract the Protocol and the port
        /// </summary>
        /// <param name="url">URL string</param>
        /// <returns>string</returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/16/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static string URLProtocolAndPort(string url)
        {
            Regex r = new Regex("^(?<proto>\\w+)://[^/]+?(?<port>:\\d+)?/", RegexOptions.Compiled);
            return r.Match(url).Result("${proto}${port}");
        }

        ///  -----------------------------------------------------------------------------
        /// <summary>
        /// Validate an array of string values to ensure that all it items are not null, you can use Defined too
        /// </summary>
        /// <param name="Values"></param>
        /// <returns>Values</returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/16/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static bool Mandatory(string[] Values)
        {
            bool ReturnValue = true;
            try
            {
                foreach (string Value in Values)
                {
                    if (Value.Length < 1)
                    {
                        ReturnValue = false;
                        goto exitForStatement0;
                    }
                }
            exitForStatement0:
                ;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ReturnValue;
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        ///  Check an array to ensure all it items are not null 
        /// </summary>
        /// <param name="Values">array of objects/values</param>
        /// <returns>boolean</returns>
        /// <remarks>
        /// </remarks>
        /// <history>
        ///   [BC]  6/16/2006  Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static bool Defined(object[] Values)
        {
            bool ReturnValue = true;
            try
            {
                foreach (string value in Values)
                {
                    if (value == null || value == string.Empty)
                    {
                        ReturnValue = false;
                        goto exitForStatement1;
                    }
                }
            exitForStatement1:
                ;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ReturnValue;
        }

    }
}
