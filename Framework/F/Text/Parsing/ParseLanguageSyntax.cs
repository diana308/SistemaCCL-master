using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;


namespace F.Text.Parsing
{
    public class ParseLanguageSyntax
    {
        //<replace this='search string' with='replace string'>source string</replace>
        public static string replace = @"<replace\s+(this\s*=(?<this>'\w*'))\s+(with\s*=(?<with>'\w*'))\s*>(?<in>(.|\n)*)\s*</replace>";

    }
}
