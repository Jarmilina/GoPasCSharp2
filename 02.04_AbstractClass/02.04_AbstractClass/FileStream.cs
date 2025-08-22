using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02._04_AbstractClass
{
    class FileStream : Stream
    {
        public override void Open()
        {
            Console.WriteLine("Opening File Stream");
        }
    }
}
