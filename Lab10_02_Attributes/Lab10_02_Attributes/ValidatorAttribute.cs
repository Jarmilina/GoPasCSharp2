using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab10_02_Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    class ValidatorAttribute : Attribute
    {
        public int MaxLength { get; set; }
    }
}
