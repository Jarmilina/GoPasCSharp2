using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab06_07_ExtensionMethods.Gopas.ClassExtensionMethods
{
    static class MethodExtender
    {
        public static string ToSentence(this string sentence)
        {
            sentence = sentence[0].ToString().ToUpper() + sentence.Substring(1);
            if (sentence[sentence.Length - 1] != '.')
            {
                sentence += '.';
            }

            return sentence;
        }

        public static string ToString(this Employee employee, bool showId)
        {
            //if (showId) return employee.ToString();
            if (showId)
            {
                return $"[{employee.id}]{employee.FirstName} {employee.LastName}";
            }
            return $"{employee.FirstName} {employee.LastName}";
        }

        public static string ToString()
        {
            return $"This extension method has a same Signature.";
        }
    }
}
