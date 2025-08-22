using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab10_02_Attributes
{
    [DebuggerDisplay("FirstName={FirstName}, LastName={LastName}")]
    [Alias("Client")]
    class Customer
    {
        [Alias("Customer ID")]
        public int Id { get; set; }

        [Alias("FName")]
        //[Validator(MaxLength = 10)]
        [Validator(MaxLength = 20)]
        public string FirstName { get; set; }
        [Alias("LName")]
        public string LastName { get; set; }

        [Obsolete("This method is obsolete, use GetFullName() instead.", true)]
        public string GetName()
        {
            return this.FirstName + " " + this.LastName;
        }

        public string GetFullName()
        {
            return this.FirstName + " " + this.LastName;
        }
    }
}
