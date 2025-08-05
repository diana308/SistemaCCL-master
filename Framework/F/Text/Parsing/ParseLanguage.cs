using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;

namespace F.Text.Parsing
{
    public class ParseLanguage
    {
        public static string RegexReplaceWith(string replaceIn, string toFind, string replaceWith, bool tokenize)
        {
            if (tokenize == false)
            {
                return System.Text.RegularExpressions.Regex.Replace(replaceIn, toFind, replaceWith, System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Multiline);
            }
            else
            {
                string toRet = replaceIn;
                MatchCollection gps = Text.Parsing.Parse.Match(replaceWith, @"<<([\w]+)>>");
                MatchCollection exps =Text.Parsing.Parse.Match(replaceIn, toFind);
                string newExp = string.Empty;
                string gp = string.Empty;

                foreach (Match m in exps)
                {
                    newExp = replaceWith;
                    foreach (Match mx in gps)
                    {
                        try
                        {
                            gp = mx.Value.Replace("<<", "").Replace(">>", "");
                            newExp = newExp.Replace(mx.Value, m.Groups[gp].Value);
                        }
                        catch
                        {

                        }


                    }
                    toRet = toRet.Replace(m.Value, newExp);
                }
                return toRet;
            }
        }

        public static string evalReplace(string source)
        {
            try
            {
                string target = source;
                MatchCollection M = Parse.Match(target, ParseLanguageSyntax.replace);
                foreach (Match m in M)
                {
                    string IN = m.Groups["in"].Value;
                    IN = IN.Replace(m.Groups["this"].Value, m.Groups["with"].Value);
                    target = target.Replace(m.ToString(), IN);
                }
                return target;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}
