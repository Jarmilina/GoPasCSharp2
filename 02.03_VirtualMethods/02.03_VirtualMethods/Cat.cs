using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02._03_VirtualMethods
{
    //class Cat : Animal
    class Cat : VirtualAnimal
    {
        public override string Sound()
        //new public string Sound()
        {
            return "meow meow";
        }
    }
}
