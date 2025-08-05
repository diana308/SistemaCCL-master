using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace F.Runtime.Application.Common
{
    public class Collections
    {
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection"></param>
        /// <param name="parameters"></param>
        /// <param name="all"></param>
        /// <returns></returns>
        public static List<T> FilterCollection<T>(List<T> collection, List<Parameter> parameters, bool all)
        {

            if (collection != null && parameters != null)
            {

                if (collection.Count > 0 && parameters.Count > 0)
                {

                    List<T> result = new List<T>();

                    int match = 0;

                    foreach (T itm in collection)
                    {

                        match = 0;
                        foreach (Parameter p in parameters)
                        {
                            System.Reflection.PropertyInfo pi = itm.GetType().GetProperty(p.Name);
                            if (pi != null)
                            {
                                object val = pi.GetValue(itm, null);
                                if (p.Value != null && val != null)
                                {
                                    if (val is DateTime)
                                    {
                                        if (val.ToString().Trim().StartsWith(p.Value.ToString().Trim())) match++;
                                    }
                                    else
                                        if (val is string)
                                        {
                                            if (p.Value.ToString().Trim().ToLower ().Contains(val.ToString().Trim().ToLower ())) match++;
                                        }
                                        else
                                            if (val.Equals(Convert.ChangeType(p.Value, val.GetType()))) match++;

                                }
                                else
                                {
                                    if (val == p.Value)
                                    {
                                        match++;
                                    }
                                }
                            }
                        }

                        if ((match > 0 && !all) || (match == parameters.Count && all))
                        {
                            result.Add(itm);
                        }

                    }
                    return result;

                }
                else
                    return collection;

            }
            return null;

        }

    }
}
