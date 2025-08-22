using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab06_08_ObjectInitializers
{
    class Employee
    {
        private int id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Department Department { get; set; }

        public Employee(int id)
            {
                this.id = id;
            }

        public override string ToString()
            {
                //return string.Format("[{0}] {1} {2}", id, FirstName, LastName);
                return string.Format("[{0}] {1} {2} {3}", id, FirstName, LastName, Department);
            }
    }
}
