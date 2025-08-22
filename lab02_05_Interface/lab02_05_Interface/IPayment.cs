using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab02_05_Interface
{
    interface IPayment
    {
        void ProcessPayment();
        string GetPaymentStatus();
    }
}
