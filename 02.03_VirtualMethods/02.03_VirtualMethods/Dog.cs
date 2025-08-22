using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02._03_VirtualMethods
{
    //class Dog : Animal
    class Dog : VirtualAnimal
    {
        public override string Sound()
        //new public string Sound()
        {
            return "woof-woof";
        }
    }
}
