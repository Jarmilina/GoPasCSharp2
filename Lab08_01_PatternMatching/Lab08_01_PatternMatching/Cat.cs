using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab08_01_PatternMatching
{
    class Cat : Animal
    {
        public string Color { get; set; }
        public void Meow()
        {
            Console.WriteLine("The cat is meowing.");
        }
    }
}
