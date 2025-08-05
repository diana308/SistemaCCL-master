using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace F.Xml
{
    public class Navigator
    {
        public static XmlNode FindFirstNode(string name, XmlNode N)
        {
            if (N != null)
            {
                if (N.Name.ToLower().Equals(name.ToLower()))
                {
                    return N;
                }
                else
                {
                    if (N.ChildNodes.Count > 0)
                    {
                        foreach (XmlNode n in N.ChildNodes)
                        {
                            XmlNode X;
                            X = FindFirstNode(name, n);
                            if (X != null)
                            {
                                return X;
                            }
                        }
                    }
                    else
                    {
                        XmlNode X;
                        X = FindFirstNode(name, N.NextSibling);
                        if (X != null)
                        {
                            return X;
                        }
                    }
                }
            }
            return null;
        }
    }
}
