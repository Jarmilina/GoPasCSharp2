using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab07_05_Closure
{
    class MyClass
    {
        public static void DoIt(MyDelegate d)
        {
            d();
        }
    }
}
