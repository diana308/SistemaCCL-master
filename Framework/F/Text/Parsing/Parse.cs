using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;


namespace F.Text.Parsing
{
    class Parse
    {
        public static bool Eval(string Expression, string Pattern)
        {
            try
            {
                Regex evaluator = new Regex(Pattern);
                return evaluator.IsMatch(Expression);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static MatchCollection Match(string Expression, string RegExpession)
        {
            try
            {
                Regex evaluator = new Regex(RegExpession);
                return evaluator.Matches(Expression);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static ArrayList MatchGroupCollection(string Group, MatchCollection Matches)
        {
            try
            {
                ArrayList grpCollection = new ArrayList();
                foreach (Match matched in Matches)
                {
                    grpCollection.Add(matched.Groups[Group].Value);
                }
                return grpCollection;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static ArrayList Discover(string Expression, string RegExp, string Group)
        {
            try
            {
                return MatchGroupCollection(Group, Parse.Match(Expression, RegExp));

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
