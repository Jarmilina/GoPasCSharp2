using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02._01_Overriding
{
    class Employee : System.Object
    {
        public string FirsName { get; set; }
        public string LastName { get; set; }
        public Employee(string firstName, string lastName)
        {
            FirsName = firstName;
            LastName = lastName;
        }
        public override string ToString()
        {
            return string.Format("{0} {1}", this.FirsName, this.LastName);
        }

        public override bool Equals(object obj)
        {
            Employee temp = obj as Employee;
            if (temp == null)
            {
                return false;
            }

            return ((this.FirsName == this.FirsName)
                && (this.LastName == this.LastName));
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(FirsName, LastName);
        }
    }
}
