using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab06_08_ObjectInitializers
{
    class Developer
    {
        //public string FirstName { get; private set; }
        //public string LastName { get; private set; }
        public string FirstName { get; init; }
        public string LastName { get; init; }
    }
}
