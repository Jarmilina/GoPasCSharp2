using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Lab10_02_Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Class)]
    class AliasAttribute : Attribute
    {
        public string Name { get; set; }
        public AliasAttribute(string name)
        {
            this.Name = name;
        }
    }
}
