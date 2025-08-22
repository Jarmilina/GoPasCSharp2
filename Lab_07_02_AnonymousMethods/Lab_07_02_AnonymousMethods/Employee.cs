using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_07_02_AnonymousMethods
{
    class Employee
    {
        int _id;
        public string Name { get; set; }
        public string ID => "EMP" + _id;
        public Employee( int id, string name)
        {
            _id = id;
            this.Name = name;
        }

        //public override string ToString() => string.Format("{0} {1}", this.ID, this.Name);
        public override string ToString() => $"[{this.ID}] {this.Name}";
    }
}
