using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace F.Text
{
    public class InputValidator
    {
         /// <summary>
        /// Value to be validated
        /// </summary>
		public string Value ;
        /// <summary>
        /// Pattern for tokenization
        /// </summary>
		private string Pattern ;
        /// <summary>
        /// Token collection
        /// </summary>
		private Hashtable Tokens ;
        /// <summary>
        /// Last error description
        /// </summary>
		private string lasterror;
        /// <summary>
        /// Flag for a valid read (value)
        /// </summary>
		public bool IsValid ;
		/// <summary>
		/// Obtain the validation tokens from the setted pattern
		/// </summary>
		public void AddTokensFromPattern(){
			if (this.Pattern !=null ){
				ClearTokens ();
                Regex evaluator = new Regex(@"\<(?<token>[\w]+)\>");
				MatchCollection  matches = evaluator.Matches (this.Pattern);
				foreach (Match m in matches)
				{
					AddToken ((string)m.Groups["token"].Value,string.Empty);
				}
			}
			
		}
		/// <summary>
		/// Add a token
		/// </summary>
		/// <param name="name">token name</param>
		/// <param name="value">token initial value</param>
		public void AddToken(string name, string value)
		{
			if (Tokens == null)
				Tokens = new Hashtable();
			if (!Tokens.ContainsKey(name))
			{
				Tokens.Add(name, value);
			}
        
		}
		/// <summary>
		/// Set a value to a token, manualy
		/// </summary>
		/// <param name="name">token name</param>
		/// <param name="value">value to be setted</param>
		public void SetToken(string name, string Value) 
		{
			try
			{
				if (Tokens != null) 
				{
					if (Tokens.ContainsKey(name))
					{
						Tokens[name] = Value;
					}   
				}
			}
			catch(System.Exception ex){
				lasterror = ex.Message;
			}

			
		}
		/// <summary>
		/// Drop a token
		/// </summary>
		/// <param name="name">token name</param>
		public void DropToken(string name){
			if (Tokens != null){
				if (Tokens.ContainsKey(name))
					Tokens.Remove(name);
			}
		}
		/// <summary>
		/// Clear all token collection
		/// </summary>
		public void ClearTokens(){
			if (Tokens != null)
			{
				Tokens.Clear();
			} 
		}
		/// <summary>
		/// Validate readed value using the pattern and regular expression evaluations
		/// </summary>
		/// <returns></returns>
		public bool Validate()
		{
			bool toRet = false;
			try
			{
				if (Pattern != null && Value != null)
				{

					Regex evaluator=new Regex(this.Pattern);
					Match m = evaluator.Match(this.Value);
					Hashtable tokens =(Hashtable) Tokens.Clone();

						if (m!=null)
						foreach (DictionaryEntry token in tokens) 
						{   

							if (token.Key!=null)
								if (m.Groups[(string)token.Key] !=null)
										SetToken(	(string)token.Key,
													(string)m.Groups[(string)token.Key].Value);
						}
					
					if (m !=null)
						toRet= m.Success ;
				}
			}
			catch (System.Exception ex) 
			{ 
				lasterror = "Validate: " + ex.Message;
				toRet = false;
			}        
			return toRet;
		}
		/// <summary>
		/// Get a Token Value
		/// </summary>
		/// <param name="name">token name</param>
		/// <returns></returns>
		public string GetToken(string name)
		{
			string toRet = string.Empty;
			if (Tokens != null)         
				if (Tokens.ContainsKey(name))
					toRet=(string)Tokens[name];
			return toRet;
		}
		/// <summary>
		/// Overloaded class constructor to set the pattern
		/// </summary>
		/// <param name="pattern">Validation pattern (tokenizer expression)</param>
		public InputValidator(string pattern)
		{
			this.Pattern = pattern;
		}
		/// <summary>
		/// Default constructor
		/// </summary>
		public InputValidator()
		{

		}
        /// <summary>
        /// Method to check y all tokens match in the same read
        /// </summary>
        /// <returns></returns>
        public bool IsAllTokensMatched()
        {
            bool toRet = false;
            int items = 0, i = 0;
            if (Tokens != null)
            {
                items = Tokens.Count ;
                foreach (DictionaryEntry en in Tokens)
                {
                    if (en.Value  != null)
                    {
                        if (en.Value.ToString().Length > 0)
                        {
                            i++;
                        }
                    }
                }

                toRet = (items == i);

            }
            return toRet;
        }
		/// <summary>
		/// Set pattern method
		/// </summary>
		/// <param name="pattern"></param>
		public void SetPattern(string pattern)
		{
			this.Pattern = pattern;
		}
		/// <summary>
		/// Get the setted tokenizer pattern
		/// </summary>
		/// <returns></returns>
		public string GetPattern()
		{
			return this.Pattern; 
		}

    }
}
