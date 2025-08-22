using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02._04_AbstractClass
{
    //class Stream
    abstract class Stream
    {
        public void Close()
        {
            Console.WriteLine("Closing Stream");
        }

        //public void Open()
        //{

        //}
        public abstract void Open();
    }
}
