//#define TRIAL
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab10_01_PreprocessorDirectives
{
    static class MessageHelper
    {
        public static void WriteMessage()
        {
#if TRIAL
    Console.WriteLine("Only in TRIAL from MessageHelper");
#endif
    Console.WriteLine("Every time from MessageHelper");
        }
    }
}