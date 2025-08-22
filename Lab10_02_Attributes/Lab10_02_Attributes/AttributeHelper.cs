using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace Lab10_02_Attributes
{
    class AttributeHelper
    {
        public static IEnumerable<string> GetAliases(object o)
        {
            foreach (var field in o.GetType().GetProperties())
            {
                foreach (AliasAttribute item in field.GetCustomAttributes(typeof(AliasAttribute), true))
                {
                    yield return item.Name;
                }

            }
        }

        public static void Validate(object o)
        {
            Type objtype = o.GetType();
            //Loop through all properties
            foreach (PropertyInfo p in objtype.GetProperties())
            {
                //for every property loop through all attributes
                foreach (Attribute a in p.GetCustomAttributes(false))
                {
                    if (a is ValidatorAttribute)
                    {
                        ValidatorAttribute c = (ValidatorAttribute)a;
                        if (c.MaxLength < ((string)p.GetValue(o, null)).Length)
                        {
                            throw new Exception("Max length issues.");
                        }
                    }

                }

            }
        }
    }
}
