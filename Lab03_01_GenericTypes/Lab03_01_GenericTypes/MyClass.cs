using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab03_01_GenericTypes
{
    class MyClass<T>
    {
        //T item;

        public T GetValue()
        {
            //return item;
            //T item;
            //T item = null;
            T item = default(T);
            return item;
        }
    }
}
