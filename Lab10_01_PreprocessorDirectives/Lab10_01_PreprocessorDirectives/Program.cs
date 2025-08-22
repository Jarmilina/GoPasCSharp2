//#define trial //case sensitive
//#define TRIAL
#define RELEASE

using Lab10_01_PreprocessorDirectives;
using System.Runtime.InteropServices;

class Program
{
    static void Main(string[] args)
    {
        //#if TRIAL
        //    Console.WriteLine("Only in TRIAL");
        //#else
        //    Console.WriteLine("Only in TRIAL");
        //#endif
        //    Console.WriteLine("Every time");

        //     MessageHelper.WriteMessage();

        //#if ENTERPRISE
        //        Console.WriteLine("Only in ENTERPRISE");
        //#elif ENTERPRISE || PROFESSIONAL
        //        Console.WriteLine("Only in ENTERPRISE AND PROFESSIONAL");
        //#elif ENTERPRISE || PROFESSIONAL || TRIAL
        //        Console.WriteLine("Only in ENTERPRISE AND PROFESSIONAL OR TRIAL");
        //#endif

        WriteLog("ENTERPRISE Only");

        intt a;

#if DEBUG && RELEASE
#line 1
#warning A build can't be both debug and release
#line default
#endif

    }

    [System.Diagnostics.Conditional("ENTERPRISE")]
    static void WriteLog(string message)
    { 
        Console.WriteLine(message);
    }
}