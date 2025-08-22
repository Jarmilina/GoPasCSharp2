using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab06_07_ExtensionMethods
{
    class ExtendedString// : ///String
    {
        public string ToSentence(string sentence)
        {
            sentence = sentence[0].ToString().ToUpper() + sentence.Substring(1);
            if (sentence[sentence.Length - 1] != '.')
            {
                sentence += '.';
            }

            return sentence;
        }
    }
}
